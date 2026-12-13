# Features and evidence levels

## Dunan Ascension 10.0

- [Army Command](docs/DUNAN-WARFARE.md) adds explicit difficulty selection, officer advancement details, role-based XP, contract history and ten distinct objectives on two original battlefield assets. Combat orders and tactical resolution use the native game.
- [Headquarters](docs/DUNAN-GUILD.md) groups the roster, squads, doctrine, Castle Development, supplies and regional records. Purchases require confirmation and an actual native receipt.
- [Expeditions](docs/DUNAN-PLAYER-GUIDE.md) connect three local victories to a regional supply line. Only previously discovered items qualify for requisition.
- [Combat](docs/DUNAN-BALANCE.md) limits Defend recovery per defender and turn, ties healing to committed damage, and separates large ordinary monsters from bosses. Two regular roles exchange some durability for pressure.

See [evidence by system](docs/DUNAN-ASCENSION.md). The following milestones retain their original evidence levels.

### What carries over from earlier versions

| System | In the 10.0 profile |
|---|---|
| Party building | 80 character profiles, 31 spell edits, 10 physical techniques, 14 Unites and 10 Star Bonds. Compatibility checks can skip individual records. |
| RPG battles | 280 enemy profiles, 58 formation remixes, 22 guarded story-boss AI records, Shields, Stagger, Momentum, Overdrive, charge warnings and weapon perks. |
| Guild | Ten [Hunts](HUNT_GUILD.md), field bounties, 22 Original Echoes, optional Nightmare tiers, the Quartermaster and eight upgrades. |
| Optional challenges | Tower of Dunan, secret bosses and the Sindar Spire menu gauntlet. The walkable Sajah dungeon requires [S2Tower](docs/S2TOWER-INTEGRATION.md). |
| Army | Four native drills, ten skirmish objectives, Veteran options and permanent officer XP. A Standard Hold the Fort victory and exact manual reload passed on 10.0. |
| Exploration | 43 walking habitats, 76 eligible treasure items, a discovery journal and the new expedition orders. |

[Start playing](docs/DUNAN-PLAYER-GUIDE.md) · [Tested limits](KNOWN_ISSUES.md)

<details>
<summary>Historical notes from earlier versions · superseded by the guidance above</summary>

## Reforged Treasures — 9.2.0

76 source-audited consumables, growth stones, equipment/accessories and orbs are
assigned to 212 ordinary native monster records across 43 walking tables. This
represents 70 displayed monster names with regional variants, not new species.
Native drops retain priority; one shared Common/Uncommon/Rare/Exceptional roll
fills only an empty native slot. Apex rarity/affix preferences, native inventory
receipts, exact-once discovery and existing save-payload ledger snapshots are
integrated. The Guild journal and F5 treasure card conceal undiscovered names.
Managed/statistical and original-engine inventory components pass. One owner-played
ordinary Tinto victory verified admission, field journal rendering/counts and cleanup;
no extra item rolled, so live receipt and journal save/reload remain untested. Final
Codex label differs from that sample. No global HP/damage/economy multiplier changed.
[Guide and limits](docs/REFORGED-TREASURES.md).

## Homecoming final integration — 9.1.2

Charge/Defend and Overdrive forecasts no longer mutate committed state. Optional
Hall challenges with a verified owning lease can use existing advanced combat and
completion rules while retaining their native controller; ordinary scripted story
admission stays unchanged. Final owner dragon attempt verified real advanced
initialization, charge/unleash and safe zero-reward escape, not victory. Pre-/post-
award native loads restored the existing earned commander branch during this pass.
Native reaction/phase/Tower-heal/rank fixtures are explicitly component evidence.
Quartermaster supplies begin after castle upgrades (page 3); live purchase remains
unverified. Generated Guild backgrounds now survive native scene asset collection
and are explicitly released/recreated by their renderer.
[Full results and limits](docs/HOMECOMING-FINAL-INTEGRATION.md).

## Sajah integration follow-up — 9.1.1

Actual S2Tower rooms/movement/transitions and two ordinary battles were observed
on 9.1.0. A guardian-staircase native selector crash was reproduced independently
and repaired in 9.1.1. The owner then passed the guardian, next section, orb,
exit/HQ return and real No.15 save/title/reload/Guild. Only reserved tower event
bytes changed among protected arrays; war data matched. Later parts, New Game+
and broader tactical special cases remain experimental. [Evidence](docs/SAJAH-STAIRCASE-REPAIR.md).


## Homecoming — 9.1.0-homecoming.1

A separate combined campaign profile selects existing tactical systems, permanent
commander progression, all ten Hunts, 22 Original Hall encounters, optional
Nightmare, four supported training drills, bounties and Guild services. It keeps
unsafe scene/extra-war/defeat options off and requires the separate S2Tower package
for the actual walkable dungeon. Shield/stagger damage/HUD queries are now
read-only; refills occur on committed hits. Managed checks, native startup and
standalone native commander clones pass. Actual Sajah exploration and changed-DLL
save/reload remain pending. [Exact evidence](docs/OPERATION-HOMECOMING.md).


## Walkable dungeon dependency — 9.0.2-s2tower.1

The real Sajah Tower of Circulating Paths is supplied by **S2Tower 0.9.0 by
dimirkoden**, downloaded separately with its complete pack. Reforged recognizes
that exact package and its reviewed shared hooks. Combined copied startup
passes; actual exploration and New Game+ remain unaccepted together. Enter from
Sajah's cave through normal gameplay. No dependency assets are included here.
The old logical Sindar Spire remains a separate menu challenge, not the cut
dungeon. [Download, credit and evidence](docs/S2TOWER-INTEGRATION.md).

## Current v1.55 story-boss coverage

Full Content selects22 source-audited encounter records:10 BossTactics,6 Boss
Revolution and6 Legendary. Nine previously disabled records gain legal tactical
choices. The three legacy majors now require an immutable discretionary entry
command and matching battle/callback ownership. No new HP, damage or turns.
Original Luca, Beast Rune, early Neclord, scripted Moth and Rowd variants remain
outside these new activations. Hall behavior and all other systems are preserved.
[Native inventory, actual factors and risks](docs/STORY-BOSS-COVERAGE-V155.md).
Native/component-tested; no current-hash rendered story acceptance.

## Current v1.54 balance audit

Full Content Preview explicitly selects RuneRecoveryMaxLevel=2; total recovery remains
one charge per eligible survivor/victory. Native maximum charges, inns, escape/death
exclusions and reward rules are preserved. The general default4 preserves old configs.
No new content/stat changes. [Effective difficulty, all systems and limits](docs/BALANCE-AUDIT-V154.md).
v1.53 gameplay acceptance below remains historical exact-hash evidence.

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

Content counts describe implemented definitions, not individually played encounters.
Normal is the intended foundation. Optional grinding strengthens parties through
ordinary levels, weapons, equipment and repeatable rewards. A whole campaign has
not yet been certified.

| Module | Implemented content | Evidence and proposed defaults |
|---|---|---|
| Characters |80 growth/affinity/rune-slot profiles, 14 traded growth tiers in v1.40| On; native/component coverage, not all characters played |
| Star Bonds |Four optional conditional effects using original Attack, Defend, Fire Wall and Bandit Attack| Original-engine damage fixtures and rendered Guild preview. Full fights await gameplay. [Party Revolution](docs/history/PARTY-REVOLUTION-V140.md). |
| Magic |31 spell edits, seven revised in v1.34, plus healing/sleep layers| On; historical ordinary healing observed, wider interactions unplayed |
| Regular enemies |280 guarded profiles| On; Normal/Hard production-copy checks, selected historical actual encounters |
| Formations |58 remixes in original locations| On; native asset/setup coverage, full campaign unplayed |
| Formation teamwork |12 ordinary remixes and five Hunts use battle-local pressure, status coordination, caster escorts and defense matchups| On for audited Normal formations; original native selector comparisons. Full fights await gameplay. [Tactical Revolution](docs/history/TACTICAL-REVOLUTION-V139.md). |
| Defend |10% additional reduction against qualifying magical monster attacks in those encounters| Independent toggle; original Guard and original damage function verified on disposable actors. |
| Boss tactics |22 policies across eligible encounter records| Six v1.35 scripted records use the guarded Normal-mode selector. Four independent family switches. The earlier major-boss opt-in keeps its existing Lucia/final Neclord scope. [Legendary Bosses](docs/history/LEGENDARY-BOSSES-V135.md). |
| Physical runes / Unites |Ten physical techniques and fourteen Unite options| On; guarded native-tested coefficients, wider balance uncalibrated |
| Rune recovery |One missing charge per eligible survivor| On; genuine recovery observed; Escape exclusion on an earlier hash |
| Sun King's Retinue |Castle contract, Cave encounter, native rewards, report/repeat| On publicly; complete exact v1.12.2 quest accepted |
| Dreamer / Thornwake |Two native-table contracts| On in fresh v1.38 settings. Existing explicit opt-outs win. Native-tested, live quests unplayed. |
| Grand Guild Hunts |Ten original-engine optional contracts with native rewards| v1.48 Undying Watch full field-acceptance/victory/item/return/report/reacceptance passed. Sun has historical full acceptance; other eight remain native/component-only. [Current evidence](docs/history/FRESH-CAMPAIGN-V148.md). |
| Story wars |Original-engine unit and objective changes for wars 1, 2, 3, 6 and 13, plus native enemy maneuver scoring for 1, 2, 3, 6, 10, 13 and 15| On; native evaluator fixtures. Full story battles await gameplay. |
| Castle Guild |Suggestion Box attendant, paginated contracts and local party-menu acceptance| v1.48 native field acceptance and live Guild report/reacceptance passed. Exact vk07 variant 3 scope; other castle layouts not certified. |
| Hall of Echoes |21 rematch definitions; 21 optional Nightmare profiles with four growth-stone choices| v1.50 source-backed setup for all21; exact-build transformed Worm/Moth victory/return and intermediate final-boss combat/defeat are distinct. Historical v1.49: Mist Shade phase-capable fight and Rowd group victory/return passed on this DLL; other additions unplayed. Sixteen story/bonus-unlockable; three normal-locked. Historical v1.47 Golem/Abomination earned wins, native stone receipt and cross-tier returns. Wolf won on earlier candidate; final-hash fight unobserved. Hall/Nightmare default off. [Evidence](docs/history/HALL-NIGHTMARE-TRIALS-V147.md). |
| Castle Army Training |Three original war scenarios, four drills and optional Veteran tactics| Legacy copied-runtime opt-in plus a default-off experimental normal-build ownership contract. Historical tavern returns and v1.36 corridor routing are separate evidence. [Current evidence](docs/history/CASTLE-GUILD-TOTAL-WAR-V136.md). |

Current bulk coverage and honest unlock exceptions: [v1.49](docs/history/GRAND-EXPANSION-V149.md).
The Full Content Preview selects all ten Hunts; it is distinct from the conservative profile.

## Difficulty and builds

Fallback factors are enemy HP1.60, damage1.45, XP1.00 and Potch0.85. Enemy/boss/hunt
profiles or role pacing can select different final factors. These do not all
multiply together. No blanket stat increase is added for publication.

The full character module intentionally changes selected builds. The earliest
prototype's unchanged-player-stats baseline is not a description of today's
80-profile module. Independently configurable layers are documented in
CONFIGURATION.md. Native legality, artwork and story callbacks remain central.

Simulations and native fixtures do not prove every party can beat every boss
without grinding. Report unavoidable status chains, excessive length or broken
scripted phases with exact version, party and settings.

## Rune charges and inns

A charge budget goes to the lowest level below its normal maximum; higher levels
wait until lower ones are full. It never exceeds normal capacity. Escape/non-victory
gets no victory regeneration. Defeated participants are excluded by default;
support/reserve rosters are not silently given recovery. The original inn routine
already fills active-party HP and normal charges, so no duplicate generic healing
patch or unverified inn feedback is added.

## War boundaries

Story-war changes use original maps, units, animations, combat and interpreter.
Castle Army Training uses the original engine. The new default-off normal-build
contract passed one Commander Rout win/return in the copy, with a post-return native
autosave whose protected flags/war/party data were subsequently verified unchanged.
v1.52 native-entry rejection/callback fixtures passed; its genuine outcome and
restored autosave remain pending. Commander experience remains deferred.
The retired custom arena is absent from the plugin; archived pure test inputs
preserve regression coverage only.


## v1.16 development note

v1.16 adds native-tested original war header object/font/tween ownership and repeat cleanup. This is research infrastructure, not a playable or visually accepted tactical UI. See [v1.16 evidence](docs/history/WAR-UI-V116.md).


## v1.17 development note

v1.17 has native-tested integrated OPD/header sessions with ordered cleanup and re-entry, not playable skirmishes. See [scope and NO-GO](docs/history/SKIRMISH-SESSION-V117.md).


## v1.18 development note

v1.18 provides private passive field instrumentation, NOT a verified field lease or playable skirmish. Independent skirmish work is paused pending a real protected field and ownership proof. See [decision](docs/history/FIELD-CONTINUATION-V118.md).


## v1.19 development note

v1.19 improves Guild spacing, state/reward/destination text and visible failed-acceptance feedback, using the existing original frame/font/cursor. Thornwake region now reads Greenhill City area. See [hash-scoped evidence](docs/history/GUILD-POLISH-V119.md).


## v1.20 development note

v1.27 expands native combat-quality decisions to Sierra, both Golden Wolf
encounters and the second Harpy encounter. [Boss expansion and evidence](docs/history/BOSS-EXPANSION-V127.md).

v1.20 refines Pest Rat/first Harpy native action and target choices, without stat/damage changes. Corrected Lucia/Luca identity confusion; v1.21 audits Luca Blight’s three original records and HP carryover. Live Luca tactics remain unavailable. [Luca encounter audit](docs/history/LUCA-ENCOUNTER-V121.md). [Native evidence and limitations](docs/history/BOSS-COMBAT-QUALITY-V120.md).

## v1.50 complex encounter families

Worm/Moth and the multipart Beast Rune reuse original controllers, scenes and legal
attacks; 21 Hall definitions and21 optional Nightmare profiles are implemented.
New families retain original phase/command authority and exclude story endings.
The final extra-texture dependency uses its original loader/release registration.
Luca stage/private HP-view infrastructure is implemented but its gauntlet is closed.
The experimental normal-build training contract remains separately opt-in; commander
XP remains absent. [Evidence and limitations](docs/history/FINAL-ENCOUNTERS-V150.md).

</details>
