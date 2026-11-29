# Operation Resurrection — repair result and acceptance gates

Current integration follow-up: [9.0.1-resurrection.4](NATIVE-INTEGRATION-COMPLETION.md).
The `.2` record below is preserved with its original hash and acceptance scope.

## Current follow-up — 29 November 2026

Development **9.0.1-resurrection.2**, DLL SHA256:
`22709D5678AA66DA73E130E376EBA91F2623D4A9BA3015EC3BB7156366A38C95`.
Two Release output directories match; zero warnings/errors. Retained managed
suite and 34 repair checks pass. No Steam installation or playable release.

**A real native castle → Sindar → castle reference round trip passed on this
hash. The walkable dungeon's added interactions are still unavailable.**

### Root cause and correction

The original `MachiOutCom` call only writes the invalid-town marker; it does not
request map loading. Old portal code changed coordinates while remaining at field
step 20. It also forced variant 1 and assigned native cache-owner fields itself.
The replacement follows original force-change preparation and step 31, uses the
existing field interpreter's `EventGameWorkSet`, preserves native cache ownership,
and records the actual player position for castle return. It neither fabricates
command bytecode nor calls `MachiInit` to force success.

The corrected unloaded probe completed all eight original map loads in 2,991 ms
on this DLL and exited normally. The native map table resolves `vc12` to area 2/
town 11, default variant 0, arrival 304,536, render map 0. Original asset bounds
agree. Metadata alone was not used as route acceptance.

### Genuine reference execution

A private observer in the marked copied runtime invoked the adapter on a normally
loaded idle headquarters field. Native progression included step31 → step32 and
native asset/scene initialization. The same `MACHICON` remained owned; `EVENTCON`
and map asset identities changed. The real `vc12` map and player rendered at the
native arrival, source-cache provenance matched, and the original adapter returned
to `vk07` variant3 at192,240. Native scene screenshots were inspected locally;
no original assets or screenshots are uploaded. The owner then walked, opened the
Guild and closed it successfully. No boss, battle or dungeon node was injected.

Before/after snapshots at Sindar and at the castle matched all five protected flag
arrays plus war, character and party records. The full game-data diff contained
`s_area_no`, `s_town_no`, `s_x`, `s_y`, play time and event timers. These location
bookkeeping fields were not restored or suppressed. Their downstream save/reload
and talisman behavior is not separately accepted; do not claim byte-identical
campaign state or zero transient native writes. One ordinary autosave wrote to
the copied save tree during the reference. Further normal writes occurred while
the owner checked controls. No original save path was written by the test.

The first entry reached Sindar but the private observer read an already-released
castle asset's name, stopping automatic return. The corrected route observer
completed the second run. An auxiliary map-snapshot observer still logged two
`Object.name` exceptions at the transition boundaries; those originated in the
private diagnostic, not the production adapter. Its private guard is corrected
for future runs. This is not an error-free whole-application certification.

### Remaining gates and preservation

The reference invokes the production adapter directly from the private observer;
it does **not** accept the normal Guild dialogue handoff, production warp save
fence, four added actors, footprint/occlusion, puzzles, guardian combat or floor
progression. Native default arrival is a reference entrance, not approval of a
four-node layout there. Both native scene admission gates remain false.

Graphical launcher previews still recorded zero GUI repaints/screens despite
frame/cursor/font loading. Normal loaded-field Guild opening now has owner evidence,
not blanket visual acceptance of every new service page or battle overlay. Native
combat/persistence acceptance of the wider repair remains pending. Earlier stalled
processes ended normally; no force-close was performed.

The original plugin hash remains `449A…1A4` (latest observed startup Phoenix.5);
personal configuration was not edited. One native save differs from the old
42-file manifest after intervening owner Steam use. Do not report full equality
or restore it. No personal saves were used for the protected reference. The
preceding `.1` hash `EC55…EF39` remains preserved separately with its historical
castle-door observations; the earlier wrong manual village slot was corrected.

Next gate: safely owned in-world interaction resources and actual traversable
placement, then production Guild entry/return and saving. Do not reopen the
walkable dungeon merely because the reference route now works.

## Preserved earlier repair record — `.1`

The following records the earlier state and is superseded by the follow-up above
where startup/probe availability or current hashes differ.

28–29 November 2026. Baseline `f7badfff55de3ac6394394ae9953238352134d7f`.
Development candidate: **9.0.1-resurrection.1**. DLL SHA256:
`EC55A2DC02F8C5D952C7DFDA3C051BB4FA0DB5760D9E9DE82D5A133A4284EF39`.

**Decision: source repairs completed; native gameplay acceptance remains BLOCKED.**
This candidate is not installed in Steam and is not a public beta. No new content,
encounters, balance multipliers or campaign progression systems were added.
Historical acceptance remains attached to its original DLLs.

## Verified starting state

The authoritative working tree and remote main matched the baseline with no local
changes at intake. The five requested Phoenix diffs and affected implementations
were reviewed; the old Phoenix report is retained as historical evidence.
The installed plugin hash is
`449A85F79DA989E9A608F0AF806E0B8D7D67842D30FDEF86AE0DAC646E92E1A4`;
its latest existing startup log labels it Phoenix.4. The repository was Phoenix.5.
The README's installed-v1.55 claim was therefore stale.

The installed personal configuration selects Army Progression, expanded castle
NPCs, True Nightmare Rework, experimental Sindar warp, training defeat return,
Normal-build training and the Original Hall roster. Experimental room NPCs,
anti-overlevel scaling, developer tools and selftests are off. These selections
were inspected, **not edited**. All 42 original save/config/plugin manifest entries
remain byte-identical. No personal save was loaded, copied or backed up for testing.

## Repairs

| Issue | Change | Acceptance limit |
|---|---|---|
| RES-01/02: incomplete rollback and premature fence release | Snapshot now includes m1ano/m1vno, ostep, px/py and pending snap. Preparation failures restore coordinates; rollback failure or a thrown native transition retains the save fence and requires an actual reload. BeforeInit no longer settles a warp. Settlement requires matching destination, initialized owner and usable field. Run initialization is removed from speculative entry. | Managed coordinator coverage; no claim of reversing native scene/resource teardown. Native scene admission is unavailable, so no new unsafe warp is attempted. |
| RES-03/04: guessed or partial placement; duplicate sprites | Bounded connected-component planner requires a supplied valid start, legal talk-approach cells and a complete plan. It rechecks reachability with placed actors blocked. No fallback anchor or failed last candidate. Dungeon requires four distinct source-backed sprite IDs; no sprite import or guessed IDs. | Native footprint, foreground, trigger ownership and appearance are unverified. Both portal and on-foot injection remain unavailable. |
| RES-05: specialist accessibility depends on experimental NPCs | Main Guild adds paginated Codex, Quartermaster and Sindar/Secret Trials routes. Existing first five service indices remain stable. Logical Spire and Tower access do not depend on room-NPC switches. | Managed navigation/routing passes; new service page has no rendered acceptance. Six-room placement is unavailable pending per-variant access and sprite validation. |
| RES-06/07: actor/target-only effects and incorrect reaction evidence | Pending effects now bind work/action/actor/target/turn/type within the synchronous original physical or normal-magic invocation. Magic witnesses the action returned by original GetActionData; it never allocates one for identification. Finalizers discard unconsumed effects. Nested, changed-command, foreign work/action and unsupported contexts retain native behavior. Storage is bounded. | Buffer/component tests and static original call-order inspection; final combined native hit/miss/counter/multihit/AoE playback is unverified. Unknown contexts do not receive the optional combo/effect layer. |
| RES-08: silent sidecar repair failure | Repair returns success/error, validates backup payload, uses an owned unique temporary, preserves backup, reports in-memory recovery and blocks ledger writes if primary repair fails. Existing runtime logs the note and honors WriteBlocked. | Real temporary-file lock, replacement failure and retry tests pass. No native campaign save/write/title/reload test on this candidate. |
| RES-10: per-candidate native allocation | One scan-owned BGCON/TSRN set with bounded sampling/cache replaces per-tile construction; no pointers cached across scenes. | Component work budgets only; no measured map-entry/GC improvement claim. |
| RES-12: double-subtracted HP at reaction postfix | Superboss/Guardian phase checks and player Surge/Riposte read the native-updated HP instead of subtracting the same damage again. Physical reaction hooks use the native resolved return amount; nested magic uses that inner method once, preserving its magic classification. | Source/native-method inspection, not a live phase-transition or fairness certificate. |

Native reaction construction precedes animated playback. It is not a player-earned
landed-hit observation. In particular, these changes do not certify every special
command or animation. Required follow-up is one representative ordinary physical,
multihit/counter and AoE sequence on the combined build, then a Shield/Charge and
optional-boss phase sequence. No boss marathon is required.

The documented 2.25x/2.75x cap remains at the existing bonus-composition boundary.
Shield, Stagger and downstream encounter/hazard modifiers can change that result;
it is not an absolute final-damage cap. No arbitrary global nerf was added.

## Read-only native map findings

An explicitly marked unloaded copied runtime loaded original vc12, vk01, vk02,
vk03, vk04 and vk05 assets. It observed 11 vc12 event variants. Variant/map 1 has
native dimensions 1216 by 1280, four original event objects, eight event records
and no special-collision rectangles. The unloaded vc12 asset exposed no person
sprite entries; initialization could populate additional runtime state, so this is
**not proof that the live map has no sprites**.

A provisional four-point footprint scan on map 1 made 3,760 original collision
calls across 256 positions; 158 returned clear. This proves those point-method
calls executed, not player traversal, correct footprint or visibility. Maps 0 and
3 raised native exceptions in this incomplete collision context. The inspection
stopped at its event budget before recording vk07/vk08. None of these observations
certifies a portal destination, vanilla triggers, native exits, or six-room access.
No vanilla event scripts were suppressed or deleted to manufacture safety.

A later headless copied launch installed the intermediate repair hooks and logged
plugin startup without a compatibility rejection, but stalled before fresh probe
output. It has no visible window. Its normal quit marker has not completed; no
force-close was performed. That startup hash differs from the final candidate and
is not exact-build acceptance. The final DLL is not substituted into a running game.

## Evidence matrix

| Check | Result | Meaning |
|---|---|---|
| Clean Release, two output directories | MANAGED PASS | Zero warnings/errors; identical DLL SHA256; source revision stamp excluded; no embedded private debug path. |
| Complete managed suite + 34 repair checks | MANAGED PASS | Existing catalogues/leases retained; locked-backup recovery, fence failure/reload, topology, navigation, bounded action buffers. |
| Fresh/full and eight repair profiles | MANAGED PASS | Configuration generation, scene separation, explicit opt-outs, checksums and no overwrite; not runtime combination acceptance. |
| Publication audit | MANAGED PASS | Source hygiene only; no assets, saves, private traces or DLL uploaded. |
| vc12 and five castle asset loads/point calls | NATIVE COMPONENT PASS, partial earlier probe | No campaign/field initialized; incomplete survey, not final-build gameplay. |
| Final-build native production audit | BLOCKED | Stalled copied startup must end normally before another run. |
| Guild previews at 1280x720, 1920x1080, 2560x1440, 3440x1440, 3840x2160 | BLOCKED | Existing harness refuses another launch while copied game remains alive. No new screenshot is claimed. |
| Native battle overlays, normal fight, multihit/AoE, Tower/Guardian | BLOCKED | No genuine disposable campaign interaction executed in this pass. Layout/source checks cannot certify native menu clearance. |
| Native save/title/reload with sidecar progression | BLOCKED | No native campaign save write or load performed. Disk tests are not PERSISTENCE PASS. |
| Dungeon/room traversal, warp/return, subsequent save/reload | BLOCKED | Missing footprint/sprite/trigger/return evidence; scene admission stays unavailable. |
| Original files | Verified unchanged | All original manifest hashes match; no Steam deployment or configuration edit. |

## Profiles and next acceptance

`tools/prepare-resurrection-profiles.ps1 -OutputDirectory <new-directory>` creates
A supported Full Content, B combined optional gameplay, C dungeon-only / room-only
experiments, and four D module opt-outs. It never installs or overwrites settings.
A leaves newer optional v9 combat/progression switches at their explicit defaults;
B deliberately opts into their integration test. C currently tests safe refusal,
not a hidden backdoor around scene admission. Anti-overlevel scaling, developer
cheats, selftests and experimental defeat return remain off in these profiles.

After the stalled copied process ends normally: run the final DLL's native audit,
then graphical previews, then representative disposable combat and native sidecar
save/reload. Only after those pass should installing this repair candidate be
considered. Native scene work additionally needs a real loaded map witness and
verified sprites; until then use the main Guild's logical Spire.

CI must be checked for the source commit that contains these fixes. An Actions
workflow and repository execution permission were active at intake; the lack of
recent runs alone does not identify a cause. Exact-commit dispatch/result is
recorded in the delivery receipt; no unrelated older green run counts as proof.
No GitHub Release, beta archive, assets or visibility changes are authorized here.

## 29 November continuation

The earlier hidden process had ended before resuming. The original separate-desktop
harness was used for a 1280x720 graphics retry of the previously committed candidate
`d90b67abba672c8fb2f85ed13f4130c5228aad72` (its CI run 46168931867 passed).
That run also timed out after 50 seconds, before a fresh native inspection report
or screenshots. It remains a copied process with no visible window; a normal quit
request was made and no force-close performed.

The diagnostic itself had a source defect: reading GRChapterManager.GRInstance
before native boot can invoke singleton creation, rather than merely observe it.
The private player log showed an attempted abstract Chapter component creation.
The observer now reads only existing GAME_WORK system fields and waits for Main;
its timeout remains active while waiting. This is a diagnostic correction, not a
proven explanation of the startup stall. It is compiled but not runtime-accepted.
The final SHA above replaces the earlier candidate hash because that diagnostic
code changed; no previous startup evidence transfers to it. Gameplay modules were
not changed in this continuation. Two new clean builds again match exactly.

Final native production execution, graphical acceptance at all five requested
resolutions, battle samples and native save/reload therefore remain BLOCKED.
