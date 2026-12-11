# Operation Homecoming — 9.1 development candidate

**Latest follow-up:** [9.1.2 final integration](HOMECOMING-FINAL-INTEGRATION.md)
records charge/Overdrive fixes, actual optional admission/escape, earned branch
restoration and remaining limits. This document preserves the earlier hash-specific
candidate and staircase evidence; its old pending statements are historical.

## Current follow-up — 9.1.1

The owner has resumed: actual Sajah entry/rooms and two ordinary battles now have
9.1.0 evidence; a staircase crash was reproduced in the global zero-range selector
and corrected separately. Use copied **No.1**, not No.18. Sajah is reached on foot
northwest of L'Renouille, not through a direct Viki destination.
The 9.1.1 retry subsequently passed: Golden Wolf guardian, next section, orb,
normal exit/HQ return, real No.15 save/title/reload, retained dungeon flags and
Guild/movement. The copied game is closed. No more testing is needed this pass.
[Exact failure, repair, measured acceptance and remaining limits](SAJAH-STAIRCASE-REPAIR.md).
The original candidate report below retains its hash-specific results.

## Decision and exact artifact

**Prepared for the remaining copied-game acceptance; not fully campaign-certified.**
The owner is unavailable for further gameplay in this pass. No further test session
is requested now. This is a bounded repair/configuration delivery, not proof that
all optional systems are complete.

- Source baseline: `ca423a074255f51c694e5e1b340ba3ca53363bb2`.
- Build: `9.1.0-homecoming.1`.
- DLL SHA256: `49490AA832AEE80DD033D8D915D08AD48CF9FDF3A84F90690657957E7870F30E`.
- Repeated Release compilation: identical hash, zero warnings/errors.
- Steam installation, personal saves/configurations and accepted fallback DLLs
  were not replaced. Only the existing protected copy received this candidate.
- Source repository remains public by owner decision. No Release, installation
  ZIP, dependency assets, private traces or saves are published.

## Demonstrated repair

An expired-stagger query previously cleared stored stagger and refilled shields.
A damage/UI query for a later turn could therefore alter a subsequent query for
an earlier/current turn before native hit commitment. The new regression failed
on that implementation and passes after the repair.

Damage and HUD queries now project the effective shield count without mutation.
Only a committed hit advances stored expiry/refill, then consumes its shield.
Guardian armor/reflection, superboss armor/drain and the tactical HUD all use the
same explicit battle-turn projection. No new Harmony target or global battle
singleton lookup is introduced by this repair. Four focused cases cover the
projection, unchanged stored state, retained current-turn stagger and one-time
refill/consumption. This does not certify every charge calculation as pure or
extend admission to unsupported special spells, Unites or nested commands.

## One coherent configuration

`tools/prepare-homecoming.ps1 -OutputDirectory <new empty destination>` generates
separate settings from the retained Full Content foundation plus
`profiles/homecoming/options.json`. It refuses an existing output, includes
checksums and copies only our dependency settings example. It neither installs
plugins nor overwrites personal configuration.

| Selected content | Boundary |
|---|---|
| Normal RPG/enemy/character/rune/Unite/Star Bond changes, supported story bosses | Original legal commands, callbacks and source guards retained |
| Level 1–2 victory rune recovery | Existing native charge/eligibility limits |
| All ten Hunts; all 22 supported Original Hall encounters including Original Luca | Story availability; no forced Nightmare or spoiler bypass |
| Optional Nightmare tiers and growth-stone offers | Still selectable, conditional native item handling |
| Four native training drills, supported Veteran and rewards | Existing return/save fence; unsupported extra wars/defeat interception off |
| Army progression, directives and cross-theater synergy | Actual native-payload sidecar association and transactional writes |
| True Nightmare, combos, weapon perks, telegraphs, Apex, Surge, Momentum and HUD | Existing action/reaction ownership; incomplete commands retain native behavior |
| Field bounties, hunt modifiers and centralized Guild services | No new map placement or campaign flags |
| Castle upgrades, Quartermaster, Honors, Bestiary, Tower of Dunan, secret bosses and logical Spire | Existing services/leases retained; logical Spire is menu content |
| Real walkable Sajah dungeon | Separate unmodified S2Tower 0.9.0 by dimirkoden required |

Anti-overlevel scaling, all-difficulty admission, custom Unity arena, developer
protection/selftests, extra-war opt-in, experimental defeat return, multi-room
NPC insertion and old `vc12` warp remain off. Spoiler Mode starts off; its warning
and second confirmation remain. Grinding still grants the original permanent
inventory/character gains; no artificial progression cap was added.

S2Tower settings select RoomArt, its author-selected guardians and an open cave
once Sajah is legitimately reached. They do not unlock world travel. No S2Tower
binary, artwork, events or implementation were changed or copied into this repo.
[Dependency credit, exact identities and setup](S2TOWER-INTEGRATION.md).

## Evidence, kept separate

| Check | Result and scope |
|---|---|
| Managed retained suites | Pass, including shield regression and transactional disk failure/retry cases. Components, not rendered combat |
| Fresh/full/eight repair/Homecoming profile checks | Pass; content selection, debug exclusions, no overwrite and checksums |
| Final copied native startup | Reforged 9.1 and exact S2Tower load together; chainloader completes, no compatibility rejection recorded |
| Native commander record application | Three standalone native clones match promoted/doctrine profiles at synthetic XP 100/250/500; original native records/arrays preserved. No campaign or earned XP injected |
| Actual field/dungeon on this hash | **Not observed.** Unattended launcher/title input did not achieve a normal campaign load; native campaign loads and save calls remained zero |
| New native save/reload on this hash | **Pending.** Managed transactional tests pass; no fabricated native write/reload result |
| Rendered tactical fix | **Pending.** No new earned battle on this candidate |

The private native component observer initially failed an integer-to-byte
reflection conversion; corrected in the observer only, then all three native
clone cases passed. Earlier launcher attempts that exited before initialization
are not counted as startup passes. Final startup used the established explicit
Steam application identity for the copied executable. No campaign was started.
Normal shutdown also recorded the previously seen `TMP_SubMeshUI.OnDisable` /
`UpdateMaterial` null-reference exception. Startup completion is not an assertion
of an error-free Unity shutdown; its underlying cause is not resolved here.

Historical evidence is preserved: Resurrection `.4` earned nine-commander XP,
real save/reload and pre-/post-award branch restoration; `.5` Plague King victory,
ordinary physical/normal magic reactions and shield break/stagger. Those outcomes
retain their own hashes. No Luca, Beast Rune, training or Plague King replay was
performed simply to renew the version label.

## Source review outcomes and remaining limits

- Tower of Dunan healing is called while the exact owned optional lease remains
  active, before retirement. Moving it after retirement or allowing relics in
  unrelated battles would be a regression; no speculative change was made.
- Secret-boss phase thresholds read actual remaining HP; native reaction ownership
  and exact-once optional payouts remain. No new controller/ending callbacks.
- Quartermaster checks the native item template and inventory capacity before
  spending currency on the main thread. No demonstrated defect justified change.
- Multi-room NPC admission remains unavailable: unloaded map metadata does not
  prove a visible sprite, walkable footprint and safe interaction on each variant.
  A genuine normally loaded field was unavailable here, so no collision detours,
  guessed coordinates or actor insertion were attempted. Main Guild routes remain.
- Special spells, Unites, nested actions and multihit/AoE/counter/charge/Defend
  completeness need representative gameplay; ordinary physical/normal magic
  evidence is not transferred to them.
- Real Sajah cave entry, connected rooms, orb, guardian, exit and dungeon progress
  save/reload remain pending. A logical Spire victory does not satisfy this gate.
- Commander promotion inputs above are fixtures. Earned promotion and story-war
  application are not gameplay-certified by native record cloning.
- New Game+ crystal and sidecar transfer through campaign reset remain unsupported.

## Later owner acceptance — one consolidated checklist

Use only the prepared protected copy, not Steam. No new campaign is required.

1. Load the prepared late-game **No.1** checkpoint (six-person party). Use Viki for
   L'Renouille if available, then travel northwest to Sajah on foot. Sajah is not
   a teleport destination. Stop if L'Renouille is unavailable; do not force flags.
2. Enter the cave above Sajah, walk through several connected rooms, use an orb
   through the normal confirm control, and complete one guardian. Leave normally.
   Do not use the summit New Game+ crystal. Stop at a hang, invisible actor or error.
3. Where the party already supports it, use a physical multihit/normal multitarget
   rune, Defend against a displayed charge, and note shield/stagger/Momentum.
   No repeated accepted Hall or Luca victory is required.
4. Return to headquarters/Guild through normal travel. Save in an empty numbered
   copied slot, return to title, reload that exact slot, then check movement,
   Guild and intended tower progress. Preserve the existing pre-/post-XP test slots.
5. Load the old pre-award and post-award slots without overwriting them to confirm
   the ledger restores the appropriate existing earned progression. A new training
   battle is not required. Current native write association is still a gate until
   its observer confirms the real completion/readback.

No pending test above is a PASS. The candidate is ready to resume targeted
acceptance, not a basis for a public playable release or starting the owner's
campaign without their decision.
