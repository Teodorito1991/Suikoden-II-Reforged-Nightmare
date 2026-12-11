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
- Owner gameplay on this exact hash now passed the previously crashing staircase,
  native Golden Wolf guardian victory, return and progression to `vj20`.
- Orb interaction, normal exit to Sajah, return to headquarters, manual No.15
  save, Return to Title, exact-slot reload, movement and Guild reopening passed.
  This is representative dungeon acceptance, not a complete six-part clear.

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

## Genuine acceptance — 11 December follow-up

The owner replayed the failing route on the exact unchanged 9.1.1 DLL. Native
records show the `boss_gol` guardian (appended native index72), VictorySignal,
field return, and entry from `vj18` into `vj20`. The guardian bit changed from
0 to1 in byte `0xDD`. The owner then collected a real orb; byte `0xE0` became2.
The cave's intended `0xE2` open bit remained1 after leaving and reloading.
No direct launch, injected outcome, debug warp or New Game+ was used.

The copied runtime recorded one native autosave followed by the owner's manual
**Data15** write. The original async completion returned true; the corresponding
sidecar entry was durable on disk. Its body matches the captured pre-save state
after accounting for the intended save-slot/timestamp metadata. On loading the
exact native payload, the restored state matches the persisted snapshot. This
closes the changed-build transactional write/readback gate for this sample.
This checkpoint had **zero commanders and zero training wins**: nonempty earned
commander retention remains the separate historical `.4` result, not a new XP
or promotion demonstration. No training replay was requested or performed.

A read-only decode compared the exact loaded checkpoint with the real Data15:

| State | Result |
|---|---|
| Character/recruitment, town, scpoi and treasure flag arrays | Unchanged |
| Event flags | Only `0xDD: 0→1`, `0xE0: 0→2`, `0xE2: 0→1`; the intended dungeon progress |
| War data | Equal |
| Normal difficulty / major compared progression scalars | Retained |
| Guardian/orb flags after actual title/reload | Retained |
| Sidecar native-payload association and disk/readback | Matched |
| Owner movement / Guild after reload | Passed |

This does **not** mean all serialized fields were identical: native time/event
and `hon_flag` bookkeeping, message speed, existing fixed-character profile
initialization, EXP and MP differed. No causal attribution of every bookkeeping
write is claimed from a pre-initialization save comparison. No broad flag
restoration or suppression was introduced. The protected-array/war result above
is the measured isolation boundary, not a full mutable-state proof.

The copied game quit normally after the completed test. Steam, original saves,
personal configurations, third-party package and fallback DLLs remain unchanged.
Raw saves, traces, captures and proprietary material remain outside Git.

**Remaining limits:** later guardians/parts, all eight-orb final door, New Game+,
broader tactical special/multihit/counter/charge cases and earned promotions are
not accepted by this representative sample. No additional tower clear or
previously accepted Hall/Luca battle is required for this pass.
