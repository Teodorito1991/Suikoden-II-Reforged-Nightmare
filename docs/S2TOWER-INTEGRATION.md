# Walkable Sajah dungeon — S2Tower dependency

## Current representative gameplay acceptance — 11 December, 9.1.1

Owner-played actual dungeon rooms, Golden Wolf guardian, progression to the next
section, orb pickup, normal exit/HQ return, manual No.15 save/title/reload and
Guild/movement passed. Guardian/orb state persisted. Native-payload sidecar write
and readback matched; only DD/E0/E2 dungeon bytes changed among the compared
protected flag arrays and war data remained equal. This closes the representative
integration gate, not all later guardians, the final door, New Game+ or a full
campaign. S2Tower remains unmodified and credited separately.
[Exact hash, crash repair and measured limits](SAJAH-STAIRCASE-REPAIR.md).
The earlier dated startup reports below preserve their original evidence scope.

## The actual dungeon and its author

The requested walkable cut dungeon is **Sajah's Tower of Circulating Paths**.
It is supplied by **S2Tower 0.9.0, by dimirkoden**, downloaded separately from
[the author's Nexus page](https://www.nexusmods.com/suikoden1and2hdremaster/mods/34).
S2Tower supplies room artwork, native-map/event repairs, orb interactions,
guardian setup and summit New Game+. Its author describes 32 rooms in six parts,
eight red orbs and six guardians. That description is not our gameplay evidence.

Reforged's old six-stage **Sindar Spire menu challenge is separate content**.
`vc12` is ordinary Sindar Ruins, not Sajah's cut dungeon. Neither the old menu
nor the experimental `vc12` warp restores the real tower. The old scene-insertion
gates remain closed. Existing logical challenge progress and rewards remain,
with a clearer menu label.

## Required dependency for the walkable dungeon

S2Tower is required for the **walkable dungeon portion of Full Content**. Core
Reforged gameplay remains usable without it; the BepInEx soft dependency orders
S2Tower before Reforged when installed. Missing this separate download does not
disable the RPG overhaul, but the dungeon is then unavailable.

Credit does not grant redistribution rights. This repository includes **none**
of S2Tower's DLL, artwork, pack, event data or implementation. The owner's archive
is installed unmodified locally. Download it from its author; do not extract its
resources into Reforged source, an installation ZIP or a public release. Our MIT
license covers our original code, not this dependency or game assets.

## Installation and play

With the game closed, install the complete `BepInEx/plugins/S2Tower/` folder,
including `S2Tower.dll`, `README.txt` and `pack/`. Do not copy just the DLL.
The source helper installs only the exact reviewed archive and refuses to replace
existing dependency files or overwrite an existing configuration:

```powershell
./tools/install-s2tower.ps1 -ArchivePath '<downloaded archive.zip>' -GamePath '<game folder>'
```

Recommended `BepInEx/config/dimir.s2tower.cfg`:

```ini
[Tower]
UnlockRule = Always
Bosses = 17,18,4,66,14,50
RoomArt = true
[Debug]
Warps = false
Trace = false
OneHitKills = false
```

Travel normally to **Sajah Village** and walk into the cave above the village.
`Always` opens the entrance when Sajah loads; it does not teleport the player,
unlock world travel or bypass the story route to Highland. Explore the connected
rooms and use the normal action button for orb pedestals. No developer hotkey
is required. The Guild's **Sajah Tower · Walkable Dungeon** entry gives directions;
it is not a substitute menu battle or debug teleport.

Debug warps can break required preloaded-map guardian handoffs. Trial Road creates
its own demo party; it is not part of this supported campaign setup. Keep the
author-selected guardian indices. The summit crystal offers **New Game+**:
accepting deliberately replaces the running campaign's story/progression under
S2Tower's rules. Save in a separate slot first. New Game+ and transfer of Reforged
sidecar progression are **not accepted together**; avoid restart during a normal
campaign test. No unrelated sidecar snapshot import is added.

## Compatibility boundaries

S2Tower installs global Harmony hooks even with debug options off. Reforged's
old exclusivity checks rejected those hooks and disabled itself/Guild. The new
adapter verifies the assembly, BepInEx metadata, complete package fingerprint and
successful pack initialization before considering shared hooks.

Only reviewed method/stage pairs on `MACHICON.EventInit`, `EVENTCON.EventMain`
and the two monster initialization methods receive an exception. Map/orb hooks
act on S2Tower's named maps; debug hooks must remain off. Unknown methods,
transpilers, changed packages, missing assets and enabled debug options do not
receive that exception. No general owner-GUID exemption or callback bypass is
added. Native game/source guards remain independent.

Unlike Hall rematches, S2Tower intentionally saves dungeon progress in native
flags. The author's manifest reserves bytes `0xDD`, `0xDF`, `0xE0` and `0xE2`.
No production Reforged writer to those bytes was found in the focused check;
that does not certify every vanilla event, other mod or New Game+ branch.
Sidecar association still uses the actual complete native save payload. No tower
flag suppression or restoration is installed.

## Exact reviewed identities

| Component | SHA256 |
|---|---|
| S2Tower 0.9.0 ZIP | `48C36C9712560AFCE28558086549F2462121782FF236A09F84B87A47B7F155FF` |
| Unmodified S2Tower DLL | `2B09C4DDD543E651E86BD9AFF1B265EEB9DB63F2D16A6EC2491C15FDF6BB6732` |
| Complete 20-file package fingerprint | `892E8E4E88F19B0E1D889C5AA02FC950E36B074AAA390EEB3802FD18E0D113FF` |
| Reforged `9.0.2-s2tower.1` | `184CE1EE932EDEB1FCC9F9DE9E1DBE7FFEB171B0C0E9DC07375F702833836690` |

Package fingerprint: sort `SHA256  relative/path` lines ordinally, use `/`
separators and LF after every line, SHA256 the UTF-8 bytes. No dependency payload
is kept in this repository.

## Verification — 3 December 2026

Installed **only in the approved protected copy, not Steam**. Initial combined
startup correctly rejected an additional Trace hook. After reviewing that exact
inactive postfix, the final candidate loaded S2Tower first, complete Reforged
second and the isolation guard, without an overlapping-hook rejection. Debug
options are off; all 20 dependency files retain original bytes. This is native
startup/compatibility evidence, not a played dungeon.

**Still unverified together:** cave entry, rendered rooms/collision, guardian
handoffs, dungeon save/reload, field return, post-visit Guild/Hall and New Game+.
Do not advertise completed exploration or story-safety acceptance from startup.
Managed regressions and profile/privacy checks supplement this evidence; no
beta, Release or dependency asset upload is authorized.

## Earlier Homecoming startup follow-up — 9.1.0

`9.1.0-homecoming.1` retains this exact dependency package and narrowly reviewed
shared-hook policy. Combined startup passes again; no rendered tower traversal,
orb/guardian handoff or dungeon-save acceptance is implied. A separate generated
Homecoming profile is available, with author assets still downloaded separately.
[Repair, evidence and pending owner checklist](OPERATION-HOMECOMING.md).
