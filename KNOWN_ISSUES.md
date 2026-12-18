# Known issues and help

**Trouble getting started?** [Windows setup help](docs/WINDOWS-SETUP.md#quick-help) · [Steam Deck help](docs/STEAM-DECK.md#if-something-goes-wrong) · [Report a problem](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/issues/new?template=bug_report.yml)

- **Keep a second save slot.** Some optional fights and skirmishes can end in Game Over. Save after promotions or purchases.
- **A Hunt disappeared after loading.** Pick it up again at the Guild. Active Hunt contracts only last until you reload or quit.
- **The dungeon is missing.** The walkable dungeon at Sajah requires [S2Tower](docs/WINDOWS-SETUP.md#2-choose-the-optional-dungeon). Sindar Spire is a separate menu challenge.
- **Moving to a new PC?** Bring the `BepInEx/NightmareRebalance` folder along with your saves to keep extra progress.
- **Still being playtested.** The team has tested individual fights, skirmishes and saves. The whole campaign and all optional outcomes have yet to be verified.

<details>
<summary>10.0 technical notes and test coverage</summary>

- The [previously documented Shiro and Kinnison warnings](docs/OPERATION-IRONCLAD-REPORT.md) recurred in the protected run. The guard left records 26 and 30 unchanged. The cause remains unconfirmed. The tested army promotion and reload checks passed.

- Ten contracts share two stock maps. Native armies, story gates, control timing and stock loss outcomes still apply. Some defeats lead to Game Over. See [individual conditions](docs/DUNAN-WARFARE.md).
- A profile alone cannot add S2Tower or make a region reachable early. Expedition Recovery requires an actual eligible drop and inventory space. Survey has no loot requirement.
- Preserve the mod ledger and its recovery file with the corresponding game saves. Reloading a branch or starting a new campaign changes which earned state applies. Older plugins cannot be expected to retain 10.0-only fields.
- [Current verification](docs/DUNAN-ASCENSION.md) distinguishes component measurements and preview captures from live outcomes. Whole-campaign difficulty, every objective combination and final Sajah floors remain unverified.

- The installed launcher completed startup with an IL2CPP signature fallback. The same TextMeshPro exception during shutdown and JobTempAlloc warning seen on 9.2 recurred. The game closed normally. No gameplay impact was established by this check.
- Keep a separate save before difficult optional encounters. The Original Luca victory path has historical evidence. Defeat, interruption and Nightmare behavior have less coverage.
- The [Steam check](docs/INSTALLATION-STATUS-V10.md) stopped at the launcher. The [live skirmish and save check](docs/DUNAN-ASCENSION.md#live-checks) used the same DLL in a protected copy.

</details>

<details>
<summary>Historical notes from earlier versions · superseded by the guidance above</summary>

## Historical — Reforged Treasures 9.2

- 212 source-backed monster/region profiles cover 70 names and 43 walking tables;
  unaudited regular records and mixed/unknown contexts retain native rewards.
- Extra treasure uses only the native empty loot slot. Original drops reduce the
  observed additional rate and are never displaced. Specialized encounters remain
  excluded. S2Tower ordinary tables require unchanged native signatures/variants;
  guardians/events/orbs and dependency assets are untouched.
- Discovery records the owned additional offer, not an ambiguous native-drop
  source or an unproven direct-to-character grant without bag increase.
- Statistical rates/value estimates are not earned campaign payouts or complete
  economy/fairness certification. Shop resale transactions were not exercised;
  native base value is an upper bound. Optional late-game farming is intentional.
- Missing/old journal fields are supported. Earlier fallback DLLs do not understand
  new fields and can omit that optional journal when resaving; keep its associated
  ledger with the saves. No native save-format change is made.
- Automatic preview timed out with zero repaint captures. A separate owner-played
  ordinary Tinto Mines victory and supplied screenshot verified the field journal,
  native walking admission and cleanup on candidate B260...7F9E9. The final DLL
  changes only its Codex row label. No extra item rolled; live treasure receipt,
  revealed names, full Guild journal visuals and treasure save/reload remain
  unobserved. Native inventory components use synthetic admission/victory inputs.

[Implementation, tested scope and remaining limits](docs/REFORGED-TREASURES.md).

## Current — 9.1.2 Homecoming integration

Charge/Overdrive forecast mutations and retained-controller optional admission are
corrected. Native collection destroying generated Guild backgrounds was reproduced
and corrected with explicit owned texture lifetime/recreation. The live dragon
now uses its intended advanced rules and was too strong
for the prepared party; owner escaped safely. Final victory, phase 2, trophy and
bonus payout remain unaccepted. Do not count the earlier under-modified win as
advanced-superboss acceptance. Current medicine purchase/new No.16 save was not
completed; its supplies are on page 3 after eight castle upgrades.

Nonempty earned commander restoration passed during this pass; native rank/doctrine
clones still use fixture XP, not earned rendered story-war promotion. Special spell,
Unite, nested-action, counter and real-miss completeness is not inferred from native
reaction fixtures. Extra room NPCs/old warp stay disabled. Later dungeon parts and
New Game+ remain outside the accepted representative 9.1.1 loop.
[Exact hashes, evidence and campaign readiness](docs/HOMECOMING-FINAL-INTEGRATION.md).
Final unattended menu preview timed out at Main without screenshots; graphics
readiness was not resolved in that harness. Native gradient lifetime passed, but
do not claim a new full rendered-menu acceptance or an error-free Unity runtime.

Historical notes below retain their original build-specific conclusions.

## Current — Sajah staircase / 9.1.1

The owner reached actual Sajah tower rooms and completed ordinary battles on
9.1.0, then hit a native crash at the first guardian staircase. A direct zero-bound
selector reproduced the exact fault. 9.1.1 repairs it; the owner then passed the
staircase, Golden Wolf, next section, orb, exit/HQ return, No.15 save/title/reload
and Guild/movement. The measured flag-array differences are only reserved tower
bytes; war data is equal. Later parts/guardians, New Game+ and broader tactical
cases remain unaccepted. Current save association/readback passes on an empty
commander ledger; nonempty earned XP keeps historical .4 acceptance only.
[Exact evidence](docs/SAJAH-STAIRCASE-REPAIR.md). Copied checkpoint is No.1, not18;
Sajah has no direct Viki entry. Keep the unmodified dependency and scene guards.


## Earlier 9.1.0 candidate limits (read current 9.1.1 results above)

- Copied normal shutdown still records a `TMP_SubMeshUI` material/OnDisable
  null reference, previously observed in unloaded graphical tests. No exception
  was suppressed, and its cause is not established by this pass.

- No current-build Sajah exploration, guardian/exit/dungeon-save acceptance yet:
  unattended original launcher/title controls did not reach a normal campaign
  load, and the owner is unavailable. Test later using the prepared checkpoint.
- Transactional disk repair passes regressions; new native write/reload on this
  DLL is pending. Historical .4 earned XP/save/rollback is preserved, not repeated.
- Shield preview mutation is fixed and covered. Rendered multihit/AoE/counter,
  charge/Defend, special spell and nested-command completeness remains unproven.
- Native promoted/doctrine record clones pass with synthetic XP; no earned rank
  or story-war promotion gameplay claim. No XP was injected into a campaign.
- Additional castle-room NPCs and old Sindar warp remain unavailable; centralized
  Guild services remain. S2Tower is the real walkable dungeon, logical Spire is not.
- Full Content/Homecoming is an opt-in experimental campaign candidate, not a
  full-playthrough certificate. [Results and pending checklist](docs/OPERATION-HOMECOMING.md).


## Current — S2Tower dependency and Ironclad follow-up

- **Actual walkable dungeon:** requires the separate unmodified S2Tower 0.9.0
  package by dimirkoden. Current 9.0.2-s2tower.1 accepts its reviewed shared hooks
  and both plugins load in the protected copy. Cave entry, room rendering,
  guardians, post-visit Guild/Hall and dungeon save/reload are not yet accepted
  together. [Setup and exact package](docs/S2TOWER-INTEGRATION.md).
- The old logical Spire menu and `vc12` ordinary Sindar warp do **not** restore
  Sajah's cut dungeon. Old room/actor gates stay closed; no completion claim.
- S2Tower intentionally saves its dungeon flags and offers a campaign-resetting
  New Game+ crystal. This is separate from zero-story-write Hall encounters.
  Reforged progression transfer through that reset is unverified. Debug warps,
  Trace and one-hit kills must remain off for supported integration.
- Exact .4 native save association, genuinely earned nine-commander XP retention
  and old/new save rollback now pass. The sidecar disk-failure fix preserves valid
  backups and delays in-memory publication until durable write; targeted tests
  pass. Native save/reload of the changed repair DLL still needs acceptance.
- Exact .5 Sindar Plague King victory returned, rewarded and cleaned up with
  protected state unchanged. Ordinary physical/normal magic ownership and shield
  break/stagger were observed. Charge/Defend, multihit/AoE/counter completeness and
  ultrawide battle overlays remain unverified. No full-campaign certificate.
- The disappearing-Riou report stopped after private collision-observer detours
  were removed, without changing .4/save/profile. Individual hook cause remains
  unresolved. Other native-script, interop, character 26/30 and shutdown warnings
  are classified in the [Ironclad report](docs/OPERATION-IRONCLAD-REPORT.md).

Sections below preserve the earlier hash-specific status and its original limits.

## Current repair candidate — 9.0.1-resurrection.4

- [Exact .4 Pest Rat acceptance](docs/FIRST-CONTACT-CURRENT-STATUS.md): earned victory/reward/Guild return, repeat-entry defeat, resource cleanup and Retry/Guild recovery passed. Second victory and live borrowed-pack preservation were not played in this run. This does not certify every Hall trial or the broader optional v9 rework.
- [Current integration evidence](docs/NATIVE-INTEGRATION-COMPLETION.md): normal copied Guild portal entry and native post-return save/reload passed on the separately retained .3 DLL. A private observer still requests the production return API; this is not a finished player-facing dungeon loop.
- The initialized entrance has zero person-sprite entries. Native actor admission stays disabled; no borrowed castle sprite, invisible placeholder or guessed interaction position is admitted.
- Saving is deliberately unavailable during the copied experimental visit because its castle return position is not persisted. Only verified castle settlement releases that session fence. Talisman/vanilla-exit behaviour and actual interrupted-transfer recovery remain unplayed.
- The logical menu Spire is not a walkable dungeon. Its guardian rendered and escaped cleanly on the combined candidate, but there was no prepared-party earned victory or actual damage sequence. Commander XP persistence is still unobserved: the automated run selected Standard introduction, which produced no qualifying reward.
- The .3 native save loaded, but its written sidecar snapshot was not selected on reload. No earned XP existed to establish actual XP loss. The .4 fix associates the complete original save/load JSON instead of differently initialized runtime records. Managed and payload-format checks pass; the owner deferred the save-only native check. Do not promote this changed hash to native persistence acceptance.
- Normal Steam gameplay, existing profiles and original save bytes were not changed. Copied integration requires its private capability; actor/room admission stays unavailable even when config opt-ins are true. Physical native reaction hooks ran in the .4 Pest Rat sample; full native production audit, combined tactical-rework/magic/AoE/counter playback and five-resolution overlay acceptance remain pending.

## Earlier .2 repair observations (historical scope)

The following findings describe the earlier repair. They do not supersede the
.3 observations or claim acceptance of the current .4 DLL.

- The old portal's transition defect is identified: `MachiOutCom` does not launch a map change, and its forced arrival variant differs from the original default. The replacement adapter passed a genuine copied-runtime castle/Sindar/castle reference with movement and Guild reopening. Normal Guild portal/fence handling and the added dungeon interactions remain unaccepted and unavailable.
- The corrected unloaded probe now loads all eight maps and verifies Sindar's native default arrival bounds. A separate rendered reference round trip preserves the compared flags/war/character/party state, but does not verify added-actor walkability, sprite ownership or every original trigger. Native location bookkeeping fields changed; downstream talisman/save/reload behavior remains unaccepted. The earlier headless stall has ended; Guild preview attempts still recorded zero repaints, with no new visual acceptance.

- **Not gameplay-certified or installed.** Managed/profile/build verification does not prove the new reaction hooks in animated combat or native sidecar persistence.
- Native Sindar portal/on-foot injection and six-room NPC placement are unavailable even when their experimental opt-ins are true. Footprint, sprites, connected player access, native triggers and return remain unverified. The main Guild offers logical Spire, Tower/Codex and Quartermaster access instead.
- Pending combat effects now require an owned original physical/normal-magic action. Unsupported or nested action contexts retain native behavior; some optional bonuses may be unavailable there until traced.
- Multihit/AoE/counter semantics and optional-boss phase timing require a genuine combined-build combat sample. Reaction construction is not animated landed-hit proof.
- Full native production audit, five-resolution battle-overlay checks and native save/reload remain unverified. Corrected diagnostic startup/map loading now passes; graphical Guild previews still produce zero repaints. This does not establish the cause of the earlier stall. No force-close was used.
- Failed sidecar primary repair is visible and blocks ledger writes; recover the file condition before expecting progression to persist. The valid backup remains intact.
- A native warp exception cannot be safely undone by restoring coordinates alone; its fault retains the save fence until an actual campaign reload. New native entry is currently unavailable to prevent that risk.
- All historical reports below retain their original scope/date and are not current status. [Current evidence matrix](docs/OPERATION-RESURRECTION-REPORT.md).


## Current v1.55 story-tactic limits

- The Full profile activates nine more source-audited policy records. Native
  selector/stat/guard tests passed; full scripted encounters/phase transitions
  were not replayed. These are not nine newly player-accepted victories.
- Unknown callback changes, including unobserved final-Neclord main-delegate
  transitions, fail closed to native choices. No unknown transition is guessed.
- Campaign Luca and Beast Rune remain native-controlled. Hall acceptance is
  separate; legacy stat/script overrides, early invulnerable Neclord, separately
  scripted Moth and Rowd variants remain excluded.
- No whole-campaign balance certificate. Original moves can still defeat an
  unprepared party; no HP/damage/extra-turn inflation was introduced.
[Effective before/after and evidence](docs/STORY-BOSS-COVERAGE-V155.md).

## Current v1.54 balance limitations

- Whole-campaign difficulty is uneven/unproven; native fixture calculations and
  assumed parties do not prove encounter duration or campaign affordability.
- Full Content fixes renewable high-tier magic by selecting RuneRecoveryMaxLevel=2.
  Existing configs keep default4 and can retain that deliberate legacy advantage.
- MajorBosses and four Legendary story policies remain independently disabled in
  Full Preview. Policy count is not a claim that every story controller is modified.
- No Hall/Luca/Beast or Army Training gameplay replay for this audit. v1.53 acceptance
  remains attached to its own DLL. Source-native balance findings are not player wins.
[Ranked risks and assumptions](docs/BALANCE-AUDIT-V154.md).

## Current v1.53 Army Training acceptance

Exact1.53.0-army-training.1 now has an owner-earned Standard Commander Rout victory,
correct castle return, movement/Guild reopening, a real native autosave, protected
saved-data readback and successful reload. All five flags, war, character and party
records match the pre-war live fingerprint. Earned750 Potch, credited0 at999,999.
The production save restriction retired at the verified return; no save-lock fault.
Full Content Preview selects four independent drills plus supported Veteran/rewards;
original completion gates remain and defeat return stays OFF (native Game Over).
Only Commander Rout Standard was played on this DLL. Other drill/tier evidence is
historical, not new exact-hash acceptance. Fresh defaults remain conservative.
No commander XP. No Hall/Hunt/RPG/story-war code change, new DLL or Steam install.
[Exact evidence and limits](docs/history/ARMY-TRAINING-RESULTS-V153.md).


## Historical v1.53 pre-implementation blocker

The real Commander Rout/restored-autosave check remains unobserved. The current
session exposes no execution-escalation route for the previously denied copied
runtime setup; the denied action was not retried or routed through another tool.
This is not a gameplay failure or acceptance. Keep normal-build training OFF in
both generated profiles. The exact v1.52 DLL and all gameplay/configuration remain
unchanged. [One bounded test](docs/history/ARMY-TRAINING-ACCEPTANCE-V153.md).

## Historical v1.52 Army Legacy decision

The training save fence now completes rejected native save callbacks, keeps refused
intent separate from actual writes, and rejects stale/malformed protected payloads.
Managed checks and original-engine save-entry hooks passed in disposable synthetic
sessions; this is not a played drill or a successful autosave. Automatic approval
review blocked preparing the campaign test copy, even after owner confirmation.
Normal-build Army Training therefore remains default OFF and excluded from Full
Content Preview. Existing native drills, Veteran tactics and earned Potch remain
implemented. No commander XP or story-war stat progression was added: no trustworthy
native extension or save/branch identity has been established. All22 supported
Original Hall entries,10 Hunts and RPG/story-war features are preserved.
[Evidence and finish-line decision](docs/history/ARMY-LEGACY-V152.md).


## Historical v1.51.1 integration

Full Content Preview selects all22 supported Original Hall definitions and10 Hunts.
Original Luca's accepted implementation is unchanged and its exact DLL preserved.
Beast Rune victory/return/cleanup passed with a deliberately boosted disposable
party: this verifies mechanics, not normal-party balance. StoryProgression and
per-entry safety/configuration gates remain; Spoiler Mode defaults OFF and requires
confirmation. The three unresolved story witnesses can use that explicit mode.
Nightmare stays optional. Training's normal-build direct-save contract remains
OFF pending current-build restored autosave and fault-path acceptance. No XP.
[Current evidence and blockers](docs/history/FEATURE-COMPLETION-V1511.md).

Earlier sections below retain their milestone-specific historical claims.

## Historical v1.51 limits

- One complete Original Luca gauntlet passed on the recorded exact DLL, including
  native HP carry, three distinct parties, final win, party restore and Guild
  reopening. No claim of Nightmare, defeat/interruption or second full-run acceptance.
- Luca remains an independently configurable opt-in. Spoiler Mode bypasses only
  story availability and never enables a disabled implementation.
- Beast Rune earned victory and the new direct training-save fault paths are still
  open. Normal-build training remains default OFF; no persistent commander XP.
- The complete campaign and every Hall encounter are not certified. Historical
  evidence belongs to its original DLL. No beta/release has been published.
- [Current evidence and boundaries](docs/history/LAST-CHALLENGE-V151.md).

## Historical v1.50 limits

- Twenty-one definitions are implemented; source/setup checks are not21 earned
  rematches. The new final-boss loader fix permits real combat and stock defeat;
  a complete earned victory/return is still unverified. It stays an experimental
  opt-in. The earlier attempt failed in `las_field_sub_func00` before the extra
  texture loader was connected; that failure is preserved as evidence.
- Worm/Moth has an earned transformed victory and clean return on final v1.50.2.
  Its Nightmare variant remains native-prepared rather than player-accepted. The
  earlier instant-kill run was not used as proof of transformation.
- Luca's three-party selection, restoration and scene-owned inter-stage sequence
  remain unresolved. The ordered owner and private HP getter are reusable code,
  not a playable gauntlet. Commander progression remains unimplemented.
- Normal-build Army Training has an owner-earned Commander Rout win and controllable
  return on final v1.50.2, using its explicit default-off experimental contract.
  Native map return subsequently autosaved the copied checkpoint after restoration;
  `GSD2SaveData.SaveFile` alone does not cover that persistence path. The actual autosave
  matches all five protected flag arrays, war data and party data; saved224 HP loss
  matches the Worm fight. Other new-contract outcomes, direct-write fault handling
  and full ordinary-install safety remain unverified.
  A rejected return blocks training and the GSD2 save-file path for that process;
  restart and reload. It is not a universal native-write firewall.
  Legacy protected-copy training evidence does not certify every normal-install
  callback, achievement or campaign state path.
- No whole-campaign certification, beta publication or Steam installation change.
  [Current evidence](docs/history/FINAL-ENCOUNTERS-V150.md).

## Historical milestone limits

## v1.49 development limits

The expanded Hall has19 implemented definitions,16 normal story/bonus unlocks,
and19 Nightmare profiles. Eleven new encounters have original-source and native setup evidence; Mist Shade
and Rowd also passed earned victory/return on this DLL. Double Head phase playback
and remaining group command controllers still need live sampling. Nightmare balance and new stone receipt during actual combat are unplayed.
Seven unlocks intentionally designate bonus memories; they can precede their own
story appearance and do not prove an individual boss-clear. Three old unresolved
memories stay normal-locked. Twelve other native records are blocked or deferred;
[the inventory](docs/history/GRAND-EXPANSION-V149.md) states why without claiming impossibility.
Army Training's private transition harness and ambient Steam/save side effects
remain an unresolved normal-build release boundary. No commander XP/persistence.
Automated fifth-page previews can intermittently omit fixed header/footer text;
33 generated captures are not a claim of perfect visual acceptance. Live Guild
use passed during both owner fights.
The v1.48 fallback and conservative profile are preserved. No full campaign has
begun or been certified; no public installable beta is authorized.


The public source repository tracks v1.50 development. The campaign baseline is v1.40.
Earlier campaign settings are documented for `1.38.0-nightmare-campaign.1`. An
installable release remains unpublished. [Campaign settings and evidence](docs/history/NIGHTMARE-CAMPAIGN-V138.md).

- **Fresh Campaign is a proposal, not full certification.** v1.48 passed a low-level
  ordinary battle, protected save/reload, one new full Hunt loop and later rune
  recovery. Mandatory story wars/boss chains, every early formation and whole
  campaign economy remain unplayed. Review the generated profile before use.
  [Readiness and opt-ins](docs/history/FRESH-CAMPAIGN-V148.md).
- **Other Hunts remain unaccepted.** Undying Watch has exact v1.48 full-quest proof;
  Sun has historical proof. The fresh profile enables these two and leaves the
  other eight separately configurable. Source audits do not prove their routes.
- **Legacy general history labels.** Current Hunt/quest/export labels are fixed,
  but the older general battle-history wrapper still says v1.13. Correlate exact
  DLL hash and current session logs; do not treat that wrapper as version proof.
- **Nightmare balance remains preliminary.** Final v1.47 .2 has strong-party
  Golem/Abomination wins and a real growth-stone receipt. Golden Wolf's win is on
  the earlier candidate, not the final hash. New-tier defeat, reasonable midgame
  parties and full campaign economy remain unplayed. Small Abomination hits can
  round unchanged despite its 10% increment. Defaults remain off.
  [Exact evidence](docs/history/HALL-NIGHTMARE-TRIALS-V147.md).
- **v1.46 progression and balance limits.** Stone Golem and Abomination have
  source-backed post-battle gates, not paired owner-played original-story unlock
  tests. Worm, Sierra and second Harpy remain testing-only. New wins used a strong
  existing party; full campaign pacing and new-trial defeats remain untested.
  Second Harpy's native payout is retained pending real economy evidence.
  [Current evidence](docs/history/HALL-NEW-MEMORIES-V146.md).
- **Hall witnesses are corrected in v1.45.** The old v1.44 first-Harpy/Sierra/
  Golden-Wolf interpretation is superseded. Verified source links now support
  Pest Rat, first Harpy and Golden Wolf; the owner exercised normal-policy
  availability on a later headquarters checkpoint. A paired original-story
  before/after save session remains unobserved.
- **Sierra and second Harpy stay story-locked.** Individual earned-victory
  witnesses remain unproven. The trials are retained under the explicit developer
  availability override; no story completion is fabricated.
  [Exact-build outcomes](docs/history/HALL-ECHOES-EARNED-V145.md).
- **Legendary Bosses gameplay acceptance is pending.** Original selectors ran
  with disposable phase states. Transformation playback, cinematic endings and
  campaign balance await play. All three Luca fights remain native in campaign
  play. [v1.35 evidence](docs/history/LEGENDARY-BOSSES-V135.md).
- **Boss Revolution gameplay acceptance is pending.** All six new policies passed
  native selection fixtures. Rendered battles, the story endings and campaign
  balance still need gameplay. [v1.33 checks](docs/history/BOSS-REVOLUTION-V133.md).
- **Whole campaign unverified.** Native fixtures cover more than actual gameplay.
  Fairness projections are not a guarantee for every party, boss or story phase.
- **Public-hash verification is limited.** A passed its own isolated startup smoke
  with fresh public config and the rendered original launcher, not a battle/quest.
  B remains runtime-untested. Both originals are preserved. Only debug-path bytes
  changed in the public copies; original quest proof remains original-hash scoped.
- **Exact builds matter.** Sun's accepted full quest belongs to v1.12.2's0B520...
  DLL. v1.13's1A599... DLL has native regression evidence, not current-hash human
  gameplay. Full hashes and scope are in [ACCEPTANCE](docs/ACCEPTANCE.md).
- **v1.15 resource evidence only.** The original OPD async/cache stage completes;
  its public atlas iterator is empty in this binary. This does not validate actual
  tactical textures, UI/audio, full chapter ownership or live field return.
  See [resource report](docs/history/WAR-RESOURCES-V115.md).
- **Castle Army Training is experimental.** Three original scenarios have live
  tavern returns in the copied test runtime. v1.32 confirmed Veteran War 3's timed
  return and Veteran Commander Rout's earned victory. The latter earned 1,500
  Potch at the purse cap. Below-cap credit, War 3 defeat return and a second
  consecutive War 3 run remain unverified. Commander XP and persistent army
  progression are deferred. [Exact-build training evidence](docs/history/ARMY-TRAINING-V132.md).
- **Story-war transitions incompletely played.** v1.36 checks native decisions
  in wars 1, 2, 3, 6, 10, 13 and 15. Full battles and their returns await gameplay.
- **Legacy major bosses opt-in.** Earlier Lucia/final Neclord policies have not completed rendered
  multi-party/phase/story validation. Public EnableMajorBosses=false. Seven earlier
  admissions also do not certify every move or transition.
- **Dreamer and Thornwake await full gameplay acceptance.** Both are native-tested
  and enabled in fresh v1.38 settings. Thornwake's Greenhill City region is verified. Its exact travel
  route remains unplayed.
- **Grand Guild routes and battles.** All seven new contracts have verified
  original field/encounter links, setup, assets and reward preparation. Exact
  story access windows, complete trips and campaign balance are unplayed.
- **Guild map coverage.** The attendant is scoped to the exact Suggestion
  Box corridor (`vk07`, event variant 3). The copied game rendered the Guild
  screens in preview. v1.48 live field acceptance and corridor Guild report/reacceptance
  passed; a current-hash protected Training return was not exercised.
- **Session-only contracts.** Actual loading/restart clears accepted/unreported
  state. Optional field reissue can start a fresh local contract. It cannot
  restore a completed report.
- **Reward limits remain native.** Rolled loot takes priority over the fallback;
  inventory capacity, decline and money cap apply. Offers are not inventory receipt.
- **Historical UI labels.** Unchanged binaries may still call Sun experimental or
  say acceptance is pending. Later documentation records exact v1.12.2 proof; the
  DLL was not rebuilt just to update those labels.
- **Hard is not the target.** Record admission is Normal/Hard component-tested,
  with historical Hard encounters, not a full Hard campaign/boss/hunt acceptance.
- **Locale/input/resolution coverage is limited.** English and selected physical
  keyboard/controller paths were observed; every mapping/display mode is unverified.
- **Uninstalling does not undo saved growth.** Back up before using the character
  module; original game save routines can retain mod-influenced values.

## Compatibility and reporting

Use the exact game hashes and BepInEx 6 IL2CPP x64 family in INSTALL.md. BepInEx 5,
Mono or interop generated for another build is unsuitable. HarmonyX/Il2CppInterop
come with the separate loader. Suikoden Fix, PKCore and S2 Character Mod are not
required. Their MP/HP/reward/character/war patches can overlap; coexistence is not
guaranteed. Foreign hooks or unexpected signatures can disable modules rather
than risk duplicate scaling.

If UI blocks controls, cancel/exit normally and disable the castle module if needed.
Keep debug/probes off. For failed entry/story transitions stop, preserve the
pre-event backup and report evidence; do not force a result or alter story flags.

Include internal mod version/hash, game build, difficulty, area, party and relevant
settings, reproduction steps and selected redacted log lines. Remove personal paths
and identifiers. Never attach tokens, proprietary binaries, generated interop,
metadata, full development logs or someone else's save collection to public issues.


## Historical development notes

### v1.16 development note

v1.16 isolated graphics tests reproduce a TMP_SubMeshUI.UpdateMaterial shutdown exception, including a no-header/probe baseline on the exact DLL. Bounded header initialization/cleanup has zero observed runtime errors, but full application shutdown is not error-free. Full WarRes.Load, chapter entry and field return remain unverified.


### v1.17 development note

v1.17 has no verified genuine field suspension/return or complete campaign/casualty isolation. Isolated graphics shutdown emits a TMP_SubMeshUI exception and JobTempAlloc warning, also reproduced without a session. Track-specific cleanup success does not establish global application leak freedom.


### v1.18 development note

No genuine field continuation evidence exists for v1.18. The native field-capture branch has not run on a normally loaded MapChapter. Audio/filter/coroutine/save callback owners remain incomplete. Zero save/event activity at a launcher is not field isolation proof.


### v1.19 development note

v1.19 has no human current-hash field/menu/complete-quest acceptance. Dreamer/Thornwake remain native/component-only; Greenhill City region is verified but Thornwake exact travel route is unplayed. A preparatory unloaded asset render timed out, then passed on retry; final native render passed. Existing shutdown exceptions/warnings remain documented.


### v1.20 development note

No v1.20 player-earned boss fight or story transition was tested. Harpy can still deal heavy damage to an underprepared illustrative party; critical/status/rune/full-fight interactions remain uncertain. Existing major policies are Lucia and final Neclord; earlier references to Luca were erroneous. No new earlier-Neclord or Luca phase changes. Boss tactics remain Normal-only.

</details>
