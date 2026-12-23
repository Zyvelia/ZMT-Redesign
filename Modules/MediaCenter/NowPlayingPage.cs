using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ZMediaCenter;

public partial class PlayerWindow
{
    private readonly DispatcherTimer nowPageTimer=new(){Interval=TimeSpan.FromMilliseconds(120)};
    private bool nowPageOpen,nowLyricsBusy;
    private int nowLyricsRevision,nowLyricsActive=-1;
    private string? nowLyricsPath;
    private LocalLyrics? nowLyrics;
    private AudioEngine? nowMeterEngine;
    private double nowUnmutedVolume=.5;

    private void InitializeNowPage()
    {
        nowPageTimer.Tick+=(_,_)=>UpdateNowPage();
        InitializeLibraryPlayer();
        InitializeVisualization();
        LibraryWave.Mode="Bars";
        LibraryBanner.IsVisibleChanged+=(_,_)=>SyncPlayerView();
        NowPage.IsVisibleChanged+=(_,_)=>SyncPlayerView();
        Loaded+=(_,_)=>SyncPlayerView();
        Unloaded+=(_,_)=>StopPlayerView();
    }
    private void SyncPlayerView()
    {
        if(closing || !IsLoaded || (!LibraryBanner.IsVisible && !NowPage.IsVisible))
        {
            StopPlayerView();
            return;
        }
        UpdateNowPage();
        nowPageTimer.Start();
    }
    private void StopPlayerView()
    {
        nowPageTimer.Stop();
        LibraryRose.SetPlaying(false);
        Rose.SetPlaying(false);
        SetNowMeterEngine(null);
        SyncZaAnalysis();
        ClearVisualization();
    }
    private void ToggleNowPage(object sender,RoutedEventArgs e)=>SetNowPage(!nowPageOpen);
    private void SetNowPage(bool visible)
    {
        if(visible&&centerDownloads)ShowCenterLibrary();
        if(closing||!ready||nowPageOpen==visible)return;
        nowPageOpen=visible;
        // Hidden retains the measured library, selection, scroll offset and panel preferences.
        LibraryLayoutGrid.Visibility=visible?Visibility.Hidden:Visibility.Visible;
        NowPage.Visibility=visible?Visibility.Visible:Visibility.Collapsed;
        CompactNowPlayingButton.ToolTip=visible?"Return to library":"Open Now Playing";
        System.Windows.Automation.AutomationProperties.SetName(CompactNowPlayingButton,visible?"Return to library":"Open Now Playing");
        LibraryToggleButton.IsEnabled=QueueToggleButton.IsEnabled=FocusButton.IsEnabled=!visible;
        if(!visible)ResetNowLyrics();
        CompactNowPlayingButton.Focus();
        SyncPlayerView();
    }
    private void ResizeNowPage(object sender,SizeChangedEventArgs e)
    {
        bool narrow=e.NewSize.Width<670;
        NowLyricsColumn.Width=narrow?new GridLength(0):new GridLength(1,GridUnitType.Star);
        Grid.SetColumn(NowPageLyricsPanel,narrow?0:1);Grid.SetRow(NowPageLyricsPanel,narrow?1:0);
        NowPageArtPanel.Margin=narrow?new Thickness(0,0,0,10):new Thickness(0,0,10,0);
    }
    private void NowPageMute(object sender,RoutedEventArgs e)
    {if(Volume.Value>0){nowUnmutedVolume=Volume.Value;Volume.Value=0;}else Volume.Value=nowUnmutedVolume;}
    private void NowPageQueue(object sender,RoutedEventArgs e)
    {SetNowPage(false);layout=layout with{QueueVisible=true};layoutFocus=false;ApplyLibraryLayout();SaveLayoutPreferences();}
    private void PlayRoseRow(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(RoseQueue,source) is ListBoxItem row)
        {
            int position=RoseQueue.ItemContainerGenerator.IndexFromContainer(row);
            if(position>=0 && position<queue.Count) Start(position);
        }
    }
    private void UpdateNowPage()
    {
        if(closing||!IsVisible)return;
        if(!nowPageOpen)
        {
            LibraryRose.SetPlaying(playing && opened && current!=null && Window.GetWindow(this)?.WindowState!=WindowState.Minimized);
            UpdateNowMeter();
            return;
        }
        Rose.SetPlaying(playing && opened && current!=null);
        RosePlay.Content=playing ? "Ⅱ  Pause" : "▶  Play";
        NowPageState.Text=current==null?"No track selected":(playing?(opened?"Playing":"Opening…"):resumePending?"Ready to resume":opened?"Paused":"Stopped")+" · "+PlaybackEngineLabel;
        NowPageInfo.Text=current==null?"Select a track from the library to start.":
            (activeStream!=null?"Network stream":Path.GetExtension(current.Path).TrimStart('.').ToUpperInvariant())+
            " · "+Clock(PlaybackPosition())+" / "+(duration>0?Clock(duration):"Live / unknown")+
            (index>=0&&activeStream==null? $" · Queue {index+1:N0} / {queue.Count:N0}":"");
        UpdateNowMeter();UpdateNowLyrics();
    }
    private void SetNowMeterEngine(AudioEngine? engine)
    {
        if(ReferenceEquals(nowMeterEngine,engine))return;
        nowMeterEngine?.EnableLevels(false);nowMeterEngine=engine;engine?.EnableLevels(true);
    }
    private void UpdateNowMeter()
    {
        // Keep the WASAPI source guard explicit; neither source is sampled during a transition.
        var engine=playing&&opened&&incomingAudio==null?advancedAudio:null;
        SetNowMeterEngine(VisualizationActive?engine:null);
        SyncZaAnalysis();
        UpdateVisualization();
    }
    private static string LevelText(double? level)=>level is not double v||!double.IsFinite(v)?"—":v<=0?"−∞ dB":$"{20*Math.Log10(v):0.0} dB";
    private void ResetNowLyrics()
    {nowLyricsRevision++;nowLyricsPath=null;nowLyrics=null;nowLyricsActive=-1;NowLyricsList.ItemsSource=null;}
    private void ReloadNowLyrics(object sender,RoutedEventArgs e){ResetNowLyrics();UpdateNowLyrics();}
    private void UpdateNowLyrics()
    {
        string path=activeStream==null?current?.Path??"":"";
        if(!Paths.Equals(nowLyricsPath,path))
        {
            ResetNowLyrics();nowLyricsPath=path;
            NowLyricsStatus.Text=path.Length==0?(activeStream==null?"Select a track to view lyrics.":"Local lyrics are unavailable for network streams."):"Loading local lyrics…";
        }
        // At most one request in flight, even during fast track changes or repeated reloads.
        if(path.Length>0&&nowLyrics==null&&!nowLyricsBusy)_=LoadNowLyrics(path,nowLyricsRevision);
        if(nowLyrics?.Timed!=true)return;
        int line=nowLyrics.ActiveIndex(PlaybackPosition());
        if(line==nowLyricsActive&&NowLyricsList.SelectedIndex==line)return;
        nowLyricsActive=line;NowLyricsList.SelectedIndex=line;
        if(line>=0)NowLyricsList.ScrollIntoView(NowLyricsList.Items[line]);
    }
    private async Task LoadNowLyrics(string path,int revision)
    {
        nowLyricsBusy=true;
        await lyricsGate.WaitAsync();
        try
        {
            if(closing||!nowPageOpen||revision!=nowLyricsRevision)return;
            var result=await Task.Run(()=>ReadLyrics(path));
            if(closing||!nowPageOpen||revision!=nowLyricsRevision)return;
            nowLyrics=result.Lyrics;NowLyricsList.ItemsSource=nowLyrics.Lines;
            NowLyricsStatus.Text=nowLyrics.Lines.Count==0?"No lyrics found. Add a matching .lrc or .txt beside the track.":(nowLyrics.Timed?"Synchronized · ":"Plain text · ")+result.Source;
            UpdateNowLyrics();
        }
        catch(Exception ex)
        {
            if(!closing&&nowPageOpen&&revision==nowLyricsRevision){nowLyrics=LocalLyrics.Parse("");NowLyricsStatus.Text="Lyrics unavailable: "+ex.Message;}
        }
        finally{lyricsGate.Release();nowLyricsBusy=false;}
    }
    private void DisposeNowPage(){nowPageTimer.Stop();nowPageOpen=false;SetNowMeterEngine(null);SyncZaAnalysis();ClearVisualization();ResetNowLyrics();}
}
