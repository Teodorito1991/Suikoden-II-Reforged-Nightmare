# Dunan Ascension — coordinated combat and economy audit

Baseline: installed 9.2 Homecoming at `9ab21a0`. This is a **source-backed balance analysis**, not a played campaign. Raw damage/growth observations below reuse the existing original-engine v1.54 components on the same supported original records; the current 9.2 authored configuration was resolved again. New 10.0 outcomes are calculated projections and targeted components, not new earned victories.

## Actual baseline and changes

Normal fallback is HP 1.60/damage 1.45/EXP 1.00/**Potch 1.00**. Audited ordinary role plans replace the HP/damage fallback; they do not multiply it again. The historical 9.2 treasure-value estimate accidentally used the generic 0.85 Potch example: that is not the installed Homecoming profile. Historical reports remain intact; current interpretation uses 1.00. Level 1–2 charge recovery, native EXP catch-up, inventory/currency/stat limits and unlimited optional farming remain.

| Confirmed issue / design finding | 9.2 | 10.0 and purpose |
|---|---|---|
| Guard sustain multiplied with incoming action count | Every positive hit against a guarding player could heal 10% max HP and grant 20 Momentum: six attackers meant 60% HP/+120 Momentum per defender round | Once per defender per native turn. Other actual AoE defenders retain their own recovery; misses, previews and stale turns earn none. Stops tank-healing/Overdrive exploits without removing Defend mitigation |
| Lifesteal used an early forecast amount | Pre-cap/pre-shield recovery was queued as a fixed HP amount | Queue earned percentage, apply it to final committed damage. A 100→65 shield reduction gives 5% healing 3 rather than 5; one damage cannot generate several additive minimum-heal points. Larger genuinely buffed hits can heal more, as their advertised rate implies |
| Ordinary durability mistaken for boss identity | Eight 1700 HP Bronzem/1500 HP Colossus source records gained five boss shields/cadence/enrage and lost Apex access simply for exceeding 1200 HP | Exact admitted original ordinary copy provenance excludes them. True owned optional bosses retain mechanics; unknown contexts do not gain broader admission. Classification cache starts only after initialized ownership |
| Impossible Wanted target | Hall/Hunt/secret surviving bosses could become Nemeses although boss encounters cannot spawn them | Only a genuine eligible native walking non-victory can promote a Nemesis; specialized challenges remain separate |
| Fatigue favored burst over defensive parties | Start turn 6 (Blood Mist 4), +6% per turn, up to+60% enemy damage | Start 8 (Blood Mist 6), +4% per turn, maximum+30%. Time pressure remains, with recovery space instead of rapidly compounding phase/charge spikes |
| Armored random fights drifted into attrition | Bulwark HP×1.60/damage×1.20 | HP×1.45/damage×1.25:9.4% less durability, 4.2% more pressure. Their original DEF/abilities still provide identity |
| Fragile threats were not especially fragile | FragilePressure HP×1.20/damage×1.25 | HP×1.15/damage×1.30:4.2% less durability, 4% more pressure. Faster threat removal matters |

Only 59 of 280 authored ordinary profiles use the two changed roles (34 Bulwarks/25 FragilePressure);221 Bruiser/Raider records keep their prior factors. Customized factor overrides retain their established precedence. No global HP escalation, scripted boss stat rewrite, scene, native controller, status legality or source callback was changed.

## Campaign comparison brackets

These are **comparison eras**, not verified chronological encounter routes. Player-level brackets are assumptions for budgeting, not recommended grinding targets or claims about available recruits. Source levels differ intentionally; regions contain weak and strong enemies. The prior opening DEF 24/MDEF 22 vector overprotects realistic low-level parties: its three-damage projection is **not evidence that the actual opening is trivial**. Native max raw hits came from the prior balanced disposable DEF/MDEF vector; projected role hits omit affinity, guards, statuses, runes, criticals, AoE/turn choices, hazards and fatigue. Full raw vectors for Balanced/Armored/Warded are in the small sanitized numeric companion.

| Era / source | Assumed player bracket | Native enemy Lv / role | Projected HP 9.2→10 | Balanced max-role hit 9.2→10 |
|---|---|---|---|---|
| Opening / Highland `va01_00_00` | 2–6 | 2 / Bruiser | 20→20 | 3→3 |
| Fortress / early wilderness comparison `vb07_00_00` | 8–15 | 10 / Bulwark | 480→435 | 53→55 |
| Muse comparison `vc02_00_00` | 12–20 | 19 / Bruiser | 95→95 | 3→3 |
| Sindar Ruins `vc12_00_00` | 15–22 | 16 / Bulwark | 432→392 | 42→44 |
| Headquarters / Cave of the Wind `vd06_00_00` | 20–28 | 21 / Bruiser | 182→182 | 91→91 |
| Two River comparison `vh04_00_00` | 25–35 | 27 / Raider | 138→138 | 98→98 |
| Greenhill comparison `ve03_00_00` | 25–35 | 15 / Bruiser | 61→61 | 29→29 |
| Matilda approach `ve04_00_00` | 30–40 | 15 / Bruiser | 61→61 | 29→29 |
| Luca-era / Twin Head Pass comparison `vg04_00_00` | 32–42 | 42 / Bruiser | 473→473 | 98→98 |
| Tinto Mines `vg15_00_00` | 40–50 | 43 / Bruiser | 284→284 | 49→49 |
| Late Highland / L'Renouille `vj02_00_00` | 50–60 | 58 / Bulwark | 2720→2465 | 304→316 |
| Final approach / world table `wj_00_00` | 55–65 | 58 / Bulwark | 2400→2175 | 298→310 |
| Optional Sajah `vj18_00_00` | 55–65+ | 1 / Bruiser | 14→14 | 3→3 |

Seven party styles informed the comparison — mixed, physical, magic, defensive, reasonably underprepared, optimized and heavily trained. Native physical damage is sensitive to net ATK−DEF; magic uses spell effect+MAG−MDEF before affinity/guard. Armored versus warded native vectors show why a single broad multiplier cannot rate either party safely. A physical party gains immediate armor-break/shield attacks but faces DEF; casters exploit MDEF and Arcane Chains at a finite high-tier charge cost; defenders now have additional turns before fatigue without infinite hit-based healing. Optimized and heavily trained builds legitimately retain higher native stats, runes, Unites and permanent stones. No automatic catch-up is added to enemies. Actual availability/equipment/spell-use plans remain campaign questions.

### Seven party stat models

A separate 21-vector arithmetic matrix tests seven styles at opening/mid/late
budgets. **These are hypothetical effective combat stats, not seven native parties
we created or played.** Net physical ATK budgets 30/150/240, MAG 20/90/150 and target
DEF/MDEF 8/10, 70/60,130/120 are explicit modeling assumptions. Audited offensive
spell-effect fields 80/180/370 are used for their respective comparison brackets;
access, affinities and actual spell selection are not inferred. Criticals, passive
runes, native skill coefficients, area/turn efficiency and conditional damage
modifiers are excluded. Example midgame model (one target, fixed jitter 4):

| Assumed style | Final ATK / MAG | Basic raw net | Spell raw net |
|---|---:|---:|---:|
| Mixed | 150 / 90 | 84 | 214 |
| Physical | 180 / 68 | 114 | 192 |
| Magic | 120 / 108 | 54 | 232 |
| Defensive | 128 / 81 | 62 | 205 |
| Reasonably underprepared | 128 / 76 | 62 | 200 |
| Optimized | 195 / 117 | 129 | 241 |
| Optional grinder | 225 / 135 | 159 | 259 |

This explains the design choice rather than predicting a campaign win rate:
armor and magic defense create different counters, stronger equipment remains
valuable, and a heavily trained party stays stronger. Raw single-target magic here is not
free DPS: a spell costs an original action/charge and can have different targeting,
affinity and element restrictions. Physical runes/Unites use their original
participants, coefficients and recovery rules. These models do not justify an
automatic enemy-level catch-up or a blanket character nerf.

## Character, rune and story-boss decisions

All 80 authored character profiles, 15 RPG revisions and 14 higher-priority Party Identity rows were compared with the current source precedence. No current source evidence justifies broadly nerfing them. The old native growth sums remain applicable because those definitions are unchanged. Example at Lv 55, **growth gain only**: Tuta MAG 154.5 equals Rina 154.5 and is below Luc 173.1; Tuta HP 132.9 versus Rina 207.5 and only two native rune slots explain the support tradeoff. Tuta’s large vanilla-relative percentage was not evidence that he invalidates full casters. Hix remains a physical guardian with one slot; Tengaar trades STR/HP for magic/warding; Bolgan trades speed/accuracy for strength/endurance. Starting/recruitment stats, equipment, stone gains and actual native level-up randomness are not included in those sums.

31 spell edits, 10 distinct physical technique coefficients and 14 Unite records retain their guarded native IDs and action/recoil/participant requirements. The highest spell tiers are still not renewable after every victory. Passive-rune combinations and enhanced Unites can be powerful when earned; their native legality remains authoritative. No extra turns, critical guarantees, healer-sniping rules or unsupported effect mutation was introduced.

The existing 22 enabled story-policy records remain selected by the definitive profile, including Lucia (not Luca), final Neclord and Legendary groups. They are **AI record counts, not 22 mandatory stat boosts**. Four core HP plans remain Double Head 2875/Pest Rat 6240/Harpy 8510/Sierra 3080; most later sources stay original HP with tactical selectors. Original story Luca’s three-team handoff, invulnerable Neclord variants and multipart Beast Rune remain native. Hall acceptance is not evidence that campaign callbacks may be relaxed. Unknown/scripted/nested scopes still retain native choices.

## Awakened Bone Dragon and multiplicative pressure

Keep its existing 30260 HP and seven initial shields. Bone Carapace retains its 15% reduction while shielded; breaking shields still provides the 50% stagger damage window and interrupts a charge. Its source-backed phase/ultimate and generic charge/fatigue factors could overlap: `1.35×1.15×1.25×1.8×1.1×1.6≈6.148`. That is a factor-product upper comparison before native base/guard and rounding, **not an observed damage hit or unavoidable wipe**. At a corresponding late-turn overlap the revised fatigue gives≈4.995. Defending against a charged turn retains its native guard plus scoped 35% charged-damage factor; offensive shield breaks remain the alternative. The owner’s prior escape proves pressure existed, not that every adequate late party cannot win. No fake win, forced final-boss replay or HP nerf was used to claim fairness.

## Complete economy and optional power

Potch is native 1.00 before eligible grade/streak/Apex/zone/upgrades and guarded hunt bonuses. Example maximum transparent ordinary factors, when all conditions truly coexist: long streak 1.20×S grade 1.15×Treasury 1.15×Golden 2.5×Highland Alert 1.25≈4.96. This is intentionally rewarding optional preparation, not a constant payout or a new multiplier. Native currency cap 999999 remains; upgrades/rune purchases and repeated difficult activities are legitimate sinks.

All 76 treasure items retain native original-loot priority and exact inventory/discovery checks. Ordinary weighted opportunity is still 30/12/4/1/53 per empty native slot; Apex 1.5 and Golden/Nemesis 2 bias Rare/Exceptional only. No blanket reduction in exciting rewards or growth-stone farming follows from hypothetical vendor profit. The following native-item-base values are resale **upper bounds**, not measured merchant credit or guaranteed loot.

| Habitat | Extra offers /100 wins | Rare / Exceptional | Extra base-value upper bound | Actual Homecoming native-base Potch /100 |
|---|---:|---:|---:|---:|
| Unnamed wilderness | 43.23 | 3.68 / 0.92 | 31,368 | 75,000 |
| North Swallow Pass | 27.69 | 2.36 / 0.59 | 23,307 | 90,000 |
| Sindar Ruins | 40.94 | 3.48 / 0.87 | 58,626 | 50,000 |
| Greenhill City | 43.39 | 3.69 / 0.92 | 91,480 | 160,000 |
| Tinto Mines | 46.08 | 3.92 / 0.98 | 253,627 | 400,000 |
| L'Renouille | 46.08 | 3.92 / 0.98 | 220,098 | 2,000, 000 |
| Sajah Tower | 39.92 | 3.40 / 0.85 | 222,938 | 1,000 |

Source native weapon quotes at stored levels 1/4/8/12/15 remain 300/2700/11000/43000/70000 Potch, not cumulative six-character upgrade budgets. Native shops/armor/inn prices were not modified. The new extra loot helps spending, especially middle regions; it does not replace meaningful blacksmith progression with endgame weapon models. Sajah’s weak original ordinary source rows deliberately retain valuable late-optional treasure; repeated grinding there is permitted, not silently scaled or capped.

Commendations remain one currency: Apex+1, current rotating bounty+1, every 10 new Bestiary records+1, one-time Honors+2, scenario/Hall-specific awards and optional challenge rewards. All eight existing castle upgrades cost 49 Commendations total. Quartermaster offers provide immediate supplies(1), permanent stones(3) and advanced elemental orbs(6), so spending versus long-term castle investment is meaningful. Rank progression and revised war participation awards are documented separately in [warfare](DUNAN-WARFARE.md); these are not duplicated by this combat layer.

## Verification and limits

- Targeted pure-component regression passes for guard once-per-turn receipts, independent AoE defenders, misses/stale/future queries, reset, post-shield/capped lifesteal, exact ordinary classification and bounded fatigue. These are not rendered attack evidence.
- Retained fatigue expectations were updated because the deliberate pressure curve changed; test failures are not hidden by retaining contradictory old thresholds.
- The normal source/formation, native attack legality, scripted command and resource-ownership guards remain. No original RNG, story flags or native callback order changed.
- See [integrated verification](DUNAN-ASCENSION.md) for native components, profile and DLL identity. The comparison tables use calculated budgets.
- No full-campaign balance certification: status-lock sequences, real equipment budgets, full Unites/counters/misses and optional-superboss wins must be evaluated during actual play. Routine incomplete evidence does not require another boss marathon.

[Numeric comparison companion](../publication/dunan-balance-10.json).
