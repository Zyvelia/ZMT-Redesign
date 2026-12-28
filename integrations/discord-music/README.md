# ZMT Discord Music Controller (Media Center 3.10.0)

This relay is a separate Discord bot for Gasai. It does not alter Yuno or any other bot. It controls **music on your Windows PC**, not audio in Discord voice channels. The Media Center initiates an authenticated HTTP connection to Gasai's numeric Tailscale IPv4 address. Tailscale encrypts the network transport; do not expose the relay port to the public internet. No inbound Windows firewall rule, Discord self-bot, mobile pairing token, audio file upload, or library copy is needed.

## Gasai installation

Copy this directory from the ZMT repository to Gasai:
```sh
mkdir -p ~/.local/share/zmt-discord-music ~/.config/zmt-discord-music ~/.config/systemd/user
cp -r ./integrations/discord-music/. ~/.local/share/zmt-discord-music/
cd ~/.local/share/zmt-discord-music
python3 -m venv .venv
.venv/bin/pip install -r requirements.txt
cp config.example.env ~/.config/zmt-discord-music/config.env
chmod 600 ~/.config/zmt-discord-music/config.env
python3 -c 'import secrets; print(secrets.token_hex(32))'
tailscale ip -4
nano ~/.config/zmt-discord-music/config.env
```
If the venv command is unavailable, install Debian's python3-venv package. The generated 64-character secret goes in ZMT_RELAY_SECRET and is entered on the desktop; do not share it. Use the numeric Tailscale IPv4 for ZMT_RELAY_BIND, and keep port 8798 private to your tailnet. Use Tailscale ACLs to permit only the Windows PC to reach it. Do not use a public DNS name or router port forwarding.

Create a new bot application in the Discord Developer Portal. Add it to your server with the bot and applications.commands scopes and View Channel, Send Messages and Embed Links permissions for the chosen channel. No Message Content intent or administrator permission is needed. Fill in its token, Discord guild, channel and your own Discord user ID. Enable Discord Developer Mode to copy numeric IDs. Optionally enter comma-separated trusted/request user IDs or role IDs. An empty allowlist grants nobody except the specified owner. Trusted users can control playback; request users can search, queue and vote to skip. Every interaction is checked again for the configured guild/channel and role. Use a restricted Discord channel if you do not want other channel viewers to see the public now-playing panel. All indexed music and playlist names are shared with authorized users for the enabled session.

```sh
cp zmt-discord-music.service ~/.config/systemd/user/
systemctl --user daemon-reload
systemctl --user enable --now zmt-discord-music.service
journalctl --user -u zmt-discord-music.service -n 30 --no-pager
```
For boot without login, enable linger for your Gasai user (if you want the service always on): `sudo loginctl enable-linger "$USER"`. This does not change existing bot services.

## Windows setup

Build/install Media Center 3.10.0. Open Media Center settings > Playback & audio > Discord music control. Enter `http://<Gasai-Tailscale-IP>:8798/` and the shared secret, confirm permission and enable the session. The connection is explicit and session-only; reopening Media Center requires enabling it again. Disable the session any time. Closing the desktop module also stops it. The relay receives current local audio title/artist, playback state, and up to ten matches per page. Search covers indexed title, artist and album; playlists and queue are paginated. Expired song IDs require a new search. Missing files can appear in the indexed total until the desktop library is reconciled.

## Commands

- /music panel — live panel (trusted/owner); previous, pause, resume, next, shuffle, repeat, skip vote and refresh.
- /music search — paged song selection; Queue for requests, Play now for trusted users.
- /music queue — browse queue, /music playlists — browse playlists, /music random — random indexed song.
- Votes are distinct users on the current track; threshold configurable (default 2). Trusted/owner can skip directly.
- Create a fresh panel after a bot restart for automatic updates. Existing buttons still require permission.

## Security and verification

The relay accepts only a shared secret from a private numeric listener and only discord.py validated interactions in the configured guild/channel. Keep the bot token and relay secret separate and private. Rotate the relay secret by editing the Gasai config and restarting, then reconnect the desktop. No arbitrary path or file operation is accepted. Song IDs are random, bounded, short-lived and revalidated against the desktop library. No audio streams or raw paths are returned. Requests expire after 12 seconds; ambiguous timeouts are not retried. Only one command is in flight. An authorized friend may interrupt music, so grant trusted status carefully.

Run `.venv/bin/python -m unittest -v test_relay.py`. Then test on Windows with a large library, multiple pages, searches by title/artist/album, queue, permissions, vote skip, disabled session, stale IDs, and reconnect. Try wrong credentials, unauthorized users and mixed media queues. This source's Windows compile and live Discord/Tailscale verification require your devices.
