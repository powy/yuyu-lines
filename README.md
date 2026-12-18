# yuyu-lines

A [Dalamud](https://github.com/goatcorp/Dalamud) plugin for Final Fantasy XIV that draws range circles on the ground around your character, so you can see at a glance what is in range.

## Features

- **Five range circles** around your character. Each one has its own on/off switch, radius (0.5 to 30 yalms), colour and line thickness.
- **Target marker**: a pixel under your current hostile target.
- **Enemy pixels**: a pixel under every other hostile enemy nearby. Use them to see which enemies are inside your range circles.
- **Profiles**: keep several setups, for example one for melee and one for ranged jobs.
- **Automatic switching by job**: bind jobs to a profile, and it loads when you change job. Jobs not bound to a profile use the default profile.

## Commands

| Command | What it does |
| --- | --- |
| `/yl` | Show or hide the circles. |
| `/yl profile <name>` | Switch to the profile called `<name>`. |
| `/yuyulines` | Open the settings window. |

You can also open the settings from the plugin installer (`/xlplugins`).

## Building

You need:

- the [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [XIVLauncher](https://goatcorp.github.io/) with Dalamud, run at least once. The build uses the Dalamud files it installs in `%APPDATA%\XIVLauncher\addon\Hooks\dev`.

```sh
git clone https://github.com/powy/yuyu-lines.git
cd yuyu-lines
dotnet build -c Release
```

The plugin is written to `bin/Release/YuyuLines.dll`.

## Installing a local build

1. In game, open `/xlsettings` → **Experimental**.
2. Under **Dev Plugin Locations**, add the full path to `bin/Release/YuyuLines.dll` and save.
3. Open `/xlplugins` → **Dev Tools** → **Installed Dev Plugins**, and enable **yuyu-lines**.

Settings are saved in `%APPDATA%\XIVLauncher\pluginConfigs\YuyuLines.json`.

## Project layout

```
Plugin.cs                  Entry point: commands, job-based profile switching
Services.cs                Dalamud services
Configuration/             Saved settings: Config, Profile, CircleConfig, PixelMarkerConfig
Drawing/OverlayWindow.cs   Draws circles and pixels in the game world with Pictomancy
Windows/ConfigWindow.cs    Settings window
```

## Acknowledgements

- **[Avarice](https://github.com/PunishXIV/Avarice)** by Puni.sh: the overlay window setup and Pictomancy drawing in `Drawing/OverlayWindow.cs` are adapted from Avarice (BSD 3-Clause).
- **[Pictomancy](https://github.com/sourpuh/ffxiv_pictomancy)** by sourpuh does the in-world drawing.
- **[Dalamud](https://github.com/goatcorp/Dalamud)** by goatcorp is the plugin framework.

See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for the full license texts.

## License

[GNU AGPL v3.0 or later](LICENSE). Pictomancy is AGPL-3.0, so a plugin built on it is AGPL too.

## Disclaimer

Third-party tools are against the FINAL FANTASY XIV Terms of Service. Use this plugin at your own risk. This project is not affiliated with or endorsed by Square Enix.

FINAL FANTASY is a registered trademark of Square Enix Holdings Co., Ltd.
