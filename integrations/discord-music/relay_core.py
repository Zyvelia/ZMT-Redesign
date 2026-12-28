"""One pending command, at-most-once delivery over an authenticated private poll."""
import asyncio
import secrets
import time

class Relay:
    def __init__(self):
        self.snapshot = {}
        self.seen = 0.0
        self.pending = None
        self.votes = set()
        self.vote_epoch = None

    @property
    def online(self):
        return self.seen > 0 and time.monotonic() - self.seen < 8 and self.snapshot.get("ready") is True

    def poll(self, message):
        snapshot = message.get("snapshot")
        if not isinstance(snapshot, dict):
            raise ValueError("snapshot required")
        self.snapshot = {k: snapshot.get(k) for k in (
            "ready", "title", "artist", "playing", "epoch", "position", "duration",
            "shuffle", "repeat", "queueCount")}
        self.seen = time.monotonic()
        if self.vote_epoch != self.snapshot.get("epoch"):
            self.vote_epoch = self.snapshot.get("epoch")
            self.votes.clear()
        p = self.pending
        reply = message.get("reply")
        if p and p["delivered"] and isinstance(reply, dict) and reply.get("id") == p["command"]["id"]:
            if not p["future"].done():
                p["future"].set_result(reply)
        if p and not p["delivered"] and not p["future"].done() and self.online:
            if p["command"]["expires"] >= int(time.time()):
                p["delivered"] = True
                return {"command": p["command"]}
        return {"command": None}

    async def request(self, action, query=None, offset=0, track=None):
        if not self.online:
            return {"ok": False, "error": "Media Center is offline or disabled."}
        if self.pending:
            return {"ok": False, "error": "Player busy. Try again in a moment."}
        future = asyncio.get_running_loop().create_future()
        pending = {"future": future, "delivered": False, "command": {
            "id": secrets.token_hex(16), "action": action, "query": query,
            "offset": offset, "track": track, "expires": int(time.time()) + 12}}
        self.pending = pending
        try:
            return await asyncio.wait_for(future, timeout=12)
        except asyncio.TimeoutError:
            return {"ok": False, "error": "Desktop did not confirm. Refresh before retrying."}
        finally:
            if self.pending is pending:
                self.pending = None
