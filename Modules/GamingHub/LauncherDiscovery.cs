using Microsoft.Win32;
using System.IO;
using System.Text.Json;
using System.Xml.Linq;

namespace ZGamingHub;

internal static class LauncherDiscovery
{
    internal static readonly string[] Sources = {"Steam","Epic","GOG","EA","Ubisoft","Xbox","Battle.net","Riot","Rockstar","itch.io","Amazon","HoYoPlay","Other","Manual"};
    static readonly StringComparer Ignore = StringComparer.OrdinalIgnoreCase;
    static bool Recoverable(Exception e) => e is IOException or UnauthorizedAccessException or ArgumentException
        or System.Security.SecurityException or JsonException or System.Xml.XmlException or InvalidOperationException or NotSupportedException;

    static bool Local(string path) => !string.IsNullOrWhiteSpace(path) && Path.IsPathFullyQualified(path)
        && !path.StartsWith(@"\") && !path.StartsWith("//") && Directory.Exists(path)
        && !File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint);

    internal static bool Supported(DriveType type) => type is DriveType.Fixed or DriveType.Removable;

    internal static List<string> ReadyDrives()
    {
        var roots = new List<string>();
        foreach(var drive in DriveInfo.GetDrives())
        {
            try
            {
                if(Supported(drive.DriveType) && drive.IsReady) roots.Add(drive.RootDirectory.FullName);
            }
            catch(Exception ex) when(Recoverable(ex)){}
        }
        return roots;
    }

    internal static IEnumerable<string> SteamFolders(IEnumerable<string> drives)
    {
        foreach(var drive in drives)
        foreach(var relative in new[]{"","SteamLibrary","Steam","Steam Library","Program Files (x86)/Steam",
            "Program Files/Steam","Games","Games/Steam","Games/SteamLibrary","Games/Steam Library","PC Games/SteamLibrary"})
        {
            var path=Path.GetFullPath(Path.Combine(drive,relative));
            if(Directory.Exists(Path.Combine(path,"steamapps"))) yield return path;
        }
    }

    internal static List<GameEntry> ScanDrives(IEnumerable<string> drives,CancellationToken ct)
    {
        var result = new List<GameEntry>();
        foreach(var root in drives)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                if(XboxRoot(root) is {} xbox && !Ignore.Equals(xbox,Path.Combine(root,"XboxGames"))) ScanRoot(xbox,"Xbox",result,ct);
                foreach(var (dir,source) in new[]{("XboxGames","Xbox"),("Riot Games","Riot"),("GOG Games","GOG"),
                    ("EA Games","EA"),("Origin Games","EA"),("Rockstar Games","Rockstar"),("Amazon Games/Library","Amazon"),
                    ("Ubisoft/Ubisoft Game Launcher/games","Ubisoft"),("Battle.net","Battle.net"),("HoYoPlay/games","HoYoPlay")})
                    foreach(var prefix in new[]{"","Program Files","Program Files (x86)","Games","PC Games"})
                        ScanRoot(Path.Combine(root,prefix,dir),source,result,ct);
                foreach(var prefix in new[]{"","Program Files","Program Files (x86)","Games","PC Games"})
                    ScanRoot(Path.Combine(root,prefix),"Battle.net",result,ct);
            }
            catch(Exception ex) when(Recoverable(ex)){}
        }
        return result;
    }

    internal static List<GameEntry> Find(IEnumerable<string> custom,IReadOnlyList<string> drives,CancellationToken ct)
    {
        var result=ScanDrives(drives,ct);
        ScanRoot(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"itch","apps"),"itch.io",result,ct);
        Legendary(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".config","legendary","installed.json"),result,ct);
        Legendary(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"heroic","legendaryConfig","legendary","installed.json"),result,ct);
        RiotMetadata(result,ct);
        RegisteredGames(result,ct);
        foreach(var drive in drives)
        foreach(var folder in new[]{"Games","PC Games","Game Library"})
            ScanRoot(Path.Combine(drive,folder),"Other",result,ct);
        foreach(var path in custom.Take(32)) ScanRoot(path,"Other",result,ct);
        return result;
    }

    internal static void ScanRoot(string path,string source,List<GameEntry> result,CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        try
        {
            if(!Local(path)) return;
            foreach(var folder in Directory.EnumerateDirectories(path).Take(2000))
            {
                ct.ThrowIfCancellationRequested();
                if(result.Count>=LibraryStore.MaxGames) return;
                try
                {
                    if(!Local(folder)) continue;
                    var name=Path.GetFileName(folder);
                    if(new[]{"GameSave","Launcher","Client","Riot Client","Battle.net","Rockstar Games Launcher","Social Club","Shared","Redist","_CommonRedist","Support","Temp","Downloads","DirectX","Redistributables"}.Contains(name,Ignore)) continue;
                    if(source=="Other" && (Directory.Exists(Path.Combine(folder,"steamapps")) ||
                        new[]{"Steam","SteamLibrary","Epic Games","GOG Games","EA Games","Riot Games","XboxGames","Ubisoft","Origin Games","Rockstar Games","Amazon Games","HoYoPlay"}.Contains(name,Ignore))) continue;
                    var exe="";
                    if(source=="Xbox")
                    {
                        var config=Path.Combine(folder,"Content","MicrosoftGame.config");
                        if(!File.Exists(config)||new FileInfo(config).Length>1024*1024) continue;
                        var xml=XDocument.Load(config);
                        var app=xml.Descendants().FirstOrDefault(x=>x.Name.LocalName=="Executable");
                        if(app==null) continue;
                        exe=Path.Combine("Content",(string?)app.Attribute("Name")??"");
                        var label=(string?)xml.Descendants().FirstOrDefault(x=>x.Name.LocalName=="ShellVisuals")?.Attribute("DefaultDisplayName");
                        if(!string.IsNullOrWhiteSpace(label)&&!label.StartsWith("ms-resource:",StringComparison.OrdinalIgnoreCase)) name=label;
                    }
                    else if(source=="Battle.net")
                    {
                        if(!File.Exists(Path.Combine(folder,".build.info"))) continue;
                    }
                    else if(source=="itch.io")
                    {
                        if(!Directory.Exists(Path.Combine(folder,".itch"))) continue;
                    }
                    else
                    {
                        var candidates=Directory.EnumerateFiles(folder,"*.exe").Take(100)
                            .Where(f=>!new[]{"unins","setup","crash","redist","update","install","repair","helper","launcherpatch"}
                                .Any(word=>Path.GetFileName(f).Contains(word,StringComparison.OrdinalIgnoreCase))).ToList();
                        if(candidates.Count==0 && !Directory.Exists(Path.Combine(folder,"__Installer")) &&
                            !Directory.Exists(Path.Combine(folder,"Binaries")) && !Directory.Exists(Path.Combine(folder,"live"))) continue;
                        if(candidates.Count==1) exe=candidates[0];
                    }
                    var entry=AdvancedLibrary.FolderEntry(source,name,folder,exe);
                    if(entry!=null) result.Add(entry);
                }
                catch(Exception ex) when(Recoverable(ex)){}
            }
        }
        catch(Exception ex) when(Recoverable(ex)){}
    }

    static void RiotMetadata(List<GameEntry> result,CancellationToken ct)
    {
        var root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),"Riot Games","Metadata");
        try
        {
            if(!Local(root))return;
            foreach(var folder in Directory.EnumerateDirectories(root).Take(200))
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    if(!Local(folder)||Path.GetFileName(folder).StartsWith("riot_client",StringComparison.OrdinalIgnoreCase))continue;
                    var file=Path.Combine(folder,Path.GetFileName(folder)+".product_settings.yaml");
                    if(!File.Exists(file)||new FileInfo(file).Length>1048576)continue;
                    var line=File.ReadLines(file).Select(x=>x.Trim()).FirstOrDefault(x=>x.StartsWith("product_install_root:",StringComparison.Ordinal));
                    if(line==null)continue;
                    var value=line.Split(':',2)[1].Trim();
                    var path=value.StartsWith('"')?JsonSerializer.Deserialize<string>(value):value.Trim((char)39);
                    if(path!=null && Local(path) && AdvancedLibrary.FolderEntry("Riot",Path.GetFileName(Path.TrimEndingDirectorySeparator(path)),path) is {} game)result.Add(game);
                }
                catch(Exception ex) when(Recoverable(ex)){}
            }
        }
        catch(Exception ex) when(Recoverable(ex)){}
    }

    static void RegisteredGames(List<GameEntry> result,CancellationToken ct)
    {
        if(!OperatingSystem.IsWindows())return;
        foreach(var hive in new[]{RegistryHive.LocalMachine,RegistryHive.CurrentUser})
        foreach(var view in new[]{RegistryView.Registry32,RegistryView.Registry64})
        try
        {
            using var key=RegistryKey.OpenBaseKey(hive,view);
            using var parent=key.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
            if(parent==null)continue;
            foreach(var id in parent.GetSubKeyNames().Take(10000))
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    using var app=parent.OpenSubKey(id);
                    if(app?.GetValue("DisplayName") is not string name || app.GetValue("InstallLocation") is not string path)continue;
                    if(new[]{"launcher","social club","battle.net","riot client","vanguard","anti-cheat","hoyoplay","editor","sdk","redistributable","dedicated server"}.Any(x=>name.Contains(x,StringComparison.OrdinalIgnoreCase)))continue;
                    var source=(app.GetValue("Publisher") as string)?.ToLowerInvariant() switch
                    {
                        string p when p.StartsWith("blizzard entertainment")=>"Battle.net",
                        string p when p.StartsWith("riot games")=>"Riot",
                        string p when p.StartsWith("rockstar games")=>"Rockstar",
                        string p when p.StartsWith("cognosphere")=>"HoYoPlay",
                        string p when p.StartsWith("amazon games")=>"Amazon",
                        _=>null
                    };
                    if(source!=null && Local(path) && AdvancedLibrary.FolderEntry(source,name,path) is {} game) result.Add(game);
                }
                catch(Exception ex) when(Recoverable(ex)){}
            }
        }
        catch(Exception ex) when(Recoverable(ex)){}
    }

    internal static string? XboxRoot(string drive)
    {
        try
        {
            var marker=Path.Combine(drive,".GamingRoot");
            if(!File.Exists(marker)||new FileInfo(marker).Length is <10 or >4096)return null;
            var bytes=File.ReadAllBytes(marker);
            if(!bytes.AsSpan(0,4).SequenceEqual("RGBX"u8))return null;
            var relative=System.Text.Encoding.Unicode.GetString(bytes,8,bytes.Length-8).TrimEnd('\0');
            if(string.IsNullOrWhiteSpace(relative)||Path.IsPathRooted(relative)||relative.Contains(':'))return null;
            var folder=Path.GetFullPath(Path.Combine(drive,relative));
            return folder.StartsWith(Path.TrimEndingDirectorySeparator(drive).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)
                && Local(folder) ? folder : null;
        }
        catch(Exception ex) when(Recoverable(ex)){return null;}
    }

    internal static void Legendary(string file,List<GameEntry> result,CancellationToken ct)
    {
        try
        {
            if(!File.Exists(file)||new FileInfo(file).Length>16777216)return;
            using var doc=JsonDocument.Parse(File.ReadAllBytes(file));
            foreach(var record in doc.RootElement.EnumerateObject().Take(LibraryStore.MaxGames))
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    var item=record.Value;
                    string Read(string key)=>item.TryGetProperty(key,out var field)?field.GetString()??"":"";
                    if(item.TryGetProperty("is_dlc",out var dlc)&&dlc.ValueKind==JsonValueKind.True)continue;
                    var folder=Read("install_path");
                    if(!Local(folder))continue;
                    var game=AdvancedLibrary.FolderEntry("Epic",Read("title"),folder,Read("executable"));
                    if(game!=null&&!string.IsNullOrEmpty(game.Executable)) result.Add(game);
                }
                catch(Exception ex) when(Recoverable(ex)){}
            }
        }
        catch(Exception ex) when(Recoverable(ex)){}
    }

    internal static int Merge(LibraryData data,IEnumerable<GameEntry> games)
    {
        var folders=new HashSet<string>(data.Games.Where(g=>!string.IsNullOrEmpty(g.Folder)).Select(g=>Path.TrimEndingDirectorySeparator(Path.GetFullPath(g.Folder))),Ignore);
        var hidden=new HashSet<string>(data.Hidden,Ignore);
        var additions=new List<GameEntry>();
        foreach(var game in games)
        {
            var folder=Path.TrimEndingDirectorySeparator(Path.GetFullPath(game.Folder));
            if(hidden.Contains(LibraryStore.Key(game))) { folders.Add(folder); continue; }
            if(folders.Add(folder)) additions.Add(game);
        }
        return LibraryStore.MergeMany(data,additions);
    }
}
