# Windows smoke tests

- [Windows](#windows)
- [Embedded Gaming](#embedded-gaming)
- [Game Server Redesign](#game-server-redesign)
- [Media Engine 6013](#media-engine-6013)
- [Notes Redesign](#notes-redesign)
- [Quick Send Redesign](#quick-send-redesign)
- [Remote Hub Redesign](#remote-hub-redesign)
- [Secure Vault Redesign](#secure-vault-redesign)
- [Shared Design](#shared-design)
- [System Monitor Redesign](#system-monitor-redesign)

## Windows

### Windows smoke tests (not run in Linux)

1. Run ZMT.bat (option 1) with .NET 8 SDK. Verify startup and six sample cards; search, category, favorites and grid/list.
2. Hover all cards and resize/maximize/restore repeatedly; verify no unexpected exit, clipped labels or layout loops.
3. In Theme Studio try all four card styles and unified colors; change accent and verify preview/card colors update.
4. Toggle waves, artwork, glass, glow, ambient and motion; compare compact/normal/spacious; toggle banner size and media dock. Verify CPU/RAM meters remain visible.
5. Choose a valid PNG/JPEG wallpaper; switch to solid and gradient. Restart with wallpaper selected; verify persistence. Try an invalid file and confirm graceful error.
6. Open marketplace and import previous index; verify entries remain read-only. Restart and confirm cached index and preferences.
7. Run ZMT.bat (option 8); confirm decorative artwork, motion and wallpaper are bypassed, then normal launch restores preferences. Check diagnostic logs.

## Embedded Gaming

### Gaming Hub 1.3 — Windows smoke test

Run against a disposable copy of the client data first. Close other clients; back up `%LOCALAPPDATA%\ZsMultiTool.CSharp.Preview`.

1. Run `ZMT.bat (option 7)`; check old-format layout defaults, saved layout roundtrip, sorting, discovery, backups and recovery. Run `ZMT.bat (option 2, module gaming-hub)` and `ZMT.bat (option 1)`; import the 1.3.0 package before opening any module.
2. Open Gaming Hub from the workspace and from Recently played. Confirm a single tab, not a second window. Add a few game entries or discover installed games. Select a game; test its cover, title, metadata and actions. No bundled game binaries or covers are expected.
3. Switch between grid and list; change cover sizes, sort modes and smart filters; check selection, pagination and collection management. Confirm Steam and local playtime sort separately; unknown size sorts last. Resize from maximized to minimum width; toggle Library panel and Details / library. At very narrow widths use the compact filter and full-width details toggle. Test at 125%/150% display scaling.
4. Switch to Theme Studio and change accent. Return to the Gaming Hub tab and confirm shared styles update. Native dialogs and combo boxes may retain Windows chrome. Pop out the tab, open a dialog, verify its parent is the pop-out, close pop-out to return. Confirm selection and data remain intact. Reopen after closing tab to verify layout persistence.
5. Launch a disposable local test executable or a game you own. Switch to another tab for 35 seconds and return; tracking must continue. Try closing the tab during tracking: decline and confirm tracking remains active; accept and verify time saved without killing the game. For Steam launches end manual tracking explicitly. Test client shutdown similarly.
6. Start discovery, artwork retrieval or a backup against test files. Attempt to close tab or client; close must be refused while a task is active. Cancel or finish the task, then close. Verify no partial backup is reported as success. Check saved library and live game files remain intact.
7. Confirm other modules and marketplace still open normally. Record any build output or `%LOCALAPPDATA%\ZsMultiTool.CSharp.Preview\crash.log` errors for diagnosis.

Tests are a checklist, not claims of a completed Windows run.

## Game Server Redesign

### Windows smoke test: Game Server Manager 1.2.0

1. Build client and game-server-manager, install 1.2.0 and restart. Check dark controls and sizing at 940x630, maximized and 125/150% scale. Drag profile splitter; verify no overlapping controls.
2. With no profiles, check actions disabled and New available. Create a disposable profile, edit fields; verify dirty indicator, cancel and confirm switching/adding/closing. Save blank name and verify normalized name and no dirty prompt. Remove an entry; confirm actual server files remain.
3. Configure a trusted disposable test server. Verify start confirmation, console navigation, stdout/stderr, CPU/RAM/uptime, hidden-console retention, pause/resume scroll, Up recall, export and clear. Test bad executable and immediate exit. Verify controls unlock on exit. Test graceful stop waiting status and close guard. Confirm force-stop only on disposable process and decline once.
4. Verify Minecraft setup still accessible for Custom and Minecraft properties hidden for non-Minecraft. Use test configuration only; verify original backup. Test offline ZIP backup/cancellation, session schedule, and disarm after unsaved edit.
5. Pair phone using Live Server with existing server permissions. Verify read list, rejected/expired start/stop, profile dirty rejection, valid locally approved action, revoke before approval, and no forced termination via mobile. Check no changes to response fields or endpoints.

## Media Engine 6013

### Required Windows validation

1. Run ZMT.bat option 7. Build the client with option 1; verify the app directory has LibVLCSharp.dll and libvlc/win-x64/libvlc.dll, libvlccore.dll, plugins/codec/libavcodec_plugin.dll. Build media-player with option 2; install 2.0.0 locally, restart client. A pre-6.0.13 host must refuse the module.
2. Open an MP3, WAV and FLAC with WASAPI and compatibility disabled. Verify status says LibVLC; check audio volume, pause/resume, seek, next/previous, shuffle, repeat-one/all, EOF, stop, mini player, keyboard controls and remote playback actions. Save/restore position after restarting.
3. Open known-good H.264/AAC MP4, MKV and HEVC samples. Verify video plays within the expanded window, no detached VLC window, resizing/maximize, aspect ratio, seeking, volume, next/previous, and closing video stops it safely with queue retained. Test switching between video and audio, opening another video, rapid track changes, EOF, sleep timer and shutdown during playback. Confirm no orphan audio/video windows.
4. Toggle software video decoding, reopen a video, verify playback. Enable Windows compatibility, reopen; confirm Windows engine status and prior preview. Test native initialization fallback in a disposable dev output copy by renaming the runtime directory (not the installed client). Restore it afterwards.
5. Enable WASAPI and verify eligible audio keeps device selection, EQ, level and crossfade. Video must still use LibVLC unless compatibility was selected. Check preferences persist after restart. Test invalid/truncated and deleted local files, and verify recovery after an error.
6. Use option 4 with the existing public key. Install on a clean x64 Windows PC with no VLC or separate .NET runtime. Install signed 2.0.0 without public PEM prompt, verify native media playback. Inspect installer size and all dependency/third-party notices. Check CPU/GPU and memory in Task Manager during playback and after stop/shutdown. Review exact redistributed source and license obligations before public distribution.

## Notes Redesign

### Notes 1.3.0 Windows smoke checklist
- Build host and notes; run NotesCoreTests with dotnet run --project tests/NotesCoreTests.
- Create notes at root, Projects, Projects/Ideas and Mobile; verify hierarchy, parent filtering and tag filter, pinned sort, search, resize and hide/show library at minimum window width.
- Open note properties, change tags/folder/pin, save, restart, verify unchanged existing database. Switch notes with a dirty draft; verify save. Test import/export and delete confirmation with unsaved edits.
- Test Ctrl+S, Ctrl+F, selection wrapping, word count, Editor/Split/Preview, checklist rendering. Create two notes with mutual links; click backlink, verify correct target; duplicates display folder labels. Verify preview cannot execute embedded content.
- On a disposable database, deny write access; edit and save, verify editor still dirty and saved revision unchanged; restore permissions and save again. Never test on the only copy of real notes.
- Pair mobile, grant note read/edit; test Mobile/subfolder, denied private note, dirty desktop rejection, stale revision rejection, valid remote update and revocation. Confirm new local revision exceeds previous one. Test with the existing phone app.

## Quick Send Redesign

### Quick Send 1.1.0 Windows smoke test
1. Build host and Quick Send; run core tests with optional --http on loopback (URL reservation may be needed).
2. Resize module to minimum width and at 125%/150% DPI; start/stop and QR/link controls remain accessible. Verify dark address dropdown and tabs, offline empty state.
3. Start a trusted private browser session, pair; drop two files and a folder, reject confirmation first, then approve. Only regular files are added; duplicate report is accurate. Multi-select/unshare; future downloads denied.
4. Upload and download several sizes including zero-byte files. Confirm bytes, average rate and ETA, Finishing before completion, history status and no incomplete published file. Stop session mid-upload and verify cleanup. Test interrupted requests, browser timeout and reconnect via fresh link; no automatic retry.
5. Search history and change direction/status filter; reopen module and verify history retained. Test corrupted history preservation.
6. Open Live Inbox/Outbox shortcuts; check central Live Server permissions unchanged, no browser shares added and independent server continues after closing Quick Send.

## Remote Hub Redesign

### Windows smoke tests

- Build host and remote-hub. Open at minimum size and 125/150% scaling; verify all session controls, tabs, filter, QR and device cards are usable.
- Start loopback, create invitation, check countdown and copy; cancel it and verify the old link fails. Issue another, pair browser; filter pending; approve status-only; verify media unavailable. Grant media, test player, remove grant; verify controls denied. Check that unrelated device changes do not reset a selected device's unsaved permission choice.
- Revoke single device, then create two sessions and an invitation, revoke all and verify all three invalid. Issue fresh invite and repeat. Expire invitation and pending request. Stop/close the window; verify the listener stops. Verify persistent Live Server mobile pairings unaffected.
- Copy diagnostic text; verify no names, IPs, links or credentials. Disconnect network during browser request, verify timeout and no command retry. Check failed listener start and restart. Test browser at phone width. Run RemoteHubCoreTests via Verify_Windows.ps1.

## Secure Vault Redesign

### Secure Vault 1.2.0 Windows smoke tests (not executed here)

Use a disposable Windows account or separate test VM with fake credentials; never overwrite a real vault. Export a backup before upgrade.

1. Build host and secure-vault, run VaultCoreTests via Verify_Windows.ps1. Open an existing test v1.1.0 vault and verify entries and authenticator codes.
2. Create a disposable vault: confirm hints for empty/short/repetitive/long passwords; mismatch rejected; 12-character minimum unchanged.
3. Add entries with mixed-case categories and blank categories. Filter by category, favorites, search; verify counts, empty states and resize. Edit a filtered entry, change category, save; entry appears with filters cleared.
4. Start edit; search, category, list and secondary actions must be disabled. Cancel restores navigation. Lock/minimize/navigate away during edit: draft cleared, saved entries intact. Verify 2-minute inactivity timeout.
5. Reveal a fake password: mask after 10 seconds (responsive UI), selection change, window deactivation, and lock. TOTP still updates normally. Reveal never copies automatically.
6. Copy fake password; verify clipboard clears after 30 seconds if unchanged. Replace clipboard with unrelated text before timeout; it must survive. Check immediate clear on lock, busy clipboard recovery while module remains open. Clipboard history is outside the guarantee.
7. Audit repeated/short passwords, select Inspect entry, verify exact entry. Re-key and backup; verify old backup still opens with old password and active vault with new password. Confirm no plaintext file export.
8. Check 100/125/150% scaling, keyboard navigation, contrast, narrow workspace, standalone close and module unload. Verify no vault API in Live Server.

## Shared Design

### Shared design Windows smoke test
1. Run `ZMT.bat (option 1)` on Windows with .NET 8 SDK. Open Theme Studio and scroll to Shared module controls. Check every accent, selection states and text readability. Tab through controls; test disabled button, confirmation Yes/No, and loading toggle. Check 100%/150%/200% display scaling and narrow windows.
2. Build Notes via `ZMT.bat (option 2, module notes)`; import notes-1.2.0.zmod after restart. Create a disposable note, type multiline text and scroll in both editor/preview. Verify list selection, filtering, tags, pinning, save, delete confirmation and rollback. Switch accent, reopen Notes, pop out and return; verify preview headings and editor colors. Check keyboard focus and save-on-close.
3. Verify Media Player continues across tab switches and Secure Vault locks on navigation using their existing smoke tests. Check all other module windows, marketplace installation and safe mode. No change in data locations or signing behavior expected.
4. Optionally copy the workspace sample into Modules and build it. Check icon rendering, live resources and the owner-bound dialog. New SDK helpers require this client or newer.

## System Monitor Redesign

### Windows verification — System Monitor 1.1.0

1. Build host and system-monitor; import the new package and reopen. Confirm 1.1.0 title. Test normal, minimum and maximized sizes at 100%, 125%, 150% scaling.
2. Open Processes directly from navigation without scrolling; verify grid uses remaining space. Filter, sort, select a running process, observe CPU and working-set charts for several readings. Select another process; history resets. Close selected process normally, verify selection clears. Filter selected process out; verify history clears. Protected/unavailable metrics must be dashes. No termination action exists.
3. Change refresh to 2 and 5 seconds; verify updates and sample counts. Pause/resume: baseline reset, no fabricated CPU reading. Minimize and restore; no new local samples while minimized except one already in flight. Leave Processes and return; baseline may take two samples to populate CPU.
4. Check Storage capacity with Explorer; Network receive/send rates with activity; graphs use adaptive scales. NVIDIA checkbox disabled by default; test enabling on supported hardware, unavailable on other systems, disabling, and closing during driver query.
5. Compact mode: aggregate view only, always on top; restore prior page and full size. Export aggregate CSV (up to 120 rows, blank unavailable fields). Close monitor and reopen; close host during sampling.
6. Run existing [System Monitor checks](#system-monitor-redesign) and mobile Live Server hardware checks; verify device permissions still enforced and no process names or start times sent to mobile. Run ZMT.bat option 7 for Windows build/test verification.
