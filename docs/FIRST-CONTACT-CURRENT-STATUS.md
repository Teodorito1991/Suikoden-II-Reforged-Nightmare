# First Contact — current Pest Rat gameplay results

1 December 2026. The supplied v1.41 assignment predates the current source.
It must not roll back later accepted Hall, Hunt, RPG or Army Training work.

Current gameplay source: `c1b69742169a070697a0db7080fc1fb2abbea9ac`.
Unchanged DLL: **9.0.1-resurrection.4**, SHA256
`BC008258564B43D586E710EDEB825FFABDB3945969D6EB30CB68FBB1A3C3BDD9`.
No new gameplay build was required for this attempt.

## The original experiment already happened

The [v1.41 record](history/HALL-FIRST-CONTACT-V141.md) documents a real Guild
launch, rendered Pest Rat/Riou, native turns, damage and effects, an earned win,
native rewards and castle return. A second entry produced an earned defeat and
stock Game Over. Its save/Retry questions were still open at that stage.

The [v1.42 record](history/HALL-SAFE-RETURN-V142.md) subsequently documents two
consecutive earned wins, actual Potch credit and Poison Orb receipt, original
position/flag/war/progression checks and resource cleanup. Defeat/Retry/re-entry
was also observed. These records retain their original hashes and limits; none
certifies the substantially later `.4` DLL.

## Initial copied-runtime startup attempt

The current DLL was staged only in the existing marked, isolated copy. An existing
Normal headquarters checkpoint was staged; no combat stats or equipment were
edited. The copied profile selected supported Original Hall
content; unsafe room/dungeon, selftests, debug protection and developer tools
remained off. No ordinary-production configuration was enabled by this test.

The initial private observer queried `GRChapterManager.GRInstance` at the
launcher. That singleton getter attempted to instantiate abstract `Chapter` and
logged errors before any campaign or Hall request. This is diagnostic evidence,
not a Pest Rat resource failure. The private observer was corrected to find an
existing `GRChapterManager` scene object, returning null when absent. Reserved
Harmony targets and the compatibility check before/after observer installation
were preserved. The gameplay DLL was not changed.

The corrected process loaded `.4`, armed the copied save guard, confirmed Cloud
off through the native API and rendered the original intro/title menu without
those abstract-Chapter errors. No compatibility guard was bypassed. Native mapped
test inputs and desktop input did not select Continue; the title returned to its
attract movie. At the recorded checkpoint: native campaign loads=0, save calls=0,
file writes=0, battle started=false. A normal owner field load was requested.

**That initial attempt was startup/observer evidence, not a Hall battle.** Its
unresolved execution boundary was normal title-to-campaign loading via unattended
input. No battle, resource-consumer or return failure was reproduced in this run.
Do not fabricate field ownership, call internal load routines with invented state,
inject a result or disable safety guards to replace the missing loaded context.

## Subsequent owner-played acceptance on the unchanged DLL

The owner loaded the copied Headquarters save through the original menus, talked
to the existing attendant and selected **Pest Rat / Original Echo**. The first
trial rendered the original monster at 5,200 HP, executed native attacks and damage,
and ended with the original victory handler. The log observed monster HP changing
from 5,200 to 3,865 and a native attack consuming `rat` pack record 1.

The earned victory credited **20,000 Potch** under this profile and added one
**Poison Orb** through native loot processing. This is an observed receipt, not a
guaranteed drop promise or a new payout. It returned to the captured Guild position
(232, 240); the owner reopened the Guild. All five protected flag arrays, complete
war data and the checked progression fields matched. Expected differences included
HP, EXP, finishing-hit data, inventory/currency and native timers. Both the owned HD
scene and owned pack completed their guarded teardown.

A second selection in the same session acquired the native scene and pack again
and rendered Pest Rat. This fight ended in a genuine **defeat**, not another win:
native chapter result 2 led to **GameOverChapter**, awarded zero Potch/items and
completed owned cleanup. Protected flags/war/checked progression again matched.
The screenshot captured the original rat actor and live attack effects. The
released trial's combat state was retired through its existing scoped cleanup.

The owner then chose stock **Retry**. A new Headquarters map owner initialized,
the attendant was inserted, and the owner confirmed movement and Guild access.
There were **zero file writes during either battle**. Retry then caused **one
native autosave**, traced at `MachiMain` step 14 to copied `gsd2/Data0`; the file
changed by step 16. This is consistent with the previously traced stock Retry
path. It must not be described as a session with no saves. No write targeted an
original save. This run did not decode/compare that autosave's entire payload.

Bounded reaction diagnostics observed ten owned physical calculation scopes over
the two fights, and zero pending Reforged effects at scope cleanup. No magic
reaction was recorded. This demonstrates actual execution of those hooks, not
full correctness of every optional combo, multihit, AoE, counter or charge effect.
The copied profile had Army Progression and True Nightmare rework OFF; this is
neither earned commander-persistence nor combined tactical-rework acceptance.

No gameplay fix or new DLL was needed. Compatibility guards were retained. Native
logs still include missing-script warnings for original debug objects, the
interop signature-substitute warning, and fail-closed character-profile warnings
for records 26/30. A JobTempAlloc remaining-allocation warning also appeared at
normal shutdown. Their cause was not attributed or suppressed, and no whole-game
error-free or leak-free claim is made. Neither battle had a reported render/control
failure. The verified cleanup claim is limited to the tracked Hall acquisitions.

## Required evidence, separated by build

| Question | Historical evidence | Current `.4` attempt |
|---|---|---|
| Real Hall-triggered Pest Rat launch | YES, v1.41 onward | **YES**, two owner-selected native entries |
| Actors, animations, turns and damage | YES, original rendered combat | **YES**, owner gameplay, live native damage/pack consumption and screenshot |
| Earned victory | YES | **YES**, first trial |
| Castle/Guild return | YES | **YES**, captured position and Guild reopened |
| Earned defeat / stock Game Over | YES | **YES**, second trial; Retry and Guild recovery worked |
| Protected campaign state | Compared flags/war/progression matched in cited runs; v1.42 resolved matched Retry autosave questions | **Matched at both outcomes**; legitimate HP/EXP/loot/timer changes allowed; later Retry autosave was not fully decoded in this run |
| Repeat encounter | YES; v1.42 includes two wins without reload | **YES**, second entry and teardown; second victory **not observed** |
| Owned versus borrowed resources | Owned pack/scene used in rendered historical trials; borrowed preservation separately component-tested | Both live trials owned `rat` and their scene slot; no new live borrowed-cache case |
| Cleanup after actual teardown | YES historically | **YES**, both trials; re-acquisition and scoped defeat-state retirement observed |
| Actual earned reward | Native payout/Poison Orb; no supplemental Hall payout | **20,000 Potch + one Poison Orb**, first win; zero on defeat |
| Enable for ordinary gameplay on this evidence alone? | Historical opt-in acceptance is build-specific | No defaults/install changed. Pest Rat Original's sampled loop passed; not certification of every Hall entry or all v9 systems |
| Current hash / tests | Historical hashes in linked reports | Unchanged `.4`; deterministic Release and managed/profile checks plus the specific rendered/owner outcomes above |

## Reusable implementation and resource boundary

`HallFirstContact.RequestCore` validates real Guild/map/system ownership, Normal,
source/availability and compatibility. It retains one Trial owner, loads an
audited native table/formation and leases the native pack through `HallPackLease`.
The normal battle request keeps `SYS_WORK.battle_no == -1`. Original combat and
victory processing remain authoritative; reporting adds no second payout.

The cleanup path waits for native release, chapter destruction, absent battle
work and the recognized field or Game Over destination. It then unloads its
owned HD scene, releases the exact owned pack and its table acquisitions. A pack
present before acquisition is borrowed and is not removed. Unknown partially
dispatched consumers stay pinned rather than being guessed safe to destroy.
These are current source boundaries, not freshly exercised native outcomes.

## Remaining scope

The First Contact primary objective is demonstrated on this DLL: real battle,
earned victory, native rewards, correct return and repeat entry. The repeat ended
in defeat and verified stock recovery. A second victory, live borrowed-pack case,
full Retry payload comparison, magic/AoE/counter playback and the independent
sidecar association fix remain outside this acceptance. No more battles were
requested in this pass. Do not replay all 22 bosses or create another loader
milestone on the strength of these remaining limits.

The original Steam installation, personal saves/configurations and accepted DLL
fallbacks remain untouched. Private observer code, saves, assets, screenshots and
raw traces stay outside Git. No release, installer or playable beta is published.
