# Install Dunan Ascension 10.0 on Windows Steam

**Playing on SteamOS?** Follow the [Steam Deck guide](docs/STEAM-DECK.md) for Proton setup, file transfer and troubleshooting. Deck compatibility is unverified.

**This is a source project.** No installer, beta or compiled plugin is published. If you already have a working 10.0 installation, go straight to the [player guide](docs/DUNAN-PLAYER-GUIDE.md). The [owner's installation record](docs/INSTALLATION-STATUS-V10.md) identifies the tested build.

**Already have the Windows setup preview?** Use the [three-step PC setup instructions](docs/WINDOWS-SETUP.md). The instructions below are for building from source and checking existing installations.

## 1. Check the game

Use a legitimate Steam installation of **Suikoden I&II HD Remaster**, app 1932640. The tested game is Windows x64 build **20278991** with English presentation. In Steam, open the game’s **Manage → Browse local files**. This guide calls that folder `GAME`.

Close the game before changing files. Preserve your saves, existing configuration and any `BepInEx/NightmareRebalance/army-ledger.json` and recovery copy. Keep the previous DLL outside the plugins folder.

The plugin checks the original files below. An unsupported build should stay disabled. Do not replace original game files to bypass the check.

| File under GAME | Tested SHA256 |
|---|---|
| `GameAssembly.dll` | `E093F175EAF3734D293CA0A236C652DD7FCC72EA5FA10D7B21103EDF12F11C3A` |
| `Suikoden I and II HD Remaster_Data/il2cpp_data/Metadata/global-metadata.dat` | `ABB6489CA1EF1728F9DE74F64A64D9C109F5DDD5BA9046226EA964B15B62F964` |

## 2. Prepare the loader and build

Use [BepInEx](https://builds.bepinex.dev/projects/bepinex_be) **6.0.0-be.697+5362580**, Unity.IL2CPP-win-x64. On a clean setup, extract the loader into GAME, start through Steam once, wait for the launcher and exit normally. That first launch generates local references.

Use PowerShell 7 and the .NET 9 SDK selected by [global.json](global.json). From the repository root, run the [build helper](build.ps1) with your game directory. Substitute your own installation path.

```powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Suikoden I and II HD Remaster'
```

The helper runs the managed tests. Use the resulting `src/NightmareRebalance/bin/Release/10.0.0-dunan-ascension.1/net6.0/ReforgedNightmare.dll`. The [project file](src/NightmareRebalance/NightmareRebalance.csproj) lists the required references. Keep generated interop and game files local.

## 3. Add the campaign profile

In PowerShell 7 from the repository root, choose a new output directory.

```powershell
./tools/prepare-dunan-ascension.ps1 -OutputDirectory ./staging-dunan
```

With the game closed, place the files as follows.

| From | Destination under GAME |
|---|---|
| Built `ReforgedNightmare.dll` | `BepInEx/plugins/ReforgedNightmare/ReforgedNightmare.dll` |
| `staging-dunan/BepInEx/config/` contents | `BepInEx/config/` keeping the folder structure |
| Complete separate S2Tower folder, if used | `BepInEx/plugins/S2Tower/` |

On an upgrade, compare the generated settings with your existing configuration before merging. Keep personal settings and preserve the matching version's JSON files. Check subfolders for old copies of the plugin. Only one Reforged DLL should load.

The real walkable Sajah dungeon requires **[S2Tower 0.9.0 by dimirkoden](docs/S2TOWER-INTEGRATION.md)**. The generated profile contains its settings only. Install the entire dependency separately, including the pack. Other Reforged systems work without it.

## 4. Check startup

Start through Steam and inspect `GAME/BepInEx/LogOutput.log`. Look for one `Reforged Nightmare 10.0.0-dunan-ascension.1 loaded` line and completed chainloader startup. If using the dungeon, check for S2Tower 0.9.0 too. For a fresh playthrough choose **Suikoden II → New Game → Normal**.

## Troubleshooting and rollback

- Missing plugin or incompatible build warning? Check the game build, IL2CPP loader, plugin depth and duplicate DLLs. Avoid overlapping balance or war patches.
- Missing progression? Keep the matching game save and mod ledger together. Avoid saving over a branch until you have checked which slot loaded.
- To revert, close the game, move the new plugin out of the plugins tree and restore the earlier DLL and matching settings. Preserve your newer ledger before trying an older version. Earlier builds may ignore newer fields.
- [Known issues](KNOWN_ISSUES.md) · [Safe reporting](SECURITY.md)
