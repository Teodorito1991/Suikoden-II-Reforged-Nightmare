# Configuration

## Dunan Ascension 10.0

Generate the recommended Normal profile in a new directory with PowerShell 7.

```powershell
./tools/prepare-dunan-ascension.ps1 -OutputDirectory .\staging-dunan
./tools/test-dunan-ascension.ps1
```

This extends Homecoming with `[Castle Guild] EnableDunanExpeditions = true`. The standalone option defaults off. Expeditions need functioning treasure discovery, regional tables, the Guild and the campaign ledger. Keep the matching JSON files with the generated CFG. Older custom role factors can override the 10.0 balance. The generator refuses to overwrite an existing profile and produces a checksum manifest. It never deploys to Steam.

Keep Normal, base treasure settings, story availability and stock defeat. Leave anti-overlevel scaling, debug options, scene insertion and experimental warp off. S2Tower 0.9.0 by dimirkoden is separately required for Sajah. See the [player guide](docs/DUNAN-PLAYER-GUIDE.md).

### Recommended gameplay choices

| Feature | Dunan profile |
|---|---|
| Difficulty | Choose Normal. EXP and Potch start at 1×. Enemy role profiles take priority over fallback scaling. |
| Rune recovery | One eligible charge per surviving character after victory, levels 1–2. |
| Hall of Echoes | Story availability first. Use the in-game warning and confirmation for early access. Nightmare challenges are selectable. |
| Army Command | Standard and supported Veteran choices, rewards, directives, permanent XP and doctrines on. Experimental loss redirection off. |
| Treasures and expeditions | Regional tables, Apex bonuses, discovery, rare notifications and expeditions on. All three treasure multipliers stay at 1. |
| Safeguards | Debug tools, anti-overlevel scaling, legacy scripted stat overrides, extended war experiments and retired arena off. |

The supported boss tactics use their own configuration. Leave the legacy boss profile and scripted override switches off. [Upgrade instructions](INSTALL.md) · [Full profile test](tools/test-dunan-ascension.ps1)

<details>
<summary>Historical notes from earlier versions · superseded by the guidance above</summary>

## Reforged Treasures — 9.2

The `[Reforged Treasures]` section is independent. A newly generated Homecoming
profile enables the supported module; Full Content/Fresh/conservative profiles
retain the default overall OFF. Existing personal configuration is not overwritten.

| Option | General default | Actual effect |
|---|---|---|
| `EnableReforgedTreasures` | false | Enable ordinary walking-victory treasure and its discovery integration |
| `EnableRegionalTreasureTables` | true | Use the curated field/monster tables; OFF gives native loot only, no generic substitute |
| `EnableApexTreasureBonuses` | true | Rare/Exceptional weight x1.5 for Apex; x2 for Golden/Nemesis; preferences stay within the selected pool |
| `EnableBestiaryTreasureDiscovery` | true | Record defeated profiles and reveal only accepted extra offers; uses existing campaign-associated saves even if Army Progression is OFF |
| `EnableRareTreasureNotifications` | true | Notify Rare/Exceptional native bag receipts only |
| `TreasureDropRateMultiplier` | 1 | Multiply all four weights; 0 disables extra offers |
| `RareTreasureWeightMultiplier` | 1 | Multiply Rare weight only |
| `ExceptionalTreasureWeightMultiplier` | 1 | Multiply Exceptional weight only |

Multipliers accept 0–5; nonfinite/invalid values resolve safely. Total extra weight
normalizes at 90%. Normal baseline weights are 30%,12%,4%,1% **conditional on an
eligible victory with no native drop**, not guaranteed items or independent rolls.
No player-level scaling/farming limit is introduced. Existing settings remain intact.
[Ownership, discovery, rates and evidence](docs/REFORGED-TREASURES.md).

## Homecoming campaign candidate — 9.2

Recommended development candidate is `9.2.0-reforged-treasures.1`; see the
[treasure guide and exact hash](docs/REFORGED-TREASURES.md). Accepted 9.1.2 remains
an unchanged fallback. Homecoming now explicitly enables the treasure module;
other existing content selections and the native save format are unchanged.
Existing personal settings are not migrated or overwritten.

```powershell
./tools/prepare-homecoming.ps1 -OutputDirectory '<new empty output directory>'
```

This produces separate Full Content settings plus explicit tactical/progression,
Nightmare, bounty and Guild opt-ins and a `dimir.s2tower.cfg` example. It does not
install plugins, bundle S2Tower, change saves or overwrite an existing profile.
Choose Normal. Anti-overlevel scaling, Spoiler Mode, developer/selftests, unsafe
scene insertion/warp, extra wars and experimental defeat return start OFF.
S2Tower `UnlockRule=Always` opens the cave only after legitimate Sajah arrival;
it does not unlock travel. Supported optional tiers remain player-selected.
[Selection, exact build and pending native acceptance](docs/OPERATION-HOMECOMING.md).


## Walkable Sajah dungeon — separate dependency

Install **S2Tower 0.9.0 by dimirkoden** separately for this part of Full Content.
It uses `BepInEx/config/dimir.s2tower.cfg`, not Reforged's old Sindar warp option.
Use `Tower.RoomArt=true`, `Tower.UnlockRule=Always`, the original guardian list
and all `Debug` options false. `Always` opens the entrance; it does not unlock
travel or teleport the player. Enter the Sajah cave normally. Our installer
preserves an existing dependency configuration and all personal Reforged settings.
[Installation and evidence](docs/S2TOWER-INTEGRATION.md).

The old experimental `vc12` actor/warp gates below remain closed; S2Tower does
not need them. Summit New Game+ deliberately resets campaign progression and
has not been tested with the Reforged ledger.

## Resurrection integration candidate

Personal configurations are never migrated or overwritten by these changes.
`EnableExperimentalSindarDungeonWarp` and room-NPC experiments remain false in
the supplied profiles. The queued Guild portal additionally requires the marked,
guarded copied integration runtime; enabling a config key alone does not open it.
No added walkable-dungeon actor is available. The logical Spire menu is separate.

Army Progression remains opt-in. The `.4` sidecar fix associates successful
native saves with their complete serialized payload, not a reused slot or display
name. It keeps the existing sidecar format, frozen completion callbacks, retention
and corrupt-write protections; original save bytes stay untouched. Exact legacy
snapshots can still resolve, but an unmatched legacy snapshot is not guessed or
imported. Native save/reload acceptance of this fix remains pending, and an earned
commander award/save/reload has not been accepted in this pass.
[Evidence and test scope](docs/NATIVE-INTEGRATION-COMPLETION.md).

## Current v1.55 Full Content story tactics

The Full profile now sets boss-tactics.json EnableMajorBosses=true (Lucia1/2 and
final Neclord only), plus all four supported Legendary groups=true. Per-boss
Enabled, Normal, legality, source/callback and compatibility guards still apply.
EnableBossProfiles and EnableScriptedBossOverrides stay false; their supplied
legacy lists are empty and neither is an AI activation switch. Fresh Campaign,
embedded defaults and personal configs are unchanged. RuneRecoveryMaxLevel remains2
in Full Content. Unknown callback transitions retain native selection.
[Dependencies and exclusions](docs/STORY-BOSS-COVERAGE-V155.md).

## Current v1.54 balance selection

`Rune Regeneration / RuneRecoveryMaxLevel` accepts1–4, default4 (legacy).
Full Content Preview explicitly selects2. It limits only which spell levels receive
the existing one-charge victory budget; it never changes maximum charges or native
recovery elsewhere. HighestDepletedLevel also respects the limit. No spillover to
levels3–4 when levels1–2 are full. Personal configs are not auto-migrated.
Use Normal with Full Content; native Hard HP stacks before role pacing and several
Normal-only policy guards exclude Hard. [Audit and examples](docs/BALANCE-AUDIT-V154.md).

## Current v1.53 Army Training acceptance

Exact1.53.0-army-training.1 now has an owner-earned Standard Commander Rout victory,
correct castle return, movement/Guild reopening, a real native autosave, protected
saved-data readback and successful reload. All five flags, war, character and party
records match the pre-war live fingerprint. Earned750 Potch, credited0 at999,999.
The production save restriction retired at the verified return; no save-lock fault.
Full Content Preview selects four independent drills plus supported Veteran/rewards;
original completion gates remain and defeat return stays OFF (native Game Over).
Only Commander Rout Standard was played on this DLL. Other drill/tier evidence is
historical, not new exact-hash acceptance. Fresh defaults remain conservative.
No commander XP. No Hall/Hunt/RPG/story-war code change, new DLL or Steam install.
[Exact evidence and limits](docs/history/ARMY-TRAINING-RESULTS-V153.md).


## Historical v1.52 Army Legacy decision

The training save fence now completes rejected native save callbacks, keeps refused
intent separate from actual writes, and rejects stale/malformed protected payloads.
Managed checks and original-engine save-entry hooks passed in disposable synthetic
sessions; this is not a played drill or a successful autosave. Automatic approval
review blocked preparing the campaign test copy, even after owner confirmation.
Normal-build Army Training therefore remains default OFF and excluded from Full
Content Preview. Existing native drills, Veteran tactics and earned Potch remain
implemented. No commander XP or story-war stat progression was added: no trustworthy
native extension or save/branch identity has been established. All22 supported
Original Hall entries,10 Hunts and RPG/story-war features are preserved.
[Evidence and finish-line decision](docs/history/ARMY-LEGACY-V152.md).


## Historical v1.51.1 integration

Full Content Preview selects all22 supported Original Hall definitions and10 Hunts.
Original Luca's accepted implementation is unchanged and its exact DLL preserved.
Beast Rune victory/return/cleanup passed with a deliberately boosted disposable
party: this verifies mechanics, not normal-party balance. StoryProgression and
per-entry safety/configuration gates remain; Spoiler Mode defaults OFF and requires
confirmation. The three unresolved story witnesses can use that explicit mode.
Nightmare stays optional. Training's normal-build direct-save contract remains
OFF pending current-build restored autosave and fault-path acceptance. No XP.
[Current evidence and blockers](docs/history/FEATURE-COMPLETION-V1511.md).

Earlier sections below retain their milestone-specific historical claims.

## Historical v1.51 checkpoint

Original Luca's three-team gauntlet now has one exact-build owner completion,
private HP carry, final earned win, clean returns and original-party restoration.
22 Hall definitions/22 optional Nightmare profiles; Nightmare Luca and failure/
repeat-run acceptance remain open. `EnableHall_luca_gauntlet` is an opt-in.
**Unlock All Bosses** is a reversible CFG preference (default OFF), with an explicit
spoiler warning and second confirmation. It changes availability only, preserving
per-entry opt-outs. Use **Restore Story Progression** to reverse it. Party drafts
store revalidated IDs, not progression. Training's new native-save checks remain
experimental/default OFF; no commander XP. Beast Rune victory remains unverified.
[Exact evidence and limits](docs/history/LAST-CHALLENGE-V151.md).

The sections below retain their milestone-specific historical evidence.

## v1.49 Full Content Preview

Run `tools/prepare-full-content.ps1 -OutputDirectory <empty-folder>` to generate
a separate proposal. No installation, save discovery or overwrite occurs. All10
Hunts and16 legitimate story/bonus Hall entries are opted in. Nightmare is a separate
optional overlay; new per-entry CFG keys use `EnableHall_<stable_id_with_underscores>`.
All11 additions default false outside this proposal. Existing eight keys retain
their defaults. `EnableNightmareStoneRewards` now allows the selected profile's
audited growth stone, not only Power. Its25% offer remains conditional on empty
native loot and inventory acceptance. No developer bypass/unsafe scripted switch or
normal-build Army Training is enabled. [Exact choices](profiles/full-content/README.md).


Close the game before editing. JSON is read at startup. Keep valid syntax, types
and audited IDs. Unknown source records fail closed; there is no guard bypass.
Public defaults are packaging-only proposals, distinct from developer embedded
fallbacks and the user's existing settings. No local user configuration changed.

## Fresh Campaign proposal (v1.48)

Use `tools/prepare-fresh-campaign.ps1 -OutputDirectory <empty-staging-folder>`.
It generates configuration only and refuses existing content. It never discovers
or changes an installed game. [Decisions and instructions](docs/history/FRESH-CAMPAIGN-V148.md).
The proposal selects Normal, native EXP/Potch rates (1.00, unlike the legacy 0.85
Potch example below), core RPG and guarded story-war systems, Sun/Undying Watch,
and five source-backed Original Echoes. Scripted Legendary changes, protected
Army Training and Nightmare tiers are off. All definitions remain in source;
additional content is independently configurable. Existing personal files and
embedded defaults are unchanged. Review/merge deliberately before use.

## Main CFG

`BepInEx/config/nightmare.suikoden2.reforged.cfg`

| Section / setting | Public value | Purpose |
|---|---|---|
| Difficulty / EnemyHpMultiplier |1.60| Fallback HP; specific final profiles may override |
| Difficulty / EnemyDamageMultiplier |1.45| Fallback enemy calculated damage |
| Difficulty / ExperienceMultiplier |1.00| Original XP rate |
| Difficulty / PotchMultiplier |0.85| Regular native reward factor |
| Rune Regeneration / EnableRuneRegeneration |true| Completed victory only |
| Rune Regeneration / RuneChargesPerVictory |1| Total budget per eligible character, not per spell level |
| Rune Regeneration / RuneRecoveryPriority |LowestDepletedLevel| Also supports HighestDepletedLevel |
| Rune Regeneration / RuneRecoveryMaxLevel |4| Highest eligible spell level1–4; Full Content explicitly2 |
| Rune Regeneration / RequireSurvivingCharacter |true| Excludes defeated/incapacitated participants |
| Features / EnableCharacterBalancing |true| Character profiles |
| Features / EnableRuneBalancing |true| Base spell layer; physical runes have separate JSON controls |
| Features / EnableEnemyProfiles, EnableEnemyTargeting |true| Regular enemy profiles/targeting |
| Hall of Echoes / EnableHallOfEchoes |false| Opt-in Hall rematches in the Castle Guild. Restart required |
| Hall of Echoes / EnableHallHarpy |false| Independent first Harpy opt-in; corrected witness is 21/10. Restart required |
| Hall of Echoes / EnableHallPestRat |true| Independent Pest Rat permission; witness is B6/02 under StoryProgression |
| Hall of Echoes / EnableHallGoldenWolf |false| Experimental native Golden Wolf rematch; corrected witness is 16/02 |
| Hall of Echoes / EnableHallSierra |false| Experimental native Sierra rematch; no proven normal story unlock; developer testing only |
| Hall of Echoes / EnableHallHarpySecond |false| Experimental second Harpy; no proven normal story unlock; developer testing only |
| Hall of Echoes / EnableHallStoneGolem |false| Native Stone Golem; source-backed C9/01 witness; restart required |
| Hall of Echoes / EnableHallAbomination |false| Native Abomination; source-backed 56/20 witness; restart required |
| Hall of Echoes / EnableHallWorm |false| Native first Worm; normal unlock unresolved, developer testing only |
| Hall of Echoes / EnableNightmareEchoes |false| Separate advanced tiers for Golden Wolf, Stone Golem and Abomination; original availability still required |
| Hall of Echoes / EnableNightmareStoneRewards |true| One 25% Stone of Power offer roll after an earned Nightmare victory with no native loot; original inventory acceptance required |
| Hall of Echoes / HallUnlockPolicy |StoryProgression| UnrestrictedTesting requires EnableDeveloperTools and changes only availability, never flags |
| Combat Reforged / EnableCombatReforgedAi |true| Native RPG selection layer |
| Features / EnableWarUnitProfiles |true| Original-war commander profiles |
| Native War / EnableNativeWarRemix |true| Guarded story-war objectives |
| Native War / EnableNativeWarAI |true| Legal native war evaluation |
| Native War / EnableWarSpecializations, EnableWarTactics |true| Additional original-war layers |
| Native War / EnableWarManeuvers |true| Additional legal-candidate scoring in audited wars and Veteran drills |
| Native War / EnableTrainingVeteran, EnableTrainingRewards |true| Independent options for Veteran tactics and earned training Potch in the copied runtime |
| Developer / EnableDeveloperTools |false| Optional diagnostics/shortcuts; not needed for Guild |
| Developer / EnableHuntDebugTools |false| Keep hunt protection unavailable in ordinary play |
| Developer / ExportNativeWarResearch |false| Developer static export only |
| Combat Reforged / RunCombatSelfTest |false| Startup probe, never ordinary play |
| Native War / RunNativeWarSelfTest |false| Startup probe, never ordinary play |
| Arena / EnableWarArena |false| Retired setting; cannot revive the arena |

The final enemy factor can come from a profile, pacing or hunt policy; the fallback
is not a promise that every factor multiplies together. Custom profile priority
and exactly-once rules remain intact. Experience/hunt rewards are separate controls.
Legacy EnableBossProfiles/EnableScriptedBossOverrides are false publicly and are
distinct from newer boss-tactics JSON. Do not enable every switch indiscriminately.

## Module JSON under BepInEx/config/ReforgedNightmare

| File | Controls |
|---|---|
| characters.json / magic.json | Per-character/spell authored values |
| enemy-profiles.json | Exact-ID regular profiles |
| combat-reforged.json | Enabled; enemy AI, boss encounters, pacing, healing, sleep, EnableTeamwork and EnableArcaneGuard |
| combat-evolution.json | Enabled; formations, boss phases, additional bosses, Unites |
| combat-mastery.json | Enabled; formations, physical runes, Unites, boss cadence |
| combat-reality.json | Enabled; formations, physical runes, Pest Rat tactics |
| boss-tactics.json | Enabled; EnableExistingBosses=true, EnableMajorBosses=false |
| rpg-evolution.json | Separate character, magic, physical rune, Unite and formation toggles. Custom legacy character and spell values keep priority. |
| boss-revolution.json | Enabled; six v1.33 policies with individual Enabled switches |
| legendary-bosses.json | `EnableMistShade`, `EnableGorudo`, `EnableWormMoth`, `EnableLaterLucia`; each defaults to true |
| war-unit-profiles.json / war-specializations.json | Original commander/branch definitions |
| native-war-rules.json / total-war-rules.json | Original scenario objectives and AI |
| war-tactics.json | Enabled, EnabledWars, tactical weights/objectives |
| native-war-witness.json | Enabled=false; read-only diagnostics, never launches |
| castle-guild.json | Enabled=true, AutoRequestAcceptedContract=true, EnableFieldReissue=true in the recommended example |
| first-expansion.json | EnableExperimentalHunt=true; Sun HP/damage and VictoryBonusPotch=2500 |
| hunt-catalogue.json | All ten enabled in the recommended v1.38 example; independent Enabled and Potch, damage and unit overrides |
| hunt-guild.json | EnableSelector=true, EnableVictoryItems=true; fallback reward rules |

Other legacy boss definitions are under `BepInEx/config/NightmareRebalance`.
Setting a later module's Enabled=false removes only that layer; it is not a universal
vanilla toggle. Restart after edits. Copy only missing files when updating.

`EnableTeamwork` and `EnableArcaneGuard` default to true when absent. Set
either to false independently to opt out. Both apply only to
[the audited Normal formations and Hunts](docs/history/TACTICAL-REVOLUTION-V139.md).
Formation teamwork also requires existing Combat Reforged enemy AI.

## Party Revolution

The BepInEx **Party Revolution** section contains `EnablePartyIdentity` and
`EnableStarBonds`. Both default to true and can be disabled independently.
Identity revisions apply at startup only to bundled character rows and respect
the existing character-module toggles. They use native growth and slot
progression. Star Bonds apply only in eligible Normal battles and can be
reviewed through **Party Strategy** at the Castle Guild.
[Profiles, requirements and caps](docs/history/PARTY-REVOLUTION-V140.md).

## Optional content

Dreamer's Circuit and Thornwake Patrol are enabled in fresh v1.38 defaults.
Keep or explicitly change their `Enabled` values in any existing file. Set any
contract's `Enabled` to false to hide its acceptance. In an
older three-contract file the new rows take their bundled defaults in memory.
Existing selections, flags, overrides and fallback-item choices retain priority.
The loader does not rewrite the existing JSON. To customize a new entry, copy
that entry from the current configuration example.

Add `"EnableFieldReissue": true` to an older `castle-guild.json` to use the
local contract option. The setting is off when omitted. Open the original
party menu at an eligible hunting ground and use the on-screen prompt. It
takes a fresh contract for the current party. Contract completions still clear
on load. [Recommended Normal profile](docs/history/NIGHTMARE-CAMPAIGN-V138.md).
The earlier Lucia and final Neclord policies require `EnableMajorBosses=true`.
The v1.35 later Lucia records have their own `EnableLaterLucia` switch. All
v1.35 policies also require Normal and the existing combat AI and boss encounter
controls. Set the relevant family switch to false and restart to use the original
selector for that family. Campaign Luca tactics are unavailable.

Disable hunting with first-expansion.json's EnableExperimentalHunt=false; hide the
attendant separately with castle-guild.json's Enabled=false. Disable custom fallback
item preparation with EnableVictoryItems=false. Native drops still belong to the
game. Reporting pays nothing again. Contracts are session-only; selector preference
persistence is not campaign quest persistence. Castle Army Training has its own
opt-in and does not award commander XP. The normal-build contract uses
EnableTrainingNormalBuild plus EnableTrainingWar and EnableTrainingDefeatReturn;
all remain default OFF. The older protected-copy path is preserved separately.
The Guild lists campaign prerequisites for the four drills. EnableTrainingWar2,
EnableTrainingWar3 and EnableTrainingChallenge select the additional drills.
EnableTrainingVeteran and EnableTrainingRewards remain independent switches.
[Current save-contract limits](docs/history/ARMY-LEGACY-V152.md).

## Development-only war bridge

v1.14 adds no gameplay switch, commander reward or contract option. Its native
resource probe requires explicit unloaded batch arguments and an isolated runtime;
RunNativeWarSelfTest=true alone does not schedule it. Existing examples remain
unchanged and no user opt-ins are migrated. Live launching stays unavailable.

v1.15 adds no player-facing setting or migration. The resource lifecycle probe is
also disabled in ordinary play and cannot grant chapter-launch permission. Shared
or unknown cleanup ownership is not overridden by a JSON setting.


## v1.16 development note

v1.16 introduces no player setting or configuration migration. The native UI probe is an explicit developer-only unloaded test path, not a new menu or enabled feature. Independent skirmish launching remains hard-disabled; existing opt-ins are preserved.


## v1.17 development note

v1.17 adds no player setting, migration or changed defaults. Existing RPG/Guild/war settings are preserved; the independent launch gate is still hard-disabled.


## v1.18 development note

No player setting/default/migration added. Passive observer requires explicit private-test arguments; it does not run in ordinary gameplay. Field retention and independent launching stay hard-disabled.


## v1.19 development note

v1.19 changes no user/default settings. Dreamer and Thornwake remain disabled by default; deliberate existing opt-ins are preserved. Item labels describe conditional fallback loot, not guaranteed grants. Original purse/inventory handling and session-only quests remain.


## v1.20 development note

Boss tactics now accepts optional EnableCombatQuality (default true) for Pest Rat, both Harpy encounters, Sierra and both Golden Wolf encounters. Missing key in existing files is valid. Set false to use the base boss tactics without the combat-quality layer; all previous opt-outs still apply. Major means Lucia lus1/lus2 and final Neclord nec3, NOT Luca Blight. Actual Luca tables luc1/luc2/luc3 are not covered. Boss tactics stay Normal-only; Hard regular-enemy compatibility is separate.

## v1.50 optional complex encounters and training

`EnableHall_worm_moth` and `EnableHall_beast_rune` default false independently.
Both require original source admission and read-only completion witnesses; neither
sets story flags. Final-boss victory/return remains unverified. Nightmare is a separate
opt-in and retains native controllers, with120% HP/1.08× relative damage once.
No Luca launch option is exposed.

`EnableTrainingNormalBuild=false` preserves the historical protected-harness gate.
Explicit true selects the experimental private-flag/native-return/save-fence contract
and also requires `EnableTrainingWar` and `EnableTrainingDefeatReturn`. Scenario,
Veteran and rewards options remain separate. Never interpret a startup or fixture
as full ordinary-install acceptance. The native post-return map autosave bypasses the GSD2 save-file hook; its five flags, war and party payloads passed the tested case, but direct-write
fault handling and other outcomes remain unverified. Keep this option off for a conservative campaign.
An unsafe return requires restart/reload before saving. No commander progression or new save bytes are written.

</details>
