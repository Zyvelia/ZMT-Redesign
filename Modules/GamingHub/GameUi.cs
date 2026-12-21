using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using ZModuleSdk;

namespace ZGamingHub;

internal static class GameUi
{
    internal static readonly ResourceDictionary Templates = LoadTemplates();
    private static ResourceDictionary LoadTemplates()
    {
        using var stream = typeof(GameUi).Assembly.GetManifestResourceStream("Shelf.xml")!;
        return (ResourceDictionary)XamlReader.Load(stream);
    }

    internal static ContextMenu Menu(params MenuItem[] items)
    {
        var menu = new ContextMenu
        {
            Template=(ControlTemplate)Templates["GameMenu"], Background=Brushes.Transparent,
            HasDropShadow=false, MinWidth=222
        };
        foreach (var item in items)
        {
            item.Template=(ControlTemplate)Templates["GameCommand"];
            item.Foreground=Brushes.White;
            item.FontSize=13;
            item.Icon ??= Icon((item.Header as string) switch
            {
                "Play game" => "\uE768",
                "Favorite / unfavorite" => "\uE734",
                "Open game folder" or "Steam folder…" or "Choose save folder" => "\uE838",
                "Set cover…" or "Find local Steam cover" or "Fetch Steam artwork" => "\uEB9F",
                "Remove" or "Delete collection" => "\uE74D",
                "Edit title" or "Game notes" => "\uE70F",
                _ => "\uE76C"
            });
            menu.Items.Add(item);
        }
        return menu;
    }

    internal static TextBlock Icon(string glyph) => new()
    {
        Text=glyph, FontFamily=new FontFamily("Segoe MDL2 Assets"), FontSize=15,
        Foreground=new SolidColorBrush(Color.FromRgb(255,93,165))
    };

    internal static Border Panel(UIElement child) => new()
    {
        Child=child, Background=new SolidColorBrush(Color.FromRgb(25,14,26)),
        BorderBrush=new SolidColorBrush(Color.FromRgb(146,48,95)), BorderThickness=new Thickness(1),
        CornerRadius=new CornerRadius(12), Padding=new Thickness(18,14,18,14)
    };

    internal static MessageBoxResult Show(Window owner,string message,string title,
        MessageBoxButton buttons=MessageBoxButton.OK,MessageBoxImage image=MessageBoxImage.None)
    {
        var dialog=new Window
        {
            Owner=owner, Title=title, WindowStyle=WindowStyle.None, AllowsTransparency=true,
            Background=Brushes.Transparent, ResizeMode=ResizeMode.NoResize, ShowInTaskbar=false,
            Width=440, SizeToContent=SizeToContent.Height, WindowStartupLocation=WindowStartupLocation.CenterOwner
        };
        var content=new StackPanel();
        dialog.Content=Panel(content);
        content.Children.Add(new TextBlock {Text=title,FontSize=18,FontWeight=FontWeights.SemiBold,
            Foreground=image==MessageBoxImage.Warning?Brushes.LightSalmon:Brushes.HotPink,TextWrapping=TextWrapping.Wrap});
        content.Children.Add(new ScrollViewer {MaxHeight=280,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            Margin=new Thickness(0,12,0,16),Content=new TextBlock {Text=message,FontSize=14,
                Foreground=Brushes.White,TextWrapping=TextWrapping.Wrap}});
        var actions=new StackPanel {Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        content.Children.Add(actions);
        var confirm=buttons==MessageBoxButton.YesNo;
        if(confirm)
        {
            var cancel=ModuleDesign.Action("No",()=>dialog.DialogResult=false);
            cancel.IsCancel=true;
            cancel.MinWidth=88;
            actions.Children.Add(cancel);
            dialog.Loaded+=(_,_)=>cancel.Focus();
        }
        var accept=ModuleDesign.Action(confirm?"Yes":"OK",()=>dialog.DialogResult=true,ModuleDesign.PrimaryStyle);
        accept.IsDefault=!confirm;
        accept.IsCancel=!confirm;
        accept.MinWidth=88;
        actions.Children.Add(accept);
        bool accepted=dialog.ShowDialog()==true;
        return confirm ? (accepted?MessageBoxResult.Yes:MessageBoxResult.No) : MessageBoxResult.OK;
    }
}
