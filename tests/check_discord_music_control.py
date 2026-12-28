"""Static and SQLite query regression checks; no live Windows/Discord service."""
from pathlib import Path
import re, sqlite3, json, xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
m=root/"Modules/MediaCenter"
src=(m/"DiscordControl.cs").read_text()
assert "BrowseDiscordTracks" in src and "LIMIT ?2 OFFSET ?3" in src
assert "AllowAutoRedirect=false,UseProxy=false" in src
assert "session.Stop.Cancel()" not in src or "StopDiscordControl" in src
assert "previous.Stop.Cancel()" in src
assert "Guid.NewGuid().ToString" in src and "library.Tracks.Contains(entry.Path,Paths)" in src
assert "StopDiscordControl();" in (m/"PlayerWindow.xaml.cs").read_text()
assert json.loads((m/"manifest.json").read_text())["version"]==ET.parse(m/"ZMediaCenter.csproj").find(".//Version").text
where=re.search(r'const string where="([^"]+)";',src).group(1)
db=sqlite3.connect(":memory:")
db.execute("CREATE TABLE browse_tracks(path TEXT,title TEXT,artist TEXT,album TEXT,path_key TEXT)")
db.executemany("INSERT INTO browse_tracks VALUES (?,?,?,?,?)",((f"C:/PRIVATE/{i}.mp3",f"SONG {i:05}","ARTIST","ALBUM",str(i)) for i in range(35000)))
db.execute("INSERT INTO browse_tracks VALUES ('C:/PRIVATE/movie.mp4','SONG MOVIE','ARTIST','ALBUM','MOVIE')")
assert db.execute("SELECT count(*) FROM browse_tracks"+where,("ARTIST",)).fetchone()[0]==35000
assert db.execute("SELECT count(*) FROM browse_tracks"+where,("PRIVATE",)).fetchone()[0]==0
assert len(db.execute("SELECT path FROM browse_tracks"+where+" ORDER BY title,path_key LIMIT ?2 OFFSET ?3",("ARTIST",10,30000)).fetchall())==10
print("Discord music static and 35,000-track SQLite query checks passed.")
