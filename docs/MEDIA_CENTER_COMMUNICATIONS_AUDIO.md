# Media Center 3.9.2 — communications audio protection

Media Center now requests Windows Core Audio's per-session opt-out from system communications ducking. It does not rewrite Windows communications settings, change the endpoint/master mixer volume, or manipulate Discord's settings or audio sessions. The protection is best-effort; it does not block playback if Windows denies access or the output device is unavailable.

- WASAPI: request protection after each output initialization, before starting playback (also covers seeks and crossfades).
- Windows compatibility, LibVLC, and Z Audio: prepare default or selected playback endpoints before opening/starting playback.
- While playing, a throttled background scan discovers newly created or moved single-process sessions owned by ZMT. Custom sessions may require stopping and restarting the stream for the opt-out to take effect.
- Discord's own attenuation is separate: in Discord desktop, open User Settings > Voice & Video and set Attenuation to 0%. Windows' Communications > Do nothing is an optional system-wide troubleshooting step, not an application change.

## Windows verification
1. Build the Media Center module and install it. Play a familiar track at a comfortable level. Join a Discord voice call and compare playback before, during and after conversation.
2. Test the WASAPI, Windows, LibVLC and Z Audio routes separately if available. Start a new track while already in a call; then test an active track when joining a call.
3. Seek, change tracks, use crossfade, and switch playback devices. Verify playback recovers and the volume slider/mixer value remains untouched.
4. Repeat with Discord's attenuation at 0%. If the issue persists, test Windows Communications > Do nothing and inspect any Bluetooth hands-free mode separately.
5. Confirm no change to Discord's own volume or other applications' mixer settings.

Microsoft API: https://learn.microsoft.com/en-us/windows/win32/api/audiopolicy/nf-audiopolicy-iaudiosessioncontrol2-setduckingpreference
Discord support: https://support.discord.com/hc/en-us/articles/206342888-How-do-I-stop-Discord-from-lowering-my-volume-when-someone-else-is-talking
