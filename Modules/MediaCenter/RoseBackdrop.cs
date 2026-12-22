using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace ZMediaCenter;

public sealed class RoseBackdrop : FrameworkElement
{
    private static readonly DependencyProperty PhaseProperty = DependencyProperty.Register(
        "Phase", typeof(double), typeof(RoseBackdrop), new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));
    private readonly Geometry petal = Geometry.Parse("M -12,2 Q -4,-9 12,-3 Q 5,7 -12,2 Z");
    private readonly Brush sheen = new LinearGradientBrush(Color.FromRgb(255,80,158),Color.FromRgb(99,6,51),80);
    private readonly Brush shade = new LinearGradientBrush(Color.FromRgb(17,9,18), Color.FromArgb(55,17,9,18),0);
    private BitmapImage? rose;
    private AnimationClock? clock;
    private bool moving;

    public RoseBackdrop()
    {
        ClipToBounds = true;
        IsHitTestVisible = false;
        IsVisibleChanged += (_,_) =>
        {
            if (!IsVisible) { SetPlaying(false); return; }
            if (rose != null) return;
            using var stream = typeof(RoseBackdrop).Assembly.GetManifestResourceStream("ZMediaCenter.ChromeRose.png");
            if (stream == null) return;
            rose = new BitmapImage();
            rose.BeginInit();
            rose.CacheOption = BitmapCacheOption.OnLoad;
            rose.DecodePixelWidth = 1200;
            rose.StreamSource = stream;
            rose.EndInit();
            rose.Freeze();
            InvalidateVisual();
        };
    }

    internal void SetPlaying(bool active)
    {
        active &= IsVisible && SystemParameters.ClientAreaAnimation;
        if (active == moving) return;
        moving = active;
        if (clock == null)
        {
            var drift = new DoubleAnimation(0,1,TimeSpan.FromSeconds(36)) { RepeatBehavior=RepeatBehavior.Forever };
            Timeline.SetDesiredFrameRate(drift,30);
            clock = drift.CreateClock();
            ApplyAnimationClock(PhaseProperty,clock);
        }
        else if (active) clock.Controller!.Resume();
        else clock.Controller!.Pause();
    }

    protected override void OnRender(DrawingContext dc)
    {
        double w=ActualWidth, h=ActualHeight;
        if (w<=0 || h<=0 || rose==null) return;
        var bounds = new Rect(RenderSize);
        dc.PushClip(new RectangleGeometry(bounds,12,12));
        double width=Math.Max(w*.55,h*2);
        dc.DrawImage(rose,new Rect(w-width,h*.48-width*.20,width,width*.5));
        dc.DrawRectangle(shade,null,bounds);
        double phase=(double)GetValue(PhaseProperty);
        for(int i=0;i<7;i++)
        {
            double t=(phase*(2+i%3)+i*.381966)%1;
            double sway=Math.Sin(t*Math.Tau*2+i);
            double x=w*(.36+.62*((i*5%7)/7.0)-.12*t)+20*sway;
            dc.PushOpacity(.68*Math.Sin(t*Math.PI));
            dc.PushTransform(new TranslateTransform(x,t*(h+30)-15));
            dc.PushTransform(new RotateTransform(t*240+i*73+18*sway));
            dc.PushTransform(new ScaleTransform(.6+.15*(i%4),.65+.35*sway));
            dc.DrawGeometry(sheen,null,petal);
            dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
        }
        dc.Pop();
    }
}
