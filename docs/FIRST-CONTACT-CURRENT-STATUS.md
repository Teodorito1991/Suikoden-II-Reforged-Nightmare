# First Contact — historical completion and current regression limit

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

## Current copied-runtime attempt

The current DLL was staged only in the existing marked, isolated copy, using an
existing healthy six-character Normal headquarters checkpoint. Its stats and
equipment were not changed. The copied profile selected supported Original Hall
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

**This is startup/observer evidence, not a current-hash Hall battle.** The exact
unresolved execution boundary is normal title-to-campaign loading via unattended
input. No battle, resource-consumer or return failure was reproduced in this run.
Do not fabricate field ownership, call internal load routines with invented state,
inject a result or disable safety guards to replace the missing loaded context.

## Required evidence, separated by build

| Question | Historical evidence | Current `.4` attempt |
|---|---|---|
| Real Hall-triggered Pest Rat launch | YES, v1.41 onward | NOT OBSERVED; no field loaded |
| Actors, animations, turns and damage | YES, original rendered combat | NOT OBSERVED |
| Earned victory | YES | NOT OBSERVED |
| Castle/Guild return | YES | NOT OBSERVED |
| Earned defeat / stock Game Over | YES | NOT OBSERVED |
| Protected campaign state | Compared flags/war/progression matched in cited runs; v1.42 resolved matched Retry autosave questions | No campaign loaded; not a battle isolation test |
| Repeat encounter | YES; v1.42 includes two wins without reload | NOT OBSERVED |
| Owned versus borrowed resources | Owned pack/scene used in rendered historical trials; borrowed preservation separately component-tested | No Hall acquisitions in this attempt |
| Cleanup after actual teardown | YES historically | NOT OBSERVED |
| Actual earned reward | Native payout/Poison Orb; no supplemental Hall payout | NOT OBSERVED |
| Enable for ordinary gameplay on this evidence alone? | Historical opt-in acceptance is build-specific | NO new enablement or certification |
| Current hash / tests | Historical hashes in linked reports | Unchanged `.4`; deterministic Release and managed/profile checks previously passed; current startup only |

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

## Next bounded check

Load the prepared copied headquarters checkpoint through the original Continue
menu. Talk to the existing Guild and select Pest Rat / Original Echo. Attempt one
native victory and return, then a repeat. Only after entry works should defeat
and exact reward/flag/resource evidence be assessed. No new loader experiment,
boss catalogue, version rollback or artificial outcome is required.

The original Steam installation, personal saves/configurations and accepted DLL
fallbacks remain untouched. Private observer code, saves, assets, screenshots and
raw traces stay outside Git. No release, installer or playable beta is published.
