# Operation Resurrection — working defect register

Baseline: `f7badfff55de3ac6394394ae9953238352134d7f`. Created before repairs.
P0 critical; P1 high; P2 medium; P3 low. Source findings are not reproduced gameplay.

| ID | Severity / status at intake | Code / native subsystem | Reproduction and expected versus observed | Evidence / root cause | Fix strategy and regression | Live requirement |
|---|---|---|---|---|---|---|
| RES-01 | P1 SOURCE CONFIRMED | WalkableDungeonRuntime / MachiOutCom | Throw after destination writes. Expected complete safe rollback; snapshot omits m1ano/m1vno/ostep, positions and run state. | Phoenix.3–5 add writes beyond the eleven-field snapshot. | Expand transaction snapshot; expose failed restoration and keep save fence when unsafe. Test every state field and restoration failure. | Disposable native entry/return and failed transition; BLOCKED until proven. |
| RES-02 | P1 SOURCE CONFIRMED | WalkableDungeonRuntime.BeforeInit / saving | Invoke unrelated EventInit during pending warp. Expected fence retained; current code clears it before destination validation. | Unconditional MarkTransitionSettled before map identity/actor checks. | Destination/owner/actor settlement contract; unrelated init cannot release. Test stale callbacks, rejection, reload. | Genuine initialized field and save/reload required. |
| RES-03 | P1 SOURCE CONFIRMED | Dungeon placement / BGCON | No valid tile, disconnected islands, or insufficient nodes. Expected no insertion; anchor and last failed candidate can still be returned. | Search has no reachability component and no complete-placement result. | Bounded collision sampling and BFS with legal approach cells; all-or-nothing placement. Managed topology negatives; native collision survey. | Rendering/occlusion and actual traversal still required. |
| RES-04 | P2 SOURCE CONFIRMED | Dungeon actors / OPD | Enter dungeon. Expected distinct compatible objects; all four use one selected sprite. | One fp_no reused; reported Phoenix.4 log is not Phoenix.5 acceptance. | Require distinct source-backed sprite candidates or reject insertion; inspect resources, never invent IDs. | Actual appearance/animation required. |
| RES-05 | P1 SOURCE CONFIRMED | CastleRoomNpcRuntime / Guild service routing | Expanded ON, experimental room NPCs OFF. Expected all services remain accessible; vk07 specialists are removed regardless of destination availability. | Distribution and experimental gate are independent. | Main Guild service fallback, including Tower/Codex access; test all switch combinations. | Two room types plus supported hub interaction; six-room acceptance separate. |
| RES-06 | P1 SOURCE CONFIRMED, native consequence UNVERIFIED | pendingHits / native reactions | Calculate two hits for same actor/target before reaction. Expected correct effect association; dictionary overwrites previous pending effects and lacks action/command ownership. | Actor/target-only dictionary. | Establish native ACTION_DATA association and bounded scope; reject unknown associations. Test duplicate calculations, distinct hits, cancellation, nested reactions. | Passive genuine multihit/AoE trace required; no landed-hit claim from allocation helper. |
| RES-07 | P1 UNVERIFIED | DamageSetReActionData / SetMagicDamageChara | Expected correct native action semantics and timing. Current report asserts landed hits without rendered/native sequence evidence. | Metadata confirms ACTION_DATA arguments; production hooks discard those arguments. | Trace existing hook boundaries without foreign Harmony overlap; retain native behavior for unsupported contexts. | Actual normal/miss/counter/multihit/AoE/return sequence required. |
| RES-08 | P1 SOURCE CONFIRMED | ArmyProgressionRules / sidecar recovery | Lock primary while backup is valid. Expected observable failed repair and preserved backup; repair exceptions are swallowed and recovery reported writable. | TryRepairPrimaryFromBackup returns void. | Explicit repair outcome; failed disk repair loads recoverable memory but blocks writes. Deterministic locked-path tests. | Native save/write/title/reload acceptance separate. |
| RES-09 | P2 UNVERIFIED | Battle overlays / IMGUI | Expected unobscured native commands at 720p,1080p,1440p,ultrawide,4K. Rectangle tests do not establish rendered compatibility. | Phoenix.2 changes not fully rendered-accepted. | Run existing graphics previews and bounded layout checks; label launcher previews accurately. | Native battle command/magic/item/target screenshots required. |
| RES-10 | P2 SOURCE CONFIRMED | Collision candidate sampling | Expected bounded map-entry work; every candidate allocates BGCON and TSRN wrappers repeatedly. | Per-tile native object construction inside expanding search. | One owned immutable sampler per scan; hard call/tile budgets; report measurements. | Native component duration and repeat cleanup required. |
| RES-11 | P3 CONFIRMED | Documentation / build / CI | Expected exact current evidence; Phoenix.1 report is stale for Phoenix.5 and recent CI absent. | Actual clean source and installed hash verified; latest log says Phoenix.4. | Preserve historical report, add current matrix, correct status and dispatch exact-head CI. | CI is not gameplay acceptance. |

Initial managed suite, fresh/full generators and publication audit pass on the
baseline. No new live acceptance is implied. No original saves were loaded or
copied, and Steam is outside the repair deployment scope.

## Repair disposition

RES-01/02/03/06/08/10 have source fixes and targeted managed coverage. RES-04 and
unverified room placement are contained by unavailable native scene admission;
no replacement sprites are claimed accepted. RES-05 has main-hub service routing,
with rendered acceptance pending. RES-07/09 remain native/gameplay verification
gaps. RES-11 documentation is reconciled; exact-head CI is recorded separately.

RES-12 (P1, SOURCE CONFIRMED): reaction postfixes read already-updated HP but
subtract the same damage again for optional-boss phases and Surge/Riposte.
Expected threshold is actual native remaining HP; premature transitions are
possible. Removed the second subtraction after tracing the original HP write.
Actual animated phase and multihit acceptance remains BLOCKED.

See [current evidence and limits](OPERATION-RESURRECTION-REPORT.md). No source fix
or managed result promotes a feature to rendered/gameplay acceptance.

`.3` runtime / `.4` source follow-up: [normal Guild wiring, save fencing and native save/reload](NATIVE-INTEGRATION-COMPLETION.md)
now have copied-runtime evidence. Actor admission and normal in-world return remain
blocked. Actual interrupted transitions have managed coverage only; no artificial
failure or repaired-coordinate snapshot is labelled native recovery.

RES-13 (P1 diagnostic SOURCE CONFIRMED): the private map probe read a lazy chapter
singleton during boot, potentially constructing native state. An abstract Chapter
creation warning was observed; causation of the startup stall is not established.
Replaced with existing system-state reads and Main-scene gating, keeping the time
budget active. Corrected exact `.2` native retry now passes all eight asset loads
and exits normally; this does not establish the cause of the earlier stall.

RES-14 (P1, SOURCE CONFIRMED): the old portal invokes `MachiOutCom`, which only
invalidates `b_townno`. It does not enter the native map-change state machine.
The code also forces variant 1; the actual native default is variant 0 at304,536.
The replacement uses original map-change helpers, step31 and `EventGameWorkSet`
on the genuine idle interpreter, retaining native loader/cache ownership. It is
compiled and passed a private native reference entry/return with owner movement/
Guild evidence. Normal Guild handoff/fence and added actors remain unaccepted;
scene admission stays false. Flag/war/character/party comparisons match; location
bookkeeping/timers differ. Talisman/save/reload behavior remains an explicit gap.

RES-15 (P1, SOURCE CONFIRMED): comparing destination coordinates is insufficient
before injection; a stale source asset could receive dungeon edits. Require the
matching original cached vc12 source and per-variant fingerprints, rejecting any
unknown ownership. Keep full-width controller snapshot values and `b_townno`.
Settle only on a subsequent expected owned idle field, including the castle return;
`EventInit` alone never releases the fence. Native fault still requires reload.


RES-16 (P1, NATIVE OBSERVATION .3): native save and title/reload completed, but
the written progression snapshot was not selected (Current had no saved metadata
and matched no persisted snapshot). The introductory drill earned no XP, so no
XP loss is alleged. .4 binds successful frozen snapshots to complete canonical
native save/load JSON, retaining exact legacy lookup and existing owner/retention/
write-block protections. Managed and native-payload-format checks pass. Native
save/reload of .4 and an earned commander award remain pending, not accepted.
