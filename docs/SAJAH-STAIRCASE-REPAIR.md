# Sajah staircase crash repair — 9.1.1

Build: `9.1.1-staircase.1`; DLL SHA256:
`B76D15AAA1D4CB37A09A7BF4E55D4537768999A5CDC9FAB09AECDD7BB6C80DF4`.

## Observed failure and reproduction

On 11 December the owner legitimately reached Sajah from L'Renouille, entered
the actual S2Tower cave and traversed `vj18` rooms 0–5. Native captures show Riou
and rendered connected rooms; the owner confirmed movement and transitions.
Two native ordinary `vj18_00` battles completed and returned. This is actual
dungeon evidence, not the logical Spire menu or a preview.

The staircase near room 5 then terminated the copied game during native battle
initialization. Windows recorded a GameAssembly breakpoint at RVA `0x1AC02D5`.
A separate campaign-free original-engine call to the production-hooked
`OldSrcBase.get_rand_maxlimit(0)` reproduced the same exception and exact fault
offset. The probe wrote its before-call receipt and never returned. That bounds
the confirmed defect without claiming a complete guardian stack trace.

The supported native function returns zero immediately for a zero maximum and
consumes no RNG. Reforged's global hunt-selector detour routes this short branch
through a failing relocated trampoline. An old Hall fixture explicitly avoided
this branch by setting an explicit one-based formation index. That fixture was
insufficient to certify ordinary single-formation selection.

## Narrow correction

Add a prefix to the existing hunt-selector patch that returns the exact native
zero-bound result without entering that trampoline. Only `nMax == 0` is handled;
all other bounds retain the original native call. The existing guarded hunt
selection postfix remains. No story callbacks, boss controllers, source guards,
battle outcomes, rewards, resource cleanup or dungeon events are skipped.

The Hall native fixture now checks zero-bound result/RNG behavior independently
before using its intended explicit selection. The fixture itself was not rerun
as a rendered battle in this pass. No S2Tower bytes or assets were changed.

## Verification

- Campaign-free native probe: old DLL crashes at the same offset; fixed DLL
  returns from zero and passes 16 direct checks across three seeds and maxima
  0,1,3,8,255. Positive-bound results and RNG states match native `Random.Range`;
  zero retains RNG. The final DLL passed; no campaign or earned outcome injected.
- Retained managed regressions pass. Release repeated with identical SHA256,
  zero warnings/errors. Publication source audit passes.
- Corrected copied startup passes with unchanged S2Tower and guards. Steam,
  personal saves/configurations and accepted fallback DLLs remain unchanged.
- **Guardian/staircase gameplay retry, orb use, exit and current-build native
  save/reload remain pending** until observed on this exact hash. A selector
  component PASS does not certify the complete dungeon.

## Corrected acceptance instructions

Use copied **No.1**, which is byte-identical to the late six-person checkpoint
previously staged incorrectly as Data18. The native UI ends at No.16. No existing
save needs replacement. Sajah is not a Viki destination: use L'Renouille if
available, leave to the world map, then head northwest to Sajah and enter its cave.
[Original route reference](https://strategywiki.org/wiki/Suikoden_II/The_last_battle).

Retry the reported staircase and one guardian, not all six parts. Do not activate
New Game+ or use dependency debug warps. Combine the pending native save/reload
and later Guild check with this trip where practical. The private launcher now
opens visibly for owner sessions; its earlier hidden-window setting left a live
background process and was a separate launch-helper error, not this native crash.
