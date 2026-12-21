using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.ComponentModel;
using ZModuleSdk;
namespace ZGamingHub;

// One visual parent per view. Keep initialized engines alive when switching sections:
// PC playtime, emulator gameplay and server console/schedules must not stop on navigation.
internal sealed partial class GamingCenterView : UserControl
{
    private readonly Window owner;
    private Window DialogOwner => Window.GetWindow(this) ?? owner;
    private readonly IModuleSessionContext? session;
    private readonly IModuleSessionContext? romSession;
    private readonly ContentControl body = new();
    private readonly Grid library = new();
    private readonly TextBox search = new(){MaxLength=200};
    private readonly ComboBox filter = new(){ItemsSource=new[]{"All games","PC games","Emulated games","Favorites","Recently played","Steam","GOG","EA","Ubisoft","GB","GBC","GBA","NES","SNES","Genesis"},SelectedIndex=0,MinWidth=125};
    private readonly ListBox list = new(){HorizontalContentAlignment=HorizontalAlignment.Stretch};
    private readonly TextBlock status = new(){TextWrapping=TextWrapping.Wrap};
    private readonly Button play,manage,previous,next;
    private readonly string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ZMultiTool","module-data");
    private readonly List<GameRow> rows=new();
    private int page,artGeneration;private readonly SemaphoreSlim artworkGate=new(1,1);private bool gridMode=true;private bool retroArea=false;private Button? pcAreaButton,retroAreaButton;private readonly TextBlock selectionDetail=new(){TextTrimming=TextTrimming.CharacterEllipsis,Margin=new Thickness(5)};
    private const int PageSize=100;
    private bool closed;
    private GamingWindow? pc;
    private ZEmulator.EmulatorWindow? rom;
    private ZGameServer.ServerWindow? servers;
    private ModManagerWindow? modDialog;
    private sealed class GameRow(bool rom,RemoteGameEntry entry,string cover,DateTimeOffset? lastPlayed):INotifyPropertyChanged
    {
        public bool Rom=>rom;public RemoteGameEntry Entry=>entry;public string Cover=>cover;public DateTimeOffset? LastPlayed=>lastPlayed;
        public string Title=>(Entry.Favorite?"★ ":"")+Entry.Title;public string Platform=>Rom?Entry.Platform:"PC / "+Entry.Platform;
        public string Label=>$"{Title} · {Platform} · {Math.Max(0,Entry.Seconds)/3600:F1} h"+(Entry.Active?" · Playing":"");
        public string Detail=>$"{Platform} · {Math.Max(0,Entry.Seconds)/3600:F1} h"+(Entry.Active?" · Playing":"");
        private BitmapSource? artwork;public BitmapSource? Artwork{get=>artwork;set{artwork=value;PropertyChanged?.Invoke(this,new(nameof(Artwork)));}}
        public event PropertyChangedEventHandler? PropertyChanged;
    }
    private static BitmapSource? DecodeCover(string path,int width=160){try{if(!Path.IsPathFullyQualified(path)||path.StartsWith(@"\\"))return null;var file=new FileInfo(path);if(!file.Exists||file.Length>20*1024*1024)return null;using var stream=file.OpenRead();var image=new BitmapImage();image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.DecodePixelWidth=width;image.StreamSource=stream;image.EndInit();image.Freeze();return image;}catch{return null;}}
    private async Task LoadArt(GameRow[] slice,int generation){foreach(var row in slice){if(closed||generation!=artGeneration)return;if(row.Artwork!=null||string.IsNullOrWhiteSpace(row.Cover))continue;await artworkGate.WaitAsync();try{if(closed||generation!=artGeneration)return;var image=await Task.Run(()=>DecodeCover(row.Cover));if(closed||generation!=artGeneration)return;row.Artwork=image;}finally{artworkGate.Release();}}}
    internal GamingCenterView(Window owner,IModuleSessionContext? session)
    {
        this.owner=owner;this.session=session;romSession=(session as IGamingComponentSession)?.EmulatorSession;
        SetResourceReference(BackgroundProperty,ModuleTheme.Background);SetResourceReference(ForegroundProperty,ModuleTheme.Text);
        var rootPanel=new DockPanel{Margin=new Thickness(8)};Content=rootPanel;
        shelf = GameUi.Templates;
        var header=new DockPanel{Margin=new Thickness(0,0,0,6)};DockPanel.SetDock(header,Dock.Top);rootPanel.Children.Add(header);
        var title=ZyStyle.Title(ModuleDesign.Heading("Gaming Center"),ZyStyle.Games);DockPanel.SetDock(title,Dock.Left);header.Children.Add(title);
        var tools=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Right};header.Children.Add(tools);
        pcAreaButton=Btn("PC Library",()=>ShowArea(false));retroAreaButton=Btn("Retro Gaming",()=>ShowArea(true));tools.Children.Add(pcAreaButton);tools.Children.Add(retroAreaButton);tools.Children.Add(Btn("Retro Studio",ShowRetroStudio));tools.Children.Add(Btn("Servers",ShowServers));tools.Children.Add(Btn("Mods",ShowMods));
        tools.Children.Add(WorkspaceControls.ActionMenu("More tools",Guard,("Scan installed games",()=>Pc().DetectInstalled()),("Manage PC games / discover",ShowPc),("Manage ROMs / add games",ShowRom),("Refresh combined library",ShowLibrary)));
        rootPanel.Children.Add(body);
        library.RowDefinitions.Add(new(){Height=GridLength.Auto});library.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});library.RowDefinitions.Add(new(){Height=GridLength.Auto});
        play=Btn("▶   Play",()=>OpenSelected(true));
        manage=Btn("Manage",()=>OpenSelected(false));
        previous=Btn("‹ Previous",()=>{page--;Render();});
        next=Btn("Next ›",()=>{page++;Render();});
        BuildBanner();
        var head=new StackPanel();
        head.Children.Add(banner);
        var query=new DockPanel { Margin=new Thickness(4,6,0,4) };
        query.Children.Add(new TextBlock { Text="Your games",FontSize=19,FontWeight=FontWeights.SemiBold,
            VerticalAlignment=VerticalAlignment.Center, Margin=new Thickness(0,0,12,0) });
        var toggle=Btn("Grid / list",()=>{gridMode=!gridMode;ConfigureView();});
        DockPanel.SetDock(toggle,Dock.Right);
        query.Children.Add(toggle);
        DockPanel.SetDock(filter,Dock.Right);
        filter.Margin=new Thickness(5,3,2,3);
        query.Children.Add(filter);
        var field=new Grid { HorizontalAlignment=HorizontalAlignment.Right,Width=230,Margin=new Thickness(0,3,0,3) };
        search.VerticalContentAlignment=VerticalAlignment.Center;
        search.Padding=new Thickness(9,3,9,3);
        System.Windows.Automation.AutomationProperties.SetName(search,"Search games");
        field.Children.Add(search);
        var hint=new TextBlock {Text="Search your games…",Opacity=.65,Margin=new Thickness(12,0,0,0),
            VerticalAlignment=VerticalAlignment.Center,IsHitTestVisible=false};
        field.Children.Add(hint);
        search.TextChanged+=(_,_)=>hint.Visibility=search.Text.Length==0?Visibility.Visible:Visibility.Collapsed;
        query.Children.Add(field);
        query.SizeChanged+=(_,_)=>field.Width=Math.Clamp(query.ActualWidth-420,80,300);
        head.Children.Add(query);
        library.Children.Add(head);
        VirtualizingStackPanel.SetIsVirtualizing(list,true);
        VirtualizingStackPanel.SetVirtualizationMode(list,VirtualizationMode.Recycling);
        ScrollViewer.SetHorizontalScrollBarVisibility(list,ScrollBarVisibility.Disabled);
        list.Background=Brushes.Transparent;
        list.BorderThickness=new Thickness(0);
        var items=new Style(typeof(ListBoxItem),(Style)shelf["ShelfItem"]);
        items.Setters.Add(new EventSetter(MouseEnterEvent,new MouseEventHandler(Lift)));
        items.Setters.Add(new EventSetter(MouseLeaveEvent,new MouseEventHandler(Lift)));
        list.ItemContainerStyle=items;
        ConfigureView();
        Grid.SetRow(list,1);
        library.Children.Add(list);
        var bottom=new DockPanel();
        foreach(var button in new[]{next,previous})
        {
            DockPanel.SetDock(button,Dock.Right);
            bottom.Children.Add(button);
        }
        status.Margin=new Thickness(5,3,0,3);
        status.VerticalAlignment=VerticalAlignment.Center;
        bottom.Children.Add(status);
        Grid.SetRow(bottom,2);
        library.Children.Add(bottom);
        list.ContextMenu=LibraryMenu();
        list.ContextMenuOpening+=(_,e)=>e.Handled=list.SelectedItem is not GameRow;
        list.PreviewMouseRightButtonDown+=(_,e)=>{list.SelectedItem=e.OriginalSource is DependencyObject source&&ItemsControl.ContainerFromElement(list,source) is ListBoxItem item?item.Content:null;};list.MouseDoubleClick+=(_,e)=>{if(e.OriginalSource is DependencyObject d&&ItemsControl.ContainerFromElement(list,d) is ListBoxItem)Guard(()=>OpenSelected(true));};list.KeyDown+=(_,e)=>{if(e.Key==Key.Enter){e.Handled=true;Guard(()=>OpenSelected(true));}};
        search.TextChanged+=(_,_)=>{page=0;Render();};filter.SelectionChanged+=(_,_)=>{page=0;Render();};ShowArea(false);
        Loaded+=DetectOnOpen;
    }
    private ContextMenu LibraryMenu()
    {
        MenuItem Command(string label,string glyph,Action action)
        {
            var item=new MenuItem {Header=label,Icon=GameUi.Icon(glyph)};
            item.Click+=(_,_)=>Guard(action);
            return item;
        }
        void Apply(Action<GamingWindow> pcAction,Action<ZEmulator.EmulatorWindow> romAction,bool refresh=true)
        {
            if(list.SelectedItem is not GameRow row)return;
            if(row.Rom ? !Rom().SelectGame(row.Entry.Key) : !Pc().SelectGame(row.Entry.Key))
                throw new InvalidOperationException("Game no longer available. Refresh the library.");
            if(row.Rom)romAction(Rom());else pcAction(Pc());
            if(refresh)ShowLibrary();
        }
        var favorite=Command("Add to favorites","\uE734",()=>Apply(pc=>pc.Favorite(),rom=>rom.Favorite()));
        var menu=GameUi.Menu(
            Command("Play game","\uE768",()=>OpenSelected(true)),
            Command("Manage game","\uE713",()=>OpenSelected(false)),
            Command("Set custom artwork…","\uEB9F",()=>Apply(pc=>pc.SetCover(),rom=>rom.ChooseCover())),
            favorite,
            Command("Open game folder","\uE838",()=>Apply(pc=>pc.OpenFolder(),rom=>rom.OpenRomFolder(),false)));
        menu.Opened+=(_,_)=>favorite.Header=list.SelectedItem is GameRow row && row.Entry.Favorite
            ? "Remove from favorites" : "Add to favorites";
        return menu;
    }
    private Button Btn(string text,Action action){var b=ModuleDesign.Use(new Button{Content=text,Margin=new Thickness(3),Padding=new Thickness(10,6,10,6)},ModuleDesign.ButtonStyle);b.Click+=(_,_)=>Guard(action);return b;}
    private void Guard(Action action){if(closed)return;try{action();}catch(Exception ex){GameUi.Show(DialogOwner,ex.Message,"Gaming Center");}}
    private void DetectOnOpen(object sender,RoutedEventArgs args)
    {
        Loaded-=DetectOnOpen;
        if(!closed)Guard(()=>Pc().DetectInstalled(true));
    }
    private GamingWindow Pc()
    {
        if(pc!=null)return pc;
        pc??=new GamingWindow(owner,session);
        pc.DiscoveryStatus+=text=>{if(!closed&&!retroArea)status.Text=text;};
        pc.LibraryChanged+=()=>{if(!closed&&!retroArea&&body.Content==library)ShowLibrary();};
        return pc;
    }
    private ZEmulator.EmulatorWindow Rom()=>rom??=new ZEmulator.EmulatorWindow(owner,romSession);
    private ZGameServer.ServerWindow Servers()=>servers??=new ZGameServer.ServerWindow(owner,session);
    private void ShowPc(){artGeneration++;body.Content=Pc();}
    private void ShowRom(){artGeneration++;body.Content=Rom();}
    private void ShowServers(){artGeneration++;body.Content=Servers();}
    private void ShowRetroStudio(){artGeneration++;var studio=new RetroGamingStudio(DialogOwner,root);studio.ShowDialog();ShowArea(true);}
    private void ShowMods(){if(modDialog!=null)return;var chosen=list.SelectedItem as GameRow;
        var entries=pc!=null?pc.ModGames():new LibraryStore(Path.Combine(root,"gaming-hub","library.json")).Load().Games.Select(g=>new ModGame(g.Id,g.Name,g.Folder)).ToArray();
        modDialog=new ModManagerWindow(DialogOwner,Path.Combine(root,"gaming-hub","mods"),entries.Where(g=>!string.IsNullOrWhiteSpace(g.Root)).ToArray(),chosen is {Rom:false}?chosen.Entry.Key:null,()=>pc?.RemoteGames().Any(g=>g.Active)==true);
        try{modDialog.ShowDialog();}finally{modDialog=null;}}

    private string warning="";
    private void ShowArea(bool retro){retroArea=retro;page=0;filter.ItemsSource=retro?new[]{"All ROMs","Favorites","Recently played","GB","GBC","GBA","NES","SNES","Genesis","N64","Nintendo DS","PSP"}:new[]{"All PC games","Favorites","Recently played"}.Concat(LauncherDiscovery.Sources).ToArray();filter.SelectedIndex=0;Highlight(pcAreaButton!,!retro);Highlight(retroAreaButton!,retro);ShowLibrary();}
    private void ShowLibrary(){body.Content=library;rows.Clear();var warnings=new List<string>();
        // Read saved libraries only until the corresponding management view is initialized.
        // Never save these snapshots. Once initialized the view's live data is authoritative.
        try{if(pc!=null){var presentation=pc.CenterPresentation();rows.AddRange(pc.RemoteGames().Select(e=>{var art=presentation.GetValueOrDefault(e.Key);return new GameRow(false,e,art.Cover??"",art.LastPlayed);}));}else{var saved=new LibraryStore(Path.Combine(root,"gaming-hub","library.json")).Load();rows.AddRange(saved.Games.Select(g=>new GameRow(false,new RemoteGameEntry(g.Id,g.Name,g.Source,g.Seconds,g.Favorite,false),g.Cover,g.LastPlayed)));}}catch(Exception ex){warnings.Add("PC library: "+ex.Message);}
        try{if(rom!=null){var presentation=rom.CenterPresentation();rows.AddRange(rom.RemoteGames().Select(e=>{var art=presentation.GetValueOrDefault(e.Key);return new GameRow(true,e,art.Cover??"",art.LastPlayed);}));}else{var store=new ZEmulator.RomLibrary(Path.Combine(root,"emulator","library.json"));rows.AddRange(store.Load().Games.Select(g=>new GameRow(true,new RemoteGameEntry(g.Path,g.Title,g.Platform,g.PlayedSeconds,g.Favorite,false),g.Cover,g.LastPlayed)));if(!store.Writable)warnings.Add(store.Warning);}}catch(Exception ex){warnings.Add("ROM library: "+ex.Message);}
        rows.RemoveAll(r=>!r.Rom&&string.Equals(r.Entry.Platform,"Steam",StringComparison.OrdinalIgnoreCase)&&string.Equals(r.Entry.Title,"Steamworks Common Redistributables",StringComparison.OrdinalIgnoreCase));
        warning=string.Join(" · ",warnings);Render();}
    private void Render(){var prior=list.SelectedItem as GameRow;var q=search.Text.Trim();var f=filter.SelectedIndex;var found=rows.Where(r=>r.Rom==retroArea&&(f==0||f==1&&r.Entry.Favorite||f==2&&r.LastPlayed!=null||f>=3&&string.Equals(r.Entry.Platform,filter.SelectedItem as string,StringComparison.OrdinalIgnoreCase))&&(q.Length==0||(r.Entry.Title??"").Contains(q,StringComparison.OrdinalIgnoreCase)||(r.Entry.Platform??"").Contains(q,StringComparison.OrdinalIgnoreCase))).OrderByDescending(r=>f==2?r.LastPlayed:null).ThenBy(r=>r.Entry.Title,StringComparer.OrdinalIgnoreCase).ThenBy(r=>r.Rom).ThenBy(r=>r.Entry.Key,StringComparer.Ordinal).ToArray();var pages=Math.Max(1,(found.Length+PageSize-1)/PageSize);page=Math.Clamp(page,0,pages-1);var slice=found.Skip(page*PageSize).Take(PageSize).ToArray();foreach(var row in rows)if(row.Artwork!=null&&!slice.Contains(row))row.Artwork=null;list.SelectionChanged-=ShelfSelectionChanged;list.ItemsSource=slice;_=LoadArt(slice,++artGeneration);list.SelectedItem=slice.FirstOrDefault(r=>prior!=null&&r.Rom==prior.Rom&&r.Entry.Key==prior.Entry.Key)??slice.FirstOrDefault();list.SelectionChanged+=ShelfSelectionChanged;previous.Visibility=next.Visibility=pages>1?Visibility.Visible:Visibility.Collapsed;previous.IsEnabled=page>0;next.IsEnabled=page+1<pages;status.Text=$"{found.Length} of {rows.Count(r=>r.Rom==retroArea)} {(retroArea?"ROMs":"PC games")} · Page {page+1}/{pages}"+(warning.Length>0?"\n"+warning:"");UpdateSelection();}
    private void ShelfSelectionChanged(object sender,SelectionChangedEventArgs e)=>UpdateSelection();
    private void UpdateSelection()
    {
        var row=list.SelectedItem as GameRow;
        play.IsEnabled=manage.IsEnabled=row!=null;
        selectionDetail.Text=row?.Detail ?? (list.Items.Count>0 ? "Select a cover to play" : "Check your filters or add games in More tools");
        selectionDetail.ToolTip=row?.LastPlayed?.ToLocalTime().ToString("g");
        if (row!=featured || row==null) _=Feature(row);
    }
    private void OpenSelected(bool launch){if(list.SelectedItem is not GameRow row)return;bool ok;if(row.Rom){ShowRom();ok=launch?Rom().PlayGame(row.Entry.Key):Rom().SelectGame(row.Entry.Key);}else{ShowPc();ok=launch?Pc().PlayGame(row.Entry.Key):Pc().SelectGame(row.Entry.Key);}if(!ok)throw new InvalidOperationException("This game no longer exists in its library. Return to Library to refresh.");}
    internal bool RunTool(string tool){if(closed)return false;switch(tool){case "library":ShowLibrary();return true;case "retro":ShowArea(true);return true;case "retro-studio":ShowRetroStudio();return true;case "pc-library":ShowArea(false);return true;case "pc":ShowPc();return true;case "rom":ShowRom();return true;case "servers":ShowServers();return true;case "mods":ShowMods();return true;default:return false;}}
    internal bool CanClose()=> modDialog==null&&(servers?.CanClose()??true)&&(pc?.CanCloseView()??true)&&(rom?.CanCloseView()??true);
    internal void Shutdown(){if(closed)return;closed=true;try{pc?.Shutdown();}finally{try{rom?.Shutdown();}finally{servers?.Shutdown();body.Content=null;}}}
    internal bool PcReady=>!closed&&pc!=null;
    internal bool RomReady=>!closed&&rom!=null;
    internal bool ServerReady=>!closed&&servers!=null;
    internal RemoteGameEntry[] PcGames()=>pc?.RemoteGames()??Array.Empty<RemoteGameEntry>();
    internal RemoteGameEntry[] RomGames()=>rom?.RemoteGames()??Array.Empty<RemoteGameEntry>();
    internal bool LaunchPc(string key,Func<bool> permitted)=>!closed&&modDialog==null&&pc?.LaunchRemoteGame(key,permitted)==true;
    internal bool LaunchRom(string key,Func<bool> permitted)=>!closed&&rom?.LaunchRemoteGame(key,permitted)==true;
    internal RemoteServerEntry[] ServerEntries()=>servers?.RemoteServers()??Array.Empty<RemoteServerEntry>();
    internal Task<bool> ServerAction(string key,string action,Func<bool> permitted)=>!closed&&servers!=null?servers.RemoteServerAction(key,action,permitted):Task.FromResult(false);
}
