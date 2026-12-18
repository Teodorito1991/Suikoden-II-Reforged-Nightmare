# Suikoden II: Reforged Nightmare

**10.0 · Dunan Ascension**  |  Windows Steam · HD Remaster · Normal difficulty

Reforged Nightmare makes party choices, tactical battles and exploration matter more throughout Suikoden II. You follow the original story. Back at headquarters, you can train commanders, take monster contracts, replay bosses or turn treasure discoveries into supply lines.

**Public source only.** There is no downloadable mod release, beta or installer. GitHub’s **Download ZIP** contains source code. Building the plugin requires a supported game installation.

[![Managed checks](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/actions/workflows/managed-tests.yml/badge.svg?branch=main)](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/actions/workflows/managed-tests.yml)

[Player guide](docs/DUNAN-PLAYER-GUIDE.md) · [Windows installation](INSTALL.md) · [Steam Deck](docs/STEAM-DECK.md) · [Known issues](KNOWN_ISSUES.md) · [What changed](CHANGELOG.md)

## Windows PC setup

We’re testing a [one-window installer for Windows Steam](docs/WINDOWS-SETUP.md). It finds the game, checks compatibility and installs the 10.0 profile. You can also select the original S2Tower ZIP for the Sajah dungeon. Only the installer **source** is on GitHub. Until a download is approved, use the [manual installation guide](INSTALL.md).

## Steam Deck

**Experimental on SteamOS.** If you already play on Windows, you can bring your 10.0 plugin and settings to the Deck. The [Steam Deck setup guide](docs/STEAM-DECK.md) covers Desktop Mode, the Proton launch option, optional S2Tower, controller shortcuts and transferring commander progress. We have verified the mod on Windows only.

## What you can do

| Activity | What changes |
|---|---|
| Build a party | 80 character profiles, revised runes, 14 Unites and 10 Star Bonds give different lineups a reason to exist. |
| Fight through the campaign | Enemy roles and formations change target priorities. Read charge warnings, break shields, build Momentum and time Overdrive. |
| Visit the Guild | Pick up one of ten Hunts, spend Commendations at the Quartermaster or invest in eight permanent castle upgrades. |
| Lead your army | Four drills and ten skirmish objectives use the original war engine. Eligible officers keep earned promotions and bring them into supported story wars. |
| Revisit bosses | The Hall of Echoes offers 22 Original encounters with optional Nightmare challenges. Story locks protect spoilers by default. |
| Explore | Chart regions, discover loot and complete expeditions to unlock supplies. The walkable dungeon at Sajah requires a separate mod. |

## Starting a campaign

Choose **Suikoden II → New Game → Normal**. Optional grinding stays rewarding. Enemies do not automatically scale to cancel out your levels.

Once headquarters is available, look beside the Suggestion Box for the Guild attendant. Open **Army Command → Custom Skirmishes → Hold the Fort** for a defensive challenge after the story unlock. You can win by protecting the fort for eight full rounds with two squads left.

The **Tower of Circulating Paths** is the walkable dungeon above Sajah Village. Install [S2Tower 0.9.0 by dimirkoden](https://www.nexusmods.com/suikoden1and2hdremaster/mods/34) separately. The Guild’s Sindar Spire is a different, menu-based challenge. [Dependency guide](docs/S2TOWER-INTEGRATION.md)

## How well tested is it?

The 10.0 plugin started successfully in the owner’s Steam installation. In a separate protected game, a player won **Hold the Fort** on Standard, returned to the castle and saved. All nine officers kept their promotions after reload.

The full campaign, other skirmish objectives and a complete player-earned expedition still need playtime. [Test results](docs/DUNAN-ASCENSION.md#live-checks) · [Installation record](docs/INSTALLATION-STATUS-V10.md)

**Keep the mod ledger with your saves.** The game keeps its own save format. Reforged stores earned progression separately in `BepInEx/NightmareRebalance/army-ledger.json`. Preserve its recovery copy too.

## Explore the project

[All guides](docs/README.md) · [Features](FEATURES.md) · [Configuration](CONFIGURATION.md) · [Building](BUILDING.md) · [Contributing](CONTRIBUTING.md) · [Credits](CREDITS.md)

This unofficial fan project is independent of KONAMI. The [MIT license](LICENSE) covers original mod code. Game assets, generated game assemblies and S2Tower are excluded. [Third-party notices](THIRD_PARTY_NOTICES.md)
