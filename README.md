# Suikoden II: Reforged Nightmare

An unofficial Windows Steam gameplay overhaul and expansion for **Suikoden II HD Remaster** (BepInEx 6 IL2CPP x64), built strictly on the original RPG and tactical war engines, artwork, animations, maps, and interfaces. **Normal** is the intended difficulty foundation.

> **Status:** Experimental. The original native save format is retained; all Reforged progression (Commanders, Commendations, Castle Upgrades, Bestiary, Honors, and Bounties) is stored in a content-addressed sidecar ledger (`army-ledger.json`). No GitHub Release or installable beta has been published.

---

## Current Builds

| Track | Version | Status | Details |
|---|---|---|---|
| **Development candidate** | `10.0.0-dunan-ascension.1` | Protected copy only. Hold the Fort on Standard passed. Nine officers kept their promotions through manual save and reload. | [Player guide](docs/DUNAN-PLAYER-GUIDE.md) · [Verification](docs/DUNAN-ASCENSION.md#live-checks) |
| **Personal Steam installation** | `9.2.0-reforged-treasures.1` (`C457…A45DC`) | Homecoming + complete S2Tower installed by owner authorization; original launcher startup verified, no campaign started | [Installed selection and preservation](docs/INSTALLATION-STATUS-V92.md) |
| **Army Training Acceptance Reference** | `1.53.0-army-training.1` (`5414…A286`) | Owner-played Commander Rout Standard victory, castle return, autosave readback & reload passed | [v1.53 Acceptance](docs/history/ARMY-TRAINING-RESULTS-V153.md) |

---

## Dunan Ascension

**[Start here](docs/DUNAN-PLAYER-GUIDE.md)** for Normal difficulty, the campaign profile and controls. The Guild now separates supplies and permanent castle upgrades. Army Command presents objective, risk and payouts before a fight. Expeditions turn discoveries into repeatable regional supply lines.

- [War objectives, AI and ranks](docs/DUNAN-WARFARE.md)
- [Headquarters and navigation](docs/DUNAN-GUILD.md)
- [Combat and economy comparisons](docs/DUNAN-BALANCE.md)

## Retained features and earlier acceptance evidence

**Reforged Treasures:** 212 native monster/region records (70 displayed names),
43 walking tables and 76 curated items. One weighted extra offer per eligible
empty-slot victory; native loot keeps priority. Apex rarity bonuses, original
inventory acceptance and a save-associated discovery journal are integrated.
Homecoming enables it; conservative profiles leave the module OFF. Use Guild →
Archives → Hunter's Bestiary, or the expanded F5 cycle.
[Rates, ownership, examples and actual evidence](docs/REFORGED-TREASURES.md).

| Subsystem | Default | Verification Level | Known Limits / Notes |
|---|---|---|---|
| **Core RPG Rebalance, Star Bonds, Hunts, Original Hall (22), Luca Gauntlet, Story Wars, Native Army Training** | Preserved (`config.example.cfg`) | Managed + profile + historical native/gameplay checkpoints (`v1.53`–`v1.55`) | Retains strict `vk07` Hall invariants and untouched native saves |
| **Pest Rat / Original Echo** | Existing opt-in; copied profile ON for this check | Exact `.4` owner-earned victory, native 20,000 Potch/Poison Orb receipt, return, repeat-entry defeat and Retry/Guild recovery | One win, not two; no whole-Hall or combined tactical-rework certification |
| **Army Progression Ledger (`army-ledger.json`)** | Default OFF; Homecoming ON | Historical .4 earned XP/save/rollback; 9.1.1 native save/reload; 9.1.2 pass loaded zero-versus-nine earned commander branches with exact-payload matches | Final-DLL new purchase/save not completed; native promotion clones use fixture XP, not earned story-war acceptance |
| **Owned Optional Encounters (Tower of Dunan, 4 Secret Superbosses, Sindar Spire Guardians)** | Opt-in via Castle Hub / Hall | Historical .5 Plague King victory; 9.1.2 native reaction/phase/healing fixtures and real advanced dragon escape | Retained-controller admission fixed; final secret-boss victory/bonus and rendered Tower healing remain unaccepted |
| **True Nightmare Combat Rework & Pure Calc / Commit Separation** | Default OFF; Homecoming ON | Shield, charge and Overdrive preview fixes; native multi-target/physical/magic components; real charge/unleash in final dragon escape | Anti-overlevel remains OFF. Full special/Unite/nested/counter/miss gameplay coverage remains unproven |
| **Sindar Spire Gauntlet (6 Logical Stages, 8 Red Orbs, Puzzles, Shrines)** | Accessible through main Guild → Sindar & Secret Trials | Managed rules & dialogue tests | **Mod-authored 6-stage logical gauntlet inspired by Sajah cut-dungeon lore** — NOT recovered original cut maps or 6 distinct native floors |
| **Actual walkable Sajah dungeon** | Requires separate **S2Tower 0.9.0 by dimirkoden** | 9.1.1 actual rooms, first guardian, orb, exit/HQ return and No.15 save/reload/Guild passed | Enter the cave in Sajah. Later guardians, final door and New Game+ remain unaccepted. [Download and setup](docs/S2TOWER-INTEGRATION.md) |
| **Multi-Room Castle NPCs (`vk01`–`vk08`)** | `EnableExperimentalCastleRoomNpcs = false` | Partial unloaded native metadata; connected access/appearance unverified | Scene admission unavailable; main Guild retains specialist service routes |
| **Sindar Ruins (`vc12`) Native Map Warp** | `EnableExperimentalSindarDungeonWarp = false` | .3 copied normal-Guild selection, cancellation, native entry/movement, return API, fence and native save/reload passed | Return still privately initiated; no safe destination-backed person sprite. Added dungeon actors stay unavailable |

The development DLL SHA256 is `6F7A428BB11EA90985584000F76C59B2F94D267861EACA4DB250839A5BAF4D78`.
Generate a separate profile with `tools/prepare-dunan-ascension.ps1`.
See [build evidence](docs/DUNAN-ASCENSION.md) before installation.
S2Tower's DLL/artwork are **not bundled**; download them from their author.
Compatibility accepts only the reviewed complete package and exact shared hook
methods with debug options off. The Guild now distinguishes the real Sajah
destination from the old menu challenge. Core RPG remains usable without the
separate dependency. Read its installation and verification limits before play.
The .4 accepted fallback and .5 guardian result retain their own hashes.
No installable artifact or release is published.

The older First Contact mission already has historical rendered acceptance.
[Current regression results](docs/FIRST-CONTACT-CURRENT-STATUS.md) now include an
owner-played Pest Rat win, repeat defeat and Retry recovery after normal loading.
No Steam installation was changed by these copied-runtime checks. Native .4
sidecar association/earned XP and .5 advanced guardian victory now have evidence;
broader combat cases and later S2Tower parts remain separate gates. The 9.1.1
representative dungeon/save loop passed; see the staircase follow-up.

---

## Key Features

### RPG Combat Overhaul (Reforged 2.0 – 4.0)
- **80 character profiles**, **31 spell adjustments**, **10 physical techniques**, and **14 Unite** improvements.
- **280 regular enemy profiles**, **58 remixed formations**, and **22 audited story-boss encounter policies** (campaign Luca and Beast Rune remain native-controlled).
- **10 Star Bonds** (4 Unite-backed + 6 lore pairings) and **Victory Rune Regeneration**.
- **Party Momentum & Dunan Overdrive:** Combos, Surges, Ripostes, and boss hits charge a `0–100%` gauge; reaching `100%` triggers **Dunan Overdrive** (`+20%` damage dealt, `-15%` damage taken).
- **Tactical Combos & Synergies:** *Shatter Strike* (Sleep), *Venom Rend* (Poison), *Arcane Chain* (2nd spell), *Elemental Overload* (3rd+ spell, `+30%`), *Spellblade Resonance* (spell → physical follow-up), *Execute Finisher* (`<= 20%` HP), *First Strike* (Turn 0/1 opener), *Armor Break* (`[BRK x1..x3]` focus-fire stacks), *Desperation Surge* (`<= 25%` HP), *Riposte* (`>= 20%` max HP hit), *Phalanx* / *Crossfire* row formations, and *Last Stand Aura* (3+ KOs).
- **Weapon Milestone Perks** (Lv 8 / 12 / 16, or Lv 6 / 10 / 14 with *Master Blacksmiths*), **Boss Phase Telegraphs & 25% HP Enrage**, **Wild Apex Packs with Elite Affixes** (*Frenzied*, *Armored*, *Ward-Blessed*, *Golden*), **Battle Grade (`S/A/B/C`) + MVP**, and **Victory Streaks**.

### Castle Guild, Quartermaster & Progression
- **Classic Suikoden II Guild UI** with main-attendant service routing for training, echoes and Quartermaster. Additional room NPC placement remains disabled pending native scene admission.
- **Dunan Commendations & Quartermaster:** Exchange Commendations for **8 Permanent Castle Upgrades** (*Field Medic Corps*, *Master Blacksmiths*, *Scout Network*, *Tactical Reserve*, *War College*, *Imperial Treasury*, *Arcane Academy*, *Grand Armory*) and **10 audited rare Runes, Growth Stones, and supplies**.
- **10 Voluntary Hunt Contracts** with Hunter Rank (*Bronze → Master*) and **Hunt Risk Modifiers** (`+35%` Potch), plus **5 Rotating Field Bounties**.
- **Hall of Echoes:** 22 supported Original boss rematches, optional Nightmare tiers with conditional growth stones, Spoiler Mode, and **Hall Mastery Medals**.
- **Hunter's Bestiary & 15 Persistent Dunan Honors:** Auto-tracks defeated species (`+1` Commendation per 10 species) and campaign achievements (`+2` Commendations each).

### Tactical War & Custom Skirmishes
- **Original Story-War Overhaul** (unit profiles, tactical AI, specializations, maneuvers, and audited objectives).
- **Army Command** offers four drills and ten objective contracts on three stock war sources. Hold the Fort, break through an escort screen or take on the Dunan Grand Trial. Army progression affects eligible in-battle copies, including those in story wars.
- **Permanent Army Progression:** 5 Commander Ranks (*Recruit → Marshal*), **Vanguard / Bulwark / Tactician** Doctrines, **Allied War Stances**, **War Mutators** (*Blood Moon*, *Iron Attrition*), **Drill Directives**, **War Unit Synergy Pairs**, and **Live War Command Bar**.

---

## In-Game Hotkeys

| Key | Action |
|---|---|
| `F2` | Toggle **Clean HUD Mode** (hide/restore corner tactical pill & War Command Bar) |
| `F3` | Toggle **Reforged 4.0 Quick Guide + Active Field Bounty** card |
| `F4` | Toggle **Battle Tactical Scanner** (enemy names, levels, weaknesses, `[BRK]` stacks) + **Party Buff Strip** |
| `F5` | Cycle **Hunter's Bestiary → 15 Dunan Honors → Commander's Dossier → Treasures → Off** |
| `F6` | Accept Local Field Hunt contract |
| `← / →` | Fast page-flip inside Castle Guild menus |

---

## Repository Layout

```text
├── src/NightmareRebalance/
│   ├── Core/           # Plugin bootstrap, settings, rules, coverage & maintenance
│   ├── Combat/         # RPG combat overhaul, AI, teamwork, Star Bonds & Reforged 2.0-4.0 runtime
│   ├── Bosses/         # Story-boss tactics, profiles & legendary boss guards
│   ├── War/            # Tactical war overhaul, AI, Army Training, Skirmishes & save fence
│   ├── Progression/    # Army Progression ledger, ranks, doctrines, Castle Upgrades, Bestiary & Honors
│   ├── Guild/          # Castle Guild headquarters, menu navigation & presentation
│   ├── Hall/           # Hall of Echoes rematches, Nightmare tiers & Luca gauntlet
│   ├── Hunts/          # Hunt Guild contracts, sessions & tactical HUD/overlay renderer
│   ├── Probes/         # Native/component diagnostic probes
│   └── Content/        # Audited JSON balance & baseline definitions
├── tests/              # Deterministic managed regression suite (40+ suites)
├── profiles/           # Fresh Campaign & Full Content configuration profiles
├── tools/              # Profile generators, playtest staging & publication audit
├── docs/               # Current guides & docs/history/ milestone archive
└── publication/        # Active build manifests & publication/history/ archive
```

---

## Building & Testing from Source

Requires the supported Windows Steam build with BepInEx 6 IL2CPP x64 (see [BUILDING.md](BUILDING.md) and [INSTALL.md](INSTALL.md)):

```powershell
# Build Release DLL and run the full managed regression suite
./build.ps1

# Generate a staged configuration profile (never touches Steam or saves)
./tools/prepare-dunan-ascension.ps1 -OutputDirectory .\staging-dunan

# Earlier profiles
./tools/prepare-fresh-campaign.ps1 -OutputDirectory .\staging-fresh
./tools/prepare-full-content.ps1   -OutputDirectory .\staging-full
./tools/prepare-v156-playtest.ps1  -OutputDirectory .\staging-v156
```

---

## Documentation

[Docs Index](docs/README.md) · [Features](FEATURES.md) · [Configuration](CONFIGURATION.md) · [Hunt Guild](HUNT_GUILD.md) · [Known Issues](KNOWN_ISSUES.md) · [Changelog](CHANGELOG.md) · [Building](BUILDING.md) · [Contributing](CONTRIBUTING.md) · [Credits](CREDITS.md)

---

## License & Legal

Original mod code is **MIT-licensed** ([LICENSE](LICENSE)). External notices are in [licenses/](licenses) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). No game binaries, loader, generated interop, extracted assets, or saves are supplied. Screenshots depict proprietary game content and are not relicensed as mod code. This unofficial project is not affiliated with or endorsed by KONAMI.
