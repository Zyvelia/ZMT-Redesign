import asyncio
import unittest
from relay_core import Relay

class RelayTest(unittest.IsolatedAsyncioTestCase):
    async def test_single_delivery_and_matching_reply(self):
        r=Relay()
        r.poll({"snapshot":{"ready":True,"epoch":"a"}})
        task=asyncio.create_task(r.request("search",query="abc"))
        await asyncio.sleep(0)
        busy=await r.request("next")
        self.assertFalse(busy["ok"])
        cmd=r.poll({"snapshot":{"ready":True,"epoch":"a"}})["command"]
        self.assertEqual(cmd["query"],"abc")
        self.assertIsNone(r.poll({"snapshot":{"ready":True,"epoch":"a"}})["command"])
        r.poll({"snapshot":{"ready":True,"epoch":"a"},"reply":{"id":"wrong","ok":True}})
        self.assertFalse(task.done())
        r.poll({"snapshot":{"ready":True,"epoch":"a"},"reply":{"id":cmd["id"],"ok":True}})
        self.assertTrue((await task)["ok"])
        self.assertIsNone(r.pending)

    async def test_offline_and_vote_reset(self):
        r=Relay()
        self.assertFalse((await r.request("next"))["ok"])
        r.poll({"snapshot":{"ready":True,"epoch":"a"}})
        r.votes.add(1)
        r.poll({"snapshot":{"ready":True,"epoch":"b"}})
        self.assertFalse(r.votes)
        r.poll({"snapshot":{"ready":False,"epoch":"b"}})
        self.assertFalse((await r.request("next"))["ok"])

if __name__=="__main__":
    unittest.main()
