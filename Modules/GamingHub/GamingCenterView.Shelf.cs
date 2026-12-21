using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using ZModuleSdk;

namespace ZGamingHub;

internal sealed partial class GamingCenterView
{
    private readonly Image previousArt = new() { Stretch = Stretch.UniformToFill };
    private readonly Image backdrop = new() { Stretch = Stretch.UniformToFill };
    private readonly TextBlock gameTitle = new()
    {
        FontSize = 32, FontWeight = FontWeights.Black, FontStyle = FontStyles.Italic,
        Foreground = Brushes.White, TextTrimming = TextTrimming.CharacterEllipsis
    };
    private readonly Grid banner = new() { ClipToBounds = true };
    private readonly ResourceDictionary shelf;
    private int bannerGeneration;
    private GameRow? featured;

    private static LinearGradientBrush Pink() =>
        new(Color.FromRgb(255,39,133), Color.FromRgb(182,0,80), 90);

    private static void Highlight(Button button, bool selected)
    {
        if (selected) button.Background = Pink();
        else button.ClearValue(BackgroundProperty);
    }

    private void BuildBanner()
    {
        using var stream = typeof(GamingCenterView).Assembly.GetManifestResourceStream("NightCircuit.png")!;
        var scene = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        scene.Freeze();
        banner.Background = new ImageBrush(scene) { Stretch = Stretch.UniformToFill };
        banner.Children.Add(previousArt);
        banner.Children.Add(backdrop);
        var shade = new LinearGradientBrush { StartPoint = new Point(0,0), EndPoint = new Point(1,0) };
        shade.GradientStops.Add(new(Color.FromArgb(255,13,7,16),0));
        shade.GradientStops.Add(new(Color.FromArgb(213,13,7,16),.34));
        shade.GradientStops.Add(new(Colors.Transparent,.76));
        banner.Children.Add(new Border { Background = shade });
        var details = new StackPanel { VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(24,0,0,0) };
        details.Children.Add(gameTitle);
        selectionDetail.Foreground = Brushes.White;
        selectionDetail.Margin = new Thickness(2,5,0,13);
        details.Children.Add(selectionDetail);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var button in new[]{play,manage})
        {
            button.MinWidth = 115;
            button.FontSize = 14;
            button.Foreground = Brushes.White;
            buttons.Children.Add(button);
        }
        Highlight(play,true);
        manage.Background = new SolidColorBrush(Color.FromArgb(217,26,14,27));
        details.Children.Add(buttons);
        banner.Children.Add(details);
        library.SizeChanged += (_,_) =>
        {
            banner.Height = Math.Clamp(library.ActualHeight * .36,130,300);
            details.MaxWidth = Math.Max(250,library.ActualWidth * .55);
            gameTitle.FontSize = banner.Height < 158 ? 24 : 34;
        };
        banner.Height = 155;
    }

    private static void Lift(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!SystemParameters.ClientAreaAnimation || sender is not ListBoxItem item ||
            VisualTreeHelper.GetChildrenCount(item)==0 ||
            VisualTreeHelper.GetChild(item,0) is not Grid surface) return;
        if (surface.RenderTransform is not TranslateTransform motion || motion.IsFrozen)
            surface.RenderTransform = motion = new TranslateTransform();
        motion.BeginAnimation(TranslateTransform.YProperty,
            new DoubleAnimation(item.IsMouseOver ? -4 : 0, TimeSpan.FromMilliseconds(140))
            { EasingFunction = new QuadraticEase() });
    }

    private void ConfigureView()
    {
        list.ItemsPanel = new ItemsPanelTemplate(new FrameworkElementFactory(
            gridMode ? typeof(WrapPanel) : typeof(VirtualizingStackPanel)));
        list.ItemTemplate = (DataTemplate)shelf[gridMode ? "Cover" : "Row"];
        ScrollViewer.SetCanContentScroll(list,!gridMode);
        if (list.SelectedItem != null) list.ScrollIntoView(list.SelectedItem);
    }

    private static BitmapSource? ReadBanner(string path)
    {
        if (System.IO.Path.IsPathFullyQualified(path) && !path.StartsWith(@"\\"))
        {
            var file = System.IO.Path.GetFileName(path);
            const string suffix = "library_600x900.jpg";
            if (file.EndsWith(suffix,StringComparison.OrdinalIgnoreCase))
            {
                var prefix = path[..^suffix.Length];
                var wide = DecodeCover(prefix+"library_hero.jpg",1280) ?? DecodeCover(prefix+"header.jpg",1280);
                if (wide != null) return wide;
            }
        }
        return DecodeCover(path,960);
    }

    private async Task Feature(GameRow? row)
    {
        var generation = ++bannerGeneration;
        featured = row;

        gameTitle.Text = row?.Title ?? (list.Items.Count>0 ? "Select a game" : "No games found");
        gameTitle.ToolTip = row?.Title;
        if (row == null || string.IsNullOrWhiteSpace(row.Cover))
        {
            previousArt.Source = backdrop.Source = null;
            return;
        }
        await Task.Delay(75);
        if (closed || generation != bannerGeneration) return;
        await artworkGate.WaitAsync();
        try
        {
            if (closed || generation != bannerGeneration) return;
            var source = await Task.Run(()=>ReadBanner(row.Cover));
            if (closed || generation != bannerGeneration) return;
            previousArt.Source = source == null ? null : backdrop.Source;
            backdrop.Source = source;
            if (source != null && SystemParameters.ClientAreaAnimation)
            {
                var fade = new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(260)) { FillBehavior=FillBehavior.Stop };
                fade.Completed += (_,_) => { if (generation == bannerGeneration) previousArt.Source = null; };
                backdrop.BeginAnimation(OpacityProperty,fade);
            }
            else previousArt.Source = null;
        }
        finally { artworkGate.Release(); }
    }
}
