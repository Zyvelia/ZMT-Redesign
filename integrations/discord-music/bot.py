"""ZMT music controller for Gasai. No audio upload, streaming or Discord voice bot."""
import os
import ipaddress
import hmac
import logging
import re
import asyncio
from aiohttp import web
import discord
from discord import app_commands
from discord.ext import commands, tasks
from relay_core import Relay

logging.basicConfig(level=logging.INFO, format="%(asctime)s %(levelname)s %(message)s")
def required(name):
    value = os.environ.get(name, "").strip()
    if not value:
        raise SystemExit("Missing " + name)
    return value

def ids(name):
    return {int(x.strip()) for x in os.environ.get(name, "").split(",") if x.strip()}

TOKEN = required("DISCORD_BOT_TOKEN")
SECRET = required("ZMT_RELAY_SECRET")
if not re.fullmatch(r"[0-9a-fA-F]{64}", SECRET):
    raise SystemExit("ZMT_RELAY_SECRET must be 64 hexadecimal characters")
GUILD = int(required("ZMT_GUILD_ID"))
CHANNEL = int(required("ZMT_CHANNEL_ID"))
OWNER = int(required("ZMT_OWNER_ID"))
TRUSTED_USERS = ids("ZMT_TRUSTED_USERS")
TRUSTED_ROLES = ids("ZMT_TRUSTED_ROLES")
REQUEST_USERS = ids("ZMT_REQUEST_USERS")
REQUEST_ROLES = ids("ZMT_REQUEST_ROLES")
THRESHOLD = max(2, min(10, int(os.getenv("ZMT_SKIP_VOTES", "2"))))
BIND = ipaddress.ip_address(required("ZMT_RELAY_BIND"))
if BIND.version != 4 or not (BIND.is_loopback or BIND in ipaddress.ip_network("100.64.0.0/10")):
    raise SystemExit("Relay must bind to a numeric Tailscale IPv4 address or loopback")
PORT = int(os.getenv("ZMT_RELAY_PORT", "8798"))
relay = Relay()
guild = discord.Object(id=GUILD)
group = app_commands.Group(name="music", description="Control your shared ZMT music session")

def permission(interaction):
    if interaction.guild_id != GUILD or interaction.channel_id != CHANNEL:
        return 0
    user = interaction.user
    roles = {r.id for r in getattr(user, "roles", [])}
    if user.id == OWNER or user.id in TRUSTED_USERS or roles & TRUSTED_ROLES:
        return 2
    if user.id in REQUEST_USERS or roles & REQUEST_ROLES:
        return 1
    return 0

async def require(interaction, level):
    if permission(interaction) >= level:
        return True
    await interaction.response.send_message("You do not have permission here.", ephemeral=True)
    return False

def clean(value, limit=100):
    text = "".join(c for c in str(value or "") if c.isprintable())[:limit]
    return discord.utils.escape_markdown(discord.utils.escape_mentions(text)) or "Unknown"

def label(value, limit=100):
    return "".join(c for c in str(value or "") if c.isprintable())[:limit] or "Unknown"

def clock(value):
    try:
        seconds = max(0, min(8640000, int(value or 0)))
    except (ValueError, TypeError, OverflowError):
        seconds = 0
    return f"{seconds//60}:{seconds%60:02}"

def panel_embed():
    s = relay.snapshot
    e = discord.Embed(title="ZMT · Media Center", color=0x9966DF)
    if not relay.online:
        e.description = "Desktop offline or Discord control disabled."
        return e
    title = s.get("title")
    e.description = f"**{clean(title)}**\n{clean(s.get('artist'))}" if title else "No shared music currently playing."
    e.add_field(name="Playback", value=("Playing" if s.get("playing") else "Paused / idle") + f" · {clock(s.get('position'))} / {clock(s.get('duration'))}", inline=False)
    e.add_field(name="Queue", value=str(s.get("queueCount") or 0))
    e.add_field(name="Shuffle", value="On" if s.get("shuffle") else "Off")
    repeat = s.get("repeat")
    e.add_field(name="Repeat", value={0:"Off", 1:"All", 2:"One"}.get(repeat, "Off") if isinstance(repeat,int) else "Off")
    return e

async def result_message(interaction, result):
    await interaction.followup.send("Done." if result.get("ok") else clean(result.get("error"), 150), ephemeral=True)

class Panel(discord.ui.View):
    def __init__(self):
        super().__init__(timeout=None)
        for name, action in [("Previous","previous"),("Pause","pause"),("Resume","play"),("Next","next"),("Shuffle","shuffle"),("Repeat","repeat"),("Vote skip","vote"),("Refresh","refresh")]:
            level = 1 if action in ("vote","refresh") else 2
            button = discord.ui.Button(label=name, style=discord.ButtonStyle.secondary, custom_id="zmt:music:"+action, row=0 if action in ("previous","pause","play","next") else 1)
            async def pressed(i, action=action, level=level):
                if not await require(i, level):
                    return
                if action == "refresh":
                    await i.response.edit_message(embed=panel_embed(), view=self)
                    return
                await i.response.defer(ephemeral=True)
                if action == "vote":
                    if not relay.online or not relay.snapshot.get("playing"):
                        await i.followup.send("No shared music playing.", ephemeral=True)
                        return
                    relay.votes.add(i.user.id)
                    if len(relay.votes) < THRESHOLD:
                        await i.followup.send(f"Skip votes: {len(relay.votes)}/{THRESHOLD}", ephemeral=True)
                        return
                    result = await relay.request("next")
                    if result.get("ok"):
                        relay.votes.clear()
                else:
                    result = await relay.request(action)
                await result_message(i, result)
                try:
                    await i.message.edit(embed=panel_embed(), view=self)
                except discord.HTTPException:
                    pass
            button.callback = pressed
            self.add_item(button)

def page_embed(result, heading):
    e = discord.Embed(title=heading, color=0x9966DF)
    songs = result.get("songs") or []
    if songs:
        e.description = "\n".join(f"**{n+1}. {clean(s.get('title'), 70)}** — {clean(s.get('artist'), 60)}" for n,s in enumerate(songs))
    else:
        e.description = "No available items on this page."
    offset = result.get("offset", 0)
    total = result.get("total", 0)
    e.set_footer(text=f"Page {offset//10+1} · {total:,} indexed items")
    return e

class Results(discord.ui.View):
    def __init__(self, user_id, action, query, track, result):
        super().__init__(timeout=300)
        self.user_id, self.action, self.query, self.track, self.result = user_id, action, query, track, result
        self.selected = None
        songs = result.get("songs") or []
        if songs:
            select = discord.ui.Select(placeholder="Choose an item", options=[
                discord.SelectOption(label=label(s.get("title")), description=label(s.get("artist")), value=s["id"]) for s in songs[:10]])
            async def selected(i):
                if action == "playlists":
                    await i.response.defer(ephemeral=True)
                    await show_page(i, "playlist", track=select.values[0], edit=True)
                else:
                    self.selected = select.values[0]
                    await i.response.send_message("Selected. Choose Queue or Play now.", ephemeral=True)
            select.callback = selected
            self.add_item(select)
        if action != "playlists":
            for name, command, level in [("Queue","enqueue",1),("Play now","play_track",2)]:
                btn=discord.ui.Button(label=name, style=discord.ButtonStyle.primary, row=1, disabled=not songs)
                async def submit(i, command=command, level=level):
                    if not await require(i, level):
                        return
                    if not self.selected:
                        await i.response.send_message("Select a song first.", ephemeral=True)
                        return
                    await i.response.defer(ephemeral=True)
                    await result_message(i, await relay.request(command, track=self.selected))
                btn.callback=submit
                self.add_item(btn)
        if action != "random":
            for name, step in [("Previous page",-10),("Next page",10)]:
                offset=result.get("offset",0)+step
                btn=discord.ui.Button(label=name, row=2, disabled=not 0<=offset<result.get("total",0))
                async def page(i, offset=offset):
                    await i.response.defer(ephemeral=True)
                    await show_page(i, action, query, track, offset, edit=True)
                btn.callback=page
                self.add_item(btn)
    async def interaction_check(self, i):
        if i.user.id != self.user_id or permission(i)<1:
            await i.response.send_message("This search belongs to another user or permission was revoked.", ephemeral=True)
            return False
        return True

async def show_page(i, action, query=None, track=None, offset=0, edit=False):
    result=await relay.request(action,query,offset,track)
    if not result.get("ok"):
        await result_message(i,result)
        return
    headings={"search":"Music search","queue_list":"Queue","random":"Random song","playlists":"Playlists","playlist":"Playlist tracks"}
    view=Results(i.user.id,action,query,track,result)
    embed=page_embed(result,headings[action])
    if edit:
        await i.edit_original_response(embed=embed,view=view)
    else:
        await i.followup.send(embed=embed,view=view,ephemeral=True)

class MusicBot(commands.Bot):
    def __init__(self):
        super().__init__(command_prefix=commands.when_mentioned,intents=discord.Intents(guilds=True),allowed_mentions=discord.AllowedMentions.none())
        self.panel_message=None
        self.runner=None
    async def setup_hook(self):
        self.add_view(Panel())
        self.tree.add_command(group,guild=guild)
        await self.tree.sync(guild=guild)
        app=web.Application(client_max_size=32768)
        app.router.add_post("/poll", poll)
        self.runner=web.AppRunner(app,access_log=None)
        await self.runner.setup()
        await web.TCPSite(self.runner,str(BIND),PORT).start()
        self.refresh_panel.start()
    @tasks.loop(seconds=5)
    async def refresh_panel(self):
        if self.panel_message:
            try:
                await self.panel_message.edit(embed=panel_embed())
            except discord.HTTPException:
                self.panel_message=None
    async def close(self):
        self.refresh_panel.cancel()
        if self.runner:
            await self.runner.cleanup()
        await super().close()

async def poll(request):
    if not hmac.compare_digest(request.headers.get("Authorization","").encode(), ("Bearer "+SECRET).encode()):
        raise web.HTTPUnauthorized()
    try:
        message=await request.json()
        if not isinstance(message,dict):
            raise ValueError()
        return web.json_response(relay.poll(message))
    except (ValueError,TypeError):
        raise web.HTTPBadRequest()

bot=MusicBot()

@group.command(name="panel",description="Publish a live music control panel")
async def panel(i:discord.Interaction):
    if not await require(i,2):
        return
    await i.response.send_message(embed=panel_embed(),view=Panel())
    bot.panel_message=await i.original_response()

@group.command(name="search",description="Find songs by title, artist or album")
async def search(i:discord.Interaction, query: app_commands.Range[str,1,120]):
    if not await require(i,1):
        return
    await i.response.defer(ephemeral=True)
    await show_page(i,"search",query)

@group.command(name="queue",description="Browse the current playback queue")
async def queue(i:discord.Interaction):
    if not await require(i,1):
        return
    await i.response.defer(ephemeral=True)
    await show_page(i,"queue_list")

@group.command(name="random",description="Find a random song in the indexed library")
async def random_song(i:discord.Interaction):
    if not await require(i,1):
        return
    await i.response.defer(ephemeral=True)
    await show_page(i,"random")

@group.command(name="playlists",description="Browse shared playlists")
async def playlists(i:discord.Interaction):
    if not await require(i,1):
        return
    await i.response.defer(ephemeral=True)
    await show_page(i,"playlists")

if __name__=="__main__":
    bot.run(TOKEN,log_handler=None)
