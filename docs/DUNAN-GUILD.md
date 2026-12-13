# Dunan Headquarters — Guild redesign

Operation Dunan Ascension replaces the crowded service list with a command-center
screen while retaining the accepted attendant, native talk admission, field input
fence, original font/frame/cursor resources and ordinary Confirm/Cancel controls.
No extra castle-room NPC, native event interpreter or replacement scene is added.

## What the player sees

The main screen presents all headquarters categories together, with an earned
progress summary and active-contract reminder beside them:

- Hunt Contracts and Guild Status.
- Army Command and Party Strategy.
- Hall of Echoes and Archives.
- Quartermaster and Castle Development.
- Secret Trials and Expeditions.

The controller/keyboard uses Up/Down to select, Left/Right for fast browsing,
Confirm to open and Cancel to restore the previous selection. Opening a page
requires a released Confirm before a new action can fire. Breadcrumbs identify
nested pages. The original source, script-idle and modal ownership checks are
unchanged.

### Army Command

Army management no longer occupies the end of a twenty-entry battle list. It
has its own hub: four native drills, ten custom-scenario entries, Commander Roster,
War Squads, stance, directive, battlefield condition and Chronicle export.

The custom list retains original drill IDs while displaying the current authored
scenario names and source battlefields. Difficulty is an explicit separate choice.
Current objective, readiness and Standard/Veteran rewards are visible before entry.
Native battlefields and their historical armies remain authoritative; the screen
does not claim arbitrary deployment of recruited characters. Story access and
unavailable scenarios remain guarded.

The roster shows actual earned XP, next-rank benefits, active rank bonuses and
doctrine descriptions. During a custom training battle a compact objective/progress
panel supplements the existing war command banner. It uses read-only native unit
snapshots at a bounded 250-ms cadence, not RNG-consuming damage prediction.

### Quartermaster and Castle Development

Supplies open immediately at Mega Medicine. Castle upgrades have their own main
category; they no longer hide shop supplies behind two pages of improvements.
Each stock row shows its currency/category. Details show cost, available balance,
party-bag occupancy and bag-stack quantity for the audited item.

Selecting an item or upgrade opens a decline-first confirmation. A second fresh
Confirm on Confirm exchange yields one purchase request. Holding the opening
button cannot purchase; Cancel/default decline returns to the exact selected row.
The navigation carries the original absolute upgrade/stock transaction index into
the purchase handler. It checks the stock identity and funds again. A supply
exchange requires the native inventory to accept the item before funds are deducted.

### Hunter's Atlas

Archives → Hunter's Bestiary now opens recorded habitats first. Select a region
to inspect only its encountered monster records, defeated counts, known combat
hints, regional treasure pools and discovered/total counts. Unknown treasure names
remain ??? until an owned native reward is actually accepted. Viewing the journal
never reveals a new reward or unlocks native travel.

The compact F5 treasure reference remains available on the field. The full journal
uses six-row pages and native focus controls; cancel restores habitat selection,
then the originating archive row.

## Rendering and lifetime

The shared logical viewport is 1180×670 and scales uniformly within screen margins.
List pages show six rows; the command dashboard uses two columns of category cards
and a separate briefing panel. Existing native fonts, cursor and frame are borrowed
through the same owned Addressables handles. Renderer-owned gradients retain their
accepted native lifetime/cleanup mechanism. No original font, sprite or texture is
destroyed by the menu redesign.

Layout and Repaint share a cached model. Focus/page/status changes invalidate it
immediately; idle values refresh at 150 ms. Native roster and journal counts update
on open/action rather than repeatedly sorting them every field tick. Luca's
preparation model stays uncached so the accepted team-selection path remains fresh.

## Graphics harness correction and evidence boundaries

The decisive instrumented run recorded **874 OnGUI calls, 437 Layout calls and
437 Repaints**, with original resources ready and the component enabled, but zero
captures. This disproved the idea that missing Unity GUI callbacks alone explained
the current failure.

A second visibility guard later in `HuntGuildOverlay.OnGUI` required a live
`HuntGuildRuntime.Visible` even during the startup-only presentation smoke. The
first guard already exempted preview mode; the second returned before the menu
renderer every time. The correction exempts only the existing strictly gated
render smoke from this second guard. Production field/menu admission, native
input ownership and compatibility checks remain unchanged. The preview does not
fabricate a live Guild owner or open a campaign.

`tools/preview-guild.ps1 -UseCurrentDesktop` remains a normal visible copied-window
diagnostic fallback alongside the earlier alternate-desktop path. Both retain
strict marked-copy and startup-only-guard preflight. It is not the root-cause fix.
Smoke mode now reports entry/Layout/Repaint/resource counters and captures seventeen
representative screens instead of many near-identical boss pages. The explicit
background setting and bounded watchdog make resource versus draw failures clear.
The preview-only camera size request follows asset readiness to avoid launcher resolution substitution. See [the integrated run](DUNAN-ASCENSION.md).

Captured on the integrated DLL, 17 private PNGs per resolution at 1280×720, 1920×1080, 2560×1440, 3440×1440 and 3840×2160.
Managed checks cover viewport/card bounds, selection visibility, category routes,
transaction identities, held-input rejection, cancellation and region navigation.
They do not certify actual native font metrics, controller hardware, drawn screens
or earned gameplay. Rendered/native results are recorded by the integrated milestone
only after genuine captures or runtime execution; no visual acceptance is claimed
merely because a view model was constructed.

No dependency art, raw game extracts, private checkpoints or screenshots belong in
the public source repository. Historical accepted gameplay retains its exact old
DLL hashes; changed UI/war paths need their own evidence.
