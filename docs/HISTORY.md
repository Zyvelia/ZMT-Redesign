# Release history

Archived notes describe the versions listed below. For current build instructions, see the [README](../README.md).

- [Client Releases](#client-releases)
- [Gaming Hub 2.3.0 Compatibility Center](#gaming-hub-230-compatibility-center)
- [Gaming Hub 2.3.1](#gaming-hub-231)
- [Gaming Hub 2.3.4 Retro Artwork Manager](#gaming-hub-234-retro-artwork-manager)
- [Gaming Hub 2.3.5 Artwork Network Hardening](#gaming-hub-235-artwork-network-hardening)
- [Gaming Hub 2.4.0 Gaming Intelligence Suite](#gaming-hub-240-gaming-intelligence-suite)
- [Gaming Hub 2.4.1 Build Hotfix](#gaming-hub-241-build-hotfix)
- [Media Center 3.8.0 Merge](#media-center-380-merge)
- [Media Center 3.8.1 Build Hotfix](#media-center-381-build-hotfix)
- [Media Center 3.8.2 Build Hotfix](#media-center-382-build-hotfix)
- [Media Center 3.8.3 Youtube Watcher Metadata Fix](#media-center-383-youtube-watcher-metadata-fix)
- [Gaming Hub 2.3.2 Notes](#gaming-hub-232-notes)
- [Gaming Hub 2.3.3 Build Hotfix](#gaming-hub-233-build-hotfix)
- [System Center 2.1.0](#system-center-210)
- [System Center 2.2.0](#system-center-220)
- [System Center 2.2.1](#system-center-221)
- [System Center 2.2.2](#system-center-222)
- [System Center 2.3.0](#system-center-230)
- [System Center 2.4.0](#system-center-240)
- [System Center 2.4.1](#system-center-241)
- [SSH Manager 1.2.0](#ssh-manager-120)
- [SSH Manager 1.3.0](#ssh-manager-130)
- [SSH Manager 1.3.1](#ssh-manager-131)
- [SSH Manager 1.3.2](#ssh-manager-132)
- [SSH Manager 1.3.3](#ssh-manager-133)
- [SSH Manager 1.4.0](#ssh-manager-140)
- [SSH Manager 1.4.1](#ssh-manager-141)
- [SSH Manager 1.4.2](#ssh-manager-142)
- [SSH Manager 1.5.0](#ssh-manager-150)
- [SSH Manager 1.6.0](#ssh-manager-160)
- [Emulator 1.1.0](#emulator-110)
- [Emulator 1.8.0](#emulator-180)
- [Emulator 2.0.0](#emulator-200)
- [Gaming Hub 1.4.0](#gaming-hub-140)

## Client Releases

Gaming Center 2.2.0 adds named ordered mod profiles, profile switching and vanilla (ZMT-managed overlays only), conflict inspection and explicit ZIP layouts for game-root, Skyrim Data-relative and Minecraft top-level JAR payloads. Select the actual game/instance root; layouts do not detect games or install loaders. The existing protected-folder guard excludes default AppData Minecraft installations; use a registered custom local instance outside protected folders. Profile switches preflight hashes, backups and target paths and hold the existing store lock; a failed multi-mod switch can leave a partial state and requires reviewing/recovering the affected mod before retrying. Reordering is installation order for new overlays, not plugin load order or conflict precedence. ZIP only, no external mod loader, RAR/7Z, or automatic launching. Rebuild host and gaming-hub-2.2.0.zmod.

Gaming Center 2.1.0 introduced Mod Manager (Mods button): select a registered PC game folder, import a ZIP with paths relative to that folder, inspect targets, enable and disable/recover. ZIP only; no scripts or installers are executed. Existing originals are hashed and backed up before deployment, journaled recovery refuses unknown external changes, and overlapping active overlays are blocked. Close games and launchers first; process detection is best effort. Archive cap 10,000 entries / 8 GiB expanded. Empty directories and backups remain after disabling; file contents, not original ACLs/timestamps, are restored. Historical foundation; see 2.2.0 above for current capabilities.

Application Manager 2.6.0 adds opt-in background checks while ZMT runs, including minimized and with its tab closed, plus normal-startup activation when enabled. Daily local-time maintenance windows (including midnight crossing), idle gating and fullscreen/protected-process checks are evaluated before scheduled checks and before each automatic upgrade. Existing per-ID policies and session-only explicit automatic approval remain. No tray host, Windows service, automatic reboot request or forced installer termination. Rebuild the host and application-manager-2.6.0.zmod.

Application Manager 2.5.0 adds Collection review: choose a saved profile, check recognizable WinGet/Store inventory, filter detected/not-detected/policy-blocked entries, and queue selected unconfirmed installs for manual approval. Exact ID/source matching only; a missing match is not proof of absence. Five-minute snapshot expiration and invalidation on new operations, current policy recheck, pending queue deduplication, and existing no-upgrade installation paths protect deployment. Copy or merge WinGet entries into other profiles; existing entries retained. Existing JSON and mixed .zrestore exports are accessible here. Custom installers remain in Mixed profiles; no automatic custom detection or copying. Rebuild application-manager-2.5.0.zmod.

Application Manager 2.4.0 adds Leftover recovery. Select an installed app, open Leftover recovery, and Track selected app before uninstalling normally. Scan after uninstall; optional exact-name discovery is read-only. Tracked exact-name user AppData folders may be manually quarantined if no fresh inventory match remains. ProgramData/Program Files matches are report-only. Reparse points, conflicting registered apps, changed size/count, and cross-drive moves are refused. The journal is written before a same-volume folder move; restore never overwrites. No automatic or permanent deletion, registry edits, service cleanup, or space reclamation is provided. Quarantine retains bytes on the same drive. Inventory/name matches are heuristic and may miss portable or unregistered apps; review data and close related processes. Rebuild application-manager-2.4.0.zmod.

Application Manager 2.3.0 adds persistent local freeze, date-based hold and exact-version policies, explicit exact updates, and independent native WinGet pin list/add/remove commands. Open Update Center → Version policies. Expired holds become manual; native pins never expire automatically or get overridden by ZMT. Native commands require a compatible WinGet version. Cached installers are conservatively blocked for local pins. Custom installers, dependencies and external/self-updaters are outside local policy scope. Rebuild application-manager-2.3.0.zmod.

Secure Vault 2.1.2 adds a UTC-aligned animated TOTP expiry ring with violet, amber and red states; respects animation quality and Windows reduced motion. It clears on privacy, lock, hidden/minimized workspace and entry changes. Existing TOTP generation, clipboard guards and encrypted vault format are unchanged. Install secure-vault-2.1.2.zmod.

Media Center 3.6.8: click Shuffle to choose Off, Classic, Smart (default preference), Full rotation, Artist balanced, Discovery or Favorites mix. Modes use the active playback queue; Full rotation and adaptive modes avoid repeating queue entries until exhausted. Classic can revisit entries with repeat all or manual Next. Smart uses saved last-played dates, Discovery uses play counts, Favorites mix weights favorites, and Artist balanced prefers a different known artist. Play Next and actual Previous/forward history remain supported. Mode and playback history use existing library/session persistence. Crossfade uses the same policy. Metadata is updated after successful playback; no mobile update is required.


Media Center 3.6.7 replaces visible track pagination with automatic bounded scrolling (200-track batches, up to 600 rows), restores recent per-view scroll anchors during the session, and includes retry/jump actions in View / columns. Group card galleries retain their existing paging. Multi-select remains scoped to the loaded window.

Windows C# / WPF desktop application. Mobile music browsing update: server-side sorting, artist/album/folder groups, and pagination without the former 20,000 offset ceiling. Media Center 3.6.3 fixes watcher right-click menu theme chrome. Media Center 3.6.4 improves playback bar spacing and preserves requested leveling/crossfade on supported audio through WASAPI by default. Explicit bypass remains optional. RC3 video leveling is still unsupported. Media Center 3.6.5 introduces the Neon Glide seek slider with a theme-aware gradient and hover feedback, and removes only the bottom cover thumbnail. Media Center 3.6.6 adds a subtle animated highlight confined to the filled seek track, active only during visible playback, with reduced-motion and drag safeguards. Rebuild and install media-player-3.6.8.zmod. The seek fill shows actual playback position; no estimated buffering layer is displayed.

#### v6.1.82 — Notes Global Search (Notes 2.7.0)

- Added a dedicated **Search all** workspace in Notes; existing Library search operators and local Find/Replace remain available.
- Searches current notes (title, body, folder and tags), Kanban tasks (including descriptions, subtasks, tags, priority and completion state), calendar event titles/descriptions/categories, code snippets (including source code), and active or archived attachments.
- Added optional content-type, date-range, task-priority, snippet-language and snippet-favorite filters.
- Added relevance ordering plus newest-first and oldest-first sorting; results are capped at 500 for responsive display.
- Added a separate History & drafts scope for recoverable drafts and recent note revisions (up to the latest 50 notes, with the journal's per-note history cap).
- Search results can open the source note, board, calendar date, snippet search, attachment export, or recovery/history workspace.
- Search is local-only. It does not execute snippet code, open attachments automatically, or modify source records.

#### Z SSH Manager 1.2.0

A native optional module for saved SSH host profiles and remote administration. Profiles include a display label, hostname/IP, port, username, group, OS hint, notes, favorite state, optional private-key path, accepted SSH server fingerprint and last-connected time. Passwords and key passphrases are requested at connection time and are not persisted. First-use host fingerprints require explicit confirmation; subsequent connections require an exact fingerprint match.

Version 1.0.0 introduced saved profiles and concurrent terminal sessions. Version 1.1.0 added an SFTP browser for directory navigation, multi-file upload, file download, folder creation and remote file/folder deletion, plus remote host/OS/uptime/memory/storage diagnostics. Version 1.2.0 adds local SSH port forwarding with active tunnel tracking and stop controls, plus favorite host sorting. Server overview hides IP addresses, routes and adapter identifiers until the user explicitly reveals private network details. Terminal sessions support command entry, streamed output, Ctrl+C interrupt, Ctrl+L output clear and independent tabs. The terminal is a basic SSH shell view, not a full VT/ANSI terminal emulator; interactive full-screen programs may not render correctly.

Host profiles are stored in `%LOCALAPPDATA%\ZMultiTool\ssh-manager\hosts.json`. Secrets are not stored in that file. Private-key files remain at their selected paths and should be protected with Windows account permissions. SFTP operations currently cover common file transfers and basic directory operations; recursive folder transfer, remote file editing and permission management are future work. Port forwarding currently supports local-to-remote tunnels through an active SSH session.

Build with `ZMT.bat` → option 2 (all modules) or build the `ssh-manager` module explicitly. Install `ssh-manager-1.2.0.zmod` through Manage ZMods / Publisher Studio. The module is auto-discovered by `Build_ZMods.ps1` from its manifest. It uses SSH.NET 2026.0.1 for current .NET 8 compatibility and security maintenance.

#### 6.1.61 Mobile music permission diagnostics
Music connection shows separate server, provider, phone and session permissions. Enable music explicitly for a selected phone; the result is displayed next to the button. A single paired phone is automatically selected. No permission is granted automatically. Session sharing still resets on stop. Windows compilation and phone playback are unverified.

#### 6.1.63 Automatic Mobile Link standard access
Trusted paired devices automatically get music status, streaming/downloads, PC music control, aggregate hardware readings, and read-only game/ROM/server catalogs. Existing devices are migrated once on server start; later device overrides persist. Uncheck Standard access before creating a QR to pair a restricted device. Standard session switches return on at each start; private Notes, Quick Send, AI and game/server execution requests remain explicit and their session switches start off. Secure Vault is not exposed. Media Center initializes in the background once if needed and installed; other module providers need to be loaded. No mobile rebuild is needed (2.8.8 recommended). Windows build and device connectivity require verification.

#### v6.1.78 — Notes Kanban boards (2.3.0)
Open Notes → Boards (or use the workspace tool). Create boards and custom columns, drag cards or move with arrows, mark completed columns, edit priorities, deadlines, subtasks, tags, note links and local file references. Boards are saved separately in notes/kanban.json with atomic replacement and a previous-copy backup. File references do not copy or upload files. Calendar and mobile integration are deferred. Limits: 50 boards, 16 columns and 500 cards per board, 16 MiB total serialized storage.

#### v6.1.79 — Notes Code Snippet Library (2.4.0)
Open Notes → Snippets or the workspace command. Create, edit, search, favorite, categorize, import UTF-8 source, export code, fill literal {{variable}} placeholders, compare previous code side by side and restore it as a new revision. Basic syntax coloring in preview, plain monospace editor. Code is never executed. Local snippets.json with atomic saves and .bak backup; no mobile sharing. Limits: 1,000 snippets, 100,000 characters per snippet, 20 code revisions each, 32 MiB serialized database.


#### v6.1.80 — Notes Advanced Markdown Editor (2.5.0)

Notes adds a heading navigator, editable visual table grid with row/column controls, inline math styling for `\(…\)` and `$…$`, Mermaid flowchart preview for simple `A[Start] --> B[Finish]` connections, collapsible preview sections using `:::details Summary` … `:::`, HTML export, and print-to-PDF support through the Windows print dialog (choose Microsoft Print to PDF). Existing Markdown source remains the canonical editable content; diagrams and math are rendered in preview and do not execute code. Mermaid support is intentionally a lightweight flowchart subset, not the full Mermaid language. HTML export is a safe basic Markdown conversion and does not guarantee pixel-identical preview output. Rebuild host and notes-2.5.0.zmod.


#### v6.1.81 — Notes Calendar Integration (Notes 2.6.0)

- Added a local calendar workspace with month, week and day views.
- Added event creation, editing and deletion with date/time, category and description.
- Added daily, weekly and monthly recurring events.
- Added links from calendar events to existing Notes documents.
- Displayed existing Kanban task deadlines on calendar dates without duplicating or migrating task data.
- Calendar data is stored separately in `calendar.json` with input validation, size limits and atomic replacement/backup behavior.
- Existing Notes documents, Kanban boards and task records remain in their existing storage formats.


#### v6.1.83 — Notes Workspace Customization (Notes 2.8.0)

- Added workspace layout controls for library panel width and editor/preview split balance.
- Added configurable Notes accent color using validated HEX values.
- Added Writer, Research and Planner layout presets.
- Added locally saved custom workspace profiles (up to 12), including layout dimensions and accent color.
- Workspace profile and layout settings persist in the existing local Notes preferences file; note content, history and attachments are unchanged.
- Existing Notes search, calendar, Kanban, snippets and recovery features remain available.

Validation: static source/regression checks and ZIP integrity checks; .NET compilation requires a Windows .NET 8 SDK and is not asserted by this package.


#### v6.1.84 — Notes Workspace Layout Editor (Notes 2.9.0)

- Added a workspace layout editor with side-by-side or stacked editor/preview arrangements.
- Added visibility controls for note properties and backlinks panels.
- Added toolbar customization: hide actions and reorder them with Move up / Move down controls.
- Toolbar order, visibility, panel preferences and editor arrangement persist in local Notes preferences.
- Preserved existing saved workspace profiles, search, calendar, Kanban, snippets, history and attachments.

## Gaming Hub 2.3.0 Compatibility Center

### Gaming Hub 2.3.0 — Game Compatibility Center

- Adds read-only per-game baseline compatibility diagnostics.
- Existing library entries are checked automatically when selected; newly discovered entries are checked during discovery.
- Adds a Compatibility report action to the selected game's context/actions menu.
- Checks installation folder, executable or Steam app ID, Visual C++ runtime registration, core Direct3D system components, .NET runtime registration, and whether the current user can create a temporary file in the installation folder.
- Persists the baseline status and check timestamp in the existing game library JSON; existing library files remain backward compatible because the new fields are optional.
- No runtimes are installed, no registry settings are changed, and no game files are modified.
- The report explicitly distinguishes detected common components from game-specific requirements. It does not claim that a game is fully compatible or that every prerequisite is present.

#### Limitations

This first release is a baseline diagnostic center, not a game-specific compatibility database. It does not yet identify exact per-game runtime requirements, validate anti-cheat, inspect GPU feature levels, or repair installations. Steam games are validated through their Steam app ID and install folder because Steam owns their launch flow.

## Gaming Hub 2.3.1

### Gaming Hub 2.3.1

#### Library organization
- Added separate **PC Library** and **Retro Gaming** areas in Gaming Center.
- PC Library filters PC titles only; Retro Gaming filters ROM entries only.
- Existing PC and emulator library stores remain separate and unchanged. No ROMs are moved or deleted.
- Added platform filters in the Retro Gaming area and launcher filters in the PC area.

#### Artwork and context menu
- Replaced oversized platform-code artwork placeholders with a clear "Artwork unavailable" fallback and a smaller platform label.
- Applied the module's dark theme resources to the game context menu and improved menu item spacing.

#### Compatibility
- Retains Gaming Hub 2.3.0 automatic compatibility checks and reports.

## Gaming Hub 2.3.4 Retro Artwork Manager

### Gaming Hub 2.3.4 — Retro Artwork Manager

- Retro Gaming Studio now lets the user select Box Covers, Gameplay Screenshots, or Title Screens before running a batch lookup.
- Each artwork type is stored independently on its ROM entry (`Cover`, `Snap`, `TitleScreen`), preserving compatibility with existing library JSON. Missing fields deserialize as empty strings.
- Artwork continues to use the Libretro thumbnail repository and the existing validated local PNG cache. Existing artwork is not overwritten by a missing-artwork scan.
- This release does not claim TheGamesDB or LaunchBox provider integration; those require separate provider/API and terms work. Metadata enrichment is not included in this release.

## Gaming Hub 2.3.5 Artwork Network Hardening

### Gaming Hub 2.3.5 — Retro Artwork Network Hardening

- Added bounded manual HTTP redirect handling for artwork requests (maximum five hops).
- Redirect destinations must remain HTTPS and may not contain embedded credentials.
- Redirect responses are disposed before following the next destination.
- Existing PNG size, signature, dimension and WPF decoder validation remains in place.
- Existing box-cover, gameplay-screenshot and title-screen selection/caching behavior is preserved.

#### Scope
This is a reliability/security hardening update for the existing Libretro thumbnails provider. It does not add TheGamesDB, LaunchBox, ROM database matching, or a new artwork gallery.

## Gaming Hub 2.4.0 Gaming Intelligence Suite

### Gaming Hub 2.4.0 — Gaming Library & Intelligence Suite

#### Included

- Smart Gaming Library: completion-aware search and filters for backlog, in-progress and completed games; library summary and existing launcher discovery remain intact.
- Game Profile Pages: central profile workspace for install details, playtime, progress, compatibility, configurations and performance records.
- Wishlist & Watchlist: persistent entries with store/platform, optional URL, target price, release date, notes, Wishlist/Watchlist/Acquired status and safe HTTP(S) store-page opening.
- Completion Tracker: per-game status and 0–100% completion.
- Game Config Manager: multiple named launch profiles per game, including launch arguments, working directory and notes. It can also load and explicitly save selected local text config files (INI/CFG/JSON/XML/TOML/YAML/TXT) after creating a timestamped backup. Activating a profile updates Gaming Hub launch settings; it does not silently edit external game configuration files.
- Dependency Checker: reuses the existing conservative, read-only Compatibility Center.
- Performance History: records session duration, average process CPU and peak process memory for directly tracked processes; manual launcher timers are clearly labeled and do not claim process telemetry.
- Benchmark Center: 20-second process benchmark for a directly tracked running game, recording average process CPU and peak memory. It does not claim in-game FPS or GPU frame-time capture.
- Graphics Settings Advisor: persistent per-game presets for resolution, quality, upscaling, V-Sync, ray tracing and notes. It stores recommendations only and does not alter game files.

#### Data and compatibility

- Retains module ID `gaming-hub` and the existing PC and Retro libraries.
- Extends the existing `library.json` schema with additive properties. Existing JSON records retain defaults for newly introduced fields.
- Wishlist, configuration, performance and benchmark records are bounded to avoid unbounded library growth.
- Existing Retro artwork manager and bounded HTTPS redirect handling are preserved from 2.3.5.

#### Validation

- Manifest JSON validation.
- Static feature/schema checks.
- ZIP integrity validation.
- A Windows .NET 8 WPF build is still required; this environment does not have the .NET SDK installed.

## Gaming Hub 2.4.1 Build Hotfix

### Gaming Hub 2.4.1 — Build Hotfix

- Fixed a C# auto-property accessor typo in `GameEntry.WorkingFolder` (`set` now has its required semicolon).
- No feature behavior or persisted data schema was intentionally changed.
- Bumped Gaming Hub module/assembly/UI version to 2.4.1.

Validation: static feature checks, project XML and manifest JSON validation, and ZIP integrity. A Windows .NET build must still be run in the target environment.

## Media Center 3.8.0 Merge

### Media Center 3.8.0 — source consolidation

- Consolidated the former `Modules/MediaCenter` and `Modules/MediaCenter/Downloader` source trees under `Modules/MediaCenter`.
- Kept the single native module identity `media-player`, display name `Media Center`, and assembly entry `ZMediaCenter.dll`.
- Renamed the project, assembly, and C# namespace from `ZMediaPlayer` to `ZMediaCenter`; updated the host loader, package registry, manifests, build script, resource names, and regression fixtures.
- Moved downloader implementation files into `Modules/MediaCenter/Downloader`.
- Removed the obsolete standalone downloader project and its duplicate module manifest.
- Updated the Media Center project to compile the downloader source as part of the same assembly and preserve its embedded remote dashboard resources.
- Updated build and test project source paths to the consolidated tree.
- Raised the Media Center module version to `3.8.0`.
- Kept existing downloader and player data roots separate (`module-data/media-downloader` and `module-data/media-player`) to avoid breaking existing user data during this source/package merge.
- Retained the internal downloader component/session bridge so downloads remain accessible inside Media Center.

#### Validation

- All project XML and module manifest JSON files parse successfully.
- All explicit project include paths resolve.
- No references to the deleted source folder paths remain.
- A .NET build and test run could not be performed in this environment because the .NET SDK is not installed. Run `Build_ZMods.ps1 -Module media-player` on the Windows development machine to compile and package the unified module.

## Media Center 3.8.1 Build Hotfix

### Media Center 3.8.1 — Build hotfix

- Fixed null-coalescing expressions in channel-rule form loading.
- Corrected the channel scan-history LINQ selector.
- Bumped project and manifest versions together to 3.8.1.

### System Center 2.4.1 — Build hotfix

- Added the missing `System.IO` import for the Windows WLAN scanner.
- Renamed the nested network sampling timestamp pattern variable to avoid C# scope collision.
- Renamed System Center title/header tuple variables to avoid deconstruction-variable scope collisions.
- Added the missing diagnostics result text block used by Ping and DNS actions.
- Corrected the Wi-Fi view model channel property to accept the rendered channel string.
- Bumped project and manifest versions together to 2.4.1.

These changes address the compiler errors reported in the December 14, 2026 build log. Runtime behavior has not been validated on Windows in this environment.

## Media Center 3.8.2 Build Hotfix

### Media Center 3.8.2 build hotfix

- Fixed the final compiler error in `Downloader/ChannelRulesView.cs`: the preview list projection now uses the valid LINQ lambda operator `=>` rather than assignment `=`.
- Bumped the Media Center project and manifest version from 3.8.1 to 3.8.2 so Publisher emits a new package version.
- System Center remains at 2.4.1; its build passed in the supplied Windows build log.

The supplied build log reported one nullable warning in `AudioProcessor.cs` (CS8601); it is not an error and was not changed as part of this syntax hotfix.

## Media Center 3.8.3 Youtube Watcher Metadata Fix

### Media Center 3.8.3 — YouTube watcher metadata repair

- Channel metadata enrichment now treats partial YouTube Data API responses as incomplete when public subscriber or video counts are missing.
- Public channel-page fallback runs when any required metadata field is missing, even if avatar and banner images were already returned.
- API and page metadata are merged field-by-field, preserving successful values while filling missing title, handle, subscriber count, video count, avatar, banner and latest-upload fields.
- Channel page parsing searches the initial-data tree for current subscriber/video text locations in addition to the legacy header metadata structure.
- Cached records missing subscriber or video counts are eligible for a refresh rather than being treated as complete for a full day.
- No YouTube cookies or credentials are used for public metadata lookup. Existing download watcher settings and subscription records are unchanged.

#### Host build dependency correction retained

- The host project links `EtwNetworkTraffic.cs` and `HardwareSensors.cs` alongside `MonitorCore.cs`.
- The host project declares TraceEvent 3.1.21 and LibreHardwareMonitorLib 0.9.4 dependencies required by those linked source files.

## Gaming Hub 2.3.2 Notes

### Gaming Hub 2.3.2 — Retro Gaming Studio

- Adds a dedicated Retro Gaming Studio launched from Gaming Center.
- Provides console filtering for GB, GBC, GBA, NES, SNES and Genesis.
- Shows ROM availability and artwork-cache coverage.
- Adds a batch action to retrieve missing Libretro Named_Boxarts artwork for existing ROM entries.
- Uses the existing bounded PNG validation/cache pipeline and existing ROM library schema.
- Saves artwork paths incrementally and preserves existing artwork; no ROM files are moved, renamed or modified.
- Existing PC Library, Retro Gaming area, Compatibility Center, servers and mods remain available.

The studio does not claim every ROM has a matching remote image. Unmatched or unavailable images are reported as unavailable. PC-game artwork enrichment remains a separate follow-up because storefront providers expose different identifiers and artwork endpoints.

## Gaming Hub 2.3.3 Build Hotfix

### Gaming Hub 2.3.3 — Retro Studio build hotfix

- Fixed RetroGamingStudio window theme assignments to use WPF resource references for Brush-valued properties.
- Added the System.Net.Http namespace for HttpRequestException handling in artwork lookup.
- No library data, ROMs, artwork, or emulator settings are changed by this hotfix.

## System Center 2.1.0

### System Center 2.1.0

#### Network Studio
- Promoted Network from the More tools menu to a first-class workspace tab.
- Added per-interface telemetry: adapter state/type/link speed, IPv4 addresses, gateway, DNS servers and receive/send rates.
- Added on-demand ping and DNS lookup diagnostics with bounded timeouts.
- Clarified that aggregate traffic can include VPN interfaces and that adapter totals are separate from aggregate totals.

#### System Center workspace redesign
- Added direct navigation for Overview, Processes, Network, Graphics and Storage.
- Increased workspace spacing, card padding, control hit targets and heading hierarchy.
- Made the overview metric grid responsive to available width.
- Kept process management, profiles/rules, GPU probing, storage inspection, compact mode and CSV history export.

#### Sampling and responsiveness
- Changed the default sampling interval from one second to two seconds; one- and five-second options remain available.
- Network adapter cards are rebuilt only when adapter identity/configuration changes; throughput labels update independently to reduce UI churn.
- Process enumeration remains limited to the Processes workspace. GPU telemetry remains opt-in and is refreshed on its slower cadence.
- Sampling still stops when the workspace is hidden/minimized or the management view is active.

#### Compatibility
- Preserved module ID `system-monitor` and assembly name `ZSystemMonitor`.
- Bumped module version to 2.1.0.

## System Center 2.2.0

### System Center 2.2.0 — Advanced Monitoring (first implementation batch)

#### Network Studio
- Added an Active Connections table for IPv4 TCP connections and UDP listeners using the Windows IP Helper owner-PID tables.
- Displays protocol, owning process, PID, local/remote endpoint, and TCP state where applicable.
- Resolves process names from the owning PID with per-refresh caching.
- Local and remote endpoint addresses are hidden by default and revealed only through the existing private-details control. Ports, protocol, process name, PID and state remain available while addresses are hidden.
- Connection enumeration runs only while Network Studio is the active workspace; it is not part of the global background sample.
- Added a 10-probe connection quality test reporting packet loss, average/minimum/maximum latency and mean successive-sample jitter.

#### Performance and reliability notes
- TCP/UDP enumeration runs off the UI thread.
- The connection table is bounded to 65,536 rows per protocol table and the displayed list is capped at 2,000 combined entries and native buffers are released in finally blocks.
- Quality tests use per-probe timeouts and do not block the UI thread.
- Per-application byte totals are not claimed in this release: Windows owner-PID connection tables expose endpoints and ownership, not per-process byte counters. Accurate per-app bandwidth accounting requires a separate ETW/WFP-based collection design.

#### Not yet included in this first batch
- Wi-Fi nearby-network scanning and LAN discovery.
- Per-application bandwidth totals/history.
- AMD/Intel GPU telemetry, general hardware sensors, SMART drive health, alerts, performance history, diagnostic reports, and the additional System Center workspaces.

#### Compatibility
- Preserved module ID `system-monitor` and assembly name `ZSystemMonitor`.
- Bumped module version to 2.2.0.

## System Center 2.2.1

### System Center 2.2.1 — Network Studio expansion

#### Application network activity
- Added a per-application live activity table grouped by owning process and PID.
- Shows observed TCP, UDP and total endpoint counts from the same Windows IP Helper tables used by Active Connections.
- Explicitly labels these as connection counts, not per-process byte totals. No bandwidth estimates are fabricated.
- Accurate per-application byte accounting remains a separate ETW/WFP collector project.

#### Wi-Fi Analyzer
- Added an on-demand nearby Wi-Fi scan using the Windows inbox `netsh wlan show networks mode=bssid` command.
- Displays SSID, BSSID, signal percentage, channel, radio type, authentication and encryption when Windows returns those fields.
- SSID and BSSID remain hidden until the existing private network details control is enabled.
- Scan is user-triggered, bounded by a 12-second timeout, limited to 100 access-point entries and does not run during normal background sampling.
- Reports a clear limitation when WLAN services are disabled or localized Windows output cannot be parsed.

#### Performance and compatibility
- No new NuGet dependencies or background polling loops.
- Preserves module ID `system-monitor`, assembly name `ZSystemMonitor`, and .NET 8 WPF target.
- Updated module version to 2.2.1.

## System Center 2.2.2

### System Center 2.2.2

#### Graphics hardware inventory
- Added read-only Windows display-class registry discovery for installed display adapters.
- Reports adapter name, inferred vendor (NVIDIA / AMD / Intel / other), and driver version where Windows exposes it.
- The Graphics workspace now distinguishes adapter identification from live telemetry capability.
- NVIDIA live utilization, temperature, and VRAM continue to use `nvidia-smi` when available.
- AMD / Intel adapters are identified, but their live utilization and temperature are not represented as available until a supported telemetry provider is implemented.
- No generic hardware temperature is fabricated. Windows does not expose a universal temperature API for every CPU, GPU, or motherboard sensor.

#### Wi-Fi scanner process safety
- The 12-second scan timeout and caller cancellation now terminate the `netsh.exe` process tree and wait for process exit.
- Prevents a timed-out or cancelled WLAN scan from leaving a child process running in the background.

#### Explicitly not included
- Per-process network byte totals / MB/s: still not implemented. The existing application table reports TCP/UDP connection counts only. A production implementation requires ETW/WFP flow accounting with lifecycle-safe trace-session ownership and aggregation.
- AMD / Intel live GPU utilization and temperature: not implemented in this release; inventory is now visible and the capability gap is explicit.
- CPU / motherboard sensor temperatures: not implemented; requires a validated sensor provider and hardware-specific fallback handling.

#### Compatibility
- Module ID remains `system-monitor`.
- Assembly remains `ZSystemMonitor.dll`.
- Target remains .NET 8 Windows / WPF.

## System Center 2.3.0

### System Center 2.3.0 — Per-application network traffic

#### Added
- Kernel TCP/IP ETW collector using Microsoft.Diagnostics.Tracing.TraceEvent.
- Per-process receive and send byte-rate measurements, grouped by the PID reported by the ETW event.
- Cumulative captured bytes since the collector started.
- Collector starts only while Network Studio is actively sampled and stops when System Center is disposed.
- Bounded display of the 100 highest-traffic processes.
- Explicit status reporting when ETW capture is unavailable or requires Administrator privileges.

#### Measurement and permission notes
- The collector measures TCP/IP kernel events, not a per-process network interface byte counter. It does not claim to account for every possible traffic path (for example, non-TCP/IP traffic or traffic whose ownership is not attributed by the provider).
- Kernel ETW session creation generally requires elevated privileges. Run ZMT as Administrator to enable collection. Without access, the table remains empty and reports the reason; it does not substitute connection counts or adapter-wide rates.
- The first sample establishes a baseline. Rates appear on the following sample.
- Build and live ETW validation must be performed on Windows with the .NET 8 SDK and the TraceEvent NuGet dependency restored. This environment cannot run that Windows build.

## System Center 2.4.0

### System Center 2.4.0 — Hardware Sensors

#### Added
- New Sensors workspace with read-only live hardware telemetry.
- Optional LibreHardwareMonitor provider for temperature, load, fan speed, power, clock and voltage readings.
- Recursive hardware/subhardware discovery for CPU, GPU, motherboard, memory and storage sensors.
- Sensor refresh is throttled to approximately four seconds; manual refresh is available.
- Sensor collection runs only while the Sensors workspace is active.
- Clear status when firmware, drivers, permissions or hardware do not expose readings. No missing values are estimated.
- Sensor provider is closed when monitoring is suspended, paused or the workspace is disposed.

#### Compatibility
- Preserves module ID `system-monitor`, assembly name `ZSystemMonitor`, and existing navigation/workspaces.
- Adds `LibreHardwareMonitorLib` 0.9.4 as an optional hardware telemetry dependency.
- No fan curves, clocks, voltages or power settings are modified; the provider is read-only.

#### Validation
- Static project/manifest/UI integration checks and ZIP integrity checks are run during packaging.
- A Windows .NET build and hardware sensor validation are still required. Sensor coverage varies by motherboard, firmware and vendor driver.

## System Center 2.4.1

### System Center 2.4.0 — Hardware Sensors

#### Added
- New Sensors workspace with read-only live hardware telemetry.
- Optional LibreHardwareMonitor provider for temperature, load, fan speed, power, clock and voltage readings.
- Recursive hardware/subhardware discovery for CPU, GPU, motherboard, memory and storage sensors.
- Sensor refresh is throttled to approximately four seconds; manual refresh is available.
- Sensor collection runs only while the Sensors workspace is active.
- Clear status when firmware, drivers, permissions or hardware do not expose readings. No missing values are estimated.
- Sensor provider is closed when monitoring is suspended, paused or the workspace is disposed.

#### Compatibility
- Preserves module ID `system-monitor`, assembly name `ZSystemMonitor`, and existing navigation/workspaces.
- Adds `LibreHardwareMonitorLib` 0.9.4 as an optional hardware telemetry dependency.
- No fan curves, clocks, voltages or power settings are modified; the provider is read-only.

#### Validation
- Static project/manifest/UI integration checks and ZIP integrity checks are run during packaging.
- A Windows .NET build and hardware sensor validation are still required. Sensor coverage varies by motherboard, firmware and vendor driver.

#### 2.4.1 build hotfix
- Added the missing `System.IO` import for the Windows WLAN scanner.
- Renamed the nested network sampling timestamp variable to avoid C# scope collision.
- Renamed title/header and DataGrid column-header variables to avoid C# deconstruction scope collisions.
- Added the diagnostics result text block used by Ping and DNS actions.
- Corrected the Wi-Fi view model channel property to accept the rendered channel string.

## SSH Manager 1.2.0

### Z SSH Manager 1.2.0

#### Added
- SFTP browser with remote directory navigation, multi-file upload, file download, folder creation and remote delete operations.
- Remote server information view for Linux and Windows OpenSSH targets.
- Local SSH port forwarding with active tunnel list and stop controls.
- Favorite host profiles and favorite-first sorting.
- Server overview keeps IP addresses, routes and adapter identifiers hidden until the user explicitly reveals private network details.
- Host profile OS hint and notes fields.
- Terminal Ctrl+C interrupt, Ctrl+L output clear and per-session close controls.
- Updated SSH.NET to 2026.0.1 and included its .NET 8 runtime dependencies in the package manifest.

#### Security and behavior
- Private network identifiers are hidden by default in server diagnostics and only displayed after an explicit reveal action.
- Passwords and key passphrases are prompted at connection time and are not persisted in host profiles.
- First-use server host keys require explicit confirmation; later connections require a matching SHA-256 fingerprint.
- SFTP and port forwarding use the same verified SSH server identity model.
- Active tunnels are stopped when their parent SSH session closes.

#### Known limitations
- The terminal is a basic shell stream view, not a full VT/ANSI terminal emulator. Full-screen terminal applications may not render correctly.
- SFTP currently supports individual file transfers and basic directory operations, not recursive directory synchronization, remote file editing or chmod/permission editing.
- Port forwarding currently supports local-to-remote forwarding only.
- A full .NET build must be run on Windows with the .NET 8 Windows Desktop SDK; this build environment does not contain the .NET SDK.

## SSH Manager 1.3.0

### Z SSH Manager 1.3.0 — Terminal Improvements

#### Added
- Replaced the plain terminal output TextBox with a read-only RichTextBox renderer.
- Added incremental ANSI SGR color parsing for standard, bright, 256-color and 24-bit RGB foreground/background colors.
- Added bold/reset ANSI text styling.
- Added command history navigation with Up and Down arrows.
- Added terminal font-size controls and a visible clear-output action.
- Added incremental UTF-8 decoding so multi-byte characters split across SSH read buffers are preserved.
- Added bounded terminal output retention to prevent unbounded document growth.

#### Preserved
- Existing saved host profile format and LocalAppData storage location.
- Existing password/key prompt behavior.
- Existing SHA-256 SSH host fingerprint confirmation and matching behavior.
- Existing SFTP, server information and local port-forwarding entry points.
- Existing module ID, entry assembly, SDK and SSH.NET dependency.

#### Known limitations
- This is an ANSI-colored shell-output renderer, not a complete VT/ANSI terminal emulator. Cursor addressing, alternate screen buffers, terminal resize negotiation, full-screen applications, and in-place carriage-return progress updates are not implemented yet.
- A Windows .NET 8 WPF build and live SSH integration test are still required.

## SSH Manager 1.3.1

### Z SSH Manager 1.3.1 — Interactive Terminal Input and Resize

#### Added
- Replaced the separate command-entry field with direct keyboard input to the existing SSH pseudo-terminal (PTY).
- Added printable Unicode text input and UTF-8 terminal writes.
- Added Enter, Backspace, Tab, Escape, arrow, Home/End, Insert/Delete and Page Up/Down terminal key sequences.
- Added Ctrl+C interrupt, Ctrl+D EOF, Ctrl+L clear-screen, and Ctrl+V clipboard paste. Ctrl+C copies selected terminal text when a selection exists.
- Added serialized SSH writes to prevent overlapping concurrent input/paste operations.
- Added terminal resize negotiation through SSH.NET `ShellStream.ChangeWindowSize`.
- Added basic carriage-return progress-line replacement, backspace handling and CSI erase-line (`K`) support to the output renderer.

#### Preserved
- Existing host profile format and storage location.
- Existing password and private-key prompts.
- Existing SHA-256 host fingerprint confirmation and changed-key rejection.
- Existing SFTP, server information and port-forwarding entry points.
- Existing Z Multi Tool module ID, entry assembly, SDK and SSH.NET dependency.

#### Validation
- Static source checks added in `tests/check_ssh_manager_131.py`.
- The Windows WPF build and live SSH PTY interaction test still require execution on a Windows machine with the .NET 8 SDK.

#### Known limitations
- The output renderer is still not a complete VT terminal screen emulator. Cursor-addressed screen updates, alternate screen buffers, mouse reporting, terminal application compatibility and robust selection/copy behavior need a dedicated terminal control or a fuller VT screen model.
- Resize dimensions are estimated from the displayed font metrics and should be verified against real terminals.

## SSH Manager 1.3.2

### Z SSH Manager 1.3.2

#### VT-style terminal rendering

- Replaced append-only ANSI output rendering with a terminal screen model.
- Added CSI cursor movement and positioning (`A`/`B`/`C`/`D`, `H`/`f`, `G`, `d`).
- Added display and line erase (`J`/`K`), character erase (`X`), character insert/delete (`@`/`P`), and line insert/delete (`L`/`M`).
- Added scroll up/down (`S`/`T`), saved/restored cursor (`s`/`u`, ESC 7/8), index/new-line controls, and reset handling.
- Preserved ANSI standard, bright, 256-color, RGB, and bold SGR rendering.
- Added bounded terminal scrollback to prevent unbounded document growth.
- Kept the interactive SSH PTY keyboard input, paste, interrupt, resize negotiation, host fingerprint verification, SFTP, server diagnostics, and port forwarding from 1.3.1.

#### Limitations

This is a practical VT-style implementation, not a complete xterm emulator. Alternate-screen handling is only partially recognized; terminal mouse reporting, full Unicode cell-width handling, scroll-region margins, and every DEC private mode are not implemented. Interactive programs such as `nano` and `htop` should be tested against real SSH servers before treating them as fully supported.

#### Validation

Static compatibility checks cover the module manifest, version, SSH integration, key handling, and terminal control paths. A Windows .NET 8 WPF build and live SSH terminal test are still required; this environment does not provide the Windows WPF build toolchain.

## SSH Manager 1.3.3

### Z SSH Manager 1.3.3

#### Terminal compatibility
- Added separate primary and alternate terminal screen buffers for DEC private modes 47, 1047, 1048, and 1049.
- Preserves the primary screen contents and cursor state while a full-screen application uses the alternate screen, then restores it when the application exits.
- Added bounded fixed-screen scrolling while the alternate screen is active.
- Added bracketed-paste mode detection (DEC private mode 2004) and wraps clipboard paste with the expected start/end markers when the remote application requests it.
- Ignores OSC, DCS, PM, and APC control strings rather than leaking their payload into terminal output.
- Retains the existing VT cursor, erase, insert/delete, scrolling, and ANSI SGR support.

#### Scope and limitations
This is an incremental VT compatibility layer, not a complete xterm implementation. Mouse reporting, sixel/graphics, full Unicode grapheme-width handling, terminal hyperlinks, and every terminal private mode are not implemented. Validate against real SSH servers and interactive programs on Windows before relying on it for production administration.

## SSH Manager 1.4.0

### Z SSH Manager 1.4.0

#### Connection manager improvements

- Added a connection-group filter with an All groups option.
- Kept the existing live host search and made it work together with group filtering.
- Added a Reconnect action that closes the selected session and starts a fresh connection using the saved profile.
- Added Duplicate connection so users can create a profile from an existing host without re-entering every field.
- Preserved existing saved host profiles, SSH private-key file selection, password/passphrase prompts, and host-key fingerprint verification.
- Kept profile data in the existing per-user LocalAppData JSON store; passwords and key passphrases are not written to host profiles.

#### Existing functionality retained

- Interactive VT-style SSH terminal, tabs, copy/paste, scrollback and resize negotiation.
- SFTP browser, server information, and local port forwarding.
- Existing host fingerprint trust checks and saved connection metadata.

#### Not included in this milestone

- SSH jump/bastion host chaining.
- SSH agent integration and key generation.
- Automatic background reconnect policy.
- Split terminal panes.
- Multi-server command execution.

These are planned as separate features so each can be implemented and tested without destabilizing the current connection path.

#### Validation

Static checks cover the connection manager UI, group filtering, reconnect and duplicate flows, profile persistence, key selection, and host fingerprint verification. A Windows .NET 8 WPF build and live SSH connection test are still required.

## SSH Manager 1.4.1

### Z SSH Manager 1.4.1

#### Advanced connection and key support

- Added optional jump-host selection to saved host profiles. A target terminal session can connect through a saved bastion profile using a local SSH forward. The target host fingerprint is still verified against the target profile; the jump host fingerprint is verified against the jump profile.
- Added Windows OpenSSH Agent / Pageant authentication through the SshNet.Agent extension. Agent identities are requested at connection time and are not copied into saved profiles.
- Added an SSH key manager that generates 3072-bit RSA private keys encrypted as PKCS#8 PEM with AES-256-CBC / PBKDF2-SHA256 and matching OpenSSH `authorized_keys` public-key lines.
- Added connection-profile display for authentication mode and selected jump host.
- Existing profile JSON remains backward-compatible: missing `UseAgent` and `JumpHostId` values default to false/null.
- Added explicit cleanup for target clients, jump clients, local forwarding and agent objects when a connection attempt fails or a terminal closes.

#### Limitations

- SFTP currently supports direct password/private-key connections only. SFTP over jump hosts and agent authentication is explicitly blocked with an explanation rather than silently attempting a direct connection.
- Generated RSA private keys are encrypted with the passphrase supplied during generation. Windows credential-vault integration remains follow-up work.
- Automatic retry/reconnect after unexpected network loss is not included yet; the existing manual Reconnect action remains available.
- Windows WPF compilation and live SSH/Pageant/jump-host tests must be run on Windows with the .NET 8 SDK.

#### Agent support reference

The Windows agent integration uses the SshNet.Agent extension's Pageant adapter, which can query identities from PuTTY Pageant / the Windows OpenSSH agent. See the package documentation for supported identity types and agent behavior.

## SSH Manager 1.4.2

### Z SSH Manager 1.4.2

#### Added
- Automatic reconnect for direct SSH terminal sessions after an unexpected disconnect. It makes up to three attempts with increasing delays and keeps the existing terminal tab and renderer.
- Reconnect authentication is reused from the current in-memory session only. Passwords and key passphrases are not written to host profiles or persisted by this feature.
- SFTP can now connect through a saved jump host using a local forwarded port. The jump connection and forwarding tunnel are owned by the SFTP window and cleaned up when it closes.
- SFTP supports Windows OpenSSH Agent and PuTTY Pageant identities, in addition to password and private-key authentication.
- Added a Windows-user-scoped credential vault foundation using DPAPI (`DataProtectionScope.CurrentUser`). Its encrypted file is stored under the current user's LocalAppData folder; the existing host-profile editor does not yet expose vault management.

#### Security
- SSH host-key fingerprint verification remains enabled for both jump-host and target connections.
- Secrets used by automatic reconnect remain in process memory for the lifetime of the terminal session and are released with the session; they are not serialized to host profile JSON.
- Vault contents are protected by Windows DPAPI for the current Windows user.

#### Limitations
- Automatic reconnect is enabled for direct terminal sessions. Jump-host terminal sessions retain manual reconnect; automatic recreation of the complete jump chain is not enabled yet.
- A reconnect restores the SSH shell connection, not the remote process state. A command that was running may have ended on the server when the transport dropped.
- The credential vault is groundwork only; UI for saving/selecting/deleting vault entries and linking them to host profiles is a later step.
- Windows WPF compilation and live SSH/SFTP tests must still be run on a Windows machine with .NET 8 and suitable SSH servers. This environment has no .NET compiler/runtime available.

## SSH Manager 1.5.0

### Z SSH Manager 1.5.0

#### Multi-tab terminal workspace
- Added a New tab action that opens another SSH session for the selected saved host, including multiple independent sessions to the same host.
- Added Close tab, Close others, and Close all session controls.
- Each tab retains its own SSH client, shell stream, terminal renderer, scrollback, and connection lifecycle.

#### Split-terminal layouts
- Added side-by-side and stacked split layouts using two already-open, independent terminal sessions.
- Added draggable WPF splitters so the pane sizes can be adjusted.
- Added Unsplit to restore the sessions to their original tabs.
- The split action requires two connected terminal tabs; open a second tab or connect to another host first.
- Selecting another tab exits the split view and restores both sessions to their normal tabs.

#### Session lifecycle
- Closing one pane/session restores the remaining session to its own tab.
- Closing other tabs and closing all tabs safely clear the split layout first.
- Existing host profiles, host-key fingerprint checks, jump-host support, agent authentication, and terminal input handling are retained.

#### Validation and limitations
- Static feature checks, Python syntax compilation, project XML, manifest JSON, and ZIP integrity are checked in this environment.
- A Windows .NET 8 WPF build and live multi-session SSH test are still required; this environment does not have the .NET SDK/compiler.

## SSH Manager 1.6.0

### Z SSH Manager 1.6.0

#### SFTP file manager improvements
- Expanded the existing remote browser toolbar with Preview, Rename, Permissions, and Properties actions.
- Added bounded UTF-8 text previews for remote files up to 1 MB. Binary files and larger files are directed to Download instead of being rendered as text.
- Added upload and download progress reporting. Multi-file uploads show aggregate progress across the selected files.
- Added remote rename and octal permission changes, with validation before applying permissions.
- Added remote properties including path, type, size, modified time, permissions, owner ID, and group ID.
- Kept double-click directory navigation, path entry, upload, download, create folder, delete confirmation, and jump-host / SSH-agent connection setup.
- Serialized file-manager operations through a busy state so users cannot accidentally start overlapping SFTP operations on the same client.

#### Validation and limitations
- Static feature checks, Python syntax compilation, project XML, manifest JSON, and ZIP integrity are checked in this environment.
- A Windows .NET 8 WPF build and live SFTP testing are still required; the .NET SDK/compiler is not available in this environment.
- Preview is text-only and limited to 1 MB. Image/document-specific previews, recursive directory transfers, transfer queueing/cancellation, and drag-and-drop are not part of this release.

## Emulator 1.1.0

### Emulator 1.1.0 / ZMT 5.5.3

The module remains a local ROM catalog and external mGBA launcher. No embedded emulator or ROM download. Existing library JSON, game statistics, selected trusted engine, remote API, and backups stay compatible.

- Compact library with list and cover grid, 48 items per page, platform/favorite/recent filters, search delay 180 ms, local cover thumbnails (96-entry session cache, refreshed when setting a cover), title tooltips and empty/search-result states.
- Move secondary game actions to a menu and right-click; select clicked game before actions. Enter/double-click launch only a registered ROM. No background double-click launch. Page controls disabled when unavailable. Scan cancel hidden when idle; cancellation checked before applying scan results.
- Separate engine settings dialog with executable picker, explicit trust confirmation, official download link and launch of mGBA without ROM for settings. mGBA handles its own controller, display scaling, save states and screenshots. UI does not implement a new emulator viewport.
- Relink a missing ROM to an existing same-platform file, rejecting duplicates and requiring confirmation. Original title, cover, favorites and playtime retained. Does not compare ROM content or move saves; choose the original moved file. Previous session-scoped remote track IDs must be refreshed after changing the path.
- Save backup remains user-selected battery/save-state file, non-destructive, with unique folder and manual restore. Close all emulator instances before backup; module can only track the process it launched. Closing the catalog while mGBA is running ends local tracking but does not kill external mGBA.

Upgrade from 5.5.2: close ZMT, extract patch into project root, run ZMT.bat option 1 and option 2 emulator, import emulator-1.1.0.zmod, restart if old assembly resident. No other module or mobile rebuild needed. See [Windows checks](../tests/WINDOWS_SMOKE_TEST.md). Windows compilation and visual testing pending.

## Emulator 1.8.0

### Emulator 1.8.0 — Additional cartridge consoles

This source milestone expands the v1.7.0 embedded libretro host without changing the host application, SDK, or other modules. Six cores are listed. Import cartridge ROMs with **+ ROM files** or **+ Scan folder**, select a title, and press **Play game**. Approve installation of its default core if needed; after installation press Play again. No external emulator application is launched.

| Console | Extensions | Default core |
|---|---|---|
| GB/GBC/GBA | .gb/.gbc/.gba | mGBA (Gambatte / VBA-M alternatives unchanged) |
| NES | .nes | Nestopia |
| SNES | .sfc/.smc | Snes9x |
| Genesis / Mega Drive | .md/.gen/.smd | Genesis Plus GX |

A .md import requires the standard SEGA header at offset 0x100 so Markdown is not scanned as a game. Unusual headerless .md dumps may not be recognized. Ambiguous .bin files, archive formats, disk-based formats, Nintendo DS and additional Sega systems are intentionally excluded. Extension recognition is not a guarantee of ROM validity. Use your own lawfully obtained ROMs. No firmware, games, or native core binaries are distributed in this source archive.

New console artwork uses platform-specific Libretro thumbnail directories. Existing manual artwork is not replaced. New ROMs receive a platform-specific core ID; existing Game Boy core selections, save paths, favorites and playtime remain intact. Alternate core saves are isolated under `embedded-core-saves/<core ID>/<ROM SHA256>/`. Save states require the same ROM and exact core build. Battery imports require approval and compatible save data. Snapshot backups now accept `.zstate` as offered by the existing backup dialog.

#### Controls

Input profiles now expose twelve RetroPad controls. Existing ten-control profiles are upgraded in memory, preserving the first ten bindings and leaving conflicting new controls unbound. The original file is not rewritten until the user saves profiles. New defaults: SNES X = keyboard C / Xbox X; SNES Y = keyboard V / Xbox Y. Genesis three-button mapping: RetroPad Y = Genesis A, RetroPad B = Genesis B, RetroPad A = Genesis C. On default keyboard this is V, Z, X respectively. Actual core mapping should be confirmed in Windows tests. Single-player digital input only; no six-button pad mode, multitap, light gun, mouse, or DS touchscreen is configured.

#### Licensing and trust

Nestopia: GPLv2. Snes9x and Genesis Plus GX: non-commercial licenses, **personal/non-commercial use only** unless permission is obtained. Their download consent and engine labels explicitly identify those restrictions. Do not ship commercially with these cores without reviewing the applicable license and obtaining necessary permission or replacing them. Core downloads are official Libretro Windows x64 nightly ZIPs; SHA256 sidecars detect local changes, not publisher authenticity. Native code runs in-process. Review license and corresponding source obligations before redistribution (including earlier MPL/GPL cores). See:

- https://docs.libretro.com/library/nestopia/
- https://docs.libretro.com/library/snes9x/
- https://docs.libretro.com/library/genesis_plus_gx/
- https://docs.libretro.com/development/licenses/
- https://buildbot.libretro.com/nightly/windows/x86_64/latest/
- https://thumbnails.libretro.com/

#### Windows validation (not performed here)

Build: `powershell -NoProfile -ExecutionPolicy Bypass -File .\Build_ZMods.ps1 -Module emulator`.

```
dotnet run --project tests/EmulatorCoreTests
dotnet run --project tests/EmulatorArtworkTests
dotnet run --project tests/EmulatorInputTests
dotnet run --project tests/EmbeddedEmulatorCoreTests -- --catalog
dotnet run --project tests/EmbeddedEmulatorCoreTests -- "<installed nestopia DLL>" "<test NES ROM>" nestopia
dotnet run --project tests/EmbeddedEmulatorCoreTests -- "<installed snes9x DLL>" "<test SNES ROM>" snes9x
dotnet run --project tests/EmbeddedEmulatorCoreTests -- "<installed genesis_plus_gx DLL>" "<test Genesis ROM>" genesis_plus_gx
```

Native smoke tests require an installed trusted DLL and its `.sha256` sidecar; confirm rendering/audio, timing, input, save/load, rewind, artwork and battery persistence for each core. Test both PAL and NTSC where applicable. Verify all earlier GB/GBC/GBA engines again. The frontend still uses basic software frame rendering, fixed session audio timing, default core options and raw-pixel scaling, not console-specific aspect correction or advanced peripherals. Windows compilation and runtime gameplay remain unverified. Back up module data before upgrading. Discord integration remains the next major app-wide project after Emulator v2.0.0.

## Emulator 2.0.0

### Emulator 2.0.0 — Unified emulation workspace

Consolidation milestone from 1.8.0; this does not certify live gameplay or add consoles. Six existing embedded core integrations, artwork, input profiles, battery saves, state slots, rewind and display preferences remain. No host or SDK change. Back up your Emulator module-data directory before updating.

#### Library and resume

The library shows game, favorite, played and cumulative session-hour counts. Open **Dashboard…** for console collections and the six most recently played games. Collection buttons apply the existing library filters. Select a recent title to jump to it. **Resume: <title>** opens the most recently played game; a missing ROM is reported rather than silently selecting another game. **Resume exit snapshot…** also appears in the selected-game panel and game context menu. An existing exit snapshot is validated by ROM identity, exact DLL hash and payload checksums, then the normal confirmation and battery backup/rollback path is used. With no exit snapshot, the game starts normally using battery data. Ordinary Play never loads an exit snapshot automatically. Under Save states, opt into saving exit snapshots; the preference is stored per library game on normal library save/session close, defaults off and survives normal updates. A core change may invalidate states. This is not crash-resume.

#### Save Center

Select a ROM, close gameplay and open **Managed saves…**. The ROM is hashed in a background task (maximum 64 MiB). The center enumerates battery.srm, clock.rtc, their previous copies and the six managed state slots with previous copies for compatible cores. It does not validate snapshot contents or display live compatibility; opening a game and using Save states does that. Screenshots, arbitrary external saves, and historical before-state backups are not included in the collection copy; they remain in their existing folders. Use Open core save folder for access or Back up all listed saves to create a uniquely named copy in backups/collection-... with core-separated paths and inventory.json. Backup is limited to 512 MiB, 256 files, 40 MiB/file. Reparse-point directories/files are rejected. The exclusive session lock prevents concurrent embedded gameplay/setup during discovery and copying. No restore, replacement import or delete operations are provided in this release. Existing manual backup remains available. Missing ROMs must be relinked to identify their managed saves.

#### Core manager

Play or explicit Resume with an absent core prompts for installation; after successful installation the requested local game opens automatically if it still exists and its core has not changed. Standalone Engine settings installation does not launch a game. Cancel core setup is available while downloading. Diagnostics run in the background with the session lock and inspect the cached x64 PE DLL, required exported symbol names, checksum sidecar format and matching SHA-256. They do not load DLLs, resolve dependencies, verify publisher signatures, check forwarded export validity, or exercise gameplay. New downloads are checked before replacement. Old DLL/sidecar files are staged for rollback if a replacement operation fails; an abrupt power loss between the two moves can still leave a mismatch, which verification rejects. A repair downloads the current nightly and may make old states incompatible. The official Libretro download endpoints and upstream license restrictions are unchanged; non-commercial-only cores remain marked and require appropriate permission for commercial use. Native code still runs in-process and is not sandboxed. No ROMs or native DLLs included.

#### Build and verification

`powershell -NoProfile -ExecutionPolicy Bypass -File .\Build_ZMods.ps1 -Module emulator`

Run `dotnet run --project tests/EmulatorDashboardTests` and optionally pass `-- "<trusted installed mGBA DLL>"` to exercise native export/hash inspection without loading the binary. Run the existing test projects in [Emulator 1.8.0](#emulator-180) and earlier milestone docs. Manual Windows acceptance: check dashboard in minimum window size; select console/favorite/recent collections; play with a core not installed, approve, cancel and retry; confirm no launch on refusal; play with existing core; enable exit snapshot, close, resume and accept/decline; confirm ordinary Play starts normally; try an incompatible state, missing ROM and corrupted DLL; back up saves for a game with multiple cores; compare original and copied files. Re-run rendering/audio, controller, artwork, pause/rewind and battery persistence tests across all six platforms. Source-contract checks are not executable C# or runtime certification. The current environment has no .NET SDK or Windows WPF runtime.

#### Next project

App-wide Discord integration: see [Discord setup](SUPPORT.md#discord-setup). This release makes no changes to host or SDK, and does not implement Discord. Start with an opt-in shared presence service and compatible optional module activity contract; application ID and transport eligibility must be verified.

## Gaming Hub 1.4.0

### Gaming Hub 1.4.0 — Library redesign

#### Changes
- Consolidated discovery, Steam sync, collection creation/deletion, hidden entries and file-task cancellation in the Library menu; view switches in View. The cancel scan button appears only during a scan.
- Per-game context menu and keyboard-accessible Game actions menu retain artwork, launch profiles, notes, collections, saves, recovery, link executable and remove operations. Right click selects the game under the pointer before showing its menu.
- Library totals show actual matching/total games, favorites and recorded local time; no invented art or statistics. Empty library offers import/discovery, and filtered-empty offers reset. Page controls are disabled at their boundaries. Cover density is disabled in list view.
- Reduced detail artwork height, adaptive details panel width, more compact cards and long title tooltips. No duplicate play button when details are visible. In narrow detail-only mode, the action menu remains accessible.
- Double-click only on a game item (left button); Enter on the selected list item launches via the existing confirmation. Clicking blank space no longer launches a selected game. Existing confirmation and remote permission recheck remain unchanged.

#### Windows acceptance checklist
1. Build client and gaming-hub; import 1.4.0. Verify both workspace and detached mode at 100%, 125% and 150% scaling; resize across 650/930 DIP thresholds.
2. Check empty library, filter with no results and reset, grid and list, sorting, cover sizes, page boundaries and collapsed navigation/details. Test long names. Right-click a non-selected item and confirm actions affect that item. Verify menu keyboard navigation, blank space double click, Enter and cancel confirmation.
3. Scan launchers and cancel; add manual executable; create, assign and delete collections; remove entry then restore hidden; confirm game files untouched. Check local/custom Steam art, Steam sync, size calculation, save backup/recovery, and launch profiles. Existing data paths and JSON schema unchanged.
4. Launch a known local game and check tracking, end tracking (game must keep running), close guard and automatic process exit; Steam retains manual tracking. Verify paired mobile catalog and approved launch request with permissions on/off.
5. Run Verify_Windows.ps1 and the static tests. Static checks are not compilation or rendering tests. No Windows runtime test performed in the authoring environment.
