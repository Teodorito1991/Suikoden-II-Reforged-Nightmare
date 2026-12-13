# Dunan Ascension 10.0 · integration record

**Dunan Ascension** `10.0.0-dunan-ascension.1` from the 9.2 installation baseline `9ab21a0`. The owner subsequently authorized [personal Steam installation](INSTALLATION-STATUS-V10.md) of this exact DLL. Gameplay evidence below comes from the protected copy. No installable release, dependency files, save data or native images are distributed here.

**DLL SHA256** `6F7A428BB11EA90985584000F76C59B2F94D267861EACA4DB250839A5BAF4D78`

[Play guide](DUNAN-PLAYER-GUIDE.md) · [Warfare](DUNAN-WARFARE.md) · [Guild](DUNAN-GUILD.md) · [Balance](DUNAN-BALANCE.md) · [Manifest](../publication/dunan-ascension-10.json)

## Scope and compatibility

Use the new Dunan profile with the original Windows Steam game, BepInEx 6 IL2CPP x64 build 697 and separate [S2Tower 0.9.0 by dimirkoden](S2TOWER-INTEGRATION.md). Both builds use the same complete 20-file dependency. The protected copy loaded both plugins. The original dungeon integration, asset ownership and staircase correction are retained. Earlier room, orb and guardian acceptance belongs to the documented earlier build.

The new profile explicitly enables the Expedition service on top of Homecoming. At startup all 98 generated Reforged keys and seven S2Tower keys matched after numeric normalization. BepInEx filled in six defaults covering disabled menu audio and sound IDs, a legacy profile path and an empty Luca draft. All 21 additional configuration files matched the profile. No enabled policy requires private hooks. Save redirection and instrumentation exist only in the local test environment.

### Campaign systems

- Normal retains 80 character profiles, 31 spell adjustments, 10 physical techniques, 14 Unites, 10 Star Bonds, 280 enemy profiles, 58 formations, 22 guarded story policy records, enhanced combat, weapon perks, Apex enemies, grade and streaks. See the [numeric comparisons](DUNAN-BALANCE.md) for role factors and their limits.
- Ten Hunts, bounties, 22 Original Echoes, optional Nightmare tiers, Tower of Dunan, secret challenges and the logical Spire remain available under their existing conditions. Original boss controllers, transformation and multipart ownership, original Luca party transitions and optional challenge leases retain separate admission and reward rules. Merely opening a Guild page never earns a battle result.
- Four drills and ten objectives share native armies. AI preferences rank legal choices, with no free actions or invented unit deployments. The seven audited story-war sources keep their story scripts and native outcomes. Story-war carryover depends on the participating officer, current owner and a compatible disposable record. Stock loss and story access remain on.
- All eight castle upgrades have consumers. Field Medic Corps heals living allies on victory, Master Blacksmiths moves perk thresholds to 6/10/14, Scout Network increases eligible Apex chance and opens the boss scanner, and Tactical Reserve starts Momentum at 35. War College increases eligible XP by 25%, Imperial Treasury increases Potch by 15%, Arcane Academy adds a recovery on S grade, and Grand Armory boosts physical and magical damage by 5%. Purchases use one shared balance. These are source checks, not eight fresh gameplay purchases.

## Implementation and safety decisions

- Each contract resolves one source war for admission, objectives, AI and spoils. The old alias fallback could audit a different battlefield. Missing state leaves native outcome processing in charge and cannot establish earned custom victory. Original chapter teardown, private flag ownership, protected record comparisons and save fencing still apply.
- The two-column dashboard routes to normal Guild services. Shop and development selections retain their own transaction identity. Supply delivery verifies the original template, available slot, cost and native inventory delta before debit. The same transaction handles approved regional requisitions. Current state is checked again on confirmation.
- Defend recovery is scoped by defender and native turn. Lifesteal uses the actual committed positive damage. Eight high-HP ordinary records regain ordinary handling. Only eligible walking opponents can become Nemeses. Game balance still needs actual party and encounter evidence.
- Save capture and completion now agree when only treasure tracking is enabled. Epoch and owner must both match before an asynchronous completion publishes state. Older callbacks, malformed records and duplicate identities cannot overwrite newer progress. New Game clears the working ledger without deleting saved branches. Older records default to empty expedition and skirmish histories. Earned counters saturate at their storage limits.
- Expeditions freeze eligible tables for one known region. A unique order and battle receipt prevent a repeated victory callback from advancing the same order twice. Survey checks local species. Recovery requires an actual native item receipt. Reporting consumes the completed order once and establishes supply access. A supply line does not reveal undiscovered loot. Fixed Quartermaster stock stays in that shop. Requisitions have minimum costs of 2/4/10/20 by rarity and account for native item value and tier. No story flags, travel shortcuts or separate save engine.

## Evidence by layer

| Layer | Direct result | Limit |
|---|---|---|
| Deterministic build | Release build and explicit rebuild produced the hash above with zero warnings and errors. Retained managed suite and all five profile scripts passed. | Public CI runs managed code and profile checks without proprietary game dependencies. |
| Native startup | Both gameplay plugins loaded with the guarded copied runtime. No production compatibility rejection. | The private observer reported 18/19 optional hooks. Fixture helpers generated interop warnings. No claim of exhaustive observation. |
| Native war components | Original War 1/2/3 data, selector access, control setter and loss checks ran. Scratch XP 500 changed native power 3→5 and toughness 5→6 in each source. Original references and RNG were restored. | Active flags and objective inputs were staged. A source row does not establish a deployed unit. No earned XP or chapter result follows from this fixture. |
| Combat and items | Native reaction tests covered repeated Defend, healing limits, magic and physical shields, Stagger, charge and Overdrive. Native inventory insertion accepted three item kinds with a single debit each. Full bags, mismatched templates and insufficient currency were rejected. | Isolated actors and inventory. No claim of a played RPG battle from these calls. |
| Expeditions | 76 item fingerprints checked. An isolated Recovery order received a native item, completed on a staged third victory and reported once. Duplicate callbacks were exercised. | Order history and victory inputs were synthetic. A player-earned expedition, requisition and campaign reload remain unverified. |
| Save owner | Native title iterator creation retained state for Continue and reset it for New Game. Managed tests covered late completions, branch isolation, malformed state and old fields. | Test never advanced the iterator or started a campaign. |
| Presentation | The repaired copied launcher produced 17 actual menu captures at each of 720p, 1080p, 1440p, 3440×1440 and 4K. Representative views were inspected, including small text and ultrawide placement. | These are rendered previews with staged selections. They do not prove physical controller operation or live outcomes. |

## Live checks

**Hold the Fort, Standard — passed on the unchanged [10.0 gameplay build](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/commit/15dca787511a54355cc3e533962ab41bed570a5e).** The owner played the protected copy and confirmed retained experience after reopening the roster. The native session and ledger checks established the following.

| Check | Result |
|---|---|
| Objective | Original War 2, eight full turns held. Victory on the turn-nine check with enemy command still standing. Native ending 4, chapter and manager result 1. |
| Castle return | Protected flags matched. Zero save calls before the return check. Only return coordinates and timers differed in the protected comparison. Destination matched and saving resumed. |
| Payment | 2,200 Potch earned and credited. The ledger went from 3 to 2 Commendations before battle and from 2 to 5 on victory. The one-point debit matches the Mega Medicine price. |
| Officers | Four leaders advanced from 70 to 140 XP each. Five supports advanced from 53 to 106 each. All nine crossed the 100 XP Lieutenant threshold. |
| History | Total drill wins increased from one to two. Hold the Fort recorded one win, zero Veteran wins and nine turns. |
| Persistence | Return autosave and subsequent manual save both succeeded. Their mod snapshots agreed except for slot and timestamp. Reloading the manual slot restored the exact associated ledger including every officer and the contract record. |

The older starting snapshot lacked three fields. Removing only the empty training records, treasure journal and expedition defaults from its normalized representation reproduced the original hash. This accounts for the initial difference. The new manual reload matched directly.

This session covered one survival objective. The other contracts, Veteran behavior, earned story-war carryover, a completed regional expedition and revised RPG pacing still need their own live evidence. The two known character signature warnings are recorded in [known issues](../KNOWN_ISSUES.md).

The 9.2 fallback remains available outside Steam. The installed 10.0 profile carries no test saves, private observers or test-earned progression.
