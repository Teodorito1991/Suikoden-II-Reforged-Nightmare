# Resurrection — native integration follow-up

Later update, 1 December: [exact .4 Pest Rat results](FIRST-CONTACT-CURRENT-STATUS.md)
include an owner-earned win, repeat defeat and Retry/Guild recovery. That narrow
Hall acceptance does not accept the sidecar fix or added walkable dungeon. The
29 November integration record below retains its original scope.

29 November 2026. Baseline source `8a2659e0cdac481e80c22fb7372596652b1c16e0`.
Final source candidate **9.0.1-resurrection.4**, SHA256:
`BC008258564B43D586E710EDEB825FFABDB3945969D6EB30CB68FBB1A3C3BDD9`.
Two matching Release builds and managed/component checks; the owner deferred
the save-only native acceptance check. No .4 rendered/gameplay acceptance.

Played predecessor **9.0.1-resurrection.3**, SHA256:
`36D26B68273CEDF636D4BAFAD6F5B651DA2DC864518A58DD4A5423652580D8BF`.

**The portal wiring and native post-return save/reload passed on .3 in the copied game.
The added walkable dungeon is not complete or enabled.** The existing menu-based
Spire is a separate service and is not evidence of a walkable dungeon.

## Focused changes

- Preserved the proven native map-change adapter without modifying its logic.
- Guild selection now queues departure. It arms its save fence immediately,
  waits for dialogue/modal closure and confirmation-key release, then issues one
  native request from the existing field-input hook. Duplicate and stale requests
  cannot issue another change.
- The session records the real player position and strong field/game/system/party
  identities. Destination settlement requires native idle state and verified map
  ownership. `EventInit` by itself never releases saving.
- Because the return position is session-only, saving stays fenced while visiting
  Sindar and during return. Verified castle settlement permits normal saving;
  actual native loading retires the old session. An interrupted handoff keeps the
  fence rather than pretending coordinate restoration reverses native teardown.
- Added bounded, read-only reaction evidence inside existing production hooks for
  the copied integration run. No foreign overlapping hook, outcome injection,
  damage change, XP grant or gameplay balance change was introduced.

The menu trial requires the marked, guarded copied runtime, a dedicated launch
argument and an explicit copied configuration opt-in. Normal installations do not
gain access to an unfinished portal or dungeon from this source change.

## Evidence and remaining gates

| Gate | Classification | Actual result and limit |
|---|---|---|
| Native map transition | **GAMEPLAY (.3)** | Normal Guild entry reached the original rendered `vc12` entrance. The successful adapter's logic is unchanged. |
| Production Guild entry | **GAMEPLAY** | Owner opened the real Guild, cancelled confirmation, selected again and moved in Sindar. Source recorded one entry request. This is the copied-only integration capability, not a shipped default. |
| Production return | **NATIVE / GAMEPLAY, partial** | The private observer requested the production return API. Native return reached the captured castle position, followed by working Guild and controls. A normal in-world return interaction is still missing. |
| Save fencing | **GAMEPLAY / PERSISTENCE** | Fence covered queued departure, visit and return. One actual native save intent was refused; the original failure callback completed. Only owned idle castle settlement released the fence. |
| Native saving and reload | **PERSISTENCE** | Two copied native file writes, actual title/load, correct castle location, owner movement/Guild check, and a new unfenced session were observed. Flags, war, character and party records matched. Inventory was not reported changed in the serialized diff. |
| Location bookkeeping | **NATIVE** | Location/return-position fields and native timers changed during transitions and room travel. These were neither suppressed nor broadly restored. No byte-identical-save claim. |
| Sidecar and commander persistence | **FAILED association (.3); SOURCE / MANAGED fix (.4), native pending** | Army Progression was off in the isolated portal phase. The combined run mistakenly selected Standard introduction, not Fort Defense: natural result, earned Potch=0, XP updates=0. After a genuine native save/title/reload the sidecar contained saved snapshots, but Current lacked their metadata and did not match any of them. No earned commander XP existed to prove a loss. The .4 fix is described below; actual earned award/save/reload is still unaccepted. |
| Live destination geometry | **NATIVE COMPONENT / RENDERED, partial** | Fully initialized map: 608×736, three original objects, six events, zero person-sprite entries, five native screens. Actual walking produced 256 bounded point observations over screens 2/3/4 and 66 directional rectangle observations. The recorded clear sample cells form one 86-cell component; this is not a complete traversability or placement mask. |
| First injected interactable | **BLOCKED** | No verified destination-backed person sprite or safe imported actor-resource lifetime. Original objects/scripts were preserved. No invisible placeholder, guessed sprite or borrowed castle-asset tree was inserted. |
| Dungeon rendering/actions | **BLOCKED** | No added Puzzle, Shrine, Guardian or Portal actor is admitted. No walkable guardian victory/floor progression is claimed. |
| Optional battle ownership | **RENDERED / GAMEPLAY, partial** | The logical Spire guardian rendered through the native battle path. A normal Run returned to the Guild with zero Potch/item reward, matching protected flags/war/progression, scene/pack teardown and empty combat/pending-effect state. Pack was owned, not borrowed. |
| Optional earned victory | **BLOCKED / not observed** | The checkpoint had solo Riou. No prepared-party victory or victory payout was accepted in this pass. The reported “broken” menu was not reproduced as a launch defect: native menu selection did launch combat. |
| Reaction commits, multihits, AoE, counters | **SOURCE / MANAGED; gameplay pending** | Bounded diagnostics are prepared on the combined build. Escape did not execute player damage, so there is no new reaction-playback certificate. |
| Shields and charged attacks | **NATIVE COMPONENT only** | Guardian shield state initialized and cleared on escape. Shield breaking, charge/unleash and Defend counterplay were not played to acceptance. |
| Cancellation/rejection/interruption | **MANAGED; cancellation also GAMEPLAY** | Managed checks cover stale owner/session, duplicate requests, held confirm, cancellation, missing destination ownership and sticky interruption faults. Owner confirmation cancellation caused no launch. No synthetic interruption is presented as an actual failed transition. |
| Talisman | **BLOCKED / not observed** | No item was fabricated and no talisman route was guessed. |

## Why actor admission stays closed

The real destination does not supply the castle's person resources. A map-asset
reference is not ownership of its actor/animation dependency tree. Importing one
would require a verified native acquisition and initialization boundary, plus
cleanup after its final field consumer. Reusing the castle sprite number after
castle cleanup would reintroduce the original lifetime problem.

The live native collision probes also traverse multiple screens and use
direction-dependent points. The unloaded four-point sampler is not certified as
the actual player footprint. Observed connected cells do not establish foreground
occlusion, original trigger exclusion, or a safe new interaction approach.

Next actor gate is **one** properly owned, visibly rendered interactable with an
actually reachable approach and native exit/save/reload evidence. Do not enable
four objects together or describe the logical menu gauntlet as its replacement.

## Specific persistence correction (.4)

The prior association hashed live records when saving and again after native load
initialization. The observed reload did not select a persisted snapshot; the
changed lifecycle boundary can include runtime normalization and timer updates.
The exact mutating field was not isolated, and no lost commander XP is alleged.

The correction hashes the complete original JSON passed to `SystemSave.Save`
and `GSD2SaveData.LoadDataCore`. It canonicalizes property order/formatting but
does not omit values, metadata or arrays. Missing campaign records, malformed
payloads and duplicate keys reject association. The existing frozen state binds
only through the original successful save completion handling. Owner checks,
sidecar retention, backup recovery and corrupt-write blocking remain intact.
No native save is edited and no slot/name-based migration is introduced. An
exact legacy fingerprint can still match; otherwise progression is not imported.

Seven targeted managed cases cover complete payload identity, formatting/order,
changed currency, changed metadata, array order, corrupt/incomplete JSON and
duplicate keys. An existing original payload passes the format/component check;
that is not a native callback or reload test. The full retained suite passes.

**Pending, at owner's request:** on the .4 copied runtime, load Headquarters,
save normally, return to title and reload that same native slot. Require actual
file completion, the exact payload-associated sidecar metadata/state and working
movement/Guild with no save fence. No battle is needed for this association check.
An earned, non-empty commander award/save/reload remains a separate later gate.

## Verification and preservation

Release .4 builds in two directories match, with zero warnings/errors. Retained
managed regressions (59 Resurrection repair checks), queue/fence cases and
fresh/full/eight-repair-profile checks pass. The managed harness reports two
test-only unassigned UI capability-field warnings; the production Release does
not. Publication audit passes. These do not promote blocked gameplay gates.
Previous `.2` and played `.3` artifacts remain preserved separately.

Only the disposable copy was staged. Steam, personal configurations and original
saves were not written by this work. No added personal-save backup, beta,
installer, GitHub Release, proprietary asset or private trace was published.
