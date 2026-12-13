# Dunan warfare — Ascension 10.0

The new optional contract layer uses the established **stock field → WarChapter
→ field** transition. It does not launch a new chapter manager, fabricate an
EVENTCON, reconstruct a battlefield, or use the archived resource-only
`NativeSkirmishSession` as a live battle owner. Original maps, units, animations,
commands, damage resolution, AI candidate enumeration and ending callbacks remain
in the original engine.

## What the audit found and changed

- Five later custom enum aliases were missing from admission and Veteran audit
  switches. Depending on the alias, they could audit War 1 while requesting a
  different source war. `TrainingWar.NativeWarFor` and `Skirmish` now provide one
  mapping for selection, source audit, Session ownership and Veteran admission.
- The ten old definitions were largely escalating attack/defence/Critical copies.
  The stable contract IDs now describe actual rout, escort, position, survival and
  deadline conditions. Blanket Critical additions and +4/+5 stat piles are gone;
  the strongest authored enemy adjustment is +2 ATK/+1 DEF.
- Old War 6/13 custom aliases no longer expose an unaccepted late-war return path.
  They use original War 1/2/3 families, whose transitions have previous real
  battlefield/return evidence. Standalone late-war training remains unavailable
  until original story-completion and safe-return evidence exists. No story war
  or archived research definition was removed.
- Standard custom contracts receive bounded scenario-specific preferences over
  original legal AI candidates; Veteran strengthens those preferences. Existing
  global AI configuration switches remain authoritative. No extra move, attack,
  hidden reinforcement, outcome injection or RNG-consuming forecast is added.
- Authored enemy variations no longer depend on Army Progression or Directives
  being enabled: the existing war-copy cache can arm for its own accepted custom
  contract. Progression/AI opt-outs otherwise retain their own behavior.
- A genuine new campaign can replace native owners without loading a numbered
  save. Field ticks reuse the existing `NativeLoadCompleted` fresh-data/party/
  private-array ownership proof to retire stale mod fences. It never restores an
  old snapshot over a new campaign or disarms by display name.

## Ten authored contracts

The old IDs and Drill numeric IDs remain stable. Their names and tactics change.
War 1/2 share the Mercenary Fortress battlefield artwork; War 3 uses Muse Plain.
These are ten objective contracts over **two original battlefield assets**, not
ten newly created maps.

| Contract | Original source | Actual completion rule | Enemy personality | Base spoils |
|---|---|---|---|---|
| Border Clash | War 1 | Rout the enemy commander by turn 24 | Aggressive | 1,800 Potch / 2 Commendations |
| Hold the Fort | War 2 | Hold through 8 complete turns with at least two squads, or rout the commander; no fort breach | Objective pressure | 2,200 / 3 |
| Muse Breakthrough | War 3 | Rout two escorts and bring allied command to x4–6/y1–3 from turn 4; commander rout is an alternative | Defensive screen | 2,800 / 4 |
| Eight-Turn Offensive | War 1 | Rout the commander by the last check in turn 8 | Aggressive | 3,200 / 4 |
| Break the Screen | War 3 | Rout four escorts, or their commander, by turn 24 | Support | 3,400 / 4 |
| Vanguard Hunt | War 1 | Rout two escorts, or their commander, by turn 20 | Flanking | 2,600 / 3 |
| Bastion Counterstroke | War 2 | Keep the fort unbreached, then rout command during turns 6–14 | Attrition | 3,800 / 5 |
| Commander's Stand | War 3 | Hold through 10 complete turns, rout two escorts and retain three squads; commander rout is an alternative | Commander hunter | 4,000 / 5 |
| Twin-Blade Raid | War 1 | Rout two escorts, or their commander, by turn 7 | Flanking | 3,600 / 5 |
| Dunan Grand Trial | War 3 | Rout four escorts **and** command while retaining two squads, by turn 30 | Commander hunter | 6,000 / 8 |

A survival condition requires `native turn > completed rounds`: merely entering
turn 8 does not count as surviving the whole eighth round. Deadline routs can
succeed during their final permitted native turn, never afterward. Rout counts
come from original UNIT_TYPE slots; opening a menu or constructing a scenario does
not satisfy them. The controller does not mutate unit flags.

Fort breach has native priority, including when an enemy command routes at the
same time. Losing allied command or all allied squads follows the audited native
loss ending. Missing command identity, incomplete/duplicate slots and invalid
coordinates retain original outcome processing. A missed objective/deadline ends
through the original normal withdrawal path **without** training spoils.
Routing command too early in Counterstroke or before the required escort work in
Grand Trial ends without a contract payout; the preparation screen states those
conditions. The defeated native command is never resurrected to prolong a drill.

All original active allied squads in a supported custom contract receive ordinary
player control at the already verified native control step. Historical story
forces are retained. This is not arbitrary deployment of recruited commanders or
support officers; no recruitment or story-war assignment is invented or changed.
Current roster/doctrine/stance/synergy interfaces remain the supported army choices.

## Native ownership and completion

Admission checks the selected source's original completion flag (War 1 A9/40,
War 2 AA/02, War 3 0C/80), script/map/roster identity, current idle castle owner,
normal compatible difficulty, no outstanding Hunt, menus/input release and no
pending save. Full native WarChapter initialization runs normally.

The custom controller arms only inside its own committed session and original
WarChapter with verified map/command identity. War 3 additionally checks its native
routable Solon Jhee record, index 61/NameId 143. The northern-passage coordinates
come from the existing audited War 3 objective, not an invented map route.

A contract decision selects only existing audited normal/loss ending numbers:
War 1/3 normal 1, loss 3 with stock Game Over; War 2 normal/evacuation 4, native
allied loss 1 without Game Over. Original warmain, event interpreter, casualty,
cleanup, chapter transition and map initialization callbacks still execute. The
controller does not call an ending directly or skip its callbacks. Story wars
without the exact training Session remain outside the controller.

The existing five-array fork and save fence stay intact. Permanent training
casualties retain the established retreat conversion. Only the exact native
post-teardown field prefix can restore campaign flag ownership. Full protected
records must match the pre-entry snapshot, except already audited timers/location
bookkeeping and the specifically restored native subcommander table. Unknown
changes block rewards/re-entry and keep the save fence until a real load/new owner
is proven. A successful launch is not a successful return.

Only verified objective victory + original successful native result/ending +
unchanged campaign return can award Potch, XP, Commendations or contract history.
The Session is consumed before payout, so repeat field ticks cannot pay twice.
Withdrawal, defeat, initialization fault or ambiguous return pays nothing. Existing
native purse caps remain authoritative. Veteran adds the existing 35% Potch bonus;
fulfilled directives retain their existing bonuses. No reward comes from a selector
fixture or a menu visit.

## Commander progression and carryover

The existing source-backed disposable `WAR_CHARA_TYPE` copy seam remains in use
for both training and original story wars. Progression modifies the in-battle
copy, never original definitions, recruitment or saved native character records.
Enemy source pointers are excluded. Existing supported active-ability delegates
must all exist before a modified copy can replace the source.

| Rank | XP | Rank-only native bonus |
|---|---:|---|
| Recruit | 0 | Original base |
| Lieutenant | 100 | +1 ATK |
| Captain | 250 | +1 ATK / +1 DEF and doctrine ability |
| General | 500 | +2 ATK / +1 DEF and doctrine support benefit |
| Marshal | 900 | +3 ATK / +2 DEF and full doctrine |

Vanguard, Bulwark and Tactician retain different native abilities/support benefits.
New UI helpers show the actual next promotion and implemented bonuses instead of
unexplained internal SP identifiers. Standard surviving leaders earn 70 XP;
Veteran surviving leaders earn 110 before directives. Supporting officers receive
75%. War College now applies its advertised 25% experience bonus once per distinct
participant's actual role in both training and supported story-war awards. The old
runtime loop gave supporting officers a flat leader bonus, could pay duplicate
entries repeatedly, omitted promotions from its summary, and never applied the
advertised bonus to story wars. The bonus is now calculated before XP/promotion
accounting; duplicate roles and overflow are covered. No unrelated stat multiplier
or additional currency was introduced.

One person appearing as support and leader is now rewarded once at their strongest
actual participation role, independent of native enumeration order. The old
99,999 sidecar XP ceiling is removed; only integer overflow is saturated. Native
stat/ability limits still apply. Contract victory counts, Veteran victories and
best completion turns are optional deep-cloned fields in the existing associated
campaign ledger. Old/missing/null fields initialize safely; earlier saves retain
earlier records. The copied runtime's records are never imported into Steam.

## Evidence boundaries

- The stock War 1/2/3 entry/return, first four drills, earned Commander Rout
  progression and save-branch behavior have historical real gameplay evidence.
- New objective logic, malformed state rejection, bounded AI score preferences,
  record branch isolation and XP role/overflow handling have targeted managed
  tests. These use synthetic armies and are not earned tactical victories.
- Original script, source roster and map fingerprints remain required at runtime.
  New native component checks are reported in the integrated 10.0 verification.
- No independent chapter-resource framework, new native map, freely deployable
  officer roster, live War 6/13 training acceptance or ten owner-played custom
  victories is claimed by this document.
- The protected 10.0 build passed [Hold the Fort on Standard](DUNAN-ASCENSION.md#live-checks).
  The player held for eight complete rounds. With enemy command still standing,
  the turn-nine check selected victory. The original castle return, payment,
  nine promotions and reloaded record were verified. This covers the survival
  route only. Veteran, the other nine contracts and fresh story-war carryover
  have no new live result here. Experimental defeat redirection remains off.

The final integrated build report distinguishes managed/native/rendered/gameplay
and persistence evidence. No Steam installation or public playable release is
part of this development assignment.
