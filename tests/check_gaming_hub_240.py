import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
module = root / "Modules" / "GamingHub"
manifest = json.loads((module / "manifest.json").read_text(encoding="utf-8"))
assert manifest["id"] == "gaming-hub"
version = manifest["version"]
assert tuple(map(int, version.split("."))) >= (2, 5, 0)
assert (module / "ZGamingHub.csproj").read_text(encoding="utf-8").find(f"<Version>{version}</Version>") >= 0
core = (module / "LibraryCore.cs").read_text(encoding="utf-8")
suite = (module / "GamingSuiteWindow.cs").read_text(encoding="utf-8")
window = (module / "GamingWindow.cs").read_text(encoding="utf-8")
for field in ("CompletionStatus", "CompletionPercent", "ConfigProfiles", "PerformanceHistory", "Benchmarks", "Graphics"):
    assert field in core, field
for feature in ("Smart Gaming Library", "Game Profile", "Wishlist & Watchlist", "Completion Tracker", "Game Config Manager", "Dependency Checker", "Performance History", "Benchmark Center", "Graphics Settings Advisor"):
    assert feature in suite, feature
for tab in ("Smart Library", "Game Profile", "Wishlist", "Completion", "Config Manager", "Dependencies", "Performance", "Benchmarks", "Graphics Advisor"):
    assert f'BuildTab("{tab}"' in suite, tab
assert "Backlog" in window and "Completed" in window and "In progress" in window
assert "20-second process benchmark" in (root / "docs/HISTORY.md").read_text(encoding='utf-8').split('\n## Gaming Hub 2.4.0 Gaming Intelligence Suite\n',1)[1].split("\n## ",1)[0]
assert "does not claim to measure in-game FPS" in suite
assert "Save config file (create backup first)" in suite
assert "config-backups" in suite
assert "Watchlist" in suite and "Open store page" in suite
assert "Completion progress" in (module / "LibraryPresentation.cs").read_text(encoding="utf-8")
print(f"Gaming Hub {version} static checks passed")
