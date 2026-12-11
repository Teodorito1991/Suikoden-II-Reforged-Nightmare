# Final personal campaign installation — 9.2

Installed on 11 December 2026 with explicit owner authorization. This is a
personal Steam installation record, not a new gameplay version or playable release.
Feature development is frozen; future repairs should address actual campaign bugs.

## Exact installed components

- Reforged `9.2.0-reforged-treasures.1`, unchanged from source commit
  `e85c293668d122d69e4325769da0e9a7eb94672f`.
- DLL SHA256: `C4572F5153DCF2973F14E3EC60B0018F16D48A5AA1DC5681DF491625B51A45DC`.
- Steam app 1932640 / build 20278991, supported original engine and metadata hashes.
- Complete unmodified **S2Tower 0.9.0 by dimirkoden**, installed from the reviewed
  owner-supplied archive. All 20 files match the archive byte for byte.
- S2Tower DLL SHA256: `2B09C4DDD543E651E86BD9AFF1B265EEB9DB63F2D16A6EC2491C15FDF6BB6732`.
- Complete package fingerprint: `892E8E4E88F19B0E1D889C5AA02FC950E36B074AAA390EEB3802FD18E0D113FF`.
- Only `ReforgedNightmare/ReforgedNightmare.dll` and `S2Tower/S2Tower.dll` exist
  under the installed plugin folder. No private observer, guard or test save was
  copied. See [dependency credit and rights](S2TOWER-INTEGRATION.md).

The exact accepted 9.1.2 fallback DLL
`822D7CDD8E9658222DBE4ECCD888336E0ED0072CD364D911D432B474FE18B5E8`
and its matching 23-file-checksum configuration profile remain retained outside
the game. The previous installed DLL/settings are archived locally as well.
Rollback copies are outside `BepInEx/plugins` and cannot load alongside 9.2.

## Effective Homecoming selection

Generated with the unchanged current `tools/prepare-homecoming.ps1`; its 97
selected preferences and every generated module JSON were checked after startup.
Unrelated BepInEx/personal settings and six unselected Reforged preferences remain
unchanged. No rebuild or balancing edits were made.

- Intended **Normal** foundation: enemy HP 1.60, damage 1.45, EXP 1.00 and Potch
  1.00, exactly as the generated profile selects. The player chooses Normal in-game.
- Character/enemy/rune/physical-technique/Unite/Star Bond and supported boss tactics.
- Existing combat rework, Momentum/Overdrive, Shields/Stagger, Armor Break/combos,
  Apex encounters, weapon perks and level 1–2-only victory charge recovery.
- Ten Hunts, bounties, all 22 supported Original Hall entries, optional supported
  Nightmare rematches/growth rewards. Hall starts with StoryProgression; Spoiler
  Mode is OFF and retains its explicit warning/second confirmation.
- Four supported native Army Training drills, Standard/supported Veteran choices,
  rewards, commander progression/doctrines and guarded original story-war systems.
- Castle upgrades, Quartermaster, Honors, Bestiary, Tower of Dunan, secret bosses,
  logical Sindar Spire and the separate real walkable Sajah dungeon.
- All five Reforged Treasures switches ON; drop-rate/Rare/Exceptional multipliers
  all 1. Original loot keeps priority; empty-slot weights remain 30/12/4/1 percent.
- Anti-overlevel scaling, debug/invulnerability/developer overrides/selftests,
  retired arena, legacy scripted-boss/stat overrides, extended experimental wars,
  training defeat return, room NPC insertion and obsolete Sindar warp remain OFF.
- S2Tower RoomArt ON, original guardian list, UnlockRule Always; all Debug options
  OFF. Always opens the cave after legitimate Sajah arrival, not world travel.

## Fresh campaign and preservation

The existing Steam mod ledger and its backup were archived locally outside the
live data folder; they were not replaced with the copied runtime's ledger. The
new startup has no pre-existing progression index to import. Native saves were
neither deleted nor structurally modified. All **14 existing Save-tree files**
(including native shared bookkeeping) retain their exact pre-install hashes.
The archived ledger preserves any old optional progress if deliberately restored
later; loading old campaigns without it will not recover their previous mod-only
progression automatically. No old ledger needs restoring for the fresh campaign.

A fresh launch initializes empty current progression. Normal saves will associate
new discoveries/commander progress through the existing native-payload ledger.
Keep `BepInEx/NightmareRebalance/army-ledger.json` with the campaign saves afterward.
No test checkpoints, boosted parties or disposable progression were installed.

## Startup verification, not new gameplay acceptance

The actual Steam installation reached the rendered original game-selection
launcher. Its log loaded S2Tower first, Reforged 9.2 second, ten Hunts, the war/RPG
modules, Hall enabled and Reforged Treasures enabled. Chainloader completed with
no unsupported-build, overlapping-hook, rollback or private-plugin entry.
The existing Il2CppInterop fallback warning remains. Normal Alt+F4 at the launcher
closed the process; the known TMP_SubMeshUI disable-time exception and JobTempAlloc
shutdown warning remain. This is not a global error/leak-free claim.

No New Game, Continue, battle, dungeon, campaign save or full playthrough was
executed. Configurations and save hashes were rechecked after normal exit.
Previously documented gameplay/component limitations remain accepted by the owner;
installation does not promote them to new gameplay acceptance. No installation
blocker was found.

## Start playing

Launch the game normally through Steam, then **Suikoden II → New Game → Normal**.
The Guild and optional services become available through ordinary campaign access;
use normal talk/confirm/cancel controls. Story-locked Hall names remain hidden
until earned, or use Unlock All Bosses with its two-step spoiler warning.

- **F3:** in-game guide.
- **F2:** clean HUD mode; **F4:** battle scanner views.
- **F5:** Bestiary → Honors → Dossier → Treasures → closed.
- **F6:** existing local Hunt acceptance shortcut where supported; castle Hunts
  can be accepted with ordinary Guild controls instead.
- **Left/Right:** fast Guild page navigation. Treasure journal: Guild →
  Tactician's Codex → Hunter's Bestiary.
- Quartermaster supplies follow the castle upgrades (Mega Medicine starts page 3).
- For the real dungeon, travel normally to Sajah Village and enter its cave.
  Logical Sindar Spire and menu-based Tower challenges are separate activities.
  Avoid S2Tower's summit New Game+ during this first normal campaign; combined
  New Game+ progression is not accepted.

No installer, installation ZIP, beta, dependency assets, private traces or GitHub
Release is published. Only this sanitized installation record is synchronized.
