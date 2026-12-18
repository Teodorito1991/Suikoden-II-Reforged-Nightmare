# Install Reforged Nightmare on Windows

## [Download the 10.0 installer · 3.5 MB](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/download/v10.0.0/Reforged-Nightmare-10.0-Setup.exe)

You need **Suikoden I&II HD Remaster** on Steam for Windows PC. Setup checks your game version and downloads the required loader. The first run needs an internet connection unless you already have the loader. On SteamOS, use the [Steam Deck guide](STEAM-DECK.md).

### 1. Find your game

Close the game. Open **Reforged-Nightmare-10.0-Setup.exe**. If the folder looks right, go straight to step 2.

If the box is empty, right-click the game in Steam and choose **Manage → Browse local files**. In the installer, use **Browse** to select the game’s EXE in that folder.

### 2. Choose the optional dungeon

Want the walkable dungeon at Sajah? Download [S2Tower 0.9.0 by dimirkoden](https://www.nexusmods.com/suikoden1and2hdremaster/mods/34) and choose **Select ZIP**. Leave it zipped.

**You can skip this step.** The rest of the mod works without S2Tower. Run setup again later to add it.

### 3. Install and play

Click **Install Reforged Nightmare**, wait for the success message, then click **Finish**. Start the game through Steam. The first start can take longer than usual.

Choose **Suikoden II → New Game → Normal**. Once you can walk around, press **F3** to open the mod guide. [See the controls and first steps](DUNAN-PLAYER-GUIDE.md).

### Quick help

| Problem | What to do |
|---|---|
| I downloaded a folder of code | Use the [Windows installer](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/download/v10.0.0/Reforged-Nightmare-10.0-Setup.exe). GitHub’s green Code button is for the source files. |
| Windows warns about the publisher | This fan-made installer is unsigned. Use the official [release page](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/tag/v10.0.0). If Windows blocks it, stop and [report the warning](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/issues/new?template=bug_report.yml). |
| Setup says the game is incompatible | Check that you selected the Windows Steam edition. Setup supports build 20278991. Leave the game files intact. |
| I already have a different version | Setup keeps existing settings and stops at conflicting files. See [manual upgrade help](../INSTALL.md#3-add-the-campaign-profile). |
| F3 does nothing on the field | Check [whether the mod loaded](../INSTALL.md#4-check-startup) and make sure there’s only one Reforged plugin. |

<details>
<summary>Download problems and offline setup</summary>

Retry the download, or put the [official BepInEx loader ZIP](https://builds.bepinex.dev/projects/bepinex_be/697/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.697+5362580.zip) beside the installer. Keep its exact filename, `BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.697+5362580.zip`, and run setup again. **Select ZIP** is only for S2Tower. Setup needs a writable local Steam folder.

</details>

<details>
<summary>Repair, disable or move to another PC</summary>

Run setup again to replace missing files. If a write fails, setup tries to remove only files it just added that still match their expected hashes.

To disable Reforged, close the game and move `BepInEx/plugins/ReforgedNightmare` outside the plugins folder. S2Tower and the loader are separate. Other mods may still use them.

Keep your saves, settings and the entire `BepInEx/NightmareRebalance` folder together. That folder holds extra progress, including commander promotions. Keep a second save before switching versions.

</details>

<details>
<summary>How the installer works and what was tested</summary>

The [build script](../tools/build-windows-setup.ps1) runs on Windows with PowerShell 7 and the .NET Framework compiler. Pass the approved 10.0 DLL as `-PluginPath`, the original archives as `-LoaderZip` and `-TowerZip`, and a fresh `-OutputDirectory` outside the repository. It validates all three inputs, generates the profile and embeds only the plugin, settings, notices and verification inventory. Archive contents stay separate. The [local integration test](../tools/test-windows-setup.ps1) accepts `-SetupPath`, `-GamePath` and `-TowerZip`. It copies three reference files into a temporary directory and never starts the game.

The installer installed the exact [10.0 gameplay DLL](INSTALLATION-STATUS-V10.md) in a disposable Windows folder. Automated button checks covered an online install and an offline loader ZIP. File checks covered optional S2Tower, repair, duplicate detection, rollback and preserving custom settings and a test ledger. These checks did not launch a new campaign or certify a fresh Steam startup. CI compiles setup source without payloads. Keep executables, dependency archives and local test folders out of Git.

</details>
