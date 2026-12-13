# Dunan Ascension 10.0 · personal Steam installation

**Installed and startup verified on 13 December 2026.** The owner authorized this upgrade from 9.2. It creates no public download.

| Component | Verified result |
|---|---|
| Gameplay source | [15dca78](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/commit/15dca787511a54355cc3e533962ab41bed570a5e) · [protected gameplay record](DUNAN-ASCENSION.md#live-checks) |
| Plugin | `10.0.0-dunan-ascension.1` · existing accepted artifact, no recompilation |
| DLL SHA256 | `6F7A428BB11EA90985584000F76C59B2F94D267861EACA4DB250839A5BAF4D78` |
| Steam | App 1932640, Windows build 20278991, original engine and metadata hashes matched |
| Loader | BepInEx 6.0.0-be.697, IL2CPP x64 |
| Dungeon | S2Tower 0.9.0 by dimirkoden. All 20 files matched the reviewed archive. |
| Campaign profile | [Dunan Ascension](../CONFIGURATION.md) generated from source, checksum manifest matched the tested profile |

## What changed

Only three files needed replacement or editing. The Reforged DLL and combat JSON were upgraded, and `EnableDunanExpeditions` was added to the existing CFG. After startup, all 98 selected Reforged settings and seven S2Tower settings matched the profile. All 21 JSON files matched. Six extra personal settings were preserved.

Normal remains the target. Story-based Hall unlocks, elective Nightmare fights, native training, officer progression, Hunts, treasures and expeditions are enabled. Automatic level scaling, experimental loss redirection, unsafe scene changes, spoiler bypasses, debug tools and self-tests remain off.

## Verification boundaries

Steam started the original launcher. BepInEx loaded one Reforged plugin and S2Tower, with no private test plugin. Startup completed and the game closed normally. No campaign was begun, loaded or played during this check. The previously observed interop signature fallback and Unity shutdown warnings recurred. See [known issues](../KNOWN_ISSUES.md).

All 14 original save files, unrelated configuration and the complete dependency remained unchanged. No protected ledger was copied. The exact [9.2 fallback](INSTALLATION-STATUS-V92.md) and matching settings remain outside the live plugin directory.

The Standard Hold the Fort victory and exact officer progression reload were observed in the protected copy on this DLL. They do not establish whole-campaign acceptance in Steam.
