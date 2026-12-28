"""Static regression checks; Windows audio/Discord runtime validation remains manual."""
from pathlib import Path
import json
import xml.etree.ElementTree as ET

m = Path(__file__).resolve().parents[1] / "Modules" / "MediaCenter"
helper = (m / "CommunicationsAudio.cs").read_text()
assert "session.GetProcessId(out var pid) != 0" in helper
assert "pid != (uint)Environment.ProcessId" in helper
assert "session.IsSystemSoundsSession() != 1" in helper
assert "session.SetDuckingPreference(true)" in helper
assert "GetAudioSessionControl(IntPtr.Zero, 0" in helper
assert "DataFlow.Render, DeviceState.Active" in helper
assert "Task.Run(CommunicationsAudio.ProtectExistingSessions)" in helper
for forbidden in ("SetMasterVolume", "SimpleAudioVolume", "Registry.", "Process.Start("):
    assert forbidden not in helper.replace("GetSimpleAudioVolume", "")
wasapi = (m / "AudioEngine.cs").read_text()
assert wasapi.index("instance.Init(") < wasapi.index("CommunicationsAudio.Prepare(") < wasapi.index("output=instance")
native = (m / "NativePlayback.cs").read_text()
assert native.index("CommunicationsAudio.Prepare(") < native.index("player.Play(nativeMedia)")
za = (m / "ZAudioPlayback.cs").read_text()
assert za.index("CommunicationsAudio.Prepare(") < za.index("await p.OpenAsync(path)") < za.index("await p.PlayAsync()")
window = (m / "PlayerWindow.xaml.cs").read_text()
assert "OpenWindowsPlayback(string path){CommunicationsAudio.Prepare();Engine=CreateEngine();" in window
assert "TickCommunicationsAudio();" in window
assert json.loads((m / "manifest.json").read_text())["version"] == ET.parse(m / "ZMediaCenter.csproj").find(".//Version").text
print("Communications audio static checks passed.")
