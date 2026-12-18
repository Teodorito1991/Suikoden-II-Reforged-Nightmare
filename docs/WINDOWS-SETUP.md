# Reforged Nightmare for Windows PC

**Private installer preview · Dunan Ascension 10.0**

GitHub hosts the source only. There is no public setup download yet. This guide is for someone who already has the preview. For Steam Deck, use the [separate SteamOS guide](STEAM-DECK.md).

## Install in three steps

1. **Close the game.** You need the Steam edition of Suikoden I&II HD Remaster on Windows x64, build 20278991. Open `Reforged-Nightmare-10.0-Setup.exe`. Check the folder it found. If needed, use **Browse** to select the game executable. Steam’s **Manage → Browse local files** shows its location.
2. **Choose whether you want the Sajah dungeon.** For the walkable dungeon, get [S2Tower 0.9.0 by dimirkoden](https://www.nexusmods.com/suikoden1and2hdremaster/mods/34) and use **Select ZIP**. Leave it zipped. You can skip this step and add it later by running setup again.
3. **Click Install Reforged Nightmare.** Keep the game closed until setup finishes. Click **Finish**, then start the game from Steam. Allow extra time for the first start. Choose **Suikoden II → New Game → Normal** for the intended difficulty.

You do not need to run PowerShell or install a development kit to use the EXE. The preview is unsigned. Use a trusted copy and check its SHA256 against the owner’s verification record. Stop if Windows blocks it or the hash differs.

## What setup does

- Checks the two [supported game file hashes](../INSTALL.md#1-check-the-game) and looks for duplicate plugins.
- Downloads [BepInEx build 697](https://builds.bepinex.dev/projects/bepinex_be) directly from its publisher if needed. Verifies the loader and optional S2Tower archive before installing files.
- Adds the verified 10.0 plugin, Dunan Ascension settings and license notices. No saves, progression ledgers, generated interop files or game assets are bundled.
- Adds missing files on a repair. Keeps existing settings, which can differ from the recommended profile. Conflicting plugin or loader files stop setup. For an older installation, see the [manual upgrade notes](../INSTALL.md#3-add-the-campaign-profile).

## If something goes wrong

| What you see | Next step |
|---|---|
| Download timed out | Retry, or put the [official loader ZIP](https://builds.bepinex.dev/projects/bepinex_be/697/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.697+5362580.zip) beside the installer as `BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.697+5362580.zip`. Run setup again. The Select ZIP button is for S2Tower only. |
| Access denied or a linked folder | Use a writable local Steam library. Setup runs with your normal Windows permissions. |
| A file differs | Keep the existing file. Check for an older loader or mod before trying again. Setup never merges two different DLL versions. |
| The game opens without the mod | Check [startup and rollback](../INSTALL.md#4-check-startup) for the plugin log line. |

If a file write fails, setup attempts to remove only files it just added that still match their expected hashes. It can leave empty directories. To disable the mod later, close the game and move the Reforged Nightmare plugin folder outside `BepInEx/plugins`. Keep your saves, settings and army ledger together. Other mods may still need BepInEx.

## Maintainers

The [build script](../tools/build-windows-setup.ps1) runs on Windows with PowerShell 7 and the .NET Framework compiler. Pass the approved 10.0 DLL as `-PluginPath`, the original archives as `-LoaderZip` and `-TowerZip`, and a fresh `-OutputDirectory` outside the repository. It validates all three inputs, generates the profile and embeds only the plugin, settings, notices and verification inventory. Archive contents stay separate. The [local integration test](../tools/test-windows-setup.ps1) accepts `-SetupPath`, `-GamePath` and `-TowerZip`. It copies three reference files into a temporary directory and never starts the game.

The owner review build installed the exact [10.0 gameplay DLL](INSTALLATION-STATUS-V10.md) in a disposable Windows folder. Automated button checks covered an online install and an offline loader ZIP. File checks covered optional S2Tower, repair, duplicate detection, rollback and preserving custom settings and a test ledger. These checks did not launch a new campaign or certify a fresh Steam startup. CI compiles setup source without payloads. Keep executables, dependency archives and local test folders out of Git.
