# Workspace & Media Center redesign — 6.1.87 / 3.9.1

## Changes
- Embedded workspace tabs use the full content width and height. The dashboard rail and dock are restored when navigating out of the module workspace; saved layout preferences are not changed.
- Top shortcuts menu retains Mobile Link, Favorites, Activity, Theme Studio, Settings, and quick access to System Center and Media Center.
- Media Center uses a persistent compact bottom transport on the library, downloads, watcher, and Now Playing pages. Artwork opens Now Playing; the queue has a dedicated button. On narrower windows the transport stacks.
- Add music provides files, folders, and M3U imports. The overflow menu contains deferred imports, rescan, audio settings, mini player, and the existing advanced controls. Track right-click actions, track layout preferences, saved library, download queue, and audio/video engines are retained.
- Decorative banner and live waveform are removed from the compact player; the dedicated Now Playing page retains visualization and lyrics.

## Windows build
From the repository root on Windows with the .NET 8 SDK:
```powershell
dotnet build .\ZMultiTool\ZMultiTool.csproj -c Release
.\Build_ZMods.ps1 -Module media-player
```
Open the newly built client and import the new Media Center package using Manage modules. Restart ZMT if the old module is already loaded.

## Validation
XML parsing of both changed XAML files and project files, manifest JSON parsing, and source-level checks of newly wired event handlers were performed. A Windows WPF build/runtime test was not available in the editing environment.

Manual regression checklist:
- Open each installed embedded module, switch tab, pop out/return, close tab, and visit Tools/Marketplace while a module remains open.
- Confirm rail/footer return on dashboard according to the saved layout; open shortcuts and change themes.
- Add tracks/files/folders and import playlists; check deferred import menu, rescan, cancel indexing, and advanced tools.
- Confirm playback continues across Library, Downloads, Watchers and Now Playing; test play/pause, previous/next, stop, shuffle, repeat, seek, volume, favorite, artwork and queue.
- Resize from the minimum window size to maximized; check that controls do not overlap, including video expansion.
- Verify right-click track actions, sortable columns, multiple selection, smart views, playlist editing and continuous scrolling.
- Verify Secure Vault privacy behaviour on tab transitions and that mobile connection/settings are still accessible.
