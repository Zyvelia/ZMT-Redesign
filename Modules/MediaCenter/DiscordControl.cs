using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ZModuleSdk;

namespace ZMediaCenter;

public partial class PlayerWindow
{
    private sealed record DiscordSong(string Id,string Title,string Artist,string Album);
    private sealed record DiscordCommand(string Id,string Action,string? Query,int Offset,string? Track,long Expires);
    private sealed record DiscordReply(string Id,bool Ok,string? Error=null,DiscordSong[]? Songs=null,int Total=0,int Offset=0);
    private sealed record DiscordPoll(DiscordCommand? Command);
    private sealed class DiscordControlSession(Uri endpoint,string secret)
    {
        internal readonly Uri Endpoint=endpoint;
        internal readonly string Secret=secret;
        internal readonly CancellationTokenSource Stop=new();
        internal readonly Dictionary<string,(string Path,long Expires)> Tracks=new();
        internal string Status="Connecting…";
    }
    private static readonly JsonSerializerOptions DiscordJson=new(JsonSerializerDefaults.Web);
    private DiscordControlSession? discordControl;
    private string discordRelayAddress="";
    private string? discordLastTrack;
    private string discordTrackEpoch=Guid.NewGuid().ToString("N");
    private static bool DiscordRelayUri(string input,out Uri? uri)
    {
        uri=null;
        if(!Uri.TryCreate(input.Trim(),UriKind.Absolute,out var parsed)||parsed.Scheme!="http"||
            parsed.UserInfo.Length!=0||parsed.AbsolutePath!="/"||parsed.Query.Length!=0||parsed.Fragment.Length!=0||
            !IPAddress.TryParse(parsed.Host,out var ip)||ip.AddressFamily!=AddressFamily.InterNetwork)return false;
        var b=ip.GetAddressBytes();
        if(!IPAddress.IsLoopback(ip)&&!(b[0]==100&&b[1]>=64&&b[1]<=127))return false;
        uri=new Uri(parsed,"poll");return true;
    }
    private void DiscordControlSettings()
    {
        if(!ready||closing)return;
        var panel=new StackPanel{Margin=new Thickness(18)};
        var dialog=new Window{Title="Discord music control",Owner=DialogOwner,Width=510,SizeToContent=SizeToContent.Height,
            WindowStartupLocation=WindowStartupLocation.CenterOwner,Content=panel};
        dialog.SetResourceReference(Window.BackgroundProperty,ModuleTheme.Background);
        dialog.SetResourceReference(Window.ForegroundProperty,ModuleTheme.Text);
        panel.Children.Add(ModuleDesign.Heading("Discord music control"));
        var help=ModuleDesign.Label("Connect to your Gasai music relay over Tailscale. Authorized Discord users can search all indexed songs and playlists and control music while the session is enabled. No tracks are uploaded; the relay receives song details only. The secret stays in memory until disabled.");
        help.TextWrapping=TextWrapping.Wrap;panel.Children.Add(help);
        panel.Children.Add(ModuleDesign.Label("Relay address (numeric Tailscale IPv4 and port)"));
        var address=ModuleDesign.Input();address.Text=discordRelayAddress;address.ToolTip="http://your-Gasai-Tailscale-IPv4:8798/";panel.Children.Add(address);
        panel.Children.Add(ModuleDesign.Label("Relay secret (64 hexadecimal characters)"));
        var password=new PasswordBox{MaxLength=64,Margin=new Thickness(0,4,0,8)};panel.Children.Add(password);
        var permissions=new CheckBox{Content="Share indexed songs, playlists and playback control",IsChecked=false,Margin=new Thickness(0,8,0,8)};
        permissions.SetResourceReference(Control.ForegroundProperty,ModuleTheme.Text);panel.Children.Add(permissions);
        var status=ModuleDesign.Label(discordControl?.Status??"Disabled");status.TextWrapping=TextWrapping.Wrap;panel.Children.Add(status);
        var enable=ModuleDesign.Action("Enable session",()=>{
            if(!DiscordRelayUri(address.Text,out var endpoint)||password.Password.Length!=64||!password.Password.All(Uri.IsHexDigit)){
                status.Text="Enter a valid private relay URL and 64-character secret.";return;
            }
            if(permissions.IsChecked!=true){status.Text="Confirm playback permission first.";return;}
            StopDiscordControl();
            discordRelayAddress=address.Text.Trim();
            var session=new DiscordControlSession(endpoint!,password.Password);
            password.Clear();discordControl=session;_=RunDiscordControlAsync(session);status.Text=session.Status;
        });
        var stop=ModuleDesign.Action("Disable session",()=>{StopDiscordControl();status.Text="Disabled";});
        panel.Children.Add(enable);panel.Children.Add(stop);
        var refresh=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
        refresh.Tick+=(_,_)=>{if(discordControl!=null)status.Text=discordControl.Status;};
        dialog.Closed+=(_,_)=>{refresh.Stop();password.Clear();};
        refresh.Start();dialog.ShowDialog();
    }
    private void StopDiscordControl()
    {
        var previous=discordControl;discordControl=null;
        if(previous!=null){previous.Tracks.Clear();previous.Stop.Cancel();}
    }
    private bool DiscordActive(DiscordControlSession s)=>ReferenceEquals(discordControl,s)&&!closing&&!s.Stop.IsCancellationRequested;
    private static string DiscordText(string? text)=>new string((text??"").Where(c=>!char.IsControl(c)).Take(120).ToArray());
    private bool DiscordAudioPath(string p)=>LocalMedia(p)&&!unavailable.Contains(p)&&(Path.GetExtension(p).ToLowerInvariant() is
        ".mp3" or ".wav" or ".flac" or ".aac" or ".m4a" or ".wma" or ".aiff" or ".aif" or ".ogg" or ".opus");
    private object DiscordSnapshot()
    {
        var path=current?.Path;
        if(!Paths.Equals(path,discordLastTrack)){discordLastTrack=path;discordTrackEpoch=Guid.NewGuid().ToString("N");}
        var share=path!=null&&DiscordAudioPath(path);
        return new{ready=ready&&!saveBlocked&&!closing,title=share?DiscordText(current?.Title):"",
            artist=share?DiscordText(current?.Metadata?.Artist):"",playing=share&&playing,epoch=discordTrackEpoch,
            position=share?PlaybackSession.SafePosition(PlaybackPosition()):0,duration=share?PlaybackSession.SafePosition(duration):0,
            shuffle=library.Shuffle,repeat=library.Repeat,queueCount=queue.Count};
    }
    private async Task RunDiscordControlAsync(DiscordControlSession session)
    {
        var ct=session.Stop.Token;
        using var handler=new HttpClientHandler{AllowAutoRedirect=false,UseProxy=false};
        using var http=new HttpClient(handler){Timeout=TimeSpan.FromSeconds(6)};
        http.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",session.Secret);
        DiscordReply? reply=null;
        try
        {
            while(DiscordActive(session))
            {
                try
                {
                    using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);deadline.CancelAfter(TimeSpan.FromSeconds(8));
                    var requestToken=deadline.Token;
                    using var req=new HttpRequestMessage(HttpMethod.Post,session.Endpoint);
                    req.Content=new StringContent(JsonSerializer.Serialize(new{snapshot=DiscordSnapshot(),reply},DiscordJson),Encoding.UTF8,"application/json");
                    using var res=await http.SendAsync(req,HttpCompletionOption.ResponseHeadersRead,requestToken);
                    res.EnsureSuccessStatusCode();
                    using var stream=await res.Content.ReadAsStreamAsync(requestToken);
                    using var payload=new MemoryStream();var buffer=new byte[4096];
                    int n;while((n=await stream.ReadAsync(buffer.AsMemory(),requestToken))>0){if(payload.Length+n>32768)throw new IOException("Relay response too large");payload.Write(buffer,0,n);}
                    var poll=JsonSerializer.Deserialize<DiscordPoll>(payload.ToArray(),DiscordJson);
                    reply=null;
                    if(!DiscordActive(session))break;
                    session.Status="Connected · Discord control enabled";
                    if(poll?.Command is { } cmd&&cmd.Id is {Length:32}&&cmd.Expires>=DateTimeOffset.UtcNow.ToUnixTimeSeconds())
                        reply=await HandleDiscordCommandAsync(session,cmd,ct);
                    await Task.Delay(750,ct);
                }
                catch(OperationCanceledException) when(ct.IsCancellationRequested){break;}
                catch(Exception){if(!DiscordActive(session))break;session.Status="Relay unavailable · retrying (no command replay)";reply=null;await Task.Delay(3000,ct);}
            }
        }
        catch(OperationCanceledException){}
        finally{session.Tracks.Clear();if(ReferenceEquals(discordControl,session))discordControl=null;session.Stop.Dispose();}
    }
    private bool DiscordCommandValid(DiscordControlSession s,DiscordCommand cmd)=>DiscordActive(s)&&ready&&!saveBlocked&&
        cmd.Expires>=DateTimeOffset.UtcNow.ToUnixTimeSeconds()&&cmd.Expires<=DateTimeOffset.UtcNow.ToUnixTimeSeconds()+30;
    private DiscordSong DiscordResultSong(DiscordControlSession s,Track track)
    {
        var now=Environment.TickCount64;
        foreach(var key in s.Tracks.Where(x=>x.Value.Expires<=now).Select(x=>x.Key).ToArray())s.Tracks.Remove(key);
        if(s.Tracks.Count>=1024)s.Tracks.Remove(s.Tracks.First().Key);
        var id=Guid.NewGuid().ToString("N");s.Tracks[id]=(track.Path,now+600000);
        return new(id,DiscordText(track.Title),DiscordText(track.Metadata?.Artist),DiscordText(track.Metadata?.Album));
    }
    private async Task<DiscordReply> HandleDiscordCommandAsync(DiscordControlSession s,DiscordCommand cmd,CancellationToken ct)
    {
        DiscordReply Fail(string msg)=>new(cmd.Id,false,msg);
        if(!DiscordCommandValid(s,cmd))return Fail("Media Center unavailable or request expired.");
        try
        {
            switch(cmd.Action)
            {
                case "search":
                    if(cmd.Query is not {Length:<=120}||cmd.Offset<0||cmd.Offset>=SqliteMusicLibrary.ResearchCapacity||database==null)return Fail("Invalid search.");
                    var db=database;TrackPage page;
                    await trackQueryGate.WaitAsync(ct);
                    try{page=await ModuleWork.RunAsync(workSession,"Discord music search",token=>db.BrowseDiscordTracks(cmd.Query,cmd.Offset,10,token),ct,WorkPriority.Normal);}
                    finally{trackQueryGate.Release();}
                    var rows=await LoadBrowseRows(page.Paths,ct);
                    if(!DiscordCommandValid(s,cmd))return Fail("Request expired.");
                    return new(cmd.Id,true,Songs:rows.Where(t=>DiscordAudioPath(t.Path)).Select(t=>DiscordResultSong(s,t)).ToArray(),Total:page.Total,Offset:page.Offset);
                case "random":
                    if(database==null)return Fail("Library unavailable.");
                    var randomDb=database;
                    var randomPage=await ModuleWork.RunAsync(workSession,"Discord random song",token=>{
                        var first=randomDb.BrowseDiscordTracks("",0,1,token);
                        return first.Total==0?first:randomDb.BrowseDiscordTracks("",Random.Shared.Next(first.Total),1,token);
                    },ct,WorkPriority.Normal);
                    var randomRows=await LoadBrowseRows(randomPage.Paths,ct);
                    if(!DiscordCommandValid(s,cmd))return Fail("Request expired.");
                    return new(cmd.Id,true,Songs:randomRows.Where(t=>DiscordAudioPath(t.Path)).Select(t=>DiscordResultSong(s,t)).ToArray(),Total:1);
                case "playlists":
                    if(cmd.Offset<0||cmd.Offset>=200)return Fail("Invalid page.");
                    return new(cmd.Id,true,Songs:library.Playlists.Skip(cmd.Offset).Take(10).Select(p=>new DiscordSong(p.Id,DiscordText(p.Name),p.Paths.Count+" tracks","")).ToArray(),Total:library.Playlists.Count,Offset:cmd.Offset);
                case "playlist":
                    var playlist=library.Playlists.FirstOrDefault(p=>p.Id==cmd.Track);
                    if(playlist==null||cmd.Offset<0||cmd.Offset>=SqliteMusicLibrary.ResearchCapacity)return Fail("Playlist unavailable.");
                    var playlistTotal=playlist.Paths.Count;
                    var playlistPaths=playlist.Paths.Skip(cmd.Offset).Take(10).ToArray();
                    var playlistRows=await LoadBrowseRows(playlistPaths,ct);
                    if(!DiscordCommandValid(s,cmd))return Fail("Request expired.");
                    return new(cmd.Id,true,Songs:playlistRows.Where(t=>DiscordAudioPath(t.Path)).Select(t=>DiscordResultSong(s,t)).ToArray(),Total:playlistTotal,Offset:cmd.Offset);
                case "queue_list":
                    if(cmd.Offset<0||cmd.Offset>PlaybackSession.MaxEntries)return Fail("Invalid page.");
                    var queueRows=queue.Skip(cmd.Offset).Take(10).Where(t=>DiscordAudioPath(t.Path)).Select(t=>DiscordResultSong(s,t)).ToArray();
                    return new(cmd.Id,true,Songs:queueRows,Total:queue.Count,Offset:cmd.Offset);
                case "play_track":case "enqueue":
                    if(cmd.Track==null||!s.Tracks.TryGetValue(cmd.Track,out var entry)||entry.Expires<=Environment.TickCount64)return Fail("Search again; selection expired.");
                    if(!library.Tracks.Contains(entry.Path,Paths)||!DiscordAudioPath(entry.Path)||!File.Exists(entry.Path)||Paths.Equals(editingPath,entry.Path))return Fail("Track unavailable.");
                    if(queue.Count>=PlaybackSession.MaxEntries)return Fail("Queue full.");
                    var target=MakeTrack(entry.Path);
                    if(cmd.Action=="play_track"){
                        var at=Math.Clamp(index+1,0,queue.Count);
                        queue.Insert(at,target);shuffleCycle.Remap(i=>i>=at?i+1:i);RefreshQueue();Start(at);
                    }else{queue.Add(target);RefreshQueue();SavePlayback();}
                    break;
                case "play":
                    if(current==null){if(queue.Count==0||!DiscordAudioPath(queue[0].Path))return Fail("No shared music in queue.");Start(0);}
                    else if(!DiscordAudioPath(current.Path))return Fail("Current item is not shared music.");
                    else if(!playing)TogglePlayback();
                    break;
                case "pause":
                    if(current==null||!DiscordAudioPath(current.Path))return Fail("No shared music playing.");
                    if(playing)TogglePlayback();break;
                case "next":case "previous":
                    if(current==null||!DiscordAudioPath(current.Path)||queue.Count==0)return Fail("No shared music queue.");
                    // Do not remotely start a video or an unshared item from a mixed queue.
                    if(queue.Any(t=>!DiscordAudioPath(t.Path)))return Fail("Queue contains unshared media.");
                    if(cmd.Action=="next")Next();else Previous();break;
                case "shuffle":library.Shuffle=!library.Shuffle;shuffleCycle.Reset();if(library.Shuffle&&index>=0)shuffleCycle.Record(index);CancelCrossfade();UpdateModes();Save();break;
                case "repeat":ToggleRepeat(this,new RoutedEventArgs());break;
                default:return Fail("Unsupported action.");
            }
            return new(cmd.Id,true);
        }
        catch(OperationCanceledException){return Fail("Request cancelled.");}
        catch(Exception){return Fail("Player or library temporarily unavailable.");}
    }
}

internal sealed partial class SqliteMusicLibrary
{
    // Search metadata, not absolute paths; only music extensions are included.
    internal TrackPage BrowseDiscordTracks(string term,int offset,int count,CancellationToken token)
    {
        if(offset<0||count is <1 or >10||term.Length>120)throw new ArgumentOutOfRangeException();
        token.ThrowIfCancellationRequested();using var db=new WindowsSqlite(path);Validate(db);using var interrupt=db.InterruptOnCancellation(token);
        db.Execute("BEGIN");
        try{
            string actual=ReadRevision(db);if(actual!=revision||!BrowseCurrent(db,actual))throw new IOException("Music index changed.");
            const string where=" WHERE (?1='' OR instr(title,?1)>0 OR instr(artist,?1)>0 OR instr(album,?1)>0) AND (lower(path) LIKE '%.mp3' OR lower(path) LIKE '%.wav' OR lower(path) LIKE '%.flac' OR lower(path) LIKE '%.aac' OR lower(path) LIKE '%.m4a' OR lower(path) LIKE '%.wma' OR lower(path) LIKE '%.aiff' OR lower(path) LIKE '%.aif' OR lower(path) LIKE '%.ogg' OR lower(path) LIKE '%.opus')";
            int total;using(var q=db.Prepare("SELECT count(*) FROM browse_tracks"+where)){q.Text(1,Key(term));q.Step();total=checked((int)q.ReadNumber(0));}
            var paths=new List<string>(count);
            using(var q=db.Prepare("SELECT path FROM browse_tracks"+where+" ORDER BY title,path_key LIMIT ?2 OFFSET ?3")){
                q.Text(1,Key(term));q.Number(2,count);q.Number(3,offset);while(q.Step()){token.ThrowIfCancellationRequested();paths.Add(q.ReadText(0));}
            }
            token.ThrowIfCancellationRequested();db.Execute("COMMIT");return new(total,offset,paths);
        }catch{db.DisposeTransaction();token.ThrowIfCancellationRequested();throw;}
    }
}
