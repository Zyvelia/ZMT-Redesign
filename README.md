# Z Multi Tool — ZyVelia v6.1.87

[Download the source](https://github.com/Zyvelia/ZMT-Redesign/archive/refs/heads/main.zip)

On Windows x64, install the .NET 8 SDK and WebView2 Runtime. Unzip the source into a fresh folder and double-click `ZMT.bat`.

- **10** builds the Release client and opens `branded\ZMultiTool.exe`. You can also run `ZMT.bat 10` directly.
- **2** followed by **Enter** builds all 11 modules in `Packages`. In ZMT, open **Manage modules** and choose **+ Import .zmod** for each module you want. For existing installations use **Import local package / repair**.

Gaming Center includes emulation and dedicated servers. System Center includes process management. Conversion Studio includes image editing. Media Center includes downloads.

## Launcher

| Option | Action |
| --- | --- |
| 1 (or Enter) | Build and open ZMT |
| 2 | Build native `.zmod` packages |
| 3 | Publish self-contained client EXE |
| 4 | Build public installer (Inno Setup 6 required) |
| 5 | Open Publisher Studio |
| 6 | Publish Publisher Studio EXE |
| 7 | Verify Windows builds and core tests |
| 8 | Launch in safe mode |
| 9 | Open crash logs |
| 10 | Publish the Release client and open it |

## Documentation

- [Setup and recovery](docs/SUPPORT.md) and [AppData migration](APPDATA_MIGRATION.md)
- [Mobile Link and live services](docs/MOBILE.md), [Discord checks](docs/DISCORD_STABLE_610.md) and [browser integration](docs/MEDIA_DOWNLOADER_180.md)
- [Publishing guide](PublisherStudio/PublishingGuide.md) and [Windows smoke tests](tests/WINDOWS_SMOKE_TEST.md)
- [Release history](docs/HISTORY.md)
