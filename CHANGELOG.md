# What’s new

## [10.0 · Dunan Ascension](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/tag/v10.0.0) — First public release

**[Windows installer](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/download/v10.0.0/Reforged-Nightmare-10.0-Setup.exe)** · **[Steam Deck ZIP](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/download/v10.0.0/Reforged-Nightmare-10.0-Steam-Deck.zip)** · [How to play](docs/DUNAN-PLAYER-GUIDE.md)

- Steam Deck players can now install directly from Desktop Mode using the [mod and loader ZIPs](docs/STEAM-DECK.md). The 10.0 plugin and settings are unchanged. The files passed an extraction and merge check. Physical Deck testing is pending.

- Build a new party around reworked recruits, runes and Unite attacks. Watch for charges, break shields and build Momentum.
- Visit the Guild for ten Hunts, boss rematches, castle upgrades and expeditions.
- Lead officers through training and ten skirmish objectives. Earn promotions that carry into supported story battles.
- Add the optional walkable dungeon at Sajah with [S2Tower by dimirkoden](docs/WINDOWS-SETUP.md#2-choose-the-optional-dungeon).
- Windows setup now finds the game and installs the tested 10.0 plugin and settings. The full campaign is still being playtested. [Known issues](KNOWN_ISSUES.md)

## Development history before launch

## 10.0 tooling — Windows PC setup preview

- Added [Windows setup source](docs/WINDOWS-SETUP.md) for a fresh install or same-version repair. Checks the game, finds Steam libraries, verifies the loader and installs the Dunan Ascension profile. The optional Sajah dungeon uses the player's unmodified S2Tower ZIP.
- Preserves existing settings and refuses conflicting files. Older versions still require manual migration. No gameplay or Steam Deck changes. No installer download or release published.

## 10.0 documentation — Steam Deck

Added [SteamOS and Proton setup instructions](docs/STEAM-DECK.md), including controller shortcuts, transferring progression and disabling the loader. No gameplay or configuration changes. Steam Deck play remains unverified.

## 13 December 2026 — Personal Steam installation and guide refresh

- Installed the unchanged 10.0 gameplay build with the Dunan Ascension profile. Verified Steam launcher startup, both plugins, all 20 S2Tower files and unchanged saves. No campaign was started.
- Updated the project overview, installation steps and [guide index](docs/README.md). [Installation evidence](docs/INSTALLATION-STATUS-V10.md) is separate from the protected battle result. No new gameplay build or public release.

## 13 December 2026 — Hold the Fort gameplay acceptance

The existing 10.0 DLL passed one player-earned Standard survival victory in the protected copy. Correct castle return, 2,200 Potch credited, one contract record and all nine promoted officers were verified. The manual save restored the same progression as the return autosave. [Evidence and remaining limits](docs/DUNAN-ASCENSION.md#live-checks). Documentation only.

## 13 December 2026 — Dunan Ascension 10.0.0-dunan-ascension.1

- Reworked ten native skirmish objectives on three stock war sources, unified source selection and Veteran admission, added an objective HUD, contract records, tactical preferences and role-correct War College awards.
- Replaced the long Guild list with a headquarters dashboard, Army Command, regional Archives, separate supplies and upgrades, and deliberate purchase confirmation.
- Added regional Survey and Recovery expeditions with earned supply lines and native requisitions.
- Repaired Defend stacking, healing from uncommitted damage, ordinary high-HP classification and unreachable Nemeses. Adjusted fatigue and two enemy roles. Kept native growth, rune limits and story-boss safeguards.
- Fixed treasure-only save completion, stale callbacks, fresh campaign carryover, ledger validation and purchase ownership. Repaired graphical preview collection.
- [Evidence and limitations](docs/DUNAN-ASCENSION.md) · [Player guide](docs/DUNAN-PLAYER-GUIDE.md). Protected candidate only. Steam stays on 9.2.

## 11 December 2026 — final personal installation (no new gameplay version)

- Install exact accepted 9.2 DLL and complete unmodified S2Tower 0.9.0 locally
  under explicit owner authorization. Generate/apply Homecoming with treasures
  enabled and unsafe/debug/anti-overlevel/Spoiler Mode options OFF.
- Archive previous mod-only progression locally for a clean fresh-campaign start;
  preserve all 14 original Save-tree files, unrelated settings and exact 9.1.2
  fallback/configuration. No test saves or diagnostic plugins imported.
- Actual Steam launcher/startup and normal quit verified without campaign input.
  Keep documented gameplay limits and known shutdown diagnostics; no new balance
  changes, build, Release or playable publication. Freeze feature development.
  [Installation record](docs/INSTALLATION-STATUS-V92.md).

## 9.2.0-reforged-treasures.1 — Operation Treasure Hunter

- Add authored regional reward profiles for 212 audited ordinary native monster
  records (70 displayed names), 43 walking tables and 76 eligible original items.
- Preserve native drops; one weighted extra offer per eligible empty-slot victory,
  with Common/Uncommon/Rare/Exceptional bands and isolated treasure RNG.
- Integrate Apex rarity bonuses and affix preferences without changing existing
  enemy stats, Potch/EXP, native loot probabilities or farming freedom.
- Confirm native bag receipt before discovery/notification. Recalculation,
  repeated callbacks, escape, defeat, full bags and unknown ownership cannot
  create duplicate or falsely reported rewards.
- Add native-style paginated Guild treasure journal and F5 reference; discoveries
  use optional deep-copied fields in the existing save-associated sidecar.
- Enable the supported module in newly generated Homecoming settings; preserve
  conservative defaults, original Steam/saves/configuration, S2Tower and fallbacks.
- Managed/statistical/native inventory component checks pass. Owner ordinary Tinto
  victory and readable field journal confirmed; no extra offer rolled. Final label
  update verified separately. Automatic preview produced no captures.
  [Treasure guide](docs/REFORGED-TREASURES.md) · [Build evidence](publication/reforged-treasures-9.2.json).

## 9.1.2-homecoming.1 — final integration corrections

- Make charge/Defend forecasts and Overdrive expiry queries read-only; advance
  state only on committed hits/gains. Targeted failing regressions now pass.
- Correct optional encounter admission for exact source-verified leases retaining
  native controllers. Existing dragon modifiers now run (30,260 HP/seven shields);
  ordinary story-boss admission and native controllers remain protected.
- Owner's final dragon attempt escaped: correct castle return, zero rewards,
  protected snapshots equal and cleanup complete. No final victory claim.
- Existing pre-/post-training saves restored zero versus nine earned commanders
  during this pass. Native production rank/doctrine clones pass with synthetic XP.
- Clarify where Quartermaster supplies are paged. Current purchase/new-save check
  remains incomplete. No accepted dungeon or boss marathon was repeated.
- Reproduce native asset collection destroying all three generated Guild textures;
  retain/recreate/release only renderer-owned gradients. Original native collection,
  owned destruction, unrelated retention and reacquisition pass. Preview harness
  now checks the renderer's actual catalogue count and includes the supplies page.
- Managed/native component/profile checks pass. Exact DLL SHA256:
  `822D7CDD8E9658222DBE4ECCD888336E0ED0072CD364D911D432B474FE18B5E8`.
  [Measured results and campaign selection](docs/HOMECOMING-FINAL-INTEGRATION.md).
  Steam, personal saves/settings and fallbacks preserved; no playable release.

## 9.1.1-staircase.1 — native single-formation crash

- **Real gameplay follow-up on the same DLL:** owner passed the formerly crashing
  staircase, Golden Wolf guardian, next section, orb pickup, normal exit/HQ return,
  No.15 manual save/title/reload and Guild/movement. Native callback, durable
  sidecar association/readback and retained guardian/orb flags confirmed.
  Other protected flag arrays and war data matched the exact loaded checkpoint.
  Later parts/New Game+/broader tactical coverage are not inferred from this.

- Reproduce the reported Sajah staircase crash at the same native fault offset
  with a campaign-free zero-bound call to the production hunt selector.
- Preserve the native zero/no-RNG result before its failing short trampoline;
  nonzero bounds and all hunt/story/resource guards remain native and unchanged.
- Add this boundary to the existing native Hall fixture so explicit formation
  selection no longer hides it. Private exact-DLL native result/RNG probe passes;
  managed suites and deterministic Release pass. The retry result is recorded above.
- Owner observed actual S2Tower rooms 0–5 and two ordinary wins on 9.1.0. No claim
  of complete dungeon acceptance. Correct copied slot to No.1 and Sajah directions;
  private owner launcher opens visibly. S2Tower/Steam/personal saves untouched.
- SHA256 `B76D15AAA1D4CB37A09A7BF4E55D4537768999A5CDC9FAB09AECDD7BB6C80DF4`.
  [Evidence and remaining checks](docs/SAJAH-STAIRCASE-REPAIR.md).


## 9.1.0-homecoming.1 — campaign integration candidate

- Fix shield/stagger damage and HUD queries mutating state before a committed hit;
  guardian/superboss modifiers share a read-only turn projection. Regression first
  reproduced the defect, then passed. No new native hooks or balance multipliers.
- Add separate no-overwrite Homecoming configuration generation and CI checks:
  Full Content, tactical systems, progression, bounties, optional Nightmare and
  credited external S2Tower settings; unsupported scene/defeat/extra-war gates off.
- Preserve accepted .4 earned progression and .5 guardian evidence. Final combined
  native startup and standalone native promoted-record clones pass; fixture XP is
  not earned promotion. Real Sajah exploration, current native save/reload and
  broader rendered tactical acceptance remain pending while owner is unavailable.
- Exact deterministic DLL SHA256: `49490AA832AEE80DD033D8D915D08AD48CF9FDF3A84F90690657957E7870F30E`.
  [Results and later consolidated checklist](docs/OPERATION-HOMECOMING.md).
  Steam/personal saves/config unchanged; no public playable artifact or Release.


## 9.0.2-s2tower.1 — real walkable-dungeon dependency

- Add a separate, credited **S2Tower 0.9.0 by dimirkoden** dependency for Sajah's
  actual cut dungeon. No third-party code, artwork, pack or event bytes bundled.
  Include original download, exact package metadata and a no-overwrite installer.
- Order S2Tower before Reforged; accept only the verified complete package's
  reviewed shared hooks with debug options off. Unknown hooks and other packages
  retain fail-closed rejection. Initial Trace-hook overlap was caught and resolved
  narrowly; both plugins and the isolation guard now load in the protected copy.
- Guild names the real walkable Sajah destination and labels the old logical
  Spire as menu content. Existing challenge mechanics/rewards and scene gates
  remain intact. Tower traversal and New Game+ are not accepted together yet.
- Include the Ironclad sidecar repair: failed replacement cannot first overwrite
  the valid backup; memory association publishes only after successful disk
  write. Failed sidecar writes show a Guild warning without falsifying native
  save completion. Windows disk-failure/retry regressions pass.
- Record exact .4 native association, earned nine-commander save/reload/rollback
  and .5 advanced guardian victory separately from this changed binary's startup.
  [Dungeon dependency](docs/S2TOWER-INTEGRATION.md) · [Ironclad evidence](docs/OPERATION-IRONCLAD-REPORT.md).

## First Contact current-DLL owner acceptance — no rebuild

- On the unchanged 9.0.1-resurrection.4 DLL, Pest Rat Original rendered, fought
  through original native combat and ended in an earned victory. Credited20,000
  Potch and one native Poison Orb; returned to captured Guild position and reopened.
- A repeat entry naturally ended in defeat/stock Game Over, with zero reward.
  Both outcomes preserved the five flags, war and checked progression, and released
  owned scene/pack resources. Stock Retry rebuilt Headquarters; movement/Guild worked.
- No writes during either battle. Retry produced one expected native autosave in
  the copied tree. No broad flag restoration, forced result or production change.
- This is one win plus repeat defeat, not two wins, sidecar acceptance or a full
  v9 combat certificate. [Exact evidence and limits](docs/FIRST-CONTACT-CURRENT-STATUS.md).

## First Contact request review — documentation / private diagnostics

- Reconciled the older v1.41 assignment with the existing rendered v1.41/v1.42
  acceptance. Preserved later Hall content and the unchanged .4 gameplay DLL.
- Corrected a private observer's startup singleton query, which attempted to
  construct abstract Chapter. Corrected copied startup renders the original
  intro/title without that error; compatibility guards remain intact.
- Current unattended input did not load a campaign. No new Hall fight, victory,
  defeat, reward or return is claimed. [Exact evidence scope](docs/FIRST-CONTACT-CURRENT-STATUS.md).

## 9.0.1-resurrection.4 — exact native-payload sidecar association

- Found a real association gap after the .3 copied native save/title/reload:
  the sidecar was written, but its saved snapshot was not selected on load.
  The introductory drill earned no commander XP, so no XP loss is claimed.
- Bind the frozen sidecar snapshot to the canonical complete JSON passed to
  original native save/load hooks, rather than mutable post-load runtime data.
  Native saves are not altered. Existing success-callback, campaign-owner,
  slot-retention and corrupt-ledger write protections remain in place.
- Keep exact legacy lookups for old snapshots; never import by slot or name.
- Deterministic Release and retained managed/profile checks pass. The native
  payload format is accepted in an offline component check. No .4 rendered
  acceptance: the owner deferred the save-only check. Preserve the .3 artifact
  and its separate portal, native Escape and save/reload evidence below.
- Walkable actor admission remains disabled. This is an integration candidate,
  not a completed dungeon, commander-XP acceptance or Steam installation.

## 9.0.1-resurrection.3 — copied-runtime Guild integration candidate

- Preserved the verified native map-change adapter. Added a queued Guild portal
  handoff that waits for dialogue/input release and retains exact session owners.
- Fence saves from selection through the session-only visit and return. Actual
  idle castle settlement releases saving; native loading resets the session.
  Ordinary unowned saves and system settings keep their existing handling.
- Normal copied Guild entry/cancellation, native arrival/movement, production
  return API, actual native write/title/reload and Guild reopening passed.
  Return initiation still uses the private observer; an in-world return is absent.
- Recorded live native collision and rendered geometry. Zero destination person
  sprites and incomplete placement/resource ownership keep dungeon actors disabled.
- Logical Spire guardian entry/rendering and native Escape/zero reward/cleanup
  passed. No earned guardian victory, reaction-playback or commander-XP retention
  is claimed. The introductory Standard drill returned normally but did not earn XP.
- Bounded copied-run diagnostics reuse existing combat hooks; no new combat or
  training balance, outcome override, save format, content or Steam installation.
- [Evidence and explicit blocked gates](docs/NATIVE-INTEGRATION-COMPLETION.md).

## 9.0.1-resurrection.2 — Sindar transition correction, still disabled

- Confirmed that the old `MachiOutCom` portal call only invalidates a town marker;
  it does not start native map loading. Replaced the dormant entry/return code with
  an adapter for native map-change preparation, step 31 and `EventGameWorkSet`.
  No event interpreter or command bytecode is fabricated.
- Native default-arrival lookup selects original `vc12` variant 0 at 304,536,
  rather than forcing variant 1. Return records the actual castle player position.
  Native cache-owner fields are no longer assigned by the portal.
- Added exact cached-source provenance before actor injection, full-width snapshot
  restoration including `b_townno`, and settlement on the subsequent owned idle
  field rather than inside `EventInit`.
- Copied-runtime startup and all eight original map asset inspections passed on
  this hash; the original default arrival exists and is in bounds. Owner normal
  castle-door evidence belongs to the preceding `.1` DLL. The subsequent copied reference on this DLL rendered
  Sindar, returned to the castle and passed owner movement/Guild checks. Compared
  flags/war/character/party matched; native location/timer fields changed. This
  does not accept the added actors or complete dungeon lifecycle.
- Both native scene gates remain unavailable. No Steam installation, personal
  configuration change, beta, release or playable-dungeon claim.

## 9.0.1-resurrection.1 — repair candidate (28 November 2026)

- Observable ledger recovery: failed primary repair preserves the valid backup and blocks writes.
- Native-action-scoped pending combat effects; magic uses original allocated action identity and inner resolved reaction amount. Cancellation/nesting/foreign contexts cannot reuse pending effects.
- Remove double-subtracted HP in optional-boss phases and player Surge/Riposte thresholds.
- Complete additional warp fields, guarded settlement and fault retention. Bounded all-or-nothing connected placement replaces guessed candidates.
- Main Guild routes Codex, Quartermaster and logical Sindar services independently of room NPC distribution.
- Native dungeon and room admission unavailable pending real footprint/sprite/event/return evidence. Existing logical services retained.
- Explicit A/B/C/D test profiles and deterministic, debug-path-free Release build.
- Managed/profile checks pass; partial earlier native map observations only. Final native/graphical/gameplay/persistence checks remain blocked by a stalled copied startup process. No Steam installation change.
- SHA256: `EC55A2DC02F8C5D952C7DFDA3C051BB4FA0DB5760D9E9DE82D5A133A4284EF39`.
- Follow-up: remove a lazy chapter-singleton read from the private map diagnostic; the graphical retry timed out, so corrected diagnostic runtime and final gameplay remain unverified.
- [Detailed evidence and known limits](docs/OPERATION-RESURRECTION-REPORT.md). Historical Phoenix reports are retained, not promoted to current-build acceptance.


## 9.0.0-phoenix.3 — Walkable Sindar Ruins (`vc12`) Collision-Verified Placement, Spawn Snap & On-Foot Entry

- **Walkable Tile Verification & Spawn Snap (`WalkableDungeonRuntime.cs`):** Replaced blind `bx ± 3` offsets with native `BGCON.EventMapAtariCheckF1` + `tokusyu_atari` collision-verified floor scanning for all 4 physical Sindar Ruins nodes (Entrance/Ascend Portal, Sindar Puzzle, Secret Shrine, Stairwell Guardian), plus automatic player spawn snapping in `AfterInit` so warping from `vk07` never places the player in a wall.
- **Native Portal Transfer + Safe On-Foot Entry (`WalkableDungeonRuntime.cs`, `CastleDialogue.cs`, `CastleGuildRuntime.cs`):** Updated `WarpIntoSindarDungeon` / `WarpBackToCastle` to use town-to-town `ctyp = 2`, `ostep = 0`, and `m1ano/m1vno`, and added `"Unseal Sindar Ruins (Walk on Foot)"` (`ArmOnFootEntry`) so players can also walk straight into Sindar Ruins (`vc12`) from the World Map to explore the real walkable dungeon.

## 9.0.0-phoenix.2 — Battle Overlay Bottom-Right Docking, Opaque Backing & Boss Display Names

- **Battle Overlay Non-Overlap (`HuntGuildOverlay.cs`):** Moved the Guard Shields strip, `F4` Tactical Scanner, and Party Buffs / Turn Order / Live DPS panels from top-left (where they covered Suikoden II's native `Fight / Let Go / Bribe / Auto` menu) to **bottom-right / bottom-center**, keeping top-left, bottom-left (enemy name), and top-right (party HP) completely unobstructed.
- **Opaque Window Backing (`HuntGuildOverlay.cs`):** Added a guaranteed solid Suikoden II deep-navy backing fill inside `Window()` before the vertical gradient so native UI elements never bleed through overlay windows.
- **Boss Display Name Resolution (`Reforged2Runtime.cs`):** Added `HallTrialCatalogue`, `SuperbossRuntime`, and `CirculatingPathsRuntime` display-name lookup to `ResolveEnemyDisplayName` so story bosses (e.g., `boss_sei_00` -> `Celestial Sword`), Secret Superbosses, and Spire Guardians never display raw internal IDs.

## 9.0.0-phoenix.1 — Project Phoenix Deep Stabilization & Audit Pass

- **Persistence Backup-Clobber & Missing-Primary Recovery (`ArmyProgressionRules.cs`):**
  - Fixed a P0 backup-clobber defect where recovering from `.bak` left a corrupt primary on disk that `SaveIndexToDisk` would copy over `.bak` on the next save. `LoadIndexFromDisk` now immediately repairs primary atomically from `.bak`, and `SaveIndexToDisk` validates the existing primary via `TryParseIndex` before promoting it to `.bak`.
  - Added missing-primary `.bak` recovery (repairs primary if `.bak` is valid; fails closed with `WriteBlocked = true` if `.bak` is corrupt).
- **100% Pure Combat Calculation vs Committed Native Hits (`Reforged2Runtime.cs`, `SuperbossRuntime.cs`, `CirculatingPathsRuntime.cs`, `NightmareReworkRuntime.cs`, `DifficultyPatches.cs`):**
  - Removed all remaining side-effects from `CalcPlayerDamage` / `PlayerCalcMagicDamage` (`ApplyPlayerPhysical`, `ApplyPlayerMagic`, Superboss Flame Barrier / phase shifts, and Spire Guardian Mirror Reflection / Chrono Cataclysm).
  - All lifesteal, Surge/Riposte/First Strike consumption, Armor Break stacks, Arcane Chain counts, Momentum, Bounties, DPS tracking, Boss Telegraphs, reflect damage, and boss phase/shield refills now commit exclusively inside `PM_DATA.DamageSetReActionData` / `PM_DATA.SetMagicDamageChara`.
- **Experimental Warp Atomic Rollback & Save Fencing (`CirculatingPathsRules.cs`, `WalkableDungeonRuntime.cs`, `TrainingNativeSave.cs`):**
  - Added `WarpCoordinateSnapshot` and `WarpTransitionGuard`: failed `WarpIntoSindarDungeon` / `WarpBackToCastle` calls now roll back all 11 native coordinate/mode fields on exception, reject re-entrant warps, and fence campaign saves (`TrainingNativeSave` / `TrainingSaveIntent`) until map initialization settles.
- **Zero-Warning Build & Adversarial Regression Suite (`NightmareReworkRules.cs`, `tests/ArmyProgressionTests.cs`):**
  - Eliminated the CS0649 test-project warning (`0 warnings` across both plugin and test projects) and expanded the managed suite to `247` Reforged v9 checks covering backup-clobber prevention, missing-primary recovery, 14-slot retention, warp rollback/save-fencing, and balance-cap composition.
  - Added comprehensive audit report in [docs/V9-DEEP-STABILIZATION-REPORT.md](docs/V9-DEEP-STABILIZATION-REPORT.md).

## 9.0.0-polish.1 — Native Integration, HUD Minimalism & Balance Polish

- **Ornate-Corner Padding Audit (`HuntGuildOverlay.cs`):** Padded every `UI_Com_Frame001_001` window (War Command bar, Sindar Spire HUD pill, Battle Pill, Battle Callout Banner, Guard Shield Strip, `F3` Guide, `F4` Tactical Scanner & Party Panel, `F5` Bestiary/Honors/Dossier) clear of the `26×26` ornate corner glyphs so text never collides with borders.
- **Native Suikoden II Battle Minimalism (`HuntGuildOverlay.cs`):**
  - Removed the default `"F4 Scan · F3 Guide"` corner tutorial nag on ordinary fights — the corner pill now appears only when real combat state (Star Bonds, Momentum/Overdrive, Apex/Nemesis/Tower/Superboss/Spire, Streak, or Morale) is active.
  - Consolidated the 3-box stacked combat feed into a single clean top-center Suikoden II-style battle callout banner.
- **Stacked Player Damage Soft-Cap (`Reforged2Rules.cs`, `Reforged2Runtime.cs`):** Added a clean multiplier ceiling (`2.25×` in ordinary/campaign fights, `2.75×` in endgame optional encounters) so stacking Perks, Talents, Overdrive, Relics, Trophies, and Cycle bonuses stays rewarding without breaking boss pacing.
- **In-World Castle Access (`CastleDialogue.cs`, `CastleGuildRuntime.cs`):** Added `"Inspect Bestiary, Honors & Dossier"` directly inside **War Chronicler Orin**'s dialogue so players can read their chronicle in-world without needing function keys.

## 9.0.0-stabilization.2 — Native Reaction Commit Separation & Immutable Save Snapshots

- **Native Action/Reaction Ownership (`NightmareReworkRules.cs`, `NightmareReworkRuntime.cs`, `DifficultyPatches.cs`):**
  - Separated pure damage calculation (`CalcPlayerDamage` / `PlayerCalcMagicDamage` / `CalcMonsterDamage`) from committed hit effects (`PM_DATA.DamageSetReActionData` and `PM_DATA.SetMagicDamageChara` with re-entrancy protection).
  - Repeated damage calculations for the same hit now return identical values without mutating shields, stagger, HP, or Momentum; cancelled/missed attacks never consume effects; distinct legitimate same-turn attacks (multihits, Double-Beat, counters, AoE) each commit cleanly through native reaction calls.
- **Immutable Pending Save Snapshots (`ArmyProgressionRules.cs`, `ArmyProgressionRuntime.cs`, `TrainingNativeSave.cs`):**
  - `CapturePendingSave` now freezes an immutable `PendingCampaignSave` clone of `Current` at save start; `CommitObservedCampaignSave` commits that frozen snapshot only on confirmed success (`cb(true)`), rejects stale-owner completions after campaign switches, and preserves original native save callbacks via `try/finally`.

## 9.0.0-stabilization.1 — Stabilization & Ownership Repair Pass

- **Priority 1 — Persistence Retention, Corruption Safety & Save Ordering (`ArmyProgressionRules.cs`, `ArmyProgressionRuntime.cs`, `TrainingNativeSave.cs`):**
  - Replaced blind 512-entry FIFO eviction with save-slot-pinned retention (`MaxLedgerEntries = 4096`) so the latest snapshot of every distinct save slot (`Data01`, `Data02`, etc.) is protected from eviction by repeated saves in other slots.
  - Enforced consistent UTF-8 byte limits (`MaxLedgerJsonBytes = 32 MiB`) across both `TrySerializeIndex` and `TryParseIndex`.
  - Added `LoadIndexFromDisk` / `SaveIndexToDisk` with pre-overwrite `.bak` backups, non-destructive `.corrupt.<ticks>.bak` quarantine, automatic `.bak` recovery, and **fail-closed write blocking** when both primary and backup are unreadable (preventing an empty in-memory ledger from overwriting on-disk progression).
  - Bound `SystemSave.Save` campaign fingerprints on async callback completion (`cb(true)`) rather than speculative request-start when a callback is present; cleared all optional-encounter runtimes on `GSD2SaveData.LoadDataCore`.
- **Priority 2 — Owned Optional Encounters (`OptionalEncounterLease.cs`, `HallFirstContact.cs`, `Combat.cs`, `TowerOfDunanRuntime.cs`, `SuperbossRuntime.cs`, `CirculatingPathsRuntime.cs`):**
  - Tied Tower of Dunan, Secret Superbosses, and Sindar Spire Guardian runs to explicit `OptionalEncounterLease` tokens bound to the accepted Hall `Trial` and native `BATTLE_WORK` pointer.
  - Removed unconditional optional completion callbacks from `WinEnd` / `NotWinEnd` so unrelated battles can never complete or abort optional activities.
  - Wired authoritative exact-once victory completion in `Combat.Complete` (`battle_exit99`) **after** `Reforged2Runtime.OnBattleVictory` so Tower post-victory healing works legitimately during reward completion while remaining unavailable in unrelated battles.
  - Wired cancellation/teardown rollback in `HallFirstContact.Finish` and `Combat.Clear` for async asset/scene failures, admission rejections, and aborts.
- **Priority 3 — Action Accounting & Fair Combat (`NightmareReworkRules.cs`, `NightmareReworkRuntime.cs`, `DifficultyPatches.cs`, `Combat.cs`, `Settings.cs`):**
  - Replaced per-target charge toggling with turn-scoped `EnemyChargeTracker`: AoEs telegraph once on the charge turn (never unleashing on target 2 of the same AoE), unleash uniformly across all targets on the next turn so Defend sees `IsUnleashing(turn)` on every target, and retire cleanly on the following turn or when Stagger-interrupted.
  - Passed actual attack classification (`isMagic` from `attack_type == 2`) through `DamageScope.Apply` and `FinalBossDamagePatch`.
  - Added per-`(turn, actor, target)` commit deduplication for shield breaks, Thorned reflect, Defend-heal/Momentum, and Vampiric leech.
  - Decoupled `EnableRuneRegeneration` in `Combat.Complete` so disabling rune recovery no longer suppresses `Reforged2Runtime.OnBattleVictory` or optional-encounter completion.
  - Separated `EnableAntiOverlevelScaling` (default `false`) into its own independent config toggle.
- **Priority 4 — Field/Dungeon Safety & Truthful Framing (`HallFirstContact.cs`, `CastleRoomNpcRuntime.cs`, `WalkableDungeonRuntime.cs`, `CastleDialogue.cs`):**
  - Restored strict `vk07` Hall invariants by default; gated multi-room Castle NPCs behind `EnableExperimentalCastleRoomNpcs = false` (with native `BGCON.EventMapAtariCheckF1` & `tokusyu_atari` trigger-clearance checks) and gated `vc12` map warping behind `EnableExperimentalSindarDungeonWarp = false` (with full idle/save/script/war preconditions).
  - Clarified all UI and documentation: the 6-stage Sindar Spire is a mod-authored gauntlet inspired by Sajah cut-dungeon lore using logical floor state (optionally reusing native `vc12` when the experimental warp gate is enabled), not recovered original cut maps.

## Unreleased (v1.56 development) — Army Progression, Drill Directives, Synergy & Optimizations

- Added opt-in **Permanent Army Progression** (`EnableArmyProgression = false`):
  commanders earn persistent XP from qualifying Army Training victories and
  advance through five military ranks (Recruit → Marshal) with selectable
  **Vanguard / Bulwark / Tactician** Doctrines using safe, delegate-verified
  native `SP_*` abilities on disposable `WAR_CHARA_TYPE` clones.
- Solved save-branching safely via a **content-addressed save-bound sidecar
  ledger** (`BepInEx/NightmareRebalance/army-ledger.json`) keyed by the SHA256
  fingerprint of native campaign records on `SystemSave.Save` /
  `GSD2SaveData.LoadDataCore`. Native `gsd2/DataXX` saves remain 100% vanilla.
- Added opt-in **Drill Directives** (`EnableDrillDirectives = false`): `Iron Wall`,
  `No Field Medicine`, and `Forced March` (6-turn cap) with bonus XP and Potch.
- Added opt-in **Cross-Theater Synergy** (`EnableCrossTheaterSynergy = false`):
  Veteran drills arm `+1` morale rune charge for the next ordinary RPG victory,
  and Hall of Echoes Nightmare clears award `+35 War XP` to party commanders.
- Added **Commander Roster**, **Drill Directive**, and **Tactician's Codex**
  entries inside the Castle Guild's Army Training menu while preserving all
  existing top-level Services indices and Guild navigation tests.
- Upgraded the Castle Guild NPC & menu UX: context-aware NPC greeting banners
  with live status badges (`[!] Report Ready`, `[★] Morale`), Left/Right fast
  page-flipping, hold-to-repeat Up/Down scrolling, animated cursor bob, nested
  breadcrumbs, Commander XP progress bar, and color-coded availability tones.
- Added opt-in **Multi-NPC Castle Hub** (`EnableExpandedCastleNpcs = false`):
  flanking **Drill Sergeant** (direct Army Training) and **Echo Archivist**
  (direct Hall of Echoes) with collision-free tile checks, plus a live
  **Pre-Battle Readiness Strip** (party avg level, active Star Bonds, morale) on
  Hunt and Hall confirmation screens.
- Wired native **Story War victories** into `ArmyProgressionRuntime` and added
  6 lore-driven **Star Bonds** (10 total: *Genkaku's Legacy*, *Mercenary
  Veterans*, *Arcane Resonance*, *Vampire Hunters*, *Wandering Blades*, and
  *Rokaku Shadows*).
- Added **Reforged 7.5: Living Castle Hub & Multi-Page NPC Dialogue (`7.5.0-living-castle.1`)**:
  - Stationed **3 new interactive Castle NPCs** (7 total in the Castle Hub) using
    collision-free tile checks and audited sprites: **Tower Keeper Kaelen**,
    **Field Scout Lyra**, and **War Chronicler Orin**.
  - Added a classic **Suikoden II Multi-Page Dialogue & Interactive Choice
    System** (`CastleDialogue.cs`) with floating Speaker Nameplates, animated
    choice boxes, in-character lore/tactics briefings, and dynamic reactive
    dialogue responding to your Highest Tower Floor, Active Nemesis, Field
    Bounty, Dunan Honors, Bestiary, and top Army Commander.
- Added **Reforged 7.0: True Nightmare Combat Rework (`7.0.0-nightmare-rework.1`)** (`EnableTrueNightmareRework = false`, opt-in):
  - **Enemy Guard Shields & Stagger:** Bosses (`5`), Elites/Apex/Hunts/Nemesis (`3`), and Shielded packs (`2`) take `-35%` damage while shielded; hitting Weaknesses or Combos breaks `2` shields (normal hits `1`); breaking all shields **Staggers** the foe (`+50%` damage taken, `-40%` damage dealt, `+25` Momentum) and **interrupts Charged attacks**.
  - **Boss & Elite Charged Devastation:** Telegraphs a `1.8x` lethal strike (`⚠ CHARGING DEVASTATION`) that can be cancelled via Shield Break or absorbed (`-65%`) by **Defending**.
  - **50% Dungeon Pack Traits & Live Zone Hazards:** *Thorned* (12% physical reflect), *Vampiric* (35% HP leech), *Shielded* (2 guard pips), *Berserk* (`+35%` DMG / `+15%` taken), plus *Arcane Storm*, *Blood Mist*, and *Highland Alert* zone hazards.
  - **Anti-Overleveling Dynamic Scaling**, **Tactical Defend-Heal** (`10%` max HP + `+20` Momentum when hit while Guarding), **Battle Fatigue** (`+6%` enemy DMG/turn from Turn 6+), and an **always-visible compact Enemy Shield/Charge/Trait HUD strip** in combat.
- **Reforged 6.0 Audit & Hardening (`6.0.0-reforged-dev.1`):**
  - Raised progression ledger `ParseIndex` limit from `2 MB` to `32 MB`
    (`MaxLedgerEntries = 512`) and added automatic `.bak` backup on parse
    failure so large multi-save ledgers never silently reset.
  - Scoped `TowerOfDunanRuntime.HasRelic` strictly to `BattleInProgress` so
    Tower Relics never leak into ordinary gameplay; fixed `Combat.ScaleEnemy`
    so Tower floors always apply escalating `TowerFloorHpMultiplier`; stopped
    re-offering already-owned relics once all 12 standard relics are drafted
    (awarding `+2` bonus Commendations instead).
  - Fixed cross-theater Hall Nightmare War XP mapping to match RPG characters
    to War Commanders by canonical name instead of mismatched numeric IDs.
  - Applied `CommanderProfile.Branch` overrides to native `WAR_CHARA_TYPE.force_type`
    in `WarRuntime.Copy`.
  - Fixed `Arcane Chain` / `Elemental Overload` to count distinct spell casts
    per turn rather than per-target AoE damage hits; moved **Bulwark** damage
    reduction to the all-damage path; scoped Nemesis ambushes to matching
    species; gated `Crossfire`/`Phalanx`/`Last Stand`/Grade/Streak bonuses
    behind opt-in switches; updated plugin version to `6.0.0-reforged-dev.1`
    and clarified local vs. GitHub CI status in `README.md`.
- Added **All-3-Difficulties Support** (`AllowAllDifficulties = false`, opt-in):
  enables Easy, Normal, and Hard difficulties across all Reforged systems
  (Hunts, Star Bonds, Boss Tactics, Legendary Bosses, Teamwork, Castle Guild
  4-NPC Hub, Hall of Echoes, Tower of Dunan, and Army Training) while verifying
  native `ConstShare.GetDifficultyRate` HP provenance on every tier.
- Added **Reforged 6.0: Synergy, Warden Floors & Chronicle** (opt-in):
  - **Party Talent Set Bonuses** (*Balanced Vanguard*, *Warband Fury*, *Arcane
    Conclave*, *Iron Citadel*) activating automatically from party Talents and
    displayed live on the `F4` Party Buff Strip.
  - **Tower of Dunan Warden Boss Floors (5 / 10 / 15)** dropping **3 Legendary
    Relics** (*Bright Shield Echo*, *Black Sword Echo*, *True Rune Surge*) plus
    an optional **Blood Oath Risk Pact** (`+15%` enemy DMG for `1.5x` Potch &
    `+2` bonus Commendations on Cash-Out).
  - **War Squad Branch Builder UI** (`Codex → War Squads`) with live War
    Synergy Partner inspector, **Escalating Nemesis Ambush Tension**
    (`20% → 80%`) with `F3` Wanted Poster, and **Campaign Chronicle Exporter**
    (`BepInEx/NightmareRebalance/chronicle.md`, auto-exported on save or via
    `Codex → Row 0`).
- Added **Reforged 5.0: Legends of Dunan** (opt-in):
  - **Endless "Tower of Dunan" Roguelite Mode** (`Codex → Tower of Dunan`):
    escalating floors atop verified Hall encounters, **12 stackable Roguelite
    Relics** drafted 1-of-3 between floors, Risk/Reward **Cash-Out** for Potch
    & Commendations, and persistent **Highest Floor** record.
  - **Character Talent Trees (All 108 Stars)** (`Codex → Party Talents`):
    every party member earns Mastery XP (Ranks I–V) and specializes as
    *Berserker* (`+DMG` + 5% Lifesteal), *Arcanist* (`+Magic DMG`), *Bulwark*
    (`-DMG Taken`), or *Tactician* (2x Armor Break + `+50%` Momentum).
  - **Shadow of Highland — Persistent Nemesis System**: fleeing or losing
    promotes the strongest enemy into a tiered Nemesis (`Tier I–V`) that can
    ambush later encounters (`20%` chance) for `+2..+6` Commendations on revenge.
  - **Custom War Squad Branch Overrides** (*Infantry / Archer / Magicians*
    overrides on disposable commander clones) and **Live Turn-Order Timeline +
    Real-Time Party DPS Meter** integrated into the `F4` Tactical Scanner.
- Added **Reforged 4.0 Tactical Polish & Mixed-Party Synergy** (opt-in):
  - **Spellblade Resonance** (`+12%` bonus physical damage after a spell is cast
    in the same turn) and **Last Stand Aura** (`+15%` damage dealt / `-10%`
    taken when 3+ allies are KO'd).
  - **Live Party Tactical Buff Strip** attached beneath the `F4` Scanner
    showing active Formations (*Phalanx* / *Crossfire* / *Last Stand*) and
    per-ally *Surge*, *Riposte*, and *Weapon Milestone* tiers.
  - **3-Tab `F5` Commander's Dossier** (`Bestiary → Dunan Honors → Army & Hall
    Records`) and **Pre-Skirmish Tactical Briefing** on the Army Training
    Difficulty screen showing active Stance, Mutator, Directive, and exact
    projected Potch + Commendation payouts.
- Added **Reforged 3.5 Tactical Depth & Endgame Finale** (opt-in):
  - **Armor Break (Focus Fire)**: Repeated hits on the same enemy stack
    `[BRK x1..x3]` (`+5%` / `+10%` / `+15%` bonus damage) displayed live on the
    `F4` Tactical Scanner.
  - **Party Formation Synergies**: **Phalanx** (3 living front-row allies take
    `-6%` physical damage) and **Crossfire** (3 living back-row allies deal
    `+6%` damage).
  - **Tier III Permanent Castle Upgrades** (*Arcane Academy* `+1` Rune Charge on
    `S`-Rank victories, *Grand Armory* `+5%` permanent damage — 8 total).
  - **15 Persistent Dunan Honors** (added *Combo Master*, *Overdrive Legend*,
    *S-Rank Virtuoso*, *Grand Architect*, *Bestiary Scholar*) and a **3-state
    `F5` Cycler** (`Off → Hunter's Bestiary → Dunan Honors Checklist → Off`).
  - **Custom Skirmishes IX & X** (*Twin Blades* & *Dunan Finale* — 10 total
    custom war skirmishes up to `+8` Commendations).
- Added **Reforged 3.0 Endgame & Honors Expansion** (opt-in):
  - **Custom Skirmishes VI–VIII** (*Iron Vanguard*, *Fortress Bastion*,
    *Imperial Apex* — 8 total custom war skirmishes up to `+6` Commendations).
  - **10 Persistent Dunan Honors** (auto-unlocking achievements stored in
    `army-ledger.json`, each awarding `+2` Dunan Commendations, viewable in
    **Codex → Dunan Honors** and on `F3`/`F5`).
  - **First-Strike Blitz** (`+12%` opener bonus on Turn 0/1) and **Elemental
    Overload** (`+30%` damage on the 3rd+ spell cast in a single turn).
  - **Tier II Permanent Castle Upgrades** (*War College* `+25%` War XP,
    *Imperial Treasury* `+15%` all battle Potch).
  - **Boss Enrage Mechanics** (bosses crossing 25% HP gain `+10%` Enrage damage
    while paying `+15%` bonus Potch and `+25` Momentum), plus **MVP damage
    totals** and **Bestiary lifetime kill stats**.
- Added **Reforged 2.5 Expansion Systems** (opt-in):
  - **Party Momentum & Dunan Overdrive** (`EnableMomentumOverdrive = false`):
    combos, surges, and boss exchanges fill a `0–100%` Momentum gauge; at `100%`,
    the party triggers **Dunan Overdrive** (`+20%` damage dealt, `-15%` taken).
  - **Execute Finisher (`<= 20%` HP), Riposte Counter (`>= 20%` max HP hit), &
    3-Line Fading Combat Feed** so simultaneous procs stack cleanly.
  - **Permanent Castle Upgrades** at the Quartermaster (*Field Medic Corps*,
    *Master Blacksmiths*, *Scout Network*, *Tactical Reserve*) stored in the
    save-bound ledger.
  - **Skirmish War Mutators** (*Blood Moon*, *Iron Attrition*, `+1` bonus
    Commendation) and a **Live War Command Bar** during army battles.
  - **Hunter's Bestiary (`F5`)** with automatic kill/Apex/weakness tracking and
    `+1` Commendation every 10 unique species catalogued.
  - **Battle Grade (`S/A/B/C`) & MVP**, **Victory Streak** Potch/Momentum
    bonuses, **Apex Pack Elite Affixes** (*Frenzied*, *Armored*, *Ward-Blessed*,
    *Golden*), **Rotating Field Bounties** (`EnableFieldBounties = false`), and
    **Clean HUD Toggle (`F2`)**.
- Added **Reforged 2.0 Overhaul Systems** (opt-in):
  - **3 True Custom Skirmishes** (*Skirmish I: Crimson Vanguard*, *Skirmish II:
    Ironclad Siege*, *Skirmish III: Highland Grand Army*) replacing scripted-only
    Wars 10 & 15, plus automatic `war_data.sub_to_leader` restoration on drill
    return.
  - **Dunan Commendations, Hunter Rank (Bronze → Master), & Castle Quartermaster
    Shop** (exchange Commendations earned from Hunts, Skirmishes, and Hall
    Medals for 10 audited rare Runes, Growth Stones, and supplies delivered
    directly to your bag).
  - **In-Battle RPG Overhaul:** **Elemental & Status Combos** (*Shatter Strike*,
    *Venom Rend*, *Arcane Chain*), **Desperation Surge** (`<= 25%` HP survival
    arms `+25%` next-turn burst), **Dynamic Wild Apex Encounters** (`10%` chance
    for `+30%` HP / `+15%` DMG / `2x` Potch / `+1` Commendation), **Weapon
    Milestone Perks** (Weapon Lv 8/12/16), **Boss Phase Telegraphs** (50% & 25%
    HP), **F4 Enemy Tactical Scanner** (real names, levels, roles, defense
    weakness hints & HP bars), **F3 Quick-Reference Guide**, **Allied War
    Stances**, and a dedicated **Castle Quartermaster NPC** in the corridor.
  - **Classic Suikoden II Guild UI Redesign:** royal-blue vertical gradients,
    drop-shadowed serif text, layered Spoils plaques, and floating Speaker
    Nameplate NPC dialogue boxes.
- Added **Hall of Echoes Mastery Medals** (best turn count & No-KO badges in
  `army-ledger.json`), **Hunt Risk Modifiers** (`EnableHuntModifiers`),
  **War Unit Synergy Pairs** (*Flik+Viktor*, *Shu+Apple*, *Luc+Mazus*,
  *Humphrey+Georg*), an optional **In-Battle Tactical HUD Pill**
  (`EnableBattleTacticalHud`), distinct audited sprites for the Drill Sergeant
  and Echo Archivist, configurable Guild menu audio (`EnableGuildMenuAudio`),
  and `tools/prepare-v156-playtest.ps1`.
- Applied hot-path optimizations: streaming startup SHA256 verification, cached
  Harmony compatibility targets (removing per-frame reflection in
  `CastleGuildRuntime`), early-exit target discovery and hoisted ally scans in
  `CombatReforgedRuntime`, pooled IL2CPP scratch buffers in `NativeTacticsBoard`,
  cached enemy commander pointers in `TotalWarRuntime`, and `O(1)` candidate
  indexing in `WarTacticsRuntime`.
- Verified with a clean `Release` plugin build (`0 warnings, 0 errors`), the full
  managed regression suite plus 39 new `ArmyProgressionTests`, profile tests, and
  publication audit. Live in-game playtest acceptance is pending; the owner's
  installed `v1.55` Steam DLL and 14 saves remain untouched. See
  [docs/ARMY-PROGRESSION-OPTIMIZATIONS-V156.md](docs/ARMY-PROGRESSION-OPTIMIZATIONS-V156.md).

## v1.55 final installation — full gameplay playtest, no rebuild

- Installed the exact accepted C5BE2F48…7055E DLL into the supported Steam game
  while closed. One Reforged plugin loaded; original launcher reached and normal
  shutdown completed without loading/starting a campaign.
- Applied generated Full Content plus the owner's selectable Nightmare/stone and
  experimental training defeat-return opt-ins. Spoiler Mode starts OFF and retains
  warning/second confirmation. Developer/selftests/legacy overrides remain OFF.
- Reviewed defeat-return's native-ending/session dependencies and unchanged save
  fences. Eligible War1/War3 return remains unverified on v1.55; Fort Defense keeps
  native Game Over. No new gameplay acceptance is claimed.
- Added an optional configuration overlay and sanitized installation record. Safe
  generator defaults unchanged;14 original saves unchanged; no additional backups,
  new DLL/version, release asset or beta publication.

## Pre-campaign integration review — documentation only, v1.55 retained

- Rechecked Full Content selection, native evidence and story-command/save ownership
  rules. No confirmed new defect or defensible boss HP retune; exact C5 DLL retained.
- Added a first-campaign readiness decision, explicitly assumed early/middle boss
  duration budgets, limitations and short setup/fallback/log guide.
- Fresh managed/config tests and comprehensive generated-profile validation passed.
  Exact-v1.55 native/startup evidence reused; no new native/gameplay/save test claim.
- Selected10 Hunts/22 Hall definitions/22 story policies/4 drills; preserved all
  opt-ins/defaults, first-campaign source and original14 saves/Steam/personal config.
- No new gameplay version, rebuild, installer, campaign start or beta/release.


## v1.55 — Story Boss Difficulty Completion

- Inventoried all31 named native boss-table IDs, with mandatory/variant/scripted
  records distinguished from optional Hall rematches. Corrected v1.54's additional
  stat-plan label: both Golden Wolves plus second Harpy; first Worm is AI-only.
- Full Content selects22 existing policy records instead of13: Lucia1/2, final
  Neclord and six Legendary records newly selected. No HP/damage/action inflation.
- Added a narrow legacy-major dispatcher command/owner/callback fence. Scripted
  entries, fallthrough, nesting, stale generations and unknown callbacks retain
  native choices. Existing Luca dispatcher/gauntlet implementation unchanged.
- Legacy BossProfiles/ScriptedBossOverrides remain OFF; empty lists add no tactics.
  Early Neclord, scripted Moth, Rowd variants, campaign Luca and Beast Rune retain
  original controllers/outcomes. Fresh/personal settings are not migrated.
- Managed/config/native-selector/stat/guard checks and copied launcher verified;
  no new earned story-boss victory, phase animation or ending acceptance.
- No regular/rune/Hunt/Hall/training/war/save changes, original installation or
  save overwrite, beta/release publication. Exact hash/evidence in milestone record.


## v1.54 — Great Balance Audit

- Traced actual Normal/Hard HP, damage precedence, seven boss stat plans, independent
  policy gates,31 spells,10 physical techniques,14 Unites,80 character profiles,
  Star Bonds, native weapon prices and optional rewards. Nine-stage numeric baseline
  written before balance edits; all-party/economy assumptions explicitly labeled.
- Fixed renewable high-tier magic in Full Content: one eligible victory charge now
  selects levels1–2. New validated RuneRecoveryMaxLevel defaults4 for compatibility.
  Both priorities respect the limit; no high-tier spillover. Native charge caps,
  inns, survival/duplicate/escape gates and unlimited optional stat farming retained.
- Corrected native inventory audit initialization order; disposable character/cache
  owners exist before actual item search. Production inventory unchanged.
- Added explicitly requested unloaded native balance measurements and focused recovery
  regressions. No new gameplay acceptance or Hall/Luca/Beast/training replay.
- No enemy/boss/character numbers, war/save logic, installed game, original14 saves
  or personal config changed. Full report records exact artifact/hash/evidence.
- Source synchronization only; source stays public and beta/release unpublished.


## v1.53 — Army Training gameplay acceptance and Full Content integration

- Owner-earned Commander Rout Standard victory, native castle return, movement,
  Guild reopen, actual autosave write/readback and reload passed on the exact DLL.
- Saved five flags/war/character/party records match pre-war live fingerprints.
  Earned750 Potch; credited0 at the native999999 cap. No injected outcome/reward.
- Save fence retired after verified restoration. Callback progress past native
  save and usable saved/reloaded data observed; boolean callback not separately logged.
- Full Preview selects four drills, supported Veteran tactics and native rewards;
  each original story prerequisite/independent switch retained. Defeat redirect OFF.
- Other drill/tier/death-conversion paths were not newly played. No commander XP.
  No Hall/Hunt retest, gameplay code change, rebuild, Steam install or beta release.
- Reuses accepted build `1.53.0-army-training.1`, SHA256
  `54144F2F61644F6B632F4513B2A4F30C240033AFD68F6F80CE1453051F7BA286`.
  [Exact results](docs/history/ARMY-TRAINING-RESULTS-V153.md).


## v1.53 — Army Training save contract simplified (development; owner playtest pending)

- Lift training save protection at the verified return instead of re-verifying
  every later save; remove the record-payload comparison and idle-tick retirement.
- Show a visible message when a fault keeps saving locked; log once, not per frame.
- Reinstall original flag arrays on a mismatched war teardown; repair any value
  written past the private fork.
- Training never stages a permanent death: `w_dead.CheckDead` deaths become the
  native retreat. Story wars unchanged.
- `EnableTrainingNormalBuild` no longer requires `EnableTrainingDefeatReturn`;
  without it a training defeat is an ordinary Game Over.
- Release build clean; 38 managed test groups pass. No game launched, no save or
  Steam install touched. Training remains default OFF.
- Build `1.53.0-army-training.1`, SHA256
  `54144F2F61644F6B632F4513B2A4F30C240033AFD68F6F80CE1453051F7BA286`.
  [Contract and owner playtest](docs/history/ARMY-TRAINING-ACCEPTANCE-V153.md).

## v1.53 acceptance preparation — documentation only, gameplay pending

- Added the single Commander Rout Standard outcome/autosave/readback procedure,
  protected-record and native reward acceptance criteria; no repeated boss/drill run.
- Reviewed existing v1.52 save hooks without code changes. No new DLL or game launch.
- No execution-escalation route is exposed for the prior denied copied-runtime
  setup. Did not retry/bypass it. Training remains default OFF; XP unimplemented.
- Latest verified gameplay code/build stays1.52.0-army-legacy.1. Full22 Original
  Hall/10Hunt/RPG/story-war configuration and unpublished beta remain unchanged.
- [Acceptance handoff](docs/history/ARMY-TRAINING-ACCEPTANCE-V153.md). No gameplay tag.

## v1.52 — Army Legacy (development; training acceptance incomplete)

- Complete native failure callbacks when training rejects SystemSave.Save,
  UISaveLoad2.Save or GSD2SaveData.SaveFile; callers no longer wait without a result.
- Do not count a refused save intent as a completed write or invalidate the native
  return for that reason. Arm ownership before publishing the private flag arrays.
- Fail closed on live-ownership verification exceptions; compare all five flag
  arrays/four records and reject missing/duplicate/stale protected JSON values.
- Native-entry rejection/fault tests and managed/native regressions passed. No new
  player-earned drill/autosave result: automatic approval review blocked preparing
  the campaign copy. Normal-build training remains default OFF in both profiles.
- Commander XP remains deferred: no native progression extension or demonstrated
  campaign/branch identity. Existing750/1,500 Potch victory rewards are preserved.
- Hall/RPG/Hunts/story wars unchanged. No Steam install, save change or beta release.
- Build `1.52.0-army-legacy.1`, SHA256
  `0840237D7ECB736BABADBD0C35F105954B1447AB757883ADB66D8099F6238895`.
  [Evidence and practical decision](docs/history/ARMY-LEGACY-V152.md).


## v1.51.1 — Full Content integration (development)

- Preview selects all22 supported Original Hall entries, including accepted Luca;
  unresolved story witnesses remain locked unless the player confirms Spoiler Mode.
- Beast Rune native victory, protected return and cleanup verified on this DLL
  using an owner-requested boosted party. Normal-party balance is not certified.
- Clarified independently disabled entries versus story locks; all safety guards
  remain. No Luca implementation refactor, boss/stat changes or repeat Luca test.
- Training native-save acceptance remains incomplete/default OFF; no commander XP.
- Build `1.51.1-feature-completion.1`, SHA256
  `DB2EA401C0F3C0DCC30E4F079AF8A29A2D5C8B70A31E42ABAE68E75998282AE9`.
  [Verification](docs/history/FEATURE-COMPLETION-V1511.md). No beta/release or Steam installation.

## v1.51 — Last Challenge (development checkpoint)

- Connected the three native Luca encounters to distinct native-roster teams and
  a private HP handoff. Exact-build owner Original completion, party restoration,
  Guild reopening/cancel and movement passed. All three protected snapshots matched.
- Fixed reserve model/equipment initialization, command-ended cleanup and dispatch
  at native idle step20 instead of the earlier return step17.
- Added confirmed, reversible Unlock All Bosses preferences; per-entry opt-outs
  and safety guards remain authoritative. Beast Rune uses a disclosed late bonus.
- Added experimental direct native training-save payload checks; default OFF,
  new gameplay/fault acceptance pending. No commander XP. Beast Rune win, Luca
  Nightmare/defeat and a second full gauntlet remain unverified.
- Build `1.51.0-last-challenge.1`, SHA256
  `7D368B2E115082BEDA83AF7F2590E733114512C73A49487619F64A496705534B`.
  [Evidence](docs/history/LAST-CHALLENGE-V151.md). No public beta/release.

## v1.50 — Final Encounters (development)

- Added original Worm/Moth and multipart final-boss controller families, bringing
  the catalogue and optional Nightmare profiles to21. Story endings stay excluded.
- Fixed the final encounter's missing extra-texture initialization with the stock
  loader and native timing-3 cleanup, without changing ordinary battle_no=-1.
- Implemented ordered Luca stage/HP receipt rules and a native-getter-verified private
  HP view. Three-party preparation/restore remains blocked; no gauntlet is exposed.
- Added an opt-in normal-build training ownership contract: private flag arrays,
  exact teardown/return ownership and save refusal during active/faulted sessions.
  Exact-build Commander Rout win/return passed; a native post-return copied
  autosave bypassed the GSD2 save-file hook. Its protected flags/war/party payload
  matched the exact loaded checkpoint; direct-write fault handling remains open.
  No persistent commander XP or unknown save fields.
- Preserved prior content, fallback artifacts, personal settings and Steam game.
- Build `1.50.0-final-encounters.2`, SHA256
  `EAF67EB039F569149C9AB811AE770C82EC48DCB6D466AD070458C39D1D5338DF`.
  [Verification scope and remaining gates](docs/history/FINAL-ENCOUNTERS-V150.md).

## v1.49 — Grand Expansion (development)

- Eleven additional original-source Hall encounters; nineteen definitions and
  optional Nightmare profiles total. Owned group templates and explicit retained
  battle-local phase/command roles reuse the existing request/return lifecycle.
- Four additional direct post-battle story witnesses; seven clearly identified
  bonus memories use verified milestone prerequisites. Three old unresolved
  memories remain normal-locked. No story flag writes or availability bypass.
- Tier-specific native Power/Magic/Speed/Magic Protection stone offers retain the
  existing conditional25% ledger, original loot priority and native inventory.
- Separate Full Content Preview enables all ten Hunts and compatible Hall entries;
  conservative profile and all personal settings remain intact.
- Corrected the general history version label. War/RPG systems otherwise preserved;
  Army Training remains protected-copy-only; no commander progression.
- Build `1.49.0-grand-expansion.1`, SHA256 `D98E62D3B09E0FBFB9DFEC7AA8AE99AB661FF3F11D8DF14B79C2673056AC822F`.
  Actual Mist Shade/Rowd earned victories, native item gains and clean returns
  passed; other new fights and Nightmare rewards remain native-only. Preview
  capture frame ownership improved; intermittent fixed-text omission remains.
  [Complete coverage and evidence](docs/history/GRAND-EXPANSION-V149.md).


This changelog records development milestones. The source repository is public.
Binary distribution requires separate owner approval.

## v1.48 — The Journey Begins: Campaign Integration (development only)

- Adds a reproducible Fresh Campaign proposal and non-overwriting staging tool.
  Core RPG/story-war layers on; native EXP/Potch rates, two recommended Hunts,
  five source-gated Original Echoes. Nightmare, scripted Legendary changes and
  protected-harness Training remain separate opt-ins/off in this profile.
- Completes The Undying Watch's first real quest loop on this exact DLL: local
  acceptance, walking encounter, earned victory, 12,236 Potch and native
  Sacrificial Jizo receipt, ordinary return, Guild report and reacceptance.
- Early levels 3–6 party won an ordinary battle with actual damage/healing;
  protected save/reload and a later one-charge victory recovery observed. No
  max-level test party, reward fixture or developer protection was used.
- Fixes stale current Hunt/quest/export version labels and contradictory contract
  default text. Encounter, reward, Hall and war engines are preserved.
- Managed/native regressions, real-profile startup, 22 Guild previews and profile
  reproducibility/non-overwrite checks pass. Full campaign, current-hash Hall
  fights and native story-war outcomes remain unverified. Training stays
  protected-copy-only; no commander XP or new war experiments.
- Build `1.48.0-campaign-integration.1`, SHA256
  `56BAB506B49F10A9D2206C9E5903769C3C79A8D092B8748A67C6D53F4923D469`.
  [Profile, evidence and limitations](docs/history/FRESH-CAMPAIGN-V148.md).

## v1.47 — Hall of Echoes: The Nightmare Trials (development only)

- Adds separate Original/Nightmare selection for three optional advanced trials:
  Abomination (6,750 HP), Stone Golem (10,500 HP), Golden Wolf (4,375 HP).
  Existing eight Original sources, progression and rewards remain intact.
- Native-legal tactical preferences and one owned final-damage increment: 10%
  for Abomination, 15% for Golem/Wolf. Fixes a real first-candidate integration
  defect: special attacks bypassed the calculation helper. Revision .2 uses the
  existing native reaction boundary once, without changing story-war/boss scope.
- Conditional 25% Stone of Power offer on earned Nightmare victory with no native
  loot, native inventory acceptance, per-trial pending-offer ledger and no payout
  after flee/defeat. Native Strength growth/cap and full bag handling checked.
- Final .2 owner evidence: five Nightmare wins across Golem and Abomination,
  actual stone inventory +1, Nightmare and Original flee, clean repeated Guild
  returns and unchanged protected state. Wolf's earlier-candidate win is separate.
- Managed/native regressions and 22 native-style previews passed. New-tier defeat,
  midgame parties and full campaign balance remain untested. Hall and Nightmare
  default off; original installed DLL/saves and v1.46 fallback preserved.
- Build `1.47.0-nightmare-trials.2`, SHA256
  `7283F4B6873C6AFA8BE4277ADF6A7E09CEB42E4607C168D3AB3A381CABE211BF`.
  [Detailed rules and evidence](docs/history/HALL-NIGHTMARE-TRIALS-V147.md).

## v1.46 — Hall of Echoes: New Memories (development only)

- Adds original Stone Golem, Abomination and first Worm rematches, extending the
  existing Hall to eight entries on two pages without replacing its engine.
- Source-backed Stone Golem C9/01 and Abomination 56/20 story witnesses; retains
  corrected v1.45 gates. Worm, Sierra and second Harpy remain testing-only.
- Exact-build owner wins credited 50,000 / 10,000 / 35,000 Potch under test settings.
  Golem and Pest Rat Let Go returns paid zero; protected campaign state and cleanup
  passed throughout. No new defeat acceptance or paired story-unlock session claim.
- Native sources, callback roles, owned resources, managed regressions and 18-screen
  graphical preview passed. Second Harpy payout remains unchanged after review.
- Global/new individual switches remain off by default; original Steam DLL, saves,
  existing beta and prior accepted artifacts preserved. No binary publication.
- Build `1.46.0-new-memories.1`, SHA256
  `35F2E3BC0A8A84EB401E92C535D503ABF3059F87112AA6F3921BE87BDD59F50D`.
  [Detailed evidence](docs/history/HALL-NEW-MEMORIES-V146.md).

## v1.45 — Hall of Echoes: Echoes Earned (development only)

- Corrects the v1.44 story-gate identity error: map indices and nonordinary battle
  IDs are not boss-resource indices. Adds Pest Rat B6/02, first Harpy 21/10 and
  Golden Wolf 16/02 witnesses linked to original category-15 preloads and native
  victory continuations. Removes the unrelated old witnesses.
- Keeps Sierra and second Harpy normal-play unlocks unavailable rather than
  guessing. Both existing encounters and the explicit developer availability
  override remain implemented. No encounter, stat or reward changes.
- Strengthens six original event-source audits and native production gate/reset
  checks. Current-hash Golden Wolf and first Harpy owner victories passed under
  StoryProgression, with native payouts and clean Guild returns.
- Owner earned Sierra and second Harpy victories on this exact DLL under the
  explicit testing override: 850 / 127,500 Potch, no items, clean Guild returns.
  Post-Harpy Pest Rat flee passed with zero payout and working Guild interaction.
- Preserves historical reports, both accepted fallback artifacts, normal default-
  off settings and all existing RPG/Hunt/war systems.
  [Exact-build results and limitations](docs/history/HALL-ECHOES-EARNED-V145.md).

## v1.44 — Hall of Echoes: Echoes of the Past (development only)

- Adds original Golden Wolf, Sierra and second Harpy trial definitions to the
  shared Hall lifecycle. Golden Wolf safely uses its verified null extra-pack
  mapping; source/scene ownership and original battle index -1 are preserved.
- Adds default StoryProgression policy, read-only source-backed Harpy / Sierra /
  Golden Wolf witnesses, separate per-trial switches and an explicit developer-only
  availability override. Pest Rat and second Harpy remain conservatively locked
  under normal progression until their witnesses are established.
- Adds five-entry pagination, hidden locked identities, original foe levels and
  truthful native reward descriptions. No new stats, payout engine or story writes.
- Owner played Golden Wolf and Sierra victories (8,500 / 850 Potch), followed by
  second Harpy defeat and stock Game Over on candidate .1. Protected state and
  owned cleanup passed. Revised candidate .2 passed Pest Rat victory, native rewards and Guild reopening;
  second Harpy victory and original-story unlock timing remain unaccepted.
- Preserves exact v1.43 fallback, installed Steam game, RPG/Hunts/war systems and
  unpublished beta. [Evidence and limitations](docs/history/HALL-ECHOES-PAST-V144.md).

## v1.43 — Hall of Echoes Second Challenger (development only)

- Adds the authentic first Harpy rematch, with its original 7,400 HP, moves,
  hap resources, mountain battlefield and native Potch rewards.
- Reuses the accepted Hall encounter and cleanup lifecycle through audited trial
  definitions. Pest Rat keeps its original IDs, scene and native loot.
- Adds two-row Guild selection and an independent default-off EnableHallHarpy
  setting. EnableHallOfEchoes also remains false by default.
- Verifies original resource mappings and loot records in the production audit.
- The owner completed Pest Rat → Harpy → Pest Rat victories and reopened the
  Guild. Exact-build receipts recorded 17,000, 34,000 and 17,000 Potch under
  tested settings, plus a Poison Orb after each Pest Rat victory.
- Harpy flee returned with no reward. An earlier native Harpy defeat reached
  stock Game Over and released the trial's resources. All terminal receipts
  preserved protected flags, war data and progression.
- Owner-earned Harpy defeat → stock Retry → Headquarters → Guild → new Pest Rat
  encounter → native flee also passed. Default-off startup installed no optional
  Hall hooks. The accepted v1.42 fallback and fourteen original saves were preserved.
- Private automation failures are excluded from acceptance. No player package
  or release was published.
  [Build hash, verification and remaining limits](docs/history/HALL-SECOND-CHALLENGER-V143.md).

## v1.42 — Hall of Echoes Safe Return (development only)

- Retires the Hall's exact combat state after native defeat so a reloaded
  Castle Guild can attach to the new field owner.
- Handles original returns without a victory and waits for native teardown
  before releasing the trial's resources.
- Two consecutive player-earned wins each delivered 17,000 Potch and one
  Poison Orb on the tested settings. Both returned to the same Guild spot.
- Matched ordinary and Hall defeats against the same Retry checkpoint.
  Their autosaves differ only in timestamps and timers.
- Adds a default-off configuration gate for the Pest Rat rematch in a
  normal source build. The feature checks compatibility before installing
  its hooks. No player package was published.
- Final acceptance on the exact normal DLL passed native victory and
  defeat → Retry → Guild → rematch. Produced a separate reproducible local
  rebuild without private debug paths.
  [Exact build and verification](docs/history/HALL-SAFE-RETURN-V142.md).

## v1.41 — Hall of Echoes First Contact (development only)

- Opens a Pest Rat rematch through the Castle Guild in a protected copied
  runtime. Normal builds keep Hall trials unavailable.
- Rendered native combat produced a victory and a return to the Guild
  corridor. A second launch ended in stock Game Over. Both runs passed the
  trial's scene and resource teardown checks.
- Native victory delivered a Poison Orb. The test party was already at the
  Potch cap. Stock Retry restored movement but the Guild attendant was absent
  in the reloaded corridor.
  [Exact build and limitations](docs/history/HALL-FIRST-CONTACT-V141.md).

## Hall of Echoes investigation (untagged)

- Rehearses a native RPG request and detached Pest Rat setup on disposable owners.
- Adds an unavailable Hall information page to the development Guild source.
- Documents blockers for live chapter entry, return and battle-only guests.
  [Engineering handoff](docs/history/HALL-OF-ECHOES-ENGINEERING-HANDOFF-V141.md).

## v1.40 — 108 Stars: Party Revolution

- Trades growth tiers for fourteen battle characters and opens four existing
  rune slots slightly earlier. Preserves custom character rows.
- Adds four optional Star Bonds tied to Defend, Attack on a poisoned target,
  Fire Wall against armor, and Bandit Attack on a wounded target.
- Adds Party Strategy to the original-style Castle Guild services menu.
- Native damage and growth lookup comparisons, managed tests and copied-game
  graphical preview passed. Full battle and campaign acceptance remain pending.
  [Party Revolution evidence](docs/history/PARTY-REVOLUTION-V140.md).

## v1.39 — Tactical Revolution

- Adds coordinated targeting and native move selection to twelve ordinary
  formations and five Hunts. Packs share pressure, disruption teams check
  existing statuses, escorts react to living casters and mixed groups weigh
  physical and magical defenses.
- Adds an independently configurable Defend enhancement for qualifying magical
  hits in those formations. Older settings files load with both new keys
  optional.
- Original native attack and target comparisons, damage checks and copied-game
  startup passed. Full RPG battle play and campaign balance await acceptance.
  [Profiles, exact build and evidence](docs/history/TACTICAL-REVOLUTION-V139.md).

## v1.38 — Nightmare Campaign

- Enables all ten native-tested Hunts in the fresh Normal campaign
  configuration and orders the catalogue by tier.
- Adds optional local contract reissue through the original party menu.
  A new request binds only to the current party and its audited walking field.
- Reduces ordinary enemies' preference for area Sleep when at least half
  the eligible players are already asleep. The existing pacing toggle
  controls the adjustment. Hunt and boss AI retain their previous rules.
- Shows the Army Training configuration and copied-runtime restrictions
  separately. A committed drill still receives its guarded teardown if
  admission settings change before return.
- Added three-stage pressure projections and verified the local acceptance
  path with native component fixtures. Full campaign play remains untested.
  [Campaign settings and evidence](docs/history/NIGHTMARE-CAMPAIGN-V138.md).

## v1.37 — Grand Guild expansion

- Adds seven replayable Hunts, from Bramble Road to The Tenzan Trial, with
  audited original formations, distinct preparation advice and rewards.
- The ten-contract list shows four rows per page. Native up/down input keeps
  the selected contract visible across page boundaries.
- Original victory handles the new Potch bonuses and conditional consumable,
  growth stone and rune orb rewards. Existing three-contract files merge the
  seven new defaults in memory and keep their existing settings.
- Native checks and a rendered copied-game preview passed. Live travel and
  complete quests for the new contracts remain unplayed.
  [Exact build and catalogue](docs/history/GRAND-GUILD-V137.md).

## v1.36.1 — Guild preview

- Runs the copied-game graphics preview on a separate Windows desktop. A
  hidden launch loaded the UI resources but did not dispatch GUI repaint.
- Captures and verifies eight native-rendered screens, including both Army
  Training difficulties, using the existing Guild renderer.
- Live Castle Guild interaction and training return remain unverified on this
  build. [Exact build and evidence](docs/history/GUILD-PREVIEW-V1361.md).

## v1.36 — Total War Revolution and Castle Guild Reborn

- Adds native enemy preferences for protecting commanders and ranged squads,
  avoiding bad trades, advancing through reachable terrain and finishing an
  exposed squad. Wars 10 and 15 receive smaller adjustments.
- Moves the Castle Guild from the tavern to the original Suggestion Box
  corridor. Confirm gives original events first priority.
- Rebuilds the Guild's service menu with separate Hunt, Training difficulty
  and Guild Status screens. Training captures the player's corridor position.
- Native fixtures cover war decisions and the new corridor. Launcher and
  Guild asset loading passed. The graphical preview produced no frames. Live
  interaction, story-war battles and training returns await campaign play.

[Exact build and evidence](docs/history/CASTLE-GUILD-TOTAL-WAR-V136.md).

## v1.35 — Legendary Bosses

- Mist Shade reserves its stronger spell for the transformed phase and a
  pressure window. Gorudo alternates physical pressure with spells against
  parties built to absorb weapon attacks.
- The transforming Worm and Moth favor different attacks, including status
  pressure when enough targets can still receive the effect. Three later Lucia
  records hold their one-use group spell for a suitable opening.
- Scoped the changes to discretionary native attack selection on Normal.
  Original targeting, use accounting and scripted callbacks stay native.
- Solo Luca's scoped selector committed a native row attack in a disposable
  fixture. Campaign Luca tactics remain disabled.

[Exact build, settings and verification](docs/history/LEGENDARY-BOSSES-V135.md).

## Documentation maintenance

- Records the owner's decision to keep the source repository public.
- Updates the README and known issues to reflect v1.32 Army Training and its
  gameplay verification limits.

## v1.34 — RPG Evolution

- Revises 15 existing character profiles with distinct roles and tradeoffs.
- Tunes seven spell effects and four additional physical techniques.
- Rebalances six original Unites while preserving their participants and side effects.
- Adds seven guarded regional remixes with reduced base HP budgets.
- Native asset, setup and coefficient tests passed. Campaign balance and full
  action playback await gameplay.

[Exact build, changes and verification](docs/history/RPG-EVOLUTION-V134.md).

## v1.33 — Boss Revolution

- Adds guarded attack selection for Celestial Sword, Worm, Abomination,
  Stone Golem, Bone Dragon and Seed.
- Improves ordinary-enemy group status scoring when few targets can still
  receive the effect.
- Compiled and verified native selectors, retained regression and startup
  on the exact candidate. Rendered boss and story acceptance remain open.

[Build hash, controls and evidence](docs/history/BOSS-REVOLUTION-V133.md).

## v1.32 — Castle Army Training (`v1.32.0-dev.2`)

- Adds an optional Veteran tier using the existing native enemy tactics.
- Adds 750 Potch on Standard or 1,500 on Veteran for a qualifying commander rout.
- Separates training difficulty, objectives and rewards from the hunt cards.
- Verified Veteran War 3 timed return and Veteran Commander Rout victory in play.
- Commander Rout earned 1,500 Potch at the purse cap. A below-cap payout and the guarded War 3 defeat return remain unverified.
- Defers commander experience until campaign ownership can be verified.

See [Army Training testing and configuration](docs/history/ARMY-TRAINING-V132.md).

## v1.31 — Commander Rout controls and defeat return

- Adds opt-in War 3 training on a distinct original battlefield. The owner completed one run and returned to the tavern with a clean return audit.
- Transfers active allied squads at the original command-selection step in Commander Rout.
- Verified earned defeat, training-only return, manual save/reload and a subsequent Fort Defense return.
- Both tested returns preserved audited campaign and character state. Commander Rout victory remains untested.

See [War Training verification](docs/history/WAR-TRAINING-V130.md) for the exact hash.

## v1.30 — Experimental Castle War Training

- Adds Fort Defense using the original War 2 scenario and four controllable squads.
- Retains standard War 1 and the same-map Commander Rout variant.
- The owner completed Fort Defense and returned to the castle. The return
  audit found equal restored flags and only position and clock differences.
- Training remains opt-in and limited to the test runtime. Repeat War 2,
  defeat and manual save/reload remain unverified on this build.

See [War Training verification](docs/history/WAR-TRAINING-V130.md) for the exact hash.

## v1.27 — Boss expansion and campaign combat polish

- Sierra varies focused pressure and area attacks based on party health.
- Both Golden Wolf encounters use a focused recovery move and are more
  likely to use their original group spell against armour than magic defence.
- The second Harpy encounter prefers its existing limited-use status move
  when it can still affect the party.
- Regular enemy targeting reads the active attack's status and discards
  previous-phase focus before scoring native-legal candidates.
- The loader banner now identifies the current development version.

No new boss admissions, stat multipliers, story changes or independent
skirmishes. See [boss expansion](docs/history/BOSS-EXPANSION-V127.md).

## v1.26 — Steam campaign installation

Installed the existing candidate without rebuilding. Verified the exact DLL
hash, plugin initialization and the original game selector in the Steam
installation. New Game entry remains unobserved. See the
[Normal campaign setup](docs/history/NORMAL-CAMPAIGN.md) for installed options.

## Unreleased — Luca caller-scope architecture audit

Rechecked the supported native selector and dispatcher without launching the
game. Result substitution remains credible, but the actor-command branch can
fall through into selection; command-bearing dispatches must remain excluded.
Prefer observing native ownership over reconstructing managers/cameras/queues.
Campaign-capable save, preferences and Cloud isolation remains unverified.
No gameplay source, DLL, configuration or beta change; Luca tactics unavailable.
See [caller-scope audit](docs/history/LUCA-CALLER-SCOPE-AUDIT.md).

## Historical — private staging workflow

Added a permanent completed-milestone GitHub synchronization policy in AGENTS.md:
update documentation/configuration guidance and exact-hash evidence, push audited
source, verify the remote commit and CI, and report the commit link. Development
remains private; existing beta assets, tags and draft releases are unchanged.

## v1.26 — Playable development integration

Packaged the exact v1.25 DLL with separate Dreamer and Thornwake opt-ins.
Verified both profiles at startup and documented original local map connections,
protected checkpoint requirements and a short quest checklist. Full campaign
isolation and rendered quest acceptance remain pending.

Reused DLL SHA256 `AA27445761E1E7581FF2D32DCF5FA608E47A072F06A5B307B809A46557EA09B0`.
[Protected gameplay candidate](docs/history/HUNT-ACCEPTANCE-V126.md).

## v1.25 — Monster Hunt Catalogue (development only)

Connected the Castle Guild request observer to native setup for all three
contracts in isolated tests. Tightened owner and Normal-rate guards and added
specific Sleep and Balloon preparation text. Dreamer and Thornwake remain
experimental and opt-in pending gameplay acceptance.

DLL SHA256 `AA27445761E1E7581FF2D32DCF5FA608E47A072F06A5B307B809A46557EA09B0`.
[Guild evidence and limitations](HUNT_GUILD.md#v125-catalogue-integration).

## v1.25 — Luca battle context decision (research only)

Mapped original scene setup, camera queue consumption and teardown. Historical
Hunt evidence does not cover these ownership boundaries for Luca. Further
isolated Luca experiments are deferred. The v1.24 DLL remains the development
baseline. [Integration decision](docs/history/LUCA-BATTLE-CONTEXT-V125.md).

## v1.24 — Luca Manager Ownership (development only)

Verified native battle-reader initialization and manager/actor queue ownership,
including reaction cleanup and re-entry. Full dispatch still requires an owned
battle field, camera and continuation. Live tactics remain unavailable.

DLL SHA256 `6543164A053D3EEFD0BBA4F60B93805472CF51E1C1AC50DA4D351AE8FBC7D427`.
[Manager ownership audit](docs/history/LUCA-MANAGER-OWNERSHIP-V124.md).

## v1.23 — Luca Action Commitment (development only)

The original solo Luca dispatcher now commits distinct basic, row and column
actions in an isolated audit. Silence and no-target cases exercise native retries.
Live tactics remain gated on full manager initialization and damage validation.

DLL SHA256 `D14F9F29939A099DE1470C5F78EDE34ADA92ABF74E4A937FA3F0184F4F00EA82`.
[Action commitment audit](docs/history/LUCA-ACTION-COMMITMENT-V123.md).

## v1.22 — Luca Tactical Dispatch Audit (development only)

Traced the solo encounter's native attack selection, retry and target-building
paths. Added isolated native row and column target checks with full and depleted
party fixtures. Live Luca tactics remain gated on verifying action commitment
through the original dispatcher. No configuration migration is required.

DLL SHA256 `C3360B8BFB82006E84DD4434DA18BB1E30709978449930CE022591E328A3E8ED`.
[Dispatch audit](docs/history/LUCA-DISPATCH-V122.md).

## v1.21 — Luca Blight Encounter Foundation (development only)

Audited Luca's three original records and traced the HP carryover and distinct
outcome callbacks. Added two isolated native selector runs covering all three
records. Existing AI changed zero choices in the paired sequences. Luca tactics
remain unavailable pending live dispatch and party handoff verification.

DLL SHA256 `92335E7432D2805536A0409ABB366EB6E155D05EE45F4F8B0670F432863B1E8D`.
[Encounter audit and evidence](docs/history/LUCA-ENCOUNTER-V121.md).

## v1.20 — Boss Combat Quality (development only)

Refined Pest Rat and first Harpy action/target preferences: focused openings and
wounded-party pressure, stronger basic recovery windows, current HP/defence response
and reduced redundant status/focus. Actual native selectors/targets differ from the
v1.19 layer, preserve RNG/legality and add no damage/HP factor. Added compatible
optional EnableCombatQuality switch; existing files/opt-outs remain supported.

Corrected a substantive audit error: lus1/lus2 are Lucia, not Luca Blight. Actual
luc1/luc2/luc3 party transitions remain unmodified and unverified. Earlier Neclord
forms remain excluded. Exact DLL `288B5D76311ADFE379D08174CE0C6CE0BE22A90FA294787F10A562F25593FA7B`; native/component evidence only, no full
boss gameplay/story-return acceptance. Guild1.19, installed v1.13, original settings,
war research and private beta preserved. [Detailed audit](docs/history/BOSS-COMBAT-QUALITY-V120.md).

## v1.19 — Hunt Guild Gameplay Polish (development only)

Refined the existing native-looking contract layout, readable spoils and state
messages. Acceptance errors now appear on screen; disabled prompts, compact quest
actions and report/acceptance feedback are clearer. Resolved Thornwake's region to
Greenhill City area through the original native registry/save-name/text alias path.

No reward, drop probability, quest lifecycle, encounter or balance changes. Dreamer/
Thornwake remain experimental and disabled by default. Exact DLL `0EF0B648CC897C2119ED6919DA250FD1FDFFD1CAC5F8F536FB8BA8B5A8A1BEA7` passed
unloaded native rendering and RPG/Hunt component checks; no human field/quest
acceptance on this hash. Installed v1.13/beta preserved, war research paused.
See [details and known limitations](docs/history/GUILD-POLISH-V119.md).

## v1.18 — Real Field Continuation Assessment (development only)

Added strictly passive field ownership/interpreter/input/menu/render/audio registry
and save-intent instrumentation, bounded diagnostics and fail-closed evidence rules.
Startup smoke verified the recorder accurately reports NO genuine field baseline.
No field suspension, resource session under a field or continuation was attempted.

Decision: NO-GO; pause independent skirmish development. The startup-only isolation
guard rejects campaign loads; a protected normal field and complete ownership/write
boundary remain unavailable. Do not substitute resource probes or fictional results.
Exact DLL `376F51AB416C9A785F18B12B6884B690224BC6BEE4DC1F32B8607CA4937AD691`. Installed v1.13, v1.17 artifact/source reference and beta preserved.
See [status, limitations and restart prerequisites](docs/history/FIELD-CONTINUATION-V118.md).

## v1.17 — Integrated Native Session and GO/NO-GO (development only)

Combined verified original OPD coroutine and header initialization under one
exclusive NativeSkirmishSession. Added ordered native cleanup, re-entry, interrupted
loading, concurrent-owner rejection and original cache/registry identity checks.
Reused the audited adapters and shared header preflight; no new gameplay system.
Two isolated processes each completed two combined sessions and an interrupted
session. Traced two native casualty-path mode33 writes and rehearsed their flag
primitive on scratch arrays, without running casualties or story callbacks.

Active skirmish remains NO-GO: genuine field continuation and complete campaign/
casualty/audio isolation are unresolved. Exact DLL `DC44899D9F3A8182BE95686A831CD351C3C9C2C077ABEFB5A9C0E173DC8E8C97`. Known shutdown TMP
exception/JobTempAlloc warning reproduce on a no-session baseline. Installed v1.13
and beta unchanged. See [decision and evidence](docs/history/SKIRMISH-SESSION-V117.md).

## v1.16 — Native War UI Ownership and Feasibility (development only)

Executed the original WarHDHeader factory and native component cleanup/reacquisition
in two isolated processes. Added scoped hierarchy-root ownership, audited prefab
callback guards and separate instance/material versus borrowed-asset rights.
Preserved shared fonts, original roots and retained field resources. No active
chapter, field return, skirmish launcher or gameplay change is enabled.

Exact DLL: `1CA1F3F56200561B49EDCADCCF1295989716F0FB7D3AA4A7D077CC27261893C1`. Managed regressions, retained native resource adapters and two
production component runs passed. A shutdown TMP exception also reproduces in an
exact-hash no-header baseline; no full application error-free claim. Installed
v1.13 and beta unchanged. See [evidence and next experiment](docs/history/WAR-UI-V116.md).

## v1.15 — Native War Resource Lifecycle (development only)

Executed the original War01 OPD async sub-coroutine, private cache publication and
native lookups, native release and reacquisition. Added ownership categories for
acquired references, shared assets, retained resources and unknown/conflicting
registrations. Actual unclassified native callbacks now block before cleanup.
Scoped/restored the native GSD2 resource selector and private cache per coroutine
step, including exception paths. Verified that the public atlas sub-coroutine is
empty on the supported build; no texture/UI/audio or battle claim follows.
All retained regressions pass. Live chapter entry, sound-bank ownership, field
continuation and full campaign-write isolation remain blocked. No player config,
installed DLL, saves or beta assets changed. [Exact evidence](docs/history/WAR-RESOURCES-V115.md).

## v1.14 — Native War Skirmish Bridge (development only)

Implemented private native ReleaseCheck ownership and original WarChapter cleanup
on an isolated scratch object. Actual War1 asset loading/release and a retained
castle asset with a colliding timing-4 ledger passed twice per process in two
exact-hash native runs. Added duplicate/nested/thread/fault/once-only guards.
All retained managed and full production-native regressions passed. No tactical
battle or live field return was attempted; chapter ownership, asynchronous UI/
audio/cache lifetimes and complete campaign-write isolation remain blockers.
Live launch and commander progression remain unavailable. No install/config/save
or beta-release asset changes. [Exact hash/evidence](docs/history/WAR-BRIDGE-V114.md).

## Proposed v1.12.2-beta.1

Packaging-only proposal, unchanged internal 1.12.2-guild-ui.1. A personal CodeView
PDB path is removed in a separately hashed public copy; no rebuild or inherited
runtime acceptance by inheritance. Candidate A subsequently passed a separate
isolated startup smoke, not a new hunt session. Original accepted DLL preserved.
Normal foundation,
Sun Guild/item fallback on in fresh defaults; unplayed contracts/major bosses,
debug and probes off. Full campaign remains experimental.

## v1.13 — Native War Foundation

Historical development foundation. Added unloaded native flag-isolation rehearsal,
exception-safe singleton/RNG restoration and field ownership prerequisites.
Two native runs, no chapter launch, earned war outcome or current-hash human
session. Independent skirmishes and training remain unavailable.

## v1.12.2 — Guild UI

Original frame/cursor/font, bounded layout, catalogue/detail and quest-state views.
Later exact-build user acceptance: complete Sun quest, two wins, native items,
actual Potch credit, field return, report/reaccept and repeat entry.

## v1.12.1 / v1.12 — Castle integration

Guarded talkable attendant, session-only quest state, automatic eligible walking
request, deduplicated completion and report without second payout.

## v1.11 / v1.11.1 — Integration and Guild repair

Consolidated earlier combat acceptance; fixed menu binding and explicit rendering
after an invisible panel/input-blocking defect.

## v1.10 — Native war audit

Read-only lifecycle witness and precise independent launch/isolation/return blockers.
No playable skirmishes or earned training.

## v1.9 / v1.8 — Boss policies and Hunt Guild

Major boss research/native policies, selector workflow, guarded native fallback
item preparation and inventory observation.

## v1.5 through v1.7 — Native hunts

Sun prototype, native rewards, voluntary walking selection, debug support and
three-contract architecture. Historical debug wins are not acceptance of every
later DLL.

## v1.3 through v1.4 — Combat reality

Production encounter guards, Hard admission maintenance, damage diagnostics,
bounded battle reports and optional encounter groundwork.

## v1.0 through v1.2 — RPG systems

Character, spell, formation, regular-enemy, boss, rune and Unite layers, with
native/component tests and explicitly uncalibrated fairness models.

## v0.1 through v0.9 — Nightmare and original war changes

Partial victory recovery, scoped multipliers, original war unit/AI/objective work.
A separate Unity arena was investigated and retired, not a current feature.
