# Steam Deck setup · Dunan Ascension 10.0

**SteamOS + Proton · experimental.** Reforged Nightmare has been tested on Windows. These instructions follow [BepInEx’s Proton guide](https://docs.bepinex.dev/master/articles/advanced/steam_interop.html#protonwine). We have not verified startup, controls, performance or save transfers on a physical Steam Deck.

If your Deck runs Windows, follow the [Windows installation guide](WINDOWS-SETUP.md).

[Get the files](#1-get-the-mod-files) · [Proton launch option](#3-install-bepinex-and-set-the-launch-option) · [Controls](#controller-shortcuts) · [Move a save](#moving-a-campaign) · [Troubleshooting](#if-something-goes-wrong)

## 1. Get the mod files

**No Windows PC needed.** On your Deck, press **Steam → Power → Switch to Desktop** and download both ZIPs.

1. [Reforged Nightmare 10.0 for Steam Deck](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/download/v10.0.0/Reforged-Nightmare-10.0-Steam-Deck.zip) · the mod, recommended settings and `START-HERE.txt`.
2. [BepInEx 697 for Proton](https://builds.bepinex.dev/projects/bepinex_be/697/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.697+5362580.zip) · the required loader. The Windows x64 filename is correct because Proton runs the Windows game.

Skip GitHub’s source code downloads and the Windows installer. Keep the two ZIPs separate until you’ve installed the loader. If you already play on another device, read [Moving a campaign](#moving-a-campaign) before replacing any files.

## 2. Find the game on the Deck

1. Install **Suikoden I&II HD Remaster** through Steam. Start the unmodified game once, wait for the launcher and quit normally. Keep the Proton version that already runs the game.
2. Use **Steam + X** for the on-screen keyboard. [Valve’s Desktop Mode guide](https://help.steampowered.com/en/faqs/view/671A-4453-E8D2-323C) explains the controls.
3. In desktop Steam, right-click the game in your Library and choose **Manage → Browse local files**. This works for internal storage and microSD libraries. Look for `Suikoden I and II HD Remaster.exe` and `GameAssembly.dll`. This folder is called **GAME** below.

## 3. Install BepInEx and set the launch option

1. Open the **BepInEx** ZIP first. If you already have this exact loader, skip extraction.
2. Extract its contents directly into **GAME**. Check that `BepInEx`, `dotnet`, `doorstop_config.ini` and `winhttp.dll` sit beside the game EXE.
3. In Steam, open the game’s **Properties → General → Launch Options**. Keep a copy of any existing options. For a clean setup, paste this single line exactly, including the quotes and percent signs.

```text
WINEDLLOVERRIDES="winhttp.dll=n,b" %command%
```

4. Start the game from its normal Steam entry while online. Allow extra time for the [first IL2CPP startup](https://docs.bepinex.dev/master/articles/user_guide/installation/unity_il2cpp.html). Quit after the launcher appears. Check for a fresh `GAME/BepInEx/LogOutput.log` and a populated `GAME/BepInEx/interop/` folder. If neither appears, fix the loader before adding the mod.

## 4. Add Reforged and check startup

Open **Reforged-Nightmare-10.0-Steam-Deck.zip**. Copy its **BepInEx** folder into **GAME** and choose **Merge**. Keep the loader files in place. Avoid creating a second `BepInEx` folder inside the first one. If upgrading, preserve personal settings and remove older copies of the plugin from the plugins folder first.

```text
GAME/
├── Suikoden I and II HD Remaster.exe
├── winhttp.dll
├── doorstop_config.ini
├── dotnet/
└── BepInEx/
    ├── core/
    ├── config/
    │   ├── nightmare.suikoden2.reforged.cfg
    │   └── ReforgedNightmare/
    └── plugins/
        └── ReforgedNightmare/
            └── ReforgedNightmare.dll
```

<details>
<summary>File verification</summary>

The [10.0 release](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/tag/v10.0.0) uses the same plugin as the Windows installer. The archive passed extraction and loader merge checks. Startup on SteamOS remains unverified.

- Mod ZIP SHA256 `317055E6EF2A7310D233113DC6913809B8AC031AE7F064D92EA5671FC42B45B9`
- Loader ZIP SHA256 `616EC7EB06CF11B2A0000E8FCEF04D1B12BB58E84A2E0BDAC9523234FC193CEB`

</details>

Start through Steam and check the new `BepInEx/LogOutput.log`. Look for **`Reforged Nightmare 10.0.0-dunan-ascension.1 loaded`** and **`Chainloader startup complete`**. If using the dungeon, check for **S2Tower 0.9.0** too.

Once startup checks out, return to Gaming Mode. For a fresh campaign choose **Suikoden II → New Game → Normal**.

## Optional Sajah dungeon

For the walkable dungeon, download [S2Tower 0.9.0 by dimirkoden](https://www.nexusmods.com/suikoden1and2hdremaster/mods/34) separately. Close the game and merge the archive’s `BepInEx` folder into **GAME**. Keep the complete `BepInEx/plugins/S2Tower/` folder, including its DLL, README and `pack/`. The mod ZIP already includes the recommended settings. [Dungeon guide](S2TOWER-INTEGRATION.md)

## Controller shortcuts

The Guild uses the game’s directional controls, Confirm and Cancel. For optional keyboard shortcuts, open the game’s controller layout in Steam Input and assign spare buttons to keyboard keys. One suggested layout is below.

| Back button | Key | Action |
|---|---|---|
| L4 | F3 | Quick guide and field bounty |
| R4 | F4 | Battle scanner |
| L5 | F5 | Cycle Bestiary, Honors, commander dossier and treasures |
| R5 | F2 | Toggle the compact HUD |

F6 accepts an eligible local Hunt when prompted. You can also use the Guild. See the [player guide](DUNAN-PLAYER-GUIDE.md) for combat, army training and expeditions.

## Moving a campaign

**Fresh start?** Skip this section. Leave old progression files on the original device.

On the verified Windows installation, the original game saves are under `GAME/Save/`. Reforged stores commander XP, upgrades and discoveries separately under `GAME/BepInEx/NightmareRebalance/`. Do not assume Steam Cloud also transfers the mod ledger.

1. Save normally on the device with the latest progress. Close the game and let any Steam Cloud sync finish.
2. Keep copies of both devices’ existing saves and ledgers before replacing files. Use the same mod version, profile and dependencies on both devices.
3. Transfer the matching native save and `GAME/BepInEx/NightmareRebalance/army-ledger.json` together. Include `army-ledger.json.bak` if present. If Steam already synced the correct native save, transfer only the corresponding ledger files. The ledger contains multiple save branches. Replacing it can discard progress unique to the other device.
4. Load the same slot. Check the party and any earned commander XP or Guild records before saving again. If progress is missing, quit without saving and check the matching files. Avoid alternating between devices with different ledgers.

## If something goes wrong

| Symptom | First check |
|---|---|
| No fresh BepInEx log | Check the launch option, Windows IL2CPP archive and location of `winhttp.dll`. Start through Steam. |
| Loader starts but Reforged is missing | Check for a nested `BepInEx/BepInEx/` folder, duplicate plugins or a source ZIP copied in place of the DLL. |
| Unsupported binary or metadata | Compare with the [supported Windows build](../INSTALL.md#1-check-the-game). Leave compatibility checks intact. |
| Sajah dungeon is unavailable | Check that the entire S2Tower folder is present. Reach the cave above Sajah Village through the story. |
| Game stops launching | Restore the previous Steam launch options. With the game closed, move the added plugin folders outside `BepInEx/plugins/` and retest the launcher. Keep your saves and ledger intact. |

If you [report a problem](../SECURITY.md), include the SteamOS and Proton versions, game build, mod version and the first failing step. Share only relevant, redacted error lines. Keep personal paths, full logs and saves private.
