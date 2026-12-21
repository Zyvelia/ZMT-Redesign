# Setup and recovery

- [AppData module recovery](#appdata-module-recovery)
- [Discord setup](#discord-setup)
- [Media Center recovery](#media-center-recovery)
- [Publishing merged modules](#publishing-merged-modules)
- [Runtime restore](#runtime-restore)

## AppData module recovery

### v6.1.2 — AppData module compatibility hotfix
The v6.1.1 source already changed the canonical root of eleven modules and the shared media handoff code. Rebuilding the client alone does not replace installed ZMod DLLs. An older Media Player DLL can still report a legacy junction path and block persistent saves. Rescanning in that state cannot be relied upon to persist.

This host update checks the validated manifest version and entry DLL assembly version before activation of the affected built-in modules. It displays an update-required message rather than running a known old build; packages remain visible and repairable. The legacy junction and link-rejection checks are unchanged. A version check is a compatibility gate, not a guarantee about arbitrary third-party binaries or saved user-configured paths. External paths and absolute paths persisted inside module data are not silently rewritten. No module data is removed, no package is automatically installed, and no signing key is accessed.

#### Installation
1. Close ZMT, keep the migration backup, and back up important current data independently.
2. Build host (ZMT.bat option 3) and Publisher Studio (option 5).
3. Run `powershell -NoProfile -ExecutionPolicy Bypass -File .\Build_AppData_Modules.ps1` from the new source. If only Music is affected, build media-player first with Build_ZMods.ps1 -Module media-player.
4. Sign and update the packages through the existing trusted workflow. Do not delete module-data or uninstall to clean up. Restart ZMT; confirm installed versions and persistent saves after restart. Avoid rolling back the affected packages below the minimum versions.

| Module ID | Minimum migrated version |
|---|---|
| ai-chat | 1.1.1 |
| application-manager | 1.2.1 |
| emulator | 2.0.2 |
| game-server-manager | 1.2.2 |
| gaming-hub | 1.4.3 |
| media-downloader | 3.1.2 |
| media-player | 2.8.4 |
| notes | 1.3.1 |
| process-commander | 1.2.1 |
| quick-send | 1.1.1 |
| secure-vault | 1.2.1 |

The other four modules have no legacy AppData root in their source and do not require an update for this issue. The shared media handoff file is compiled into both Media Player and Media Downloader. Existing migrated package versions have not been incremented again, because the module source itself is unchanged. If the same version is installed but still reports the old root, inspect the actual package provenance and reinstall a freshly built, signed package. Do not disable reparse-point security.

#### Validation
Static checks inspect every module source and manifest, check the activation guard and target list, and validate source package versions. Windows build, module loading, actual database persistence and migration remain unverified here. If a saved absolute path still points through the legacy junction, reselect its canonical location; retain original data and contact support before attempting manual database changes.

## Discord setup

### Z Multi Tool 6.1.4 — Discord setup and troubleshooting

The supplied public application ID `1491150039253258330` is now bundled for fresh profiles and existing disabled profiles with a blank ID. Existing valid custom IDs are preserved. Invalid enabled settings still fail closed. The bundled ID is not a bot token or secret, and no sharing permission is enabled by this change.

#### Quick setup
1. Start Discord desktop and sign in. In Discord, enable activity sharing if desired.
2. Open ZMT Settings → Discord. The ID is already populated for new profiles; use **Use bundled application ID** to replace a custom or incorrect ID explicitly.
3. Enable Rich Presence and turn off Privacy Mode if you intend to share. Apply settings. Resume this session if paused.
4. Click **Test presence (30 s)**. Check the applied connection result; local acceptance is not proof of public visibility.
5. Enable supported module names and individual title, artist, timing and other sharing permissions as desired, then apply again.

The readiness panel distinguishes unapplied connection field changes from the effective saved configuration. Clicking Test while blocked explains the reason and does not transmit activity. Desktop detection checks process names once on first viewing settings and again on demand; it cannot prove sign-in or RPC readiness. Retry remains available during a reconnect delay. Applying settings remains explicit. Emergency disable, session pause, existing activity permissions, priority ordering, and webhook controls remain intact.

The ID was supplied by the user; ownership, Discord application name, asset registration and live RPC acceptance are not independently verified. The Discord developer portal must contain the corresponding application and any desired registered artwork. No bot, token or webhook is needed for presence. The integration retains the existing local IPC transport.

#### Build
Run `ZMT.bat` option 3 for the client, option 5 for Publisher Studio, and option 4 if an updated installer is needed. No module versions or SDK files changed. Verify using `Verify_Discord.ps1` on Windows with .NET 8, and manually exercise blocked settings, opt-in, the 30-second test, and a live media activity. Existing module packages remain valid if compatible with the AppData migration.

Static checks are not compilation or live integration tests. Historical version assertions in the selected regression checks were synchronized with the current host and migrated module versions.

## Media Center recovery

### ZMT 6.1.50 / Media Center 3.5.0 — stability and recovery

#### Changes and operation
- Open Media Center → Settings → Dependencies & recovery → Media Center recovery status. The view shows local library/session/queue checkpoint results, current activity, presence of session backup, video resume state, and the initialized downloader's dependency configuration and interrupted job count. Refresh is read-only, does not initialize the downloader, and does not validate the entire database. Use the existing Library health and downloader database maintenance tools for full manual checks. No report is sent outside the application.
- Queue load converts any previously running or unrecognized state to Paused, marks it Interrupted previous session and clears its automatic schedule. Existing Paused/Queued/Completed/Failed/Cancelled/Blocked/No output reported rows remain as saved. The persisted queue is updated by the next successful checkpoint. Review interrupted items in Downloads → Queue or Recovery and use Retry or Requeue interrupted jobs. Partial files remain intact; a readable header is not proof of download completeness. No job restarts merely because it was interrupted.
- Library startup validates SQLite with quick_check(1) before loading metadata and maintaining derived browse indexes. Queue startup runs quick_check before accepting records. New automatic queue backups pass quick_check before publishing; existing daily backups are not retroactively validated. New queue writes request synchronous=FULL. These checks do not change schema, automatically restore databases, or delete media. A damaged primary remains in place with persistence disabled.
- Exiting/updating the module waits for active library loading, scan, metadata edit, or import. If a library or local playback save fails, the user must explicitly approve exiting with unsaved changes (No is default). Active streams intentionally skip local playback checkpointing. The existing paused session restore, shuffle remapping, video positions, queue checkpoint ordering and media engines remain intact.
- The downloader refuses release while busy or if a writable queue cannot checkpoint. An unreadable queue may close without overwriting its original database. A detached background session remains alive if its final checkpoint fails. Stop background work and resolve the error before retrying. Host tab removal still permits background playback/downloading under the existing settings; closing a tab is not the same as exiting ZMT.
- Shutdown isolates independent player resource cleanup steps and attempts remaining cleanup even when an individual cleanup action throws; exception types are written to local Trace listeners when configured. No new engine or process-kill mechanism. Existing dependency failure handling, explicit retries and recovery tools retained.

#### Compatibility and backup
Keep existing library, playlist, queue, settings and media files in place. Back up both module-data/media-player and module-data/media-downloader with all ZMT instances closed, including any SQLite sidecar files, before upgrading or restoring. If damaged, preserve the original files and validate a trusted backup before offline restoration. Do not overwrite an open SQLite database. Existing standalone downloader source shares the updated queue/shutdown code; previous signed standalone package remains available for rollback. Host package ID media-player remains unchanged, SDK unchanged. Rebuild the client (ZMT.bat option 3) and then `powershell -NoProfile -ExecutionPolicy Bypass -File .\Build_ZMods.ps1 -Module media-player`; expected package `media-player-3.5.0.zmod`.

#### Windows acceptance checklist (not executed here)
1. Build the host and media-player package, install over 3.4.0 and check library, playlists, history, artwork and existing download profiles. Ensure old standalone downloader does not run alongside it.
2. Play a local track, switch to Downloads, start a permitted test download, switch back, and verify playback/volume/queue and automatic import. Exit with active downloads: guard must refuse. Stop jobs and wait for checkpoints, then exit; restart and verify saved position restores paused (no autoplay).
3. Use a disposable test profile, interrupt ZMT during a download, restart: job is Paused, interruption reason visible, old schedule cleared, partial files untouched. Retry manually. Check recovery for a partial file without a completion record. Verify scheduled jobs that never started retain schedule and completed jobs stay completed.
4. On copies only, test a corrupted queue/library and corrupt playback-session JSON. Expect preserved original and persistence blocked; valid session JSON backup may recover using existing behavior. Validate a good SQLite backup and reject a damaged copy. No automatic destructive repair. Check new daily queue backup on a writable profile.
5. Simulate write failure by using disposable read-only test storage or holding a conflicting DB lock. Verify save protection offers explicit exit decision for player, and downloader release remains blocked until checkpoint succeeds. Test release while background session is detached. Restore permissions and retry.
6. Test missing yt-dlp/FFmpeg, output-device disconnect, malformed media, cancelled scan and closing during an active import. Confirm existing diagnostics and retry behavior; no destructive cleanup. Check memory/CPU and playback responsiveness under simultaneous work on Windows; no benchmark claimed.
7. Run `dotnet run --project tests/MediaDownloaderCoreTests/MediaDownloaderCoreTests.csproj`, `dotnet run --project tests/MusicPlaybackCoreTests/MusicPlaybackCoreTests.csproj`, `dotnet run --project tests/MusicStateCoreTests/MusicStateCoreTests.csproj`, and `dotnet run --project tests/MusicSqliteCoreTests/MusicSqliteCoreTests.csproj` on Windows with .NET 8. C# tests and WPF build are not executed here. The Python recovery fixture validates SQLite behavior using Python's SQLite, not winsqlite3 interop.

## Publishing merged modules

### Publisher Studio — merged module inventory and scan fix

Base: Z Multi Tool 6.1.84. This update improves Publisher Studio source/package discovery, reports the exact legacy-to-current mappings, and fixes the Media Center source manifest type. It does not change signing keys, installed module data, or marketplace releases.

#### Build
Extract the complete source ZIP to a new folder, launch `ZMT.bat`, use option 6 to publish a replacement Publisher Studio EXE (or option 5 to run it from source). Start the Publisher Studio build from this same source folder. Select this source root and click Scan modules. The dropdown lists the ten active modules plus the All active modules option. The scan log now names each of the four retained legacy manifests and the replacement that contains its functionality. Bulk publish > Scan Packages also identifies excluded legacy packages instead of only reporting a hidden count. Select one current version per active module.

| Retired ID | Current replacement | Minimum merged version |
| --- | --- | --- |
| emulator | gaming-hub | 2.0.0 |
| game-server-manager | gaming-hub | 2.0.0 |
| image-studio | media-converter-studio | 2.0.0 |
| process-commander | system-monitor | 2.0.0 |
| media-downloader | media-player | 3.0.0 |

Normal build-all excludes retired standalone IDs. The Emulator and Game Server Manager source folders remain because Gaming Center links their implementation files; Process Commander source remains because System Center links its process-management files. Image Studio had no independent engine beyond the shared conversion engine, and its image workflows are available in Conversion Studio. Media Downloader source is now nested under `Modules/MediaCenter/Downloader` and compiled into the Media Center assembly; it no longer has its own manifest. Explicit command-line legacy builds remain available for rollback where their project files are retained, but Publisher Studio cannot publish or add retired/pre-merge packages to the native catalog. The local cleanup and remote release inventory intentionally retain legacy entries for manual backup and recovery.

#### Clean existing online marketplace listings
1. Publish and catalog the stable merged replacements using the same publisher ID as the old listings. Do not republish already-published identical versions unnecessarily.
2. Open Publisher Studio > Repository > Unlist merged standalone modules. Review the listed IDs and repository; enter the exact confirmation phrase shown.
3. Only eligible retired IDs owned by the selected publisher with a stable merged replacement in the catalog are removed. The original index is saved in RepositoryBackups and the update uses the existing remote SHA conflict guard. No GitHub releases or tags are deleted. The action requires GitHub access and does not verify every replacement asset again; the stable catalog entry is the eligibility criterion.
4. Refresh the marketplace on the client. Old locally installed packages must be uninstalled separately after verifying replacement operation. Back up module data first and do not delete legacy module-data directories: merged modules reuse them.

#### Validation
Twelve focused Python scripts passed (source-level checks and the existing Python SQLite fixture). The PublisherCoreTests C# suite includes retirement ID, pre-merge version, stable replacement and publisher-ownership cases, but could not be executed because no .NET SDK is installed in the environment. No live repository was accessed or changed. Windows UI and publisher compilation require local verification.

## Runtime restore

### ZMT 6.1.58 — Windows runtime restore hotfix

Fix NETSDK1047 for net8.0-windows/win-x64. The host project declares win-x64 early, before NuGet restore; framework-dependent debug and verification builds restore and build with identical explicit RID and SelfContained=false. Self-contained publish restores before clean, then publishes with SelfContained=true. The launcher uses the RID-specific executable path. Installer version synchronized. The mobile protocol, QR pairing, module versions, installed data and signing workflow are unchanged.

Run ZMT.bat, option 1 (or Enter). Option 8 uses the same corrected build path. .NET 8 Windows Desktop Runtime is needed for framework-dependent execution; publishing remains self-contained. SDK 10 can target .NET 8 if the needed reference/runtime packs are available.

If a restore fails, read the first NuGet error. If generated intermediates remain stale, close ZMT and remove only ZMultiTool/obj and ZModuleSdk/obj, then retry. No application data deletion is necessary.

Validation in delivery environment: static checks and archive integrity only; Windows SDK and PowerShell were unavailable. Run option 7 and test native QR pairing on Windows/iPhone.
