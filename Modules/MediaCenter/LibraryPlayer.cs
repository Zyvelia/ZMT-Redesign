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
        bool hero=LibraryBanner.IsVisible;
        bool small=ActualHeight<540||ActualWidth<760;
        HeroCover.Width=HeroCover.Height=ActualWidth<560?0:small?92:Math.Clamp(ActualHeight*.26,142,210);
        HeroContent.Margin=new Thickness(0,0,hero?Math.Max(0,Math.Min(ActualWidth*.34,ActualWidth-HeroCover.Width-560)):0,0);
        PlaybackTrackInfo.Visibility=hero?Visibility.Visible:Visibility.Collapsed;
        HeroTitle.FontSize=small?19:Math.Clamp(ActualHeight*.046,24,34);
        LibraryWave.Height=small?20:34;
        StatusLabel.Visibility=hero?Visibility.Collapsed:Visibility.Visible;
        CountLabel.Visibility=ActualWidth<900?Visibility.Collapsed:Visibility.Visible;
        LibraryTitle.MaxWidth=ActualWidth<800?95:200;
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
