# Operation Ironclad — save integrity and combat validation

Follow-up: [9.0.2 S2Tower dependency integration](S2TOWER-INTEGRATION.md) includes
these focused disk repairs without transferring `.4`/`.5` gameplay acceptance
to the changed dependency build. The owner redirected the next priority to the
real walkable cut Sajah dungeon. Remaining combat/save checks stay explicit.

## Scope and build identity

Started from `ef1163fee7613b660834b5ae20b0565ef2ef6df4` and the unchanged
**9.0.1-resurrection.4** DLL:
`BC008258564B43D586E710EDEB825FFABDB3945969D6EB30CB68FBB1A3C3BDD9`.
The repair candidate is **9.0.1-resurrection.5**:
`FA836F9176806434DF52F2A5F8FFB63C701975FF6672C51A48140F6CA1B46C8D`.

Tests on 2–3 December 2026 use only the marked disposable copied game, original
native menus and normally loaded Normal checkpoints. The copied save guard
redirects campaign files locally; the native Steam API confirms Cloud is off.
The only loaded plugins are Reforged Nightmare and its private observer/guard.
No original Steam deployment, personal save/configuration edit, extra personal
backup, release or beta publication is part of this pass. Private checkpoints,
payload hashes, screenshots and traces are not publication inputs.

## Evidence matrix

| Boundary | Result | Exact scope |
|---|---|---|
| Original native save/sidecar association | PERSISTENCE PASS, unchanged `.4` | Normal save, original success callback, real file write, title/reload; canonical payload selects the exact disk snapshot |
| Earned commander XP | GAMEPLAY / PERSISTENCE PASS, unchanged `.4` | Commander Rout Standard: real victory, nine commanders awarded, native save and exact reload |
| Pre-/post-award branches | PERSISTENCE PASS, unchanged `.4` | Earlier save restores zero commanders/zero wins; later save restores nine commanders/one win; movement/Guild work on both |
| Sidecar replacement failure | FAILED before repair; MANAGED PASS after repair | Real Windows file lock reproduces backup clobbering; fixed replacement preserves both primary and previous backup |
| In-memory publication after failed disk write | SOURCE REVIEWED / MANAGED PASS | Failed sidecar write cannot publish a nonexistent durable save association; successful retry publishes the frozen snapshot |
| `.5` deterministic Release / startup | MANAGED PASS / native startup observed | Two identical Release hashes, zero production build warnings/errors; copied plugin loads and guard arms |
| `.5` existing progression load | PERSISTENCE observation | Loads the prior earned nine-commander/one-win snapshot; a new native `.5` save/reload is still pending |
| Combined tactical combat | Partial native/gameplay evidence, `.5` | Owned ordinary physical and normal magic calculations/reactions, shield break/stagger and cleanup observed; charge, multihit/AoE/counter coverage incomplete |
| Advanced optional guardian victory | GAMEPLAY PASS, `.5` | Owner-earned Sindar Plague King victory, native rewards, correct castle return and unchanged protected state |
| Battle overlay rendering | Partial RENDERED evidence, `.5` | A 1920×1080 active spell capture shows the native-style hazard/shield panel; command-window, scanner and ultrawide coverage remain unverified |

This matrix is deliberately narrower than a full-campaign certificate. Historical
Hall victories, defeat/Retry and portal evidence retain their original DLL hashes.
The accepted `.4` Pest Rat win and repeat defeat were not replayed for Ironclad.

## Native save association and earned progression

The unchanged `.4` first saved a legitimate empty progression snapshot through
the normal menu. A read-only observer recorded the original completion callback
returning true and the redirected native file write succeeding. The JSON supplied
to the native save and subsequent load produced the same canonical fingerprint.
The loaded `Current` state matched the selected on-disk snapshot, including its
save metadata. No state was fabricated to make the ledger nonempty.

The owner then completed **Commander Rout, Standard difficulty**, not the
introductory drill. The authoritative native outcome recorded the opposing
commander routed, allies remaining and five turns. It awarded and credited
**750 Potch** and updated **nine commanders** exactly once: participating leader
entries received **70 XP**, supporting entries **53 XP**. There were **zero
promotions**; this does not demonstrate a positive rank-stat bonus.

The exact native return prefix found all five protected flag arrays equal and
zero save calls before restoration. The persistent-data diff contained location
bookkeeping and elapsed play/event timers, with no reported war, character or
party record changes before the intended rewards. Native return restored saving.

A different normal numbered save retained all nine earned XP entries. Loading
the earlier pre-war save restored zero entries and zero wins; reloading the later
save restored the nine exact XP values and one win. The owner confirmed movement
and Guild reopening after both loads. No injected XP, slot-name fallback or
cross-campaign import was used. Full private fingerprints remain outside Git.

The existing startup commander-copy component check passes independently. Actual
earned values remain Recruit rank; applying promoted earned records to native
commander clones is not claimed by this run.

## Confirmed defects and narrow corrections

### Valid backup overwritten before a failed primary replacement

The old save routine copied a valid primary over `.bak` before attempting to
replace the primary. With a readable primary held open against replacement, the
write failed **after** overwriting the previous valid backup. A deterministic
temporary-file regression reproduced that failure before the correction.

`ArmyProgressionRules.SaveIndexToDisk` now writes a unique owned temporary and
uses `File.Replace` to replace a valid primary and promote its old contents as
one native filesystem operation. Invalid-primary handling retains the known-good
backup. Failure cleans only the operation's own temporary. The lock regression
now preserves both prior files and passes successful-retry checks. This is
filesystem/component evidence, not power-loss durability certification.

### Memory-only association after sidecar failure

Previously, `CommitObservedCampaignSave` updated the live index before writing
it. A disk failure could therefore make an unsaved association appear available
within the current process. The new `TryPersistPendingSave` works on a candidate
index and publishes it only after successful disk persistence. It retains the
frozen callback snapshot and existing campaign-owner guard.

Failure preserves the earned live session state, logs the specific error and
shows a short persistent warning in the existing Guild status footer. A native
save success remains a native success; no failure is falsely sent to the game.
The warning clears after a durable sidecar commit. No save schema, campaign
flags, reward formulas or save-slot association policy changed.

## Combat boundaries and remaining coverage

Source review retains an owned synchronous native action scope, exact
work/action/actor/target/turn/magic keys, deferred calculation effects and scope
cleanup. The magic wrapper classifies the inner native reaction rather than
committing it a second time. Unsupported or nested contexts retain native
behavior. Earlier fixes use the actual native remaining HP for phase thresholds.

Reaction construction occurs before rendered playback; a constructed action or
positive calculation alone is not proof of an animated landed hit. Pending
buffer/component checks do not replace genuine multihit, AoE, miss, counter,
healing, shield/stagger and charged-attack gameplay evidence. No speculative
combat balance or dispatcher changes were made to increase apparent coverage.

On `.5`, a legitimate six-character party completed Sindar Plague King at
11,440 HP through four native turns. The result credited 23,000 Potch and one
native Poison Orb, returned to the Guild position and matched the five protected
flag arrays, war and checked progression fields. Owned pack cleanup completed;
enemy-state count and pending effects returned to zero. The owner reopened the
Guild and confirmed the encounter worked.

Both observed ordinary Attack commands had matching owned calculation/reaction
keys. Four normal magic reactions were also owned; each scope retired pending
effects. Earlier unowned reactions correlated with special spell and Unite
commands, not a demonstrated failure of the ordinary physical scope. Those
unsupported paths retain native behavior; no guard was widened. Shields fell
from four to zero and the stagger state was observed. The short encounter did
not exercise a charged attack/Defend window, a multi-enemy AoE or all multihit and
counter mechanics. Observed native HP loss and healing do not identify every
modifier or establish a lifesteal effect.

The combined copied profile enables progression and the existing tactical
systems, keeps anti-overlevel scaling independent/off, and leaves cheats,
selftests, experimental defeat return, room actors and walkable dungeon gates
off. This sample is the existing **logical** Spire guardian, not a walkable
new dungeon. The owner explicitly corrected the scope after this test: the
requested feature is the real cut Sajah dungeon. `vc12` ordinary Sindar Ruins
and menu floors do not satisfy that requirement. Actual cut-map restoration
remains unimplemented; this pass must not imply otherwise.

## Warning classification

| Observation | Classification and practical limit |
|---|---|
| Riou disappears while walking under private instrumentation | Private collision-observer-group artifact: same `.4`, save and settings work after removing those two diagnostic detours. The individual hook/ABI mechanism was not isolated; no gameplay render fix is claimed |
| IL2CPP signature substitution | Loader compatibility fallback logged before Reforged loads; this is not evidence that every native signature is correct or harmless |
| Missing original `DebugMenu2` / null scripts | Native object-instantiation provenance observed; no matched no-mod control establishes a vanilla-only cause. Not suppressed |
| Character profiles 26/30 | Shiro/Kinnison source guards reject their current records and leave them unchanged. Saved fixed data alone does not explain the live rejection. No widened admission or unsupported claim of an overlapping mod |
| `JobTempAlloc` at shutdown | Unresolved allocator warning; tracked Hall resource cleanup does not establish a globally leak-free application. No broad allocator patch |

Private geometry diagnostics are now separately opt-in and absent from the
Ironclad launch. The production compatibility checks still run around observer
installation; no guard is disabled to obtain a result.

## Verification, remaining risks and recommendation

Full retained managed regressions pass, including the targeted Windows
replacement/failed-commit/retry cases. Fresh-campaign, Full Content and eight
Resurrection profile checks pass. The source publication audit passes. The DLL
has no detected personal source path or external PDB reference; two Release
builds produce the exact `.5` hash above. Git synchronization and exact-commit CI
are reported separately at delivery; local checks alone do not prove a push.

For a campaign today, prefer the supported campaign profile and keep the wider
tactical rework optional until its combined native cases are exercised. Earned
progression save association has real `.4` evidence; the `.5` disk-failure repair
still needs its normal native write/reload check. Keep unfinished scene actors,
warp and experimental defeat return off. Preserve accepted fallbacks.

Do not declare the walkable Sindar implementation complete, promise all optional
bosses are balanced, or call the full campaign certified on these results.
