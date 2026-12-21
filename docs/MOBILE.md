# Mobile Link and live services

- [Music and pairing](#music-and-pairing)
- [Live AI](#live-ai)
- [Live Reliability](#live-reliability)
- [Live Server](#live-server)
- [MagicDNS](#magicdns)
- [Mobile Link](#mobile-link)
- [Native pairing](#native-pairing)
- [Remote Hub setup](#remote-hub-setup)

## Music and pairing

#### Mobile Link and music

1. Install the current mobile app (v2.8.8 or newer for music without an app-imposed download quota) from the [mobile repository builds](https://github.com/Zyvelia/MultiTool_Going_Moblie/actions).
2. Connect both devices to the same permitted Tailscale network. Open **Integrations > Mobile Link** on the desktop. Select the Tailscale adapter and start the connection (default TCP 8790). Use the validated MagicDNS hostname or IP fallback.
3. Create a native pairing QR. In the mobile app, open Mobile Link, choose Scan pairing QR and confirm pairing. Do not share the QR or expose the port publicly. Browser invitations are a separate optional Remote Hub feature (default 8785).
4. Standard music sharing is automatic for trusted phones unless explicitly disabled. Ensure Media Center is installed and Mobile Link is online. Open Music on mobile v2.8.10 or newer.
5. Download tracks for offline playback. Original audio and tags are retained; the server supplies embedded artwork as a display-sized JPEG. Mobile v2.8.8 removes the earlier total and per-track download quotas; actual free device storage still applies. Music sharing on the desktop is session-only; saved offline copies remain on the phone.

If Windows denies listener access, consult the scoped URL-reservation guidance in [Live Server](#live-server). This guide predates the Mobile Link name and is retained for protocol and HTTP.sys reference. Do not use a wildcard reservation or public port forwarding.

## Live AI

### Remote AI Chat — protocol 1, ZMT 5.4.5

Prerequisites: Ollama installed and running on PC, an installed model (`ollama list`), desktop Live Server and a paired phone on your private Tailscale network. Enable the paired device's AI permission and the session AI switch; type the exact approved model name. Sharing defaults off at startup; no public forwarding. AI Chat module itself need not be open. Only local Ollama is supported in this version; no cloud keys or provider selection from mobile. The model may generate inaccurate text.

API uses the existing Bearer device token. Temporary session codes are denied. GET /api/v1/capabilities includes ai_chat; GET /api/v1/ai/models returns {models:[approvedModel]}. POST /api/v1/ai/start accepts JSON {model,messages:[{role,content}]} with alternating user/assistant context ending in user. At most 16 messages, 30,000 chars each, 60,000 total, 512 KiB request body. Returns {id}. GET /api/v1/ai/result?id=... returns {id,status,text}; status generating, complete, cancelled or error. POST /api/v1/ai/cancel?id=... with empty body requests cancellation. Only owning paired device can read/cancel its job. One generation at a time; max three minutes and 2048 output tokens; existing ChatCore response limit 100,000 chars. Mobile polls partial text; no SSE. Completed response held in memory until replaced or server stopped. No automatic retries of start. Disconnecting the phone does not guarantee immediate cancellation; timeout applies. Device revocation or disabled/model-changed sharing cancels running work via periodic checks.

Windows smoke test: build ZMT, run `dotnet run --project tests/LiveServerCoreTests`, pair phone, enable AI, select a real model and send multi-turn prompts. Verify streaming increments, cancellation, wrong model, expired/revoked token, another device cannot read/cancel, busy response, Ollama offline, desktop stop and model change. Build Flutter branch and repeat on a real phone. Check previous live features. No Windows or Flutter runtime available in authoring environment.

## Live Reliability

### Live Server 5.4.8 validation and transport

- Rebuild client from 5.4.7; no module changes. Use mobile integration branch. Start on the explicit Tailscale IPv4 interface, not a wildcard. Never use Funnel or public port forwarding. Both devices must be on the allowed tailnet. Restrict access using Tailscale ACLs and Windows firewall.
- HTTPS is optional, for deployments where an administrator has already configured HTTP.sys SSL binding for the exact address and port, a scoped HTTPS URL ACL, and a server certificate with IP SAN matching the Tailscale IPv4 address that both phone and Windows trust. Use normal platform certificate verification. Check existing configuration with `netsh http show sslcert` and `netsh http show urlacl`. Do not install untrusted roots or disable certificate validation. Standard Tailscale DNS-name certificates do not match literal IPv4 addresses; this release does not automate issuing or provisioning certificates or proxying DNS names. If HTTPS is enabled but not configured correctly, requests fail; never silently downgrade. For private HTTP, Tailscale encrypts traffic between tailnet nodes; HTTP itself provides no certificate authentication.
- Copy redacted diagnostics omits addresses, codes, tokens, payloads, device identifiers and paths. Recent activity shows route category, HTTP status and a short local device ID; no content or query strings. Session only; 200 records; no persistent log. Authentication failures (including pairing) are throttled after eight failures in a minute per peer, bounded 256 entries. This is not comprehensive DoS protection.
- Test on Windows: start/stop both transports (HTTPS only with provisioned trusted certificate), status, wrong code, ninth attempt HTTP 429, retry after a minute, valid pairing, revoke, server restart, permissions, stream seeking, note conflict, upload/download, hardware, Ollama, game and server requests. Validate certificate mismatch fails and no HTTP fallback. Check diagnostics omit secrets. Run ZMT.bat option 7 for Windows compilation and .NET tests. Verify phone app background/resume and reconnection; test each module before publishing. No automatic local-approval bypass added.

## Live Server

### ZMT 5.4.0 — Live Server, protocol 1

This client-owned read-only server is independent of the existing Remote Hub (8785) and Quick Send. No existing ZMod or publisher needs rebuilding. It runs while ZMT runs, including when navigating to other tools or minimizing. It does not run as a Windows service. Safe mode never starts it.

#### Start on Windows

1. Start ZMT 5.4.0 (ZMT.bat option 1) and open **Live Server** on the left rail.
2. For local tests select 127.0.0.1. For phone access install/sign into Tailscale on PC and phone, use **Refresh adapters**, then select the detected Tailscale IPv4 address. Default port 8790 is separate from Remote Hub. Choose another free port if necessary.
3. Start Live Server, approve the private-network warning, copy the server URL. The access code is random, 256-bit, shown only via Copy code, and changes on every start. Do not paste it into chat, logs, URL queries or public repositories.
4. For authenticated requests use `Authorization: Bearer <code>` or `X-Access-Code: <code>`. No cookies or browser cross-origin requests. The unauthenticated health endpoint reveals only protocol/reachability.
5. Use tailnet ACLs/grants to limit which devices can reach TCP port 8790 on this PC. The network adapter is selected exactly, and only loopback or detected Tailscale IPv4 addresses may be used. No LAN wildcard, public IP, router forwarding, Funnel, or automatic firewall changes. The HTTP transport is inside Tailscale's encrypted tunnel; this is not HTTPS and is not an internet-facing endpoint.
6. If HttpListener reports access denied, a Windows administrator can reserve the exact selected URL for your normal account. In elevated PowerShell (replace the example IP with the selected address):

```powershell
$ip = '100.64.1.23' # example only
$port = 8790
$account = 'YOUR-PC\YOUR-WINDOWS-USER' # normal ZMT account, not elevated admin if different
netsh http add urlacl url="http://${ip}:${port}/" user="$account"
```

If Windows Firewall blocks it, create a scoped rule only for the selected Tailscale interface and address, with the relevant tailnet peers restricted by ACLs. Do not allow the port on all interfaces. Remove the URL reservation when no longer needed: `netsh http delete urlacl url="http://${ip}:${port}/"`. No changes are made automatically by the application.

#### Protocol

| Method | Path | Authorization | Response |
|---|---|---|---|
| GET | /api/status or /api/v1/status | none | `{status:"ok",protocol:1,auth_required:true}` |
| GET | /api/v1/capabilities | session code | capability flags, protocol and client version |
| GET | /api/v1/modules | session code | `{modules:[{id,name,version,active}]}` installed native ZMods only |
| GET | /api/v1/state | session code | `{version,modules,media}`; media null unless explicitly enabled and available |
| GET (upgrade) | /api/v1/events | session code | JSON text frames `{type:"state",data:{...}}` every ~2 seconds; reconnect after 5 minutes |

Requests are limited to 12 concurrent, with at most 3 simultaneous WebSocket streams. WebSocket consumers must reconnect with the current code. Requests with Origin, a request body, unexpected host or out-of-scope peer are rejected. This initial API only reads state; it cannot execute a remote action. No sensitive module data or arbitrary file paths are published. Music status is off on startup; enable only if desired. Stop cancels live connections and invalidates the code. Auto-start is opt-in and uses the exact saved address; missing adapter is not silently replaced. It issues a new code each start. Settings export does not propagate auto-start configuration.

#### Existing Android app compatibility

The Flutter `MultiTool_Going_Moblie` project currently uses legacy Python API endpoints `/api/status`, `/api/songs`, `/api/stream/{id}`, `/api/artwork/{id}`, `/api/now-playing` and `/api/control`. Its `trusted_http.dart` adds device-trust HMAC headers; protocol 1 does not implement that pairing or verify those headers. The status test alone works, but music library, artwork, streaming, remote playback and old HMAC pairing are not compatible yet. The phone's full diagnostics may therefore report music failure. No mobile repository changes were made in this phase. A future mobile adapter must negotiate capabilities and use the new authorization scheme or a separately implemented paired-device protocol. Secure Vault data is not exposed.

#### Windows smoke test

- Run ZMT.bat option 7 for the .NET builds and core tests, including `LiveServerCoreTests`. Then start local listener; use PowerShell `Invoke-RestMethod "$url/api/status"`. Set `$headers=@{Authorization="Bearer $code"}` using the session code privately. Verify `/api/v1/modules`, `/api/v1/state`, `/api/v1/capabilities` work with headers and return 401 without them. Wrong code returns 401; POST returns 405; `/api/songs` returns 404 with auth. Use a .NET ClientWebSocket with Authorization header for `/api/v1/events` and check state every ~2s. Verify media null until enabled, module status changes on open/close, and stop closes streams and rotates code on restart.
- Repeat on two Tailscale-connected devices. Confirm non-tailnet devices cannot connect; test adapter disconnection and missing-adapter auto-start. Verify no listening socket in safe mode and after ZMT exits. Confirm Remote Hub and Quick Send still work independently.

This release has static source checks only in the build environment. Windows compilation, URL reservations/firewall behavior, live connections and mobile transport are not verified there.

#### v5.4.2 — Live Music (includes v5.4.1 pairing)
Client 5.4.2, Media Player 1.5.1. Rebuild client and Media Player; install the updated module, open it locally, start Live Server on Tailscale, pair phone, select device and toggle streaming / PC control separately. Enable corresponding session switches. Use mobile branch zmt-live-server-v1, Live Server > Open live music. Stream original supported audio with single HTTP ranges; no transcoding. Temporary session credentials cannot stream or control. Track IDs are opaque and rotate at restart. No arbitrary path API. Phone playback is screen-scoped; stop legacy playback first. Windows and Flutter runtime not tested; private HTTP transport may be restricted by OS. Full static suite timed out; targeted live music, live server and source checks passed.

#### v5.4.4: hardware readings
GET /api/v1/hardware (Bearer paired-device token) requires hardware_read device grant and active session sharing. Temporary session credentials cannot access it. Returns sampled_at, cpu, ram, ram_used, ram_total, receive, send, drives (name,total,free), gpus (name,usage,temperature,used_mib,total_mib), gpu_status. Rates are bytes/sec; memory and disk sizes are bytes except GPU MiB fields. Nullable readings indicate unavailable counters, including first CPU/network sample. At most one sampler runs at a time; a competing request receives 429. Cache expires after three seconds and is invalidated by sharing changes. No process details. GPU telemetry is NVIDIA-only and explicitly opt-in. Mobile polls while foregrounded, clears history on failure or background and backs off. Test on Windows and a physical phone with Tailscale: pair, deny before granting, enable hardware read and session switch, compare readings with Task Manager, toggle GPU off/on, revoke and verify denial, restart and verify session switch is off, verify temporary code denied. No real-device tests executed here.

#### 6.1.63 — Library browsing
`/api/v1/music/library` supports `view=songs|artists|albums|folders`, optional exact `group` (case-insensitive), `sort=title|title_desc|artist|album|duration`, `q`, `offset`, and `limit` (1–100). Group pages return `groups`, `group_total`, `total` matching tracks and `has_more`; track pages return `songs`, `total`, `has_more`. `browse_version=1` marks support. Folder groups use the containing folder name only; identical names are grouped together. Absolute paths never appear in responses. Existing authorization and track IDs are preserved. Large collections still require the desktop to assemble a track snapshot per request; no multi-million-track performance claim.

#### Playlist synchronization (6.1.69 / Media Center 3.6.9)
Paired streaming permission allows playlist list and ordered pages. Editing additionally requires existing PC control permission. SQLite remains authoritative. Revision checks reject stale changes. Create, rename, delete, add, remove and move operations are scoped to existing library tracks; deletion never deletes media. Offline downloaded audio remains available. Mobile offline editing and automatic playlist download mirroring are not part of this initial release.

#### Remote watchers (6.1.70 / Media Center 3.7.0)
Open Downloads on the PC before using Music → YouTube watchers on mobile 2.9.3. Existing paired music-stream permission permits list and review; music-control permission also permits edits. Review does not update the automation baseline. New watchers start paused and require an existing matching safe subfolder under the configured music root. Cookie settings and paths stay local. Revision checks, recent review membership, blocklist, duplicate checks and existing queue persistence apply. Refresh after changes. Download requests start only the newly queued job; actual progress is still viewed on PC. Artwork, push notifications, bulk mobile selection and live mobile progress are deferred.

## MagicDNS

### ZMT 6.1.56 — desktop MagicDNS connection hotfix

Only the Windows desktop source is updated. The native mobile protocol, pairing token format, device store, permissions, existing module APIs and port defaults (Live Server 8790, browser Remote Hub 8785) are preserved.

#### Use
1. Open Live Server on the Windows PC and choose its Tailscale adapter, not This PC only.
2. Leave MagicDNS hostname blank to discover the local name with `tailscale status --json`, or enter the full `device.tailnet.ts.net` name. Leave IP-only unchecked. Start the private HTTP listener.
3. Copy the preferred URL. The separate IP URL remains available for older/native clients that reject names. Create a one-time pairing code under Paired devices for native clients. Existing saved IP credentials still work on the original endpoint.
4. Remote Hub browser invitations remain a separate optional feature and use port 8785. They retain their existing hostname discovery and scoped URL reservation assistant.

MagicDNS is resolved asynchronously and must match the selected local Tailscale address. Exact host prefixes, selected local addresses, and private peer scopes are enforced. IPv6 is allowed only when resolved and assigned to that same Tailscale adapter. If discovery or hostname URL registration fails, Live Server explicitly reports the IP-only fallback. HTTPS remains on the original trusted IP certificate endpoint. No firewall or URL ACL changes are made automatically. For Windows access denied, an administrator can reserve the exact reported URL for the current Windows account using `netsh http add urlacl url="http://device.tailnet.ts.net:8790/" user="COMPUTER\User"`; substitute the real hostname and account. Do not use wildcard reservations or expose these listeners publicly.

Manual hostname and IP-only mode are session UI choices, not stored preferences; automatic startup rediscovers the name unless HTTPS is enabled. Existing mobile releases that reject hostname syntax cannot be made to accept it by a desktop change alone.

#### Validation
Seven static Python scripts and a Node browser timeout behavior test passed; JavaScript syntax and XAML XML were checked. The browser timeout no longer requires AbortSignal.timeout and remains active during response parsing. .NET SDK is unavailable in the packaging environment, so compilation and Windows/phone integration have not been performed. Use the existing desktop build process and rebuild/package Remote Hub 1.2.2 as well. Verify both host/IP URLs, pairing and permissions, exact host rejection, DNS mismatch fallback, adapter disconnect, URL ACL failure, restart, and browser approval on the actual tailnet before publishing.

## Mobile Link

### 6.1.59 — Mobile Link integration

Open **Integrations → Mobile Link** on the left rail (phone icon when collapsed), or search Mobile Link in Ctrl+K. This built-in page uses the existing Live Server and device store; no ZMod is required. Start the connection on the Tailscale adapter, then select Create native pairing QR. The default QR is `zmtremote://pair?payload=<percent-encoded protocol-1 JSON>`; the mobile 2.8.6+ in-app scanner accepts both this and legacy JSON. The iOS custom URL scheme opens the pairing confirmation if supported by the camera/OS. No credentials are redeemed automatically. For mobile 2.8.2–2.8.5 use Legacy in-app QR or copy URL and pairing code. The optional browser button opens the existing Remote Hub module if installed; it is not required. Existing paired devices, permission switches, listener and runtime restore settings are preserved. Custom schemes are not exclusive; keep QR private and use the in-app scanner if uncertain. Windows compilation, iOS build and device tests required.

## Native pairing

### ZMT 6.1.57 — Native iOS pairing

Requires the iOS app version 2.8.2+7 from branch `zmt-native-pairing-6156`, commit `e976cfdd2eca798e6c6997d8908f6ff9946207cb`. This is not the old Python API or the Remote Hub browser portal. No changes to the remote-hub module package or existing API protocol.

1. Build the desktop client from the updated source with the normal client build script. Both devices must be connected to the same permitted Tailscale network. Do not expose the port publicly.
2. Open Live Server (desktop navigation), select the Tailscale IPv4 adapter, leave Use IP only unchecked, and start on port 8790. The MagicDNS field can be blank for discovery or contain your full device.tailnet.ts.net hostname. Manual hostname/IP preference is retained across restarts.
3. Under Paired devices, enter a name, click Create pairing QR. On iOS open Live Server, choose Scan pairing QR, grant camera access, scan, and tap Pair this phone. The URL and code can also be copied separately for manual pairing. If already paired to an old endpoint, use Forget pairing on phone first and revoke the old device on desktop if appropriate.
4. The QR contains JSON {"protocol":1,"url":"http://device.tailnet.ts.net:8790","code":"<64 hex characters>"}. The code is secret; do not share QR screenshots. It expires after five minutes, a successful redemption, cancellation, replacement, or server stop. The display clears on the next two-second UI refresh after expiry/redemption. The permanent token is returned by POST /api/v1/pair and stored on the phone in secure storage; desktop retains its hash and permissions.
5. MagicDNS is resolved by the phone to exactly one Tailscale IPv4 address before pairing. The visible hostname and pinned numeric transport address are both stored. Native pairing works even if the direct hostname HTTP.sys reservation failed, provided MagicDNS and the IP listener work. Browser hostname access still requires the exact reservation. If DNS discovery itself fails, use the IP URL or correct the name. Stored tokens are never automatically retargeted to changed DNS addresses; revoke and pair again if the Tailscale IPv4 changes. HTTPS retains trusted IP-SAN certificate requirements.
6. Enable the relevant per-device permissions and desktop session switches, and open the applicable module. These permissions are unchanged.

#### Validation and smoke test

Static desktop regression checks and browser JS timeout test passed; older gaming/server test scripts still assert obsolete module versions (unchanged). No .NET SDK or Flutter/Xcode is present in this environment. New C# invitation tests and Dart QR/DNS/persistence tests require execution on their respective toolchains. The mobile branch's CI includes its new Dart test and both build jobs. Verify on an actual iPhone: camera permission, scan, successful pairing, second-use denial, expiry, cancelled code, invalid/browser QR rejection, desktop restart and reconnection, revoke, manual IP/hostname fallback, and music streaming/control with both permission switches enabled. Windows HTTP.sys URL reservations and firewall remain machine-specific. No end-to-end connection is claimed.

## Remote Hub setup

### Remote Hub 1.2.1 — connection setup and dark device view

ZMT source 6.1.55, based on 6.1.54. Only Remote Hub and host version metadata changed, plus tests/docs. Media Center remains 3.6.2.

#### Start and pair

1. Select the local Tailscale adapter, leave MagicDNS blank for discovery (or enter the full verified hostname), and keep IP mode off. Port defaults to 8785.
2. Start hub and confirm private HTTP use. If Windows reports error 5, choose **Fix access denied**. Read the exact URL in the confirmation and approve UAC. Only the netsh tool is elevated. The reservation grants listening rights to the original process's Windows SID; it does not grant delegation, change firewall rules, delete existing reservations, or reserve wildcard URLs. The reservation persists until removed. Start hub again after success.
3. A first one-use, five-minute invitation is created automatically only after the listener starts. Its QR and copy controls are at the top of the right panel. Keep the link private. Both devices must be on your trusted tailnet. Open the invitation on the intended device; approve its pending request locally. Generate another invite for each additional device. Loopback mode is restricted to this PC.
4. The Devices and Diagnostics views use explicit dark content panels instead of WPF TabControl chrome. Closing the window stops the temporary server and revokes sessions. Persistent mobile Live Server is unchanged.

#### Manual fallback

Use **Copy fix command**, then paste the command into an elevated Windows terminal. This contains the exact URL and the SID of the account that originally ran the app (important if UAC uses a different admin account). If the command reports an existing reservation, inspect it using `netsh http show urlacl url="http://YOUR-EXACT-HOSTNAME:8785/"`. Do not delete unrelated reservations. If you need to remove your own verified reservation, `netsh http delete urlacl url="http://YOUR-EXACT-HOSTNAME:8785/"` from an administrator terminal removes that exact reservation; do not do this while another service depends on it. No automatic firewall changes. If startup succeeds but the other device cannot connect, check MagicDNS, tailnet ACLs and scoped Windows firewall configuration.

Reference: https://learn.microsoft.com/en-us/windows/win32/http/add-urlacl

#### Windows acceptance tests (not yet run here)

- Build `remote-hub` with Build_ZMods.ps1, verify manifest 1.2.1 and open in client. Check dark Devices/Diagnostics content at default size, minimum size and high DPI. Check QR scanning on a phone.
- Test loopback and verified MagicDNS; simulate missing reservation on a fresh unused port; cancel the confirmation and UAC separately; verify no listener starts; retry approved reservation as a standard user. Verify existing reservations are not overwritten, inspect the exact reservation using netsh and ensure no wildcard entry or firewall change was created.
- Confirm invitation is generated only after successful startup, expires, is consumed once, and still requires desktop approval. Test second invite, stop/close, revoke, permissions and diagnostics redaction. Confirm LAN peers outside permitted private endpoints are rejected. Verify port conflicts and DNS errors remain distinguishable.
- Existing static tests and new setup wiring check pass in Linux; no .NET SDK, WPF rendering, HTTP.sys, UAC or actual Tailscale network test available here.
