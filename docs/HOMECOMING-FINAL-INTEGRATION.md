# Homecoming final integration — 9.1.2

Build: `9.1.2-homecoming.1`. DLL SHA256:
`822D7CDD8E9658222DBE4ECCD888336E0ED0072CD364D911D432B474FE18B5E8`.
Source parent: `16a5793d68bb3849f31dd9a6a9e6b8da3c0e9689`.

This is a protected-copy development candidate, not an installed Steam update
or a public playable release. Preserve accepted `9.1.1-staircase.1` and its
[real Sajah acceptance](SAJAH-STAIRCASE-REPAIR.md). Those activities were not repeated.

## Confirmed defects corrected

| Problem | Correction | Evidence |
|---|---|---|
| Enemy damage forecasts armed, consumed or interrupted charge state before a committed hit | Forecasts only project the multiplier. Positive native hit commitment advances charge and publishes warnings. Defend sees the projected unleash before the first target commits | Regression reproduced before repair; managed turn/AoE checks and original native reaction components pass. Final live dragon trace charges on turn 2 and unleashes on turn 3 |
| A future-turn Overdrive query cleared current Momentum and expiry | HUD/damage queries are read-only; the next committed Momentum gain retires expiry | Private native-record regression reproduced and then passed, including querying a future turn followed by the current turn |
| A source-audited optional boss retaining its native controller was excluded by the ordinary scripted-battle guard | Admit only the exact accepted optional Hall lease, native work, copied formation, campaign, loaded pack and owned scene. Preserve native controllers, ordinary request `battle_no=-1`, compatibility checks and the existing victory/reward pipeline | Earlier attempt rendered Bone Dragon at 8,900 HP and missed its advanced rules. Final build admits its existing 3.40 multiplier: 30,260 HP and seven shields. Story bosses without this lease retain the old exclusion |
| Generated Guild backgrounds became native-null after scene asset collection; managed wrappers remained non-null | Retain only the three renderer-owned gradients through native collection, check native liveness before reuse and destroy them on renderer teardown | Original native unused-asset collection reproduced loss of all three textures; corrected native lifecycle preserves them, destroys owned instances, preserves an unrelated texture and reacquires them |
| Quartermaster supplies were difficult to discover behind eight upgrades | Add a supplies navigation hint; existing paginated navigation and inventory checks retained | Mega Medicine is the first supply on page 3. Live purchase was not completed |

No new HP/damage multiplier, story callback, save schema, tactical engine or NPC
placement was introduced. The optional dragon's higher HP is its existing design
finally taking effect, not a new difficulty increase selected for this pass.

## Evidence and limits

- **Managed:** retained regression suites pass, including the six added charge
  forecast regressions. Homecoming, fresh, Full Content and eight repair-profile
  checks pass. These are components/configuration checks, not campaign balance proof.
- **Original-engine components, final DLL:** native physical and magic reaction
  construction, actual HP subtraction, repeated physical hits, multiple targets,
  shield break/stagger, charge projection, scoped effect cleanup and full-bag
  rejection pass on disposable records. Amounts and admission inputs are synthetic.
  Tower healing and secret-boss phase/refill checks invoke mod callbacks with
  synthetic victory/admission; they are not earned victories.
- **Automatic menu preview, final DLL:** the separate-desktop attempt reached
  Main and queued original frame/cursor/font resources but produced zero images
  before the 50-second harness timeout. It quit normally and restored the copied
  plugin set. Preview initialization/render readiness remains unresolved; no new
  visual acceptance is claimed. This does not invalidate the independently
  reproduced and repaired native gradient lifetime, but a full post-battle HUD
  repaint was not exercised after that renderer-only repair.
- **Commander application:** production `Enhance` followed by the native war-unit
  copy matches expected Vanguard, Bulwark and Tactician profiles at fixture XP
  100/250/500, preserves source records and excludes enemy progression. No XP was
  injected into a campaign; earned promotion in a rendered story war is untested.
- **Actual campaign loads during this integration pass:** pre-award No.13 restored
  zero commanders/zero wins; post-award No.14 restored nine commanders/one earned
  drill, with exact native-payload ledger matches. The retained award contains
  nonzero XP. Owner confirmed the roster. This was on the intermediate 9.1.2 DLL
  `53B642E024D76F6AB9E42FA2EFAA7F240EA83890882906ED46AA119F33B37522`;
  persistence implementation is unchanged in the final DLL.
- **Actual optional combat (combat candidate `E033732B96ED6944050DEE0648209BE60121120DEDA2140A2B333A6F6515A4FB`):** owner encountered the correctly admitted
  Awakened Bone Dragon, then escaped because the party was outmatched. Native
  damage, charging/unleashing, ordinary castle return and cleanup were observed.
  Protected flag arrays, war and checked progression matched; Potch delta was zero
  and no item reward was delivered. Pending effects and enemy tactical states
  were empty afterward. This is an escape pass, not victory/phase-2 acceptance. The final binary adds only renderer lifetime/preview fixes to this combat path; native component and GUI lifetime checks cover that final binary without another owner battle.
- **Not completed:** current medicine receipt/spending and a new No.16
  save/reload; final-DLL secret-boss earned victory, trophy and bonus payout.
  The earlier under-modified dragon win does not satisfy those gates. Historical
  accepted native save/earned-XP and guardian results retain their original hashes.

The dragon proved too strong for the prepared party while it was defending.
Its fairness and the combined optional superboss difficulty remain playtest
questions. No further owner fight was requested to brute-force acceptance.

Special spells, Unites, counters, misses and nested calls retain existing native
behavior where an exact supported action scope cannot be established. Zero-damage
reaction fixtures are not a rendered miss test, and multi-target fixtures are not
whole-Unite certification. Unknown/nested scopes are not guessed or broadly admitted.

## Final campaign selection

Generate a **new output directory** with `tools/prepare-homecoming.ps1`; existing
personal configuration is never overwritten. Choose Normal. The profile selects:

- Existing character/enemy profiles, formations, rune/Unite/Star Bond systems,
  supported story-boss tactics and level 1–2 victory rune recovery.
- All ten Hunts, 22 Original Hall encounters with story availability, optional
  Nightmare tiers/rewards, four supported native training drills, Veteran choices,
  rewards and guarded original story-war improvements.
- Army progression, doctrines, cross-theater synergy, bounties, castle upgrades,
  Quartermaster, optional challenges, tactical HUD, shields, charge, combos and
  Momentum/Overdrive. Optional content does not become mandatory story progression.
- Separate unmodified S2Tower 0.9.0 by dimirkoden for the **real walkable Sajah
  dungeon**. Logical Spire and Tower menu challenges remain clearly separate.

Anti-overlevel scaling, invulnerability/debug/selftests, unsafe room insertion,
old Sindar warp, unsupported extra wars and experimental training defeat return
remain OFF. Spoiler Mode starts OFF and retains its two-confirmation player option.

Additional room NPC placement remains blocked by missing verified live sprite,
collision and event ownership per room/variant. Keep services at the accepted
central Guild and Hooded Stranger; cosmetics do not block the campaign.

## Readiness decision

No confirmed main-campaign blocker remains from this pass. The candidate is ready
for a deliberate personal installation decision, with optional superboss balance,
unsupported special-action extensions, later dungeon parts and New Game+ explicitly
outside full acceptance. Keep the mod ledger with saves to retain optional progress.
The owner has not started the full campaign; neither did this work.

Steam installation, personal saves/configurations and accepted fallback artifacts
were not replaced. The protected game quit normally. Only sanitized source and
verification summaries belong in Git; no assets, saves, raw traces, dependency
binaries, installable package or GitHub Release are part of this delivery.
