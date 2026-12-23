using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace ZMediaCenter;

public sealed class MusicThumbnail : Image
{
    private int revision;
    public MusicThumbnail()
    {
        Loaded+=(_,_)=>Reload();
        DataContextChanged+=(_,_)=>Reload();
        Unloaded+=(_,_)=>{revision++;Source=null;};
    }
    private async void Reload()
    {
        int request=++revision;
        Source=null;
        if(!IsLoaded)return;
        DependencyObject? parent=this;
        while(parent!=null && parent is not PlayerWindow) parent=VisualTreeHelper.GetParent(parent);
        if(parent is not PlayerWindow player)return;
        Source=player.FallbackCover;
        string? path=DataContext switch { Track t=>t.Path,Playlist p=>p.Paths.FirstOrDefault(),_=>null };
        if(string.IsNullOrWhiteSpace(path))return;
        await Task.Delay(85);
        if(request!=revision)return;
        var image=await player.ReadThumbnail(path,()=>revision==request);
        if(request==revision && image!=null) Source=image;
    }
}

public partial class PlayerWindow
{
    private readonly SemaphoreSlim thumbnailSlot=new(1);
    internal ImageSource? FallbackCover=>RoseFallback.Source;
    internal async Task<BitmapSource?> ReadThumbnail(string path,Func<bool> relevant)
    {
        if(ArtworkMode=="Off"||!LocalMedia(path)||IsVideoPath(path))return null;
        await thumbnailSlot.WaitAsync();
        try
        {
            if(closing||!relevant())return null;
            return await Task.Run(()=>diskArt.Get(path,64));
        }
        catch(System.IO.IOException){return null;}
        catch(UnauthorizedAccessException){return null;}
        finally{thumbnailSlot.Release();}
    }

    private void InitializeLibraryPlayer()
    {
        using var stream=typeof(PlayerWindow).Assembly.GetManifestResourceStream("ZMediaCenter.ChromeRose.png");
        if(stream!=null)
        {
            var image=new BitmapImage();
            image.BeginInit();
            image.CacheOption=BitmapCacheOption.OnLoad;
            image.DecodePixelWidth=640;
            image.StreamSource=stream;
            image.EndInit();
            image.Freeze();
            var cover=new CroppedBitmap(image,new Int32Rect(280,0,320,320));
            cover.Freeze();
            RoseFallback.Source=cover;
        }
        SizeChanged+=(_,_)=>ArrangePlayer();
        LibraryBanner.IsVisibleChanged+=(_,_)=>ArrangePlayer();
        Loaded+=(_,_)=>ArrangePlayer();
        HeroTitle.SizeChanged+=(_,_)=>ScrollTitle();
        TitleViewport.SizeChanged+=(_,_)=>ScrollTitle();
        HeroTitle.IsVisibleChanged+=(_,_)=>ScrollTitle();
    }

    private void ScrollTitle()
    {
        var offset=(TranslateTransform)HeroTitle.RenderTransform;
        offset.BeginAnimation(TranslateTransform.XProperty,null);
        double overflow=HeroTitle.ActualWidth-TitleViewport.ActualWidth;
        if(!HeroTitle.IsVisible||overflow<2||TitleViewport.ActualWidth<=0||!SystemParameters.ClientAreaAnimation)return;
        var travel=TimeSpan.FromSeconds(Math.Max(2,overflow/36));
        var motion=new DoubleAnimationUsingKeyFrames{AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever};
        motion.KeyFrames.Add(new LinearDoubleKeyFrame(0,TimeSpan.FromSeconds(2)));
        motion.KeyFrames.Add(new LinearDoubleKeyFrame(-overflow,travel+TimeSpan.FromSeconds(2)));
        motion.KeyFrames.Add(new LinearDoubleKeyFrame(-overflow,travel+TimeSpan.FromSeconds(3)));
        offset.BeginAnimation(TranslateTransform.XProperty,motion);
    }

    private void ArrangePlayer()
    {
        // The transport stays underneath the content on every Media Center page.
        // Stack the controls on narrow hosts instead of reserving space for a banner.
        bool narrow=ActualWidth<800;
        HeroCover.Width=HeroCover.Height=narrow?44:54;
        HeroContent.Margin=new Thickness(0);
        CompactInfoColumn.Width=new GridLength(1,GridUnitType.Star);
        CompactTransportColumn.Width=new GridLength(narrow?0:2,GridUnitType.Star);
        Grid.SetRowSpan(PlaybackTrackInfo,narrow?1:2);
        PlaybackTrackInfo.Margin=narrow?new Thickness(0,0,0,3):new Thickness(0,0,12,0);
        Grid.SetColumn(PlaybackControlsGrid,narrow?0:1);
        Grid.SetRow(PlaybackControlsGrid,narrow?1:0);
        Grid.SetColumn(CompactSeekRow,narrow?0:1);
        Grid.SetRow(CompactSeekRow,narrow?2:1);
        HeroTitle.FontSize=15;
        StatusLabel.Visibility=Visibility.Collapsed;
        CountLabel.Visibility=ActualWidth<760?Visibility.Collapsed:Visibility.Visible;
        LibraryTitle.MaxWidth=ActualWidth<800?100:200;
    }
    private void OpenCompactNowPlaying(object sender,RoutedEventArgs e)
    {
        if(centerDownloads){ShowCenterLibrary();SetNowPage(true);return;}
        SetNowPage(!nowPageOpen);
    }
    private void CompactQueueClick(object sender,RoutedEventArgs e)
    {
        if(centerDownloads)ShowCenterLibrary();
        if(nowPageOpen)NowPageQueue(sender,e);
        else ToggleNowPlaying(sender,e);
    }
    private void ShowAddMusicMenu(object sender,RoutedEventArgs e)
    {
        if(sender is not FrameworkElement target)return;
        var menu=MusicMenu(target);
        MusicAction(menu,"Add music files…",AddFiles,!scanning);
        MusicAction(menu,"Add a folder…",AddFolder,!scanning);
        MusicAction(menu,"Import an M3U playlist…",ImportM3u,!scanning);
        menu.Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom;
        menu.IsOpen=true;
    }
    private void ShowCompactTools(object sender,RoutedEventArgs e)
    {
        var menu=MusicMenu(ToolsToggleButton);
        MusicAction(menu,CenterImportButton.Content?.ToString()??"Imports",DownloadInboxClick);
        MusicAction(menu,"Now Playing",(_,__)=>{ShowCenterLibrary();SetNowPage(true);});
        MusicAction(menu,"Rescan all folders",(_,__)=>{ShowCenterLibrary();SetNowPage(false);CheckFiles(this,new RoutedEventArgs());});
        MusicAction(menu,"Audio settings",AudioSettingsClick);
        MusicAction(menu,"Mini player",MiniClick);
        MusicAction(menu,ToolsPanel.Visibility==Visibility.Visible?"Hide advanced tools":"Advanced library and playback tools",(_,__)=>{
            ShowCenterLibrary();SetNowPage(false);
            ToolsPanel.Visibility=ToolsPanel.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;
        });
        menu.Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom;
        menu.IsOpen=true;
    }
    private void ShowPlaybackStatus(object sender,RoutedEventArgs e)
        =>ZModuleSdk.ModuleDesign.Inform(DialogOwner,"Playback status",StatusLabel.Text);

    private void ToggleTrackTools(object sender,RoutedEventArgs e)
        =>ExtraTrackTools.Visibility=ExtraTrackTools.IsVisible?Visibility.Collapsed:Visibility.Visible;

    private void HeartClick(object sender,RoutedEventArgs e)
    {
        e.Handled=true;
        var track=sender==HeroHeart?current:(sender as Button)?.DataContext as Track;
        if(!ready||closing||track==null||!LocalMedia(track.Path))return;
        var metadata=GetMetadata(track.Path);
        metadata.Favorite=!metadata.Favorite;
        RefreshShuffleMetadata(track.Path,metadata);
        Save();
        Refresh();
        RefreshHeart();
    }
    private void RefreshHeart()
    {
        HeroHeart.IsEnabled=current!=null && activeStream==null && LocalMedia(current.Path);
        HeroHeart.Content=HeroHeart.IsEnabled && ReadMetadata(current!.Path)?.Favorite==true?"♥":"♡";
    }
}
