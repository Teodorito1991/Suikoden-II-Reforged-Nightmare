using NightmareRebalance;

internal static class ArmyProgressionTests
{
    internal static void Run()
    {
        int checks = 0;
        void Check(bool ok, string message)
        {
            checks++;
            if (!ok) throw new InvalidOperationException("ArmyProgressionTests: " + message);
        }

        // 1. Rank thresholds
        Check(ArmyProgressionRules.RankForXp(0) == ArmyRank.Recruit, "0 XP is Recruit");
        Check(ArmyProgressionRules.RankForXp(99) == ArmyRank.Recruit, "99 XP is Recruit");
        Check(ArmyProgressionRules.RankForXp(100) == ArmyRank.Lieutenant, "100 XP is Lieutenant");
        Check(ArmyProgressionRules.RankForXp(250) == ArmyRank.Captain, "250 XP is Captain");
        Check(ArmyProgressionRules.RankForXp(500) == ArmyRank.General, "500 XP is General");
        Check(ArmyProgressionRules.RankForXp(900) == ArmyRank.Marshal, "900 XP is Marshal");

        // 2. Doctrine progression & OverhaulRules bounds
        var flik = new CommanderProfile
        {
            NameId = 3, Name = "Flik", Branch = "Any",
            Attack = 8, Defense = 7, AssistAttack = 2, AssistDefense = 1,
            Abilities = new[] { "SP_MOUNT" }, Uses = new byte[] { 0 }
        };
        var vanguardGeneral = new CommanderProgress { NameId = 3, Name = "Flik", Xp = 550, Doctrine = ArmyDoctrine.Vanguard };
        var upgradedFlik = ArmyProgressionRules.ApplyProgression(flik, vanguardGeneral);
        Check(upgradedFlik.Attack >= 10 && upgradedFlik.Attack <= 20, "Vanguard General ATK bounded");
        Check(upgradedFlik.Defense == 8, "Captain DEF bonus applied");
        Check(upgradedFlik.AssistAttack == 3, "Vanguard General +1 Assist ATK");
        Check(upgradedFlik.Abilities.Contains("SP_MOUNT") && upgradedFlik.Abilities.Contains("SP_CRITICAL"), "No duplicate SP_MOUNT; unlocks SP_CRITICAL");
        Check(upgradedFlik.Abilities.Length == upgradedFlik.Abilities.Distinct().Count() && upgradedFlik.Abilities.Length <= 3, "Distinct bounded abilities");

        var tuta = new CommanderProfile
        {
            NameId = 23, Name = "Tuta", Branch = "Any",
            Attack = 3, Defense = 5, AssistAttack = 0, AssistDefense = 2,
            Abilities = new[] { "SP_MEDICAL1" }, Uses = new byte[] { 2 }
        };
        var tacticianGeneral = new CommanderProgress { NameId = 23, Name = "Tuta", Xp = 600, Doctrine = ArmyDoctrine.Tactician };
        var upgradedTuta = ArmyProgressionRules.ApplyProgression(tuta, tacticianGeneral);
        Check(upgradedTuta.Uses[0] == 3, "Tactician boosts active SP_MEDICAL1 uses up to cap 3");
        Check(upgradedTuta.Abilities.Contains("SP_SEE_THROUGH"), "Tactician General unlocks SP_SEE_THROUGH");
        Check(upgradedTuta.AssistDefense == 3, "Tactician General +1 Assist DEF");

        var maxed = new CommanderProfile
        {
            NameId = 99, Name = "CapTest", Branch = "Any",
            Attack = 19, Defense = 19, AssistAttack = 5, AssistDefense = 5,
            Abilities = new[] { "SP_MOUNT", "SP_CRITICAL", "SP_HP_PLUS" }, Uses = new byte[] { 0, 0, 0 }
        };
        var marshal = new CommanderProgress { NameId = 99, Name = "CapTest", Xp = 1200, Doctrine = ArmyDoctrine.Bulwark };
        var bounded = ArmyProgressionRules.ApplyProgression(maxed, marshal);
        Check(bounded.Attack == 20 && bounded.Defense == 20 && bounded.AssistAttack == 5 && bounded.AssistDefense == 5, "Marshal stats never exceed OverhaulRules caps");
        Check(bounded.Abilities.Length == 3, "Ability count never exceeds 3");

        // 3. Drill Directives
        var ironEnemy = ArmyProgressionRules.ApplyDirective(flik, DrillDirective.IronWall, isEnemy: true);
        var ironAlly = ArmyProgressionRules.ApplyDirective(flik, DrillDirective.IronWall, isEnemy: false);
        Check(ironEnemy.Defense == flik.Defense + 2 && ironAlly.Defense == flik.Defense, "Iron Wall buffs enemy DEF only");

        var noMedAlly = ArmyProgressionRules.ApplyDirective(tuta, DrillDirective.NoMedicine, isEnemy: false);
        var noMedEnemy = ArmyProgressionRules.ApplyDirective(tuta, DrillDirective.NoMedicine, isEnemy: true);
        Check(noMedAlly.Uses[0] == 0 && noMedEnemy.Uses[0] == 2, "No Field Medicine zeroes allied SP_MEDICAL uses only");

        Check(ArmyProgressionRules.IsDirectiveFulfilled(DrillDirective.ForcedMarch, 6), "Forced March fulfilled at turn 6");
        Check(!ArmyProgressionRules.IsDirectiveFulfilled(DrillDirective.ForcedMarch, 7), "Forced March missed at turn 7");
        Check(ArmyProgressionRules.AdjustedPotch(1500, DrillDirective.ForcedMarch, 5) == 2025, "Forced March 1.35x Potch bonus");
        Check(ArmyProgressionRules.AdjustedPotch(1500, DrillDirective.ForcedMarch, 8) == 1500, "Missed Forced March pays base Potch");

        // 4. Training XP, Subcommanders, and Cross-Theater Synergy
        var state = new ArmyLedgerState();
        var participants = new[]
        {
            new CommanderParticipation(3, "Flik", Leader: true, Survived: true),
            new CommanderParticipation(4, "Viktor", Leader: false, Survived: true),
            new CommanderParticipation(11, "Humphrey", Leader: true, Survived: false)
        };
        var summary = ArmyProgressionRules.AwardTrainingXp(state, participants, veteran: true, DrillDirective.IronWall, 5, enableCrossTheaterSynergy: true);
        Check(summary.CommandersUpdated == 3 && summary.DirectiveFulfilled, "All three distinct commanders awarded");
        Check(state.Commanders[3].Xp == 149, "Veteran + survivor + Iron Wall 1.35x leader XP = round(110*1.35)=149");
        Check(state.Commanders[4].Xp == 111, "Subcommander earns 75% of leader XP = round(110*1.35*0.75)=111");
        Check(state.Commanders[11].Xp == 122, "Routed leader earns base*1.35 = round(90*1.35)=122");
        Check(summary.RanksGained == 3, "All three promoted to Lieutenant");
        Check(state.MoraleBonusCharges == 1, "Veteran drill arms +1 cross-theater morale charge");

        var hallSummary = ArmyProgressionRules.AwardHallNightmareXp(state, new[] { (3, "Flik"), (23, "Tuta") });
        Check(hallSummary.CommandersUpdated == 2 && state.Commanders[3].Xp == 184 && state.Commanders[23].Xp == 35 && state.HallNightmareClears == 1,
            "Hall Nightmare clear awards +35 War XP to party commanders");

        // 5. Content-addressed save-bound ledger & branch isolation
        var index = new ArmyLedgerIndex();
        string hashA = ArmyProgressionRules.ComputeFingerprint(new[] { "{\"gold\":100}" }, new[] { new byte[] { 1, 2, 3 } });
        string hashB = ArmyProgressionRules.ComputeFingerprint(new[] { "{\"gold\":200}" }, new[] { new byte[] { 1, 2, 3 } });
        Check(hashA != hashB && hashA.Length == 64, "Distinct saves produce distinct SHA256 fingerprints");

        ArmyProgressionRules.BindSnapshot(index, hashA, state, utcTicks: 1000);
        // Advance state further and bind to branch B
        state.Commanders[3].Xp = 950;
        ArmyProgressionRules.BindSnapshot(index, hashB, state, utcTicks: 2000);

        string json = ArmyProgressionRules.SerializeIndex(index);
        var reloaded = ArmyProgressionRules.ParseIndex(json);
        var branchA = ArmyProgressionRules.ResolveSnapshot(reloaded, hashA);
        var branchB = ArmyProgressionRules.ResolveSnapshot(reloaded, hashB);
        var unknown = ArmyProgressionRules.ResolveSnapshot(reloaded, "0000");
        Check(branchA.Commanders[3].Xp == 184, "Reloading older save restores exact pre-branch XP");
        Check(branchB.Commanders[3].Xp == 950, "Branch B preserves independent Marshal XP");
        Check(unknown.Commanders.Count == 0, "Unknown/vanilla save starts cleanly at 0 XP");

        // 6. Production army management is separated from battle lists.
        var menu = new GuildMenuNavigation { ArmyRosterCount = 3 };
        GuildChoice Confirm() { menu.Confirm(false,false,GuildQuestState.NoContract,true); return menu.Confirm(true,true,GuildQuestState.NoContract,true); }
        menu.Open(false,10);menu.Move(false,true);Confirm();
        Check(menu.Page==GuildPage.ArmyCommand,"Army service opens dedicated command hub");
        menu.Move(false,true);menu.Move(false,true);
        Check(Confirm()==GuildChoice.None&&menu.Page==GuildPage.ArmyRoster,"Officer route opens roster without browsing battles");
        Check(Confirm()==GuildChoice.CycleDoctrine,"Roster confirm retains doctrine assignment");
        Check(menu.Back()&&menu.Page==GuildPage.ArmyCommand&&menu.Focus==2,"Roster cancel restores command hub focus");
        for(int i=0;i<3;i++)menu.Move(false,true);
        Check(Confirm()==GuildChoice.CycleDirective&&menu.Page==GuildPage.ArmyCommand,"Directive changes in management, separate from battle list");
        menu.OpenDirect(GuildPage.Codex,10);
        Check(Confirm()==GuildChoice.None&&menu.Page==GuildPage.Training&&menu.Focus==GuildMenuNavigation.CodexRow,"Historical direct Codex retains its fallback parent");

        // 7. Menu UX: Left/Right page-flipping, hold-to-repeat timer, NPC banners, semantic tones
        Check(GuildMenuNavigation.MovePageFocus(0, 22, 4, false, true) == 4, "Right flips to page 2");
        Check(GuildMenuNavigation.MovePageFocus(20, 22, 4, false, true) == 0, "Right wraps from final page to page 1");
        Check(GuildMenuNavigation.MovePageFocus(0, 22, 4, true, false) == 20, "Left wraps from page 1 to final page");
        var repeat = new MenuRepeatTimer();
        Check(repeat.Step(true, true), "Initial press fires immediately");
        int repeats = 0;
        for (int f = 0; f < 30; f++) if (repeat.Step(false, true)) repeats++;
        Check(repeats == 2, "Hold-to-repeat fires after initial delay at steady interval");
        repeat.Reset();
        Check(!repeat.Step(false, false), "Release resets repeat timer");

        var (repHeader, repGreeting) = GuildPresentation.NpcBanner(GuildQuestState.AwaitingReport, "sun-kings-retinue", 0, 0, false);
        Check(repHeader.Contains("Report Ready") && repGreeting.Contains("Sun King's Retinue"), "NPC banner highlights completed hunt report");
        var (morHeader, _) = GuildPresentation.NpcBanner(GuildQuestState.NoContract, null, 2, 3, true);
        Check(morHeader.Contains("Morale +2"), "NPC banner highlights armed cross-theater morale");
        Check(GuildRebornScreen.NoteTone("Completed — report to Guild") == "success", "Completed note uses success tone");
        Check(GuildRebornScreen.NoteTone("Unavailable in settings") == "alert", "Unavailable note uses alert tone");
        Check(GuildMenuNavigation.Breadcrumb(GuildPage.ArmyRoster).Contains("Roster"), "Breadcrumb identifies nested Roster page");

        // 8. Multi-NPC Castle Hub, Readiness Strip, Story War XP & Expanded Star Bonds
        var (dsHeader, dsGreeting) = GuildPresentation.NpcBanner(GuildQuestState.NoContract, null, 1, 2, true, CastleNpcRole.DrillSergeant);
        Check(dsHeader.Contains("Drill Sergeant") && dsHeader.Contains("Morale +1") && dsGreeting.Contains("drill"), "Drill Sergeant NPC banner");
        var (eaHeader, eaGreeting) = GuildPresentation.NpcBanner(GuildQuestState.NoContract, null, 0, 0, false, CastleNpcRole.EchoArchivist);
        Check(eaHeader.Contains("Echo Archivist") && eaGreeting.Contains("Hall of Echoes"), "Echo Archivist NPC banner");

        menu.OpenDirect(GuildPage.Training, 10);
        Check(menu.Page == GuildPage.Training && menu.Focus == 0, "Drill Sergeant opens Army Training directly");
        menu.OpenDirect(GuildPage.Echoes, 10);
        Check(menu.Page == GuildPage.Echoes && menu.Focus == 0, "Echo Archivist opens Hall of Echoes directly");

        string ready = GuildPresentation.ReadinessStrip(42, 2, 1);
        Check(ready.Contains("Lv 42") && ready.Contains("2 Star Bonds") && ready.Contains("Morale +1"), "Pre-battle readiness strip formats level, bonds and morale");

        var storyState = new ArmyLedgerState();
        var storyAward = ArmyProgressionRules.AwardStoryWarXp(storyState, new[] { new CommanderParticipation(3, "Flik", true, true) });
        Check(storyAward.CommandersUpdated == 1 && storyState.Commanders[3].Xp == 80 && storyState.TotalStoryWarsWon == 1, "Story war victory awards 80 XP to surviving leader");

        Check(StarBondRules.Catalogue.Length == 10, "Expanded Star Bond catalogue has 10 bonds");
        Check(StarBondRules.Includes(StarBondRules.Catalogue.Single(b => b.Unite == -1), new[] { 1, 18 }), "Riou + Nanami bond matches");
        Check(StarBondRules.Includes(StarBondRules.Catalogue.Single(b => b.Unite == -2), new[] { 2, 3 }), "Flik + Viktor bond matches");
        Check(StarBondRules.Includes(StarBondRules.Catalogue.Single(b => b.Unite == -3), new[] { 53, 61 }), "Luc + Mazus bond matches");
        Check(StarBondRules.Includes(StarBondRules.Catalogue.Single(b => b.Unite == -4), new[] { 36, 45 }), "Kahn + Sierra bond matches");
        Check(StarBondRules.Includes(StarBondRules.Catalogue.Single(b => b.Unite == -5), new[] { 11, 44 }), "Georg + Killey bond matches");
        Check(StarBondRules.Includes(StarBondRules.Catalogue.Single(b => b.Unite == -6), new[] { 73, 63 }), "Kasumi + Mondo bond matches");

        // 9. Hall Mastery Medals, Hunt Risk Modifiers & War Unit Synergy Pairs
        var medalState = new ArmyLedgerState();
        ArmyProgressionRules.RecordHallClear(medalState, "stone-golem", nightmare: false, turns: 6, noKo: true);
        Check(ArmyProgressionRules.HallMedalTag(medalState.HallRecords["stone-golem"]) == "✓ 6T No-KO", "Original Hall medal recorded");
        ArmyProgressionRules.RecordHallClear(medalState, "stone-golem", nightmare: true, turns: 4, noKo: true);
        Check(ArmyProgressionRules.HallMedalTag(medalState.HallRecords["stone-golem"]) == "★ NM 4T No-KO", "Nightmare Hall medal takes display priority");
        ArmyProgressionRules.RecordHallClear(medalState, "stone-golem", nightmare: true, turns: 7, noKo: false);
        Check(medalState.HallRecords["stone-golem"].BestNightmareTurns == 4 && medalState.HallRecords["stone-golem"].NoKoNightmare, "Best turns and No-KO badge are monotonic");
        Check(GuildRebornScreen.NoteTone("★ NM 4T No-KO") == "success", "Hall medal note uses success tone");

        Check(ArmyProgressionRules.HuntModifierStatFactor(HuntRiskModifier.FrenziedQuarry, hp: false) == 1.20, "Frenzied Quarry +20% damage");
        Check(ArmyProgressionRules.HuntModifierStatFactor(HuntRiskModifier.IroncladQuarry, hp: true) == 1.25, "Ironclad Quarry +25% HP");
        Check(ArmyProgressionRules.HuntModifierBonusPotch(2000, HuntRiskModifier.FrenziedQuarry) == 2700, "Hunt Risk Modifier +35% bonus Potch");

        var mercPair = ArmyProgressionRules.FindWarSynergy(3, new[] { 3, 4 });
        Check(mercPair != null && mercPair.Title == "Mercenary Command", "Flik + Viktor war synergy detected");
        var flikSynergy = ArmyProgressionRules.ApplyWarSynergy(flik, mercPair);
        Check(flikSynergy.Attack == flik.Attack + 1 && flikSynergy.AssistAttack == flik.AssistAttack + 1, "War synergy applies bounded bonuses");

        menu.OpenDirect(GuildPage.Codex, 10);
        menu.Move(false, true);
        menu.Move(false, true);
        Check(Confirm() == GuildChoice.CycleHuntModifier, "Codex Hunt row cycles Hunt Risk Modifier");

        // 10. Extended War Scenarios, Custom Skirmishes, Quartermaster, Hunter Rank, Weapon Perks, Combos & Telegraphs
        foreach (int w in new[] { 6, 13 })
        {
            Check(TrainingResultRules.VictoryPotch(w, false, 1, 1, 0, true, true, false) == 750, $"War {w} Standard victory pays 750");
            Check(TrainingResultRules.VictoryPotch(w, true, 1, 4, 0, false, true, false) == 1500, $"War {w} Veteran objective ending pays 1500");
            Check(TrainingResultRules.VictoryPotch(w, true, 2, 1, -1, false, false, false) == 0, $"War {w} defeat pays 0");
        }

        Check(Reforged2Rules.Skirmishes.Length == 10, "10 Custom Skirmish scenarios defined");
        var grandBoost = Reforged2Rules.ApplySkirmishEnemyBoost(flik, Reforged2Rules.Skirmishes[2]);
        Check(grandBoost.Attack == flik.Attack + 1 && grandBoost.Defense == flik.Defense + 1 && !grandBoost.Abilities.Contains("SP_CRITICAL"), "Muse contract uses modest bonuses without granting every enemy Critical");

        Check(Reforged2Rules.QuartermasterStock.Length == 10, "Quartermaster stocks all 10 audited rare items");
        Check(Reforged2Rules.HunterRankForClears(0) == HunterRank.Unranked && Reforged2Rules.HunterRankForClears(1) == HunterRank.Bronze && Reforged2Rules.HunterRankForClears(15) == HunterRank.Master, "Hunter Rank progression");
        Check(Reforged2Rules.HunterPotchBonusMultiplier(HunterRank.Master) == 1.25, "Master Hunter +25% Potch multiplier");

        Check(Reforged2Rules.ApplyWeaponAttackPerk(100, 7) == 100, "Weapon Lv 7 has no milestone perk");
        Check(Reforged2Rules.ApplyWeaponAttackPerk(100, 8) == 106, "Weapon Lv 8 Keen Edge +6% ATK");
        Check(Reforged2Rules.ApplyWeaponAttackPerk(100, 16) == 114 && Reforged2Rules.ApplyWeaponDefensePerk(100, 16) == 90, "Weapon Lv 16 Masterwork +14% ATK / -10% phys taken");

        var shatter = Reforged2Rules.EvaluatePhysicalCombo(100, targetSleeping: true, targetBalloon: false, targetPoisoned: false);
        Check(shatter.Name == "Shatter Strike" && shatter.BonusDamage == 20, "Shatter Strike combo bonus");
        var chain = Reforged2Rules.EvaluateArcaneChain(100, spellsCastThisTurn: 2);
        Check(chain.Name == "Arcane Chain" && chain.BonusDamage == 18, "Arcane Chain 2nd-spell combo bonus");

        string p1 = Reforged2Rules.BossPhaseBanner("Neclord", 4500, 10000, 0, out int ph1);
        string p2 = Reforged2Rules.BossPhaseBanner("Neclord", 2000, 10000, ph1, out int ph2);
        Check(ph1 == 1 && p1.Contains("fury") && ph2 == 2 && p2.Contains("Desperation"), "Boss phase telegraphs trigger at 50% and 25%");

        menu.OpenDirect(GuildPage.Training, 10);
        for (int i = 0; i < GuildMenuNavigation.QuartermasterRow; i++) menu.Move(false, true);
        Check(Confirm() == GuildChoice.None && menu.Page == GuildPage.Quartermaster, "QuartermasterRow opens Quartermaster Shop");
        Check(Confirm()==GuildChoice.None&&menu.Page==GuildPage.PurchaseConfirm&&menu.Focus==0,"Shop selection opens a decline-first confirmation");
        Check(menu.Confirm(true,true,GuildQuestState.NoContract,true)==GuildChoice.None,"Held input cannot pay for an exchange");
        menu.Move(false,true);
        Check(Confirm()==GuildChoice.BuyQuartermaster&&menu.PurchaseIndex==Reforged2Rules.CastleUpgrades.Length,"A fresh second confirmation preserves the stock transaction index");
        Check(menu.Back() && menu.Page == GuildPage.Training && menu.Focus == GuildMenuNavigation.QuartermasterRow, "Back from Quartermaster restores focus");

        // 11. Apex Encounters, Desperation Surge, Allied War Stances, Weakness Hints & Quartermaster NPC
        Check(Reforged2Rules.ShouldSpawnApex(0) && Reforged2Rules.ShouldSpawnApex(9) && !Reforged2Rules.ShouldSpawnApex(10), "Apex 10% roll boundary");
        Check(Reforged2Rules.ShouldArmDesperation(25, 100) && !Reforged2Rules.ShouldArmDesperation(26, 100) && !Reforged2Rules.ShouldArmDesperation(0, 100), "Desperation Surge arms on surviving <= 25% HP");
        Check(Reforged2Rules.ApplyDesperationSurge(100) == 125, "Desperation Surge +25% damage");
        Check(Reforged2Rules.TacticalWeaknessHint(120, 80) == "Weak: Magic" && Reforged2Rules.TacticalWeaknessHint(80, 120) == "Weak: Phys" && Reforged2Rules.TacticalWeaknessHint(90, 95) == "Balanced", "Tactical weakness hints");
        var assaultFlik = Reforged2Rules.ApplyStance(flik, ArmyStance.AllOutAssault);
        Check(assaultFlik.Attack == flik.Attack + 1 && assaultFlik.Defense == flik.Defense - 1, "All-Out Assault stance +1 ATK / -1 DEF");
        var (qmHeader, qmGreeting) = GuildPresentation.NpcBanner(GuildQuestState.NoContract, null, 0, 0, true, CastleNpcRole.Quartermaster);
        Check(qmHeader == "Castle Quartermaster" && qmGreeting.Contains("Commendations"), "Castle Quartermaster NPC banner");
        menu.OpenDirect(GuildPage.Codex, 10);
        menu.Move(false, true);
        Check(Confirm() == GuildChoice.CycleStance, "Codex row 1 cycles Allied War Stance");

        // 12. Reforged 2.5: Momentum/Overdrive, Execute, Riposte, Affixes, Castle Upgrades, Mutators, Grade, Streak, Bestiary & Bounties
        int mom = Reforged2Rules.AddMomentum(75, 25, out bool triggeredOd);
        Check(mom == 100 && triggeredOd, "Momentum reaches 100 and triggers Dunan Overdrive");
        Check(Reforged2Rules.ApplyOverdriveAttack(100) == 120 && Reforged2Rules.ApplyOverdriveDefense(100) == 85, "Overdrive +20% ATK / -15% damage taken");
        var exec = Reforged2Rules.EvaluateExecuteFinisher(100, 18, 100);
        Check(exec.Name == "Execute Finisher" && exec.BonusDamage == 15, "Execute Finisher +15% on targets <= 20% HP");
        Check(Reforged2Rules.EvaluateExecuteFinisher(100, 21, 100).BonusDamage == 0, "Execute Finisher does not proc above 20% HP");
        Check(Reforged2Rules.ShouldArmRiposte(20, 80, 100) && !Reforged2Rules.ShouldArmRiposte(19, 81, 100), "Riposte arms on heavy hit >= 20% max HP");
        Check(Reforged2Rules.ApplyRiposte(100) == 120, "Riposte grants +20% counter damage");
        Check(Reforged2Rules.WeaponPerk(6, masterBlacksmiths: true).TierName == "Keen Edge" && Reforged2Rules.WeaponPerk(14, masterBlacksmiths: true).TierName == "Masterwork", "Master Blacksmiths shifts weapon perks 2 levels earlier");
        Check(Reforged2Rules.ApexAffixDamageMultiplier(ApexAffix.Frenzied) == 1.10 && Reforged2Rules.ApexAffixPotchMultiplier(ApexAffix.Golden) == 2.50, "Apex Elite Affix multipliers");
        Check(Reforged2Rules.ApplyApexIncomingReduction(100, ApexAffix.Armored, false) == 90 && Reforged2Rules.ApplyApexIncomingReduction(100, ApexAffix.WardBlessed, true) == 90, "Armored & Ward-Blessed Apex reductions");
        Check(Reforged2Rules.BattleGrade(0, 2, 0, 0) == "S" && Reforged2Rules.BattleGrade(0, 5, 0, 0) == "A" && Reforged2Rules.BattleGrade(1, 3, 2, 0) == "B" && Reforged2Rules.BattleGrade(2, 3, 0, 0) == "C", "Battle Grade S/A/B/C calculation");
        Check(Reforged2Rules.StreakPotchMultiplier(4) == 1.0 && Reforged2Rules.StreakPotchMultiplier(5) == 1.10 && Reforged2Rules.StreakPotchMultiplier(10) == 1.20 && Reforged2Rules.StreakStartingMomentum(10) == 10, "Victory Streak Potch & Momentum bonuses");
        var bloodMoonFlik = Reforged2Rules.ApplyMutator(flik, WarMutator.BloodMoon);
        Check(bloodMoonFlik.Attack == flik.Attack + 2 && bloodMoonFlik.Defense == flik.Defense - 1, "Blood Moon War Mutator +2 ATK / -1 DEF");
        Check(Reforged2Rules.BestiaryMilestonesFor(9) == 0 && Reforged2Rules.BestiaryMilestonesFor(10) == 1 && Reforged2Rules.BestiaryMilestonesFor(25) == 2, "Bestiary Commendation milestones every 10 species");
        Check(Reforged2Rules.CastleUpgrades.Length == 8 && Reforged2Rules.FieldBounties.Length == 5, "8 Castle Upgrades and 5 rotating Field Bounties");
        menu.OpenDirect(GuildPage.Codex, 10);
        for (int i = 0; i < 4; i++) menu.Move(false, true);
        Check(Confirm() == GuildChoice.CycleMutator, "Codex row 4 cycles War Mutator");
        var ledger = new ArmyLedgerState();
        ledger.CastleUpgrades.Add("field-medic-corps");
        ledger.Bestiary["m01"] = new BestiaryEntry { Name = "Highland Soldier", Kills = 3, HighestLevel = 12, WeaknessHint = "Balanced" };
        var clonedLedger = ledger.Clone();
        Check(clonedLedger.CastleUpgrades.Contains("field-medic-corps") && clonedLedger.Bestiary["m01"].Kills == 3, "Ledger Clone preserves CastleUpgrades and Bestiary");

        // 13. Reforged 3.0: Elemental Overload, First Strike, Boss Enrage, 10 Dunan Honors & Tier II Upgrades
        var overload = Reforged2Rules.EvaluateArcaneChain(100, spellsCastThisTurn: 3);
        Check(overload.Name == "Elemental Overload" && overload.BonusDamage == 30, "3rd+ spell in a turn escalates to Elemental Overload (+30%)");
        var fs = Reforged2Rules.EvaluateFirstStrike(100, turn: 0, firstActionUsed: false);
        Check(fs.Name == "First Strike" && fs.BonusDamage == 12, "First Strike grants +12% opener bonus on turn 0/1");
        Check(Reforged2Rules.EvaluateFirstStrike(100, turn: 0, firstActionUsed: true).BonusDamage == 0, "First Strike only triggers once per battle");
        Check(Reforged2Rules.Honors.Length == 15, "15 Dunan Honors defined");
        ledger.TotalDrillsWon = 5;
        ledger.ApexPacksCleared = 3;
        int commBefore = ledger.Commendations;
        var honorsUnlocked = Reforged2Rules.EvaluateNewHonors(ledger, currentWinStreak: 10);
        Check(honorsUnlocked.Count == 4 && ledger.Commendations == commBefore + 8, "Dunan Honors auto-unlock and award +2 Commendations each");
        Check(Reforged2Rules.EvaluateNewHonors(ledger, currentWinStreak: 10).Count == 0, "Dunan Honors do not double-award");
        Check(Reforged2Rules.BossEnrageDamageMultiplier == 1.10 && Reforged2Rules.BossEnragePotchMultiplier == 1.15, "Boss Enrage 25% HP mechanical multipliers");

        // 14. Reforged 3.5: Armor Break Focus Fire, Formation Synergies, Grand Armory & Tier III Honors
        Check(Reforged2Rules.ApplyArmorBreak(100, 1) == 105 && Reforged2Rules.ApplyArmorBreak(100, 3) == 115 && Reforged2Rules.ApplyArmorBreak(100, 5) == 115, "Armor Break stacks 1..3 (+5%..+15%)");
        Check(Reforged2Rules.ApplyPhalanxDefense(100, 3) == 94 && Reforged2Rules.ApplyPhalanxDefense(100, 2) == 100, "Phalanx front-row defense requires 3 living front allies");
        Check(Reforged2Rules.ApplyCrossfireAttack(100, 3) == 106 && Reforged2Rules.ApplyCrossfireAttack(100, 2) == 100, "Crossfire back-row offense requires 3 living back allies");
        Check(Reforged2Rules.ApplyGrandArmory(100, true) == 105 && Reforged2Rules.ApplyGrandArmory(100, false) == 100, "Grand Armory permanent +5% damage");
        ledger.TotalCombosLanded = 25;
        ledger.TotalOverdrivesTriggered = 10;
        ledger.TotalSRanks = 15;
        var tier3Honors = Reforged2Rules.EvaluateNewHonors(ledger, currentWinStreak: 0);
        Check(tier3Honors.Count == 3, "Combo Master, Overdrive Legend & S-Rank Virtuoso honors unlock");

        // 15. Reforged 4.0: Spellblade Resonance & Last Stand Aura
        var sb = Reforged2Rules.EvaluateSpellbladeResonance(100, spellCastThisTurn: true);
        Check(sb.Name == "Spellblade Resonance" && sb.BonusDamage == 12, "Spellblade Resonance +12% physical follow-up after spell");
        Check(Reforged2Rules.EvaluateSpellbladeResonance(100, spellCastThisTurn: false).BonusDamage == 0, "Spellblade Resonance requires a spell cast this turn");
        Check(!Reforged2Rules.IsLastStandActive(2) && Reforged2Rules.IsLastStandActive(3), "Last Stand Aura activates at 3+ KO allies");
        Check(Reforged2Rules.ApplyLastStandAttack(100, 3) == 115 && Reforged2Rules.ApplyLastStandDefense(100, 3) == 90, "Last Stand Aura grants +15% ATK / -10% damage taken");

        // 16. Reforged 5.0: Character Talents, War Branch Override, Nemesis System & Endless Tower of Dunan
        int zerkDmg = Reforged5Rules.ApplyTalentPhysical(100, CharacterTalent.Berserker, 3, out int lifesteal);
        Check(zerkDmg == 114 && lifesteal == 6, "Berserker Rank III+ grants +14% physical DMG and 5% lifesteal");
        Check(Reforged5Rules.ApplyTalentMagic(100, CharacterTalent.Arcanist, 3) == 116, "Arcanist Rank III+ grants +16% magic DMG");
        Check(Reforged5Rules.ApplyTalentDefense(100, CharacterTalent.Bulwark, 3) == 86, "Bulwark Rank III+ reduces damage taken by 14%");
        Check(Reforged5Rules.MomentumBonusForTalent(20, CharacterTalent.Tactician) == 30, "Tactician generates +50% extra Momentum");
        var archerFlik = Reforged5Rules.ApplyBranchOverride(flik, WarBranchOverride.Archer);
        Check(archerFlik.Branch == "Archer", "Custom War Branch Override reassigns commander branch");
        var nem1 = Reforged5Rules.PromoteNemesis(null, "m99", "Highland Capt", 1);
        var nem2 = Reforged5Rules.PromoteNemesis(nem1, "m99", "Highland Capt", 2);
        Check(nem1.Tier == 1 && nem2.Tier == 2 && Reforged5Rules.NemesisCommendationReward(2) == 3, "Nemesis promotion escalates tier and Commendation bounty");
        Check(Reforged5Rules.ShouldAmbushWithNemesis(0) && Reforged5Rules.ShouldAmbushWithNemesis(19) && !Reforged5Rules.ShouldAmbushWithNemesis(20), "Nemesis 20% ambush boundary");
        Check(Reforged5Rules.TowerRelics.Length == 12, "12 Roguelite Tower Relics defined");
        var draft = Reforged5Rules.DraftRelics(new[] { "vampiric-fang" }, seed: 42);
        Check(draft.Length == 3 && !draft.Any(r => r.Id == "vampiric-fang"), "Tower Relic draft rolls 3 unique unowned relics");
        Check(Reforged5Rules.TowerCashOutPotch(5, goldenChalice: true) == 3750 && Reforged5Rules.TowerCashOutCommendations(5, goldenChalice: true) == 6, "Tower Cash-Out Potch & Commendations with Golden Chalice");
        menu.OpenDirect(GuildPage.Codex, 10);
        for (int i = 0; i < 6; i++) menu.Move(false, true);
        Check(Confirm() == GuildChoice.None && menu.Page == GuildPage.PartyTalents, "Codex row 6 opens Party Talents");
        Check(Confirm() == GuildChoice.CycleTalent, "Confirm inside Party Talents cycles character talent");
        Check(menu.Back() && menu.Page == GuildPage.Codex && menu.Focus == 6, "Back from Party Talents restores Codex focus");
        menu.Move(false, true);
        Check(Confirm() == GuildChoice.None && menu.Page == GuildPage.TowerOfDunan, "Codex row 7 opens Tower of Dunan");
        Check(Confirm() == GuildChoice.TowerAction, "Confirm inside Tower triggers TowerAction");

        // 17. Reforged 6.0: Party Talent Sets, Tower Warden Legendary Relics, Blood Oath, Nemesis Escalation, War Squads & Chronicle
        Check(Reforged5Rules.EvaluateTalentSet(new[] { CharacterTalent.Berserker, CharacterTalent.Arcanist, CharacterTalent.Bulwark, CharacterTalent.Tactician }) == TalentSetBonus.BalancedVanguard, "Balanced Vanguard set bonus activates with 1 of each Talent");
        Check(Reforged5Rules.EvaluateTalentSet(new[] { CharacterTalent.Berserker, CharacterTalent.Berserker, CharacterTalent.Berserker }) == TalentSetBonus.WarbandFury, "Warband Fury activates with 3+ Berserkers");
        Check(Reforged5Rules.EvaluateTalentSet(new[] { CharacterTalent.Arcanist, CharacterTalent.Arcanist, CharacterTalent.Arcanist }) == TalentSetBonus.ArcaneConclave, "Arcane Conclave activates with 3+ Arcanists");
        Check(Reforged5Rules.EvaluateTalentSet(new[] { CharacterTalent.Bulwark, CharacterTalent.Bulwark, CharacterTalent.Bulwark }) == TalentSetBonus.IronCitadel, "Iron Citadel activates with 3+ Bulwarks");
        Check(Reforged5Rules.IsWardenFloor(5) && !Reforged5Rules.IsWardenFloor(4) && Reforged5Rules.LegendaryRelics.Length == 3, "Warden Floors every 5th floor with 3 Legendary Relics");
        var wardenDraft = Reforged5Rules.DraftRelicsForFloor(5, Array.Empty<string>(), 1);
        Check(wardenDraft.Length == 3 && wardenDraft.All(r => r.Name.Contains("★")), "Warden Floor 5 drafts Legendary Relics");
        Check(Reforged5Rules.TowerCashOutPotch(5, false, bloodOath: true) == 3750 && Reforged5Rules.TowerCashOutCommendations(5, false, bloodOath: true) == 7, "Blood Oath grants 1.5x Potch and +2 bonus Commendations");
        Check(Reforged5Rules.NemesisAmbushChance(0) == 20 && Reforged5Rules.NemesisAmbushChance(3) == 50 && Reforged5Rules.NemesisAmbushChance(10) == 80, "Nemesis ambush chance escalates 20% -> 80%");
        string chronicle = Reforged5Rules.BuildChronicleMarkdown(ledger);
        Check(chronicle.Contains("# Suikoden II: Reforged Nightmare") && chronicle.Contains("Dunan Honors"), "Campaign Chronicle exports valid Markdown summary");
        menu.OpenDirect(GuildPage.Codex, 10);
        for (int i = 0; i < 5; i++) menu.Move(false, true);
        Check(Confirm() == GuildChoice.ExportChronicle, "Codex row 5 exports Campaign Chronicle");
        for (int i = 0; i < 3; i++) menu.Move(false, true);
        Check(Confirm() == GuildChoice.None && menu.Page == GuildPage.WarSquads, "Codex row 8 opens War Squads Branch Builder");
        Check(Confirm() == GuildChoice.CycleBranch, "Confirm inside War Squads cycles branch override");
        Check(Reforged2Rules.EvaluateExecuteFinisher(100, 35, 100, executionerSeal: true).BonusDamage == 15 && Reforged2Rules.EvaluateExecuteFinisher(100, 36, 100, executionerSeal: true).BonusDamage == 0, "Executioner Seal expands Execute Finisher threshold to <= 35% HP");
        Check(Reforged2Rules.ApplyRiposte(100, bulwark: true) == 130 && Reforged2Rules.ApplyRiposte(100, bulwark: false) == 120, "Bulwark Talent boosts Riposte to +30%");

        // 18. Audit Regression Tests: Large 64+ snapshot ledger (>2MB) & unstackable relic draft exhaustion
        var largeIndex = new ArmyLedgerIndex();
        var bigState = new ArmyLedgerState { Commendations = 42, HighestTowerFloor = 12 };
        for (int e = 0; e < 180; e++)
            bigState.Bestiary[$"mon_{e:D3}"] = new BestiaryEntry { Name = $"Highland Elite Soldier Type {e:D3}", Kills = e + 1, ApexKills = e % 3, HighestLevel = 45, WeaknessHint = "Weak: Magic" };
        for (int s = 0; s < 64; s++)
            ArmyProgressionRules.BindSnapshot(largeIndex, $"SAVEHASH_{s:D4}_ABCDEF0123456789", bigState, s + 1);
        string bigJson = ArmyProgressionRules.SerializeIndex(largeIndex);
        var reloadedLarge = ArmyProgressionRules.ParseIndex(bigJson);
        Check(reloadedLarge.Snapshots.Count == 64 && reloadedLarge.Snapshots["SAVEHASH_0063_ABCDEF0123456789"].Bestiary.Count == 180,
            "64+ populated snapshots serialize and reload cleanly without silent 2MB truncation");
        var allOwnedRelics = Reforged5Rules.TowerRelics.Select(r => r.Id).ToArray();
        Check(Reforged5Rules.DraftRelics(allOwnedRelics, seed: 7).Length == 0,
            "Tower Relic draft never re-offers already-owned unstackable relics");

        // 19. Reforged 7.0: True Nightmare Combat Rework (Shields, Stagger, Charge, Traits, Hazards, Anti-Overleveling, Fatigue)
        Check(NightmareReworkRules.InitialShields(true, false, PackTrait.None) == 5 && NightmareReworkRules.InitialShields(false, true, PackTrait.None) == 3 && NightmareReworkRules.InitialShields(false, false, PackTrait.Shielded) == 2, "Boss/Elite/Shielded Guard Shield counts");
        Check(NightmareReworkRules.ApplyShieldAndStaggerDamage(100, shields: 2, staggered: false) == 65 && NightmareReworkRules.ApplyShieldAndStaggerDamage(100, shields: 0, staggered: true) == 150, "Shielded -35% / Staggered +50% damage math");
        Check(NightmareReworkRules.ShieldBreakAmount(true, false) == 2 && NightmareReworkRules.ShieldBreakAmount(false, false) == 1, "Weakness/Combo breaks 2 shields; normal hit breaks 1");
        Check(NightmareReworkRules.ShouldChargeThisTurn(2, true, false, false) && !NightmareReworkRules.ShouldChargeThisTurn(2, true, false, true), "Boss charges on turn 2 unless Staggered");
        Check(NightmareReworkRules.AntiOverlevelHpMultiplier(30, 20) > 1.4 && NightmareReworkRules.AntiOverlevelHpMultiplier(20, 20) == 1.0, "Anti-overleveling scales underleveled enemies up");
        Check(NightmareReworkRules.BattleFatigueMultiplier(7, ZoneHazard.Calm) == 1.0 && NightmareReworkRules.BattleFatigueMultiplier(10, ZoneHazard.Calm) > 1.10 && NightmareReworkRules.BattleFatigueMultiplier(6, ZoneHazard.BloodMist) > 1.0, "Battle Fatigue ramps on long fights and earlier in Blood Mist");
        Check(NightmareReworkRules.ComputeThornedReflect(100, 50) == 12 && NightmareReworkRules.ComputeThornedReflect(100, 10) == 9, "Thorned reflects 12% and never kills attacker");
        Check(NightmareReworkRules.ComputeVampiricHeal(100) == 35 && NightmareReworkRules.ComputeDefendHeal(200) == 20, "Vampiric 35% leech & Defend 10% heal");

        // 20. Reforged 7.5: Living Castle Hub & Multi-Page NPC Dialogue System
        var kaelenScript = CastleDialogueScripts.Build(CastleNpcRole.TowerKeeper, ledger, towerPendingDraft: true, towerFloor: 3);
        Check(kaelenScript.Speaker == "Tower Keeper Kaelen" && kaelenScript.Pages.Length == 2 && kaelenScript.Choices[0].ActionId == "open-tower", "Kaelen Tower Keeper reactive Relic Draft dialogue");
        ledger.ActiveNemesis = new NemesisRecord { Name = "Highland Capt", Title = "the Unbroken", Tier = 2, Affix = ApexAffix.Frenzied };
        var lyraScript = CastleDialogueScripts.Build(CastleNpcRole.FieldScout, ledger, false, 0);
        Check(lyraScript.Speaker == "Field Scout Lyra" && lyraScript.Pages[0].Contains("Highland Capt the Unbroken"), "Lyra Field Scout reacts dynamically to active Nemesis");
        var orinScript = CastleDialogueScripts.Build(CastleNpcRole.WarChronicler, ledger, false, 0);
        Check(orinScript.Speaker == "War Chronicler Orin" && orinScript.Choices.Any(c => c.ActionId == "export-chronicle"), "Orin War Chronicler dialogue & chronicle export choice");
        var dlg = new CastleDialogueSession();
        dlg.Open(kaelenScript, instantReveal: true);
        Check(dlg.Active && !dlg.AtChoices && dlg.PageIndex == 0, "Dialogue opens at page 0");
        Check(dlg.StepConfirm(false, false) == null, "Releasing confirm unlocks dialogue advance");
        Check(dlg.StepConfirm(true, true) == null && dlg.PageIndex == 1 && !dlg.AtChoices, "Confirm advances to page 1 (typewriter active)");
        Check(dlg.StepConfirm(false, false) == null && dlg.StepConfirm(true, true) == null && dlg.AtChoices, "Confirm fast-completes typewriter and reveals choices");
        dlg.Move(false, true);
        Check(dlg.ChoiceFocus == 1, "Down moves choice cursor");
        Check(dlg.StepConfirm(false, false) == null && dlg.StepConfirm(true, true) == "lore-tower", "Confirm selects highlighted dialogue choice");

        // 21. Reforged 8.0: Secret Superbosses (True Luca, Omega Beast Rune, Eternal Neclord, Awakened Bone Dragon)
        Check(SuperbossRules.All.Length == 4 && SuperbossRules.Find("true-luca") != null && SuperbossRules.Find("omega-beast") != null &&
              SuperbossRules.Find("eternal-neclord") != null && SuperbossRules.Find("awakened-dragon") != null, "All 4 Secret Superbosses registered");
        var lucaSpec = SuperbossRules.Find("true-luca")!;
        Check(SuperbossRules.EvaluatePhase(lucaSpec, 10000, 10000) == 1 && SuperbossRules.EvaluatePhase(lucaSpec, 6000, 10000) == 2 &&
              SuperbossRules.EvaluatePhase(lucaSpec, 2500, 10000) == 3, "True Luca 3-phase HP thresholds (100/65/30%)");
        Check(SuperbossRules.PhaseDamageMultiplier(lucaSpec, 3, 3) > SuperbossRules.PhaseDamageMultiplier(lucaSpec, 3, 2) &&
              SuperbossRules.PhaseDamageMultiplier(lucaSpec, 2, 1) > SuperbossRules.PhaseDamageMultiplier(lucaSpec, 1, 1), "Phase & ultimate turn damage escalation");
        var necSpec = SuperbossRules.Find("eternal-neclord")!;
        Check(SuperbossRules.EvaluatePhase(necSpec, 6000, 10000) == 1 && SuperbossRules.EvaluatePhase(necSpec, 4500, 10000) == 2, "Sindar 2-phase threshold (50%)");
        var strangerScript = CastleDialogueScripts.Build(CastleNpcRole.SuperbossSeer, ledger, false, 0);
        Check(strangerScript.Speaker == "Hooded Stranger" && strangerScript.Choices.Length == 8 &&
            strangerScript.Choices.Any(c=>c.ActionId=="s2tower-info") && strangerScript.Choices.Any(c=>c.ActionId=="open-sajah") &&
            SuperbossRules.All.All(s=>strangerScript.Choices.Any(c=>c.ActionId=="confirm-superboss:"+s.Id)),
            "Hooded Stranger distinguishes actual Sajah dungeon information and preserves logical Spire/all four Superbosses");
        var confirmScript = CastleDialogueScripts.SuperbossConfirmScript("omega-beast", ledger);
        Check(confirmScript.Choices[0].ActionId == "launch-superboss:omega-beast", "Superboss seal confirmation launches exact encounter");
        foreach (var bossSpec in SuperbossRules.All) ledger.DefeatedSuperbosses.Add(bossSpec.Id);
        Check(SuperbossRules.AllCleared(ledger.DefeatedSuperbosses) && ledger.Clone().DefeatedSuperbosses.Count == 4, "Superboss victories persist and clone cleanly");
        var clearedStranger = CastleDialogueScripts.Build(CastleNpcRole.SuperbossSeer, ledger, false, 0);
        Check(clearedStranger.Pages[0].Contains("Sovereign of Dunan"), "Hooded Stranger reacts when all 4 Secret Superbosses are vanquished");

        // 22. Reforged 8.5: Cut Sajah Dungeon Restoration ("Tower of Circulating Paths")
        Check(CirculatingPathsRules.Floors.Length == 6 && CirculatingPathsRules.Floors.Sum(f => f.OrbsOnFloor) == 8, "Sajah Cut Dungeon has 6 floors totaling exactly 8 Red Orbs");
        Check(CirculatingPathsRules.OrbProgressBar(3) == "●●●○○○○○" && CirculatingPathsRules.OrbProgressBar(8) == "●●●●●●●●", "Red Orb progress bar renders 0..8 orbs");
        Check(CirculatingPathsRules.CycleDamageBonus(2) > 1.09 && CirculatingPathsRules.CyclePotchMultiplier(2) > 1.29, "Cycle Rank blessings scale party DMG & Potch");
        var floor1Dlg = CastleDialogueScripts.CirculatingPathsScript(1, 0, false, false, false, false, 0);
        Check(floor1Dlg.Choices.Any(c => c.ActionId == "sajah-puzzle") && floor1Dlg.Choices.Any(c => c.ActionId == "sajah-shrine") && floor1Dlg.Choices.Any(c => c.ActionId == "sajah-guardian"), "Floor 1 dialogue offers Sindar Puzzle, Secret Shrine & Stairwell Guardian");
        var puzDlg = CastleDialogueScripts.CirculatingPuzzleScript(2);
        Check(puzDlg.Choices.Length == 3 && puzDlg.Choices[0].ActionId == "sajah-puzzle-safe" && puzDlg.Choices[1].ActionId == "sajah-puzzle-risky", "Sindar Puzzle offers safe vs risky choice");
        Check(CirculatingPathsRules.Blessings.Length == 4 && CirculatingPathsRules.FindBlessing("serpent-fang") != null && CirculatingPathsRules.Floors.All(f => !string.IsNullOrEmpty(f.GuardianMechanicName)), "All 4 Spire Blessings & 6 Guardian Mechanics defined");
        var summitDlg = CastleDialogueScripts.CirculatingPathsScript(6, 8, true, true, true, true, 1);
        Check(summitDlg.Speaker == "Rune of Circulating Paths" && summitDlg.Choices[0].ActionId == "sajah-cycle-yes", "Summit violet crystal offers Rune of Circulating Paths Cycle blessing");
        ledger.CirculatingCycleRank = 2; ledger.CirculatingClears = 2;
        Check(ledger.Clone().CirculatingCycleRank == 2 && ledger.Clone().CirculatingClears == 2, "Circulating Cycle Rank persists & clones cleanly");

        // 23. Stabilization Pass (Priorities 1-4): Persistence Retention/Recovery, Optional Lease Ownership, Turn-Scoped Charging
        // Priority 1a: Save-slot pinning prevents old saves from being evicted by 600+ saves in another slot
        var retentionIndex = new ArmyLedgerIndex();
        var oldSlotState = new ArmyLedgerState { Commendations = 77, TotalDrillsWon = 9 };
        ArmyProgressionRules.BindSnapshot(retentionIndex, "OLD_SAVE_SLOT_01", oldSlotState, 100, "Data01");
        for (int i = 0; i < 600; i++)
            ArmyProgressionRules.BindSnapshot(retentionIndex, $"SLOT02_HIST_{i:D4}", new ArmyLedgerState { Commendations = i }, 200 + i, "Data02");
        ArmyProgressionRules.PruneExcessUnpinned(retentionIndex, maxEntries: 50);
        Check(ArmyProgressionRules.ResolveSnapshot(retentionIndex, "OLD_SAVE_SLOT_01").Commendations == 77, "Pinned older save slot survives 600+ saves & pruning in another slot");
        Check(ArmyProgressionRules.ResolveSnapshot(retentionIndex, "SLOT02_HIST_0599").Commendations == 599, "Latest snapshot of active slot is pinned");

        // Priority 1b: Disk backup recovery & fail-closed write blocking on corrupt ledger
        string tmpDir = Path.Combine(Path.GetTempPath(), "reforged-ledger-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            string ledgerFile = Path.Combine(tmpDir, "army-ledger.json");
            var idx1 = new ArmyLedgerIndex();
            ArmyProgressionRules.BindSnapshot(idx1, "HASH_A", new ArmyLedgerState { Commendations = 12 }, 10, "Data01");
            Check(ArmyProgressionRules.SaveIndexToDisk(ledgerFile, idx1, writeBlocked: false, out _), "Initial disk save succeeds");
            ArmyProgressionRules.BindSnapshot(idx1, "HASH_B", new ArmyLedgerState { Commendations = 24 }, 20, "Data01");
            Check(ArmyProgressionRules.SaveIndexToDisk(ledgerFile, idx1, writeBlocked: false, out _), "Second save creates .bak backup and updates primary");
            Check(File.Exists(ledgerFile + ".bak"), ".bak backup file created before atomic overwrite");

            // Corrupt primary only -> recovers from .bak
            File.WriteAllText(ledgerFile, "{ CORRUPT JSON !!!");
            var rec = ArmyProgressionRules.LoadIndexFromDisk(ledgerFile);
            Check(rec.RecoveredFromBackup && !rec.WriteBlocked && rec.Index.Snapshots.ContainsKey("HASH_A"), "Corrupt primary recovers cleanly from .bak backup");

            // Corrupt BOTH primary and .bak -> writeBlocked = true, refuses to overwrite
            File.WriteAllText(ledgerFile, "{ CORRUPT PRIMARY");
            File.WriteAllText(ledgerFile + ".bak", "{ CORRUPT BACKUP");
            var failed = ArmyProgressionRules.LoadIndexFromDisk(ledgerFile);
            Check(failed.WriteBlocked && !failed.RecoveredFromBackup, "Corrupt primary + backup blocks writes fail-closed");
            Check(!ArmyProgressionRules.SaveIndexToDisk(ledgerFile, new ArmyLedgerIndex(), failed.WriteBlocked, out _), "Write-blocked ledger refuses to overwrite on-disk file");
        }
        finally { try { if (Directory.Exists(tmpDir)) Directory.Delete(tmpDir, true); } catch { } }

        // Priority 2: OptionalEncounterLease explicit ownership & exact-once victory payout
        var lease = new OptionalEncounterLease(OptionalEncounterKind.TowerOfDunan, "tower-f1");
        Check(!lease.BattleActive && !lease.TryClaimVictory((IntPtr)0x1111), "Unaccepted lease cannot claim victory");
        Check(lease.MarkAccepted("rat") && lease.BindBattleWork((IntPtr)0x1111) && lease.BattleActive, "Accepted lease binds to exact BATTLE_WORK pointer");
        Check(!lease.TryClaimVictory((IntPtr)0x2222) && lease.BattleActive, "Unrelated BATTLE_WORK cannot complete or clear owned optional lease");
        Check(!lease.TryClaimNonVictory((IntPtr)0x2222) && lease.BattleActive, "Unrelated NotWinEnd cannot abort owned optional lease");
        Check(lease.TryClaimVictory((IntPtr)0x1111) && !lease.BattleActive, "Matching BATTLE_WORK claims victory and retires BattleActive");
        Check(!lease.TryClaimVictory((IntPtr)0x1111), "Duplicate victory callback cannot double-award");

        var abortedLease = new OptionalEncounterLease(OptionalEncounterKind.SecretSuperboss, "true-luca");
        abortedLease.MarkAccepted("superboss-true-luca");
        Check(abortedLease.CancelOrTeardown() && !abortedLease.BindBattleWork((IntPtr)0x3333), "Cancelled/aborted lease cannot later bind or award");

        // Priority 3: Turn-scoped EnemyChargeTracker (AoE never charges on target 1 and unleashes on target 2; Defend sees unleash across all targets)
        var ct = new EnemyChargeTracker();
        double t2Hit1 = ct.CommitDamageMultiplier(2, isBoss: true, isElite: false, staggered: false, out bool tele1, out bool unl1);
        double t2Hit2 = ct.CommitDamageMultiplier(2, isBoss: true, isElite: false, staggered: false, out bool tele2, out bool unl2);
        Check(t2Hit1 == 1.0 && tele1 && !unl1 && t2Hit2 == 1.0 && !tele2 && !unl2, "Turn 2 AoE telegraphs once on target 1 and never unleashes on target 2");
        double t3Hit1 = ct.CommitDamageMultiplier(3, isBoss: true, isElite: false, staggered: false, out bool tele3, out bool unl3);
        bool defendSeesHit1 = ct.IsUnleashing(3);
        double t3Hit2 = ct.CommitDamageMultiplier(3, isBoss: true, isElite: false, staggered: false, out bool tele4, out bool unl4);
        bool defendSeesHit2 = ct.IsUnleashing(3);
        Check(t3Hit1 == NightmareReworkRules.ChargedAttackMultiplier && unl3 && t3Hit2 == NightmareReworkRules.ChargedAttackMultiplier && !unl4 && defendSeesHit1 && defendSeesHit2, "Turn 3 AoE unleashes uniformly across all targets and Defend sees charged state on every target");
        double t4Hit = ct.CommitDamageMultiplier(4, isBoss: true, isElite: false, staggered: false, out _, out _);
        Check(t4Hit == 1.0 && !ct.IsUnleashing(4), "Charge retires cleanly on Turn 4");
        ct.CommitDamageMultiplier(5, isBoss: true, isElite: false, staggered: false, out bool tele5, out _);
        ct.Interrupt();
        double t6AfterInterrupt = ct.CommitDamageMultiplier(6, isBoss: true, isElite: false, staggered: false, out _, out bool unl6);
        Check(tele5 && t6AfterInterrupt == 1.0 && !unl6, "Stagger interrupt cancels armed charge before next turn");

        // A forecast may visit future turns; it must not arm, consume or cancel a charge.
        var forecastCharge = new EnemyChargeTracker();
        Check(forecastCharge.PreviewDamageMultiplier(2,true,false,false)==1.0 && forecastCharge.ChargedOnTurn==-1,
            "HOMECOMING: damage forecast must not arm a boss charge");
        forecastCharge.CommitDamageMultiplier(2,true,false,false,out _,out _);
        Check(forecastCharge.PreviewDamageMultiplier(3,true,false,false)==NightmareReworkRules.ChargedAttackMultiplier &&
            forecastCharge.ChargedOnTurn==2 && forecastCharge.UnleashingOnTurn==-1,
            "Forecast must not consume the pending charge before a native hit commits");
        forecastCharge.PreviewDamageMultiplier(4,true,false,false);
        Check(forecastCharge.PreviewDamageMultiplier(3,true,false,false)==NightmareReworkRules.ChargedAttackMultiplier && forecastCharge.ChargedOnTurn==2,
            "Future forecast must preserve current-turn charge damage");
        Check(forecastCharge.IsUnleashing(3),"Defend sees a projected charged attack before the first reaction commit");
        forecastCharge.PreviewDamageMultiplier(3,true,false,true);
        Check(forecastCharge.ChargedOnTurn==2,"Stagger preview cannot cancel stored charge");
        forecastCharge.CommitDamageMultiplier(3,true,false,false,out _,out bool committedUnleash);
        Check(committedUnleash && forecastCharge.UnleashingOnTurn==3 && forecastCharge.PreviewDamageMultiplier(3,true,false,false)==NightmareReworkRules.ChargedAttackMultiplier,
            "Commit unleashes once and all AoE targets retain charged damage");

        // 24. Stabilization Pass 2: Pure Damage Calculation vs Native Hit Commit + Immutable PendingCampaignSave
        // Finding 1: Repeated calculations return identical damage without mutating shields; two legitimate same-turn attacks both commit
        var sr = new ShieldReactionState { MaxShields = 2, Shields = 2, IsBoss = true };
        sr.Charge.CommitDamageMultiplier(2, isBoss: true, isElite: false, staggered: false, out _, out _);
        int calc1 = sr.CalculatePlayerDamage(100, currentTurn: 2);
        int calc2 = sr.CalculatePlayerDamage(100, currentTurn: 2);
        int calc3 = sr.CalculatePlayerDamage(100, currentTurn: 2);
        Check(calc1 == 65 && calc2 == 65 && calc3 == 65 && sr.Shields == 2 && !sr.IsStaggered(2),
            "Repeated calculations of one hit return consistent shielded damage without mutating shields");
        // First legitimate hit on Turn 2 commits (e.g. normal hit 1)
        bool broke1 = sr.CommitPlayerHit(currentTurn: 2, hitWeak: false, comboProcced: false, hasDragonTrophy: false, out bool intr1);
        Check(!broke1 && !intr1 && sr.Shields == 1, "First legitimate hit consumes 1 shield");
        // Second legitimate hit on the SAME turn (e.g. multihit / Double-Beat / counter) calculates consistently and breaks final shield
        int secondCalcA = sr.CalculatePlayerDamage(100, currentTurn: 2);
        int secondCalcB = sr.CalculatePlayerDamage(100, currentTurn: 2);
        Check(secondCalcA == 65 && secondCalcB == 65 && sr.Shields == 1, "Second same-turn attack calculation is pure and consistent");
        bool broke2 = sr.CommitPlayerHit(currentTurn: 2, hitWeak: false, comboProcced: false, hasDragonTrophy: false, out bool intr2);
        Check(broke2 && intr2 && sr.Shields == 0 && sr.IsStaggered(2), "Second legitimate same-turn attack commits, staggers, and interrupts charge");
        Check(sr.CalculatePlayerDamage(100, currentTurn: 2) == 150 && sr.CalculatePlayerDamage(100, currentTurn: 2) == 150,
            "Post-stagger repeated calculations consistently return +50% damage");
        Check(sr.CalculatePlayerDamage(100, currentTurn: 4) == 65,
            "Expired stagger query projects the restored shields");
        Check(sr.Shields == 0 && sr.StaggeredUntilTurn == 3,
            "HOMECOMING: damage query must not refill shields or erase stagger state");
        Check(sr.CalculatePlayerDamage(100, currentTurn: 3) == 150,
            "Future-turn query must not corrupt current staggered damage");
        Check(!sr.CommitPlayerHit(4,false,false,false,out _) && sr.Shields==1 && sr.StaggeredUntilTurn==-1,
            "Committed next-turn hit restores shields once then consumes one");

        // Finding 2: Frozen PendingCampaignSave snapshot protects against live mutation, interleaved/failed saves, and stale owners
        var asyncIdx = new ArmyLedgerIndex();
        var liveState = new ArmyLedgerState { Commendations = 10, TotalDrillsWon = 1 };
        IntPtr boundOwner = (IntPtr)0xA001;
        var save1 = ArmyProgressionRules.CapturePendingSaveSnapshot("gsd2/Data01", "HASH_SAVE_1", (IntPtr)0xA001, liveState, 1000);
        // Live state mutates before Save 1 completes, and an interleaved Save 2 starts and fails
        liveState.Commendations = 99;
        liveState.TotalDrillsWon = 5;
        var save2 = ArmyProgressionRules.CapturePendingSaveSnapshot("gsd2/Data02", "HASH_SAVE_2", (IntPtr)0xA001, liveState, 2000);
        Check(!ArmyProgressionRules.TryCommitPendingSave(asyncIdx, save2, ref boundOwner, succeeded: false) && !asyncIdx.Snapshots.ContainsKey("HASH_SAVE_2"),
            "Failed async save never binds snapshot");
        Check(ArmyProgressionRules.TryCommitPendingSave(asyncIdx, save1, ref boundOwner, succeeded: true),
            "Confirmed async Save 1 commits cleanly");
        var resolved1 = ArmyProgressionRules.ResolveSnapshot(asyncIdx, "HASH_SAVE_1");
        Check(resolved1.Commendations == 10 && resolved1.TotalDrillsWon == 1,
            "Save 1 committed its frozen pre-mutation snapshot (10), not later mutated live Current (99)");
        // Campaign load switches owner to 0xB002; late stale-owner completion from 0xA001 must be rejected
        boundOwner = (IntPtr)0xB002;
        var staleSave = ArmyProgressionRules.CapturePendingSaveSnapshot("gsd2/Data03", "HASH_STALE", (IntPtr)0xA001, liveState, 3000);
        Check(!ArmyProgressionRules.TryCommitPendingSave(asyncIdx, staleSave, ref boundOwner, succeeded: true) && !asyncIdx.Snapshots.ContainsKey("HASH_STALE"),
            "Stale-owner async save completion is rejected after campaign switch");

        // 25. Native Integration & Polish Pass (9.0.0-polish.1): Stacked damage soft-cap & in-world Chronicler
        Check(Reforged2Rules.ApplyStackedPlayerDamageCap(100, 400, endgameOptional: false) == 225,
            "Campaign player damage soft-caps at 2.25x base damage");
        Check(Reforged2Rules.ApplyStackedPlayerDamageCap(100, 400, endgameOptional: true) == 275,
            "Endgame optional player damage soft-caps at 2.75x base damage");
        Check(Reforged2Rules.ApplyStackedPlayerDamageCap(100, 180, endgameOptional: false) == 180,
            "Moderate damage buffs below soft-cap pass through untouched");
        var orinPolish = CastleDialogueScripts.Build(CastleNpcRole.WarChronicler, ledger, false, 0);
        Check(orinPolish.Choices[0].ActionId == "toggle-chronicle-view",
            "War Chronicler Orin exposes in-world Bestiary/Honors/Dossier inspection");

        // 26. Project Phoenix Deep Stabilization (9.0.0-phoenix.1):
        // 26a. Persistence: Missing primary + valid .bak recovery, corrupt primary never clobbers .bak, unsupported schema, leftover .tmp, 14-slot retention
        string phoenixDir = Path.Combine(Path.GetTempPath(), "reforged-phoenix-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(phoenixDir);
            string ledgerFile = Path.Combine(phoenixDir, "army-ledger.json");
            string bakFile = ledgerFile + ".bak";
            string tmpFile = ledgerFile + ".tmp";

            // Seed valid primary + .bak
            var pIdx = new ArmyLedgerIndex();
            ArmyProgressionRules.BindSnapshot(pIdx, "H_SLOT1", new ArmyLedgerState { Commendations = 33 }, 100, "Data01");
            Check(ArmyProgressionRules.SaveIndexToDisk(ledgerFile, pIdx, false, out _), "Phoenix: initial save succeeds");
            ArmyProgressionRules.BindSnapshot(pIdx, "H_SLOT2", new ArmyLedgerState { Commendations = 66 }, 200, "Data02");
            Check(ArmyProgressionRules.SaveIndexToDisk(ledgerFile, pIdx, false, out _), "Phoenix: second save creates valid .bak");

            // Case 1: Missing primary, valid .bak -> recovers AND repairs primary
            File.Delete(ledgerFile);
            var missRec = ArmyProgressionRules.LoadIndexFromDisk(ledgerFile);
            Check(missRec.RecoveredFromBackup && !missRec.WriteBlocked && missRec.Index.Snapshots.ContainsKey("H_SLOT1") && File.Exists(ledgerFile),
                "Phoenix: missing primary recovers from valid .bak and repairs primary on disk");

            // Case 2: Corrupt primary + valid .bak -> recovers, repairs primary, and subsequent save preserves valid .bak (never copies corrupt bytes to .bak!)
            File.WriteAllText(ledgerFile, "{ CORRUPT_PRIMARY_BYTES");
            var corRec = ArmyProgressionRules.LoadIndexFromDisk(ledgerFile);
            Check(corRec.RecoveredFromBackup && !corRec.WriteBlocked, "Phoenix: corrupt primary recovers from valid .bak");
            ArmyProgressionRules.BindSnapshot(corRec.Index, "H_SLOT3", new ArmyLedgerState { Commendations = 99 }, 300, "Data03");
            Check(ArmyProgressionRules.SaveIndexToDisk(ledgerFile, corRec.Index, corRec.WriteBlocked, out _), "Phoenix: post-recovery save succeeds");
            string bakAfterSave = File.ReadAllText(bakFile);
            Check(ArmyProgressionRules.TryParseIndex(bakAfterSave, out _, out var bakAfterStatus) && bakAfterStatus == ArmyProgressionRules.LedgerParseStatus.Ok,
                "Phoenix: .bak remains valid JSON after post-recovery save (never clobbered by corrupt primary)");

            // Case 3: Even if primary is corrupted externally right before SaveIndexToDisk, SaveIndexToDisk refuses to copy corrupt primary onto .bak
            File.WriteAllText(ledgerFile, "{ CORRUPT_BEFORE_SAVE");
            Check(ArmyProgressionRules.SaveIndexToDisk(ledgerFile, corRec.Index, false, out _), "Phoenix: save overwrites externally corrupted primary atomically");
            string bakProtected = File.ReadAllText(bakFile);
            Check(ArmyProgressionRules.TryParseIndex(bakProtected, out _, out var bakProtStatus) && bakProtStatus == ArmyProgressionRules.LedgerParseStatus.Ok,
                "Phoenix: SaveIndexToDisk never copies corrupt primary over valid .bak");

            // Case 4: Missing primary + corrupt .bak -> fail-closed WriteBlocked
            File.Delete(ledgerFile);
            File.WriteAllText(bakFile, "{ CORRUPT_BAK");
            var missCor = ArmyProgressionRules.LoadIndexFromDisk(ledgerFile);
            Check(missCor.WriteBlocked && !missCor.RecoveredFromBackup, "Phoenix: missing primary + corrupt .bak fails closed");

            // Case 5: Unsupported future schema version -> fail-closed WriteBlocked
            File.Delete(bakFile);
            File.WriteAllText(ledgerFile, "{\"SchemaVersion\":99,\"Snapshots\":{}}");
            var futureVer = ArmyProgressionRules.LoadIndexFromDisk(ledgerFile);
            Check(futureVer.WriteBlocked && futureVer.Status == ArmyProgressionRules.LedgerParseStatus.Corrupt,
                "Phoenix: unsupported schema version blocks writes fail-closed");

            // Case 6: Leftover interrupted .tmp ignored when primary is valid
            Check(ArmyProgressionRules.SaveIndexToDisk(ledgerFile, pIdx, false, out _), "Phoenix: restore valid primary");
            File.WriteAllText(tmpFile, "{ PARTIAL_INTERRUPTED_TMP");
            var withTmp = ArmyProgressionRules.LoadIndexFromDisk(ledgerFile);
            Check(!withTmp.WriteBlocked && withTmp.Status == ArmyProgressionRules.LedgerParseStatus.Ok && withTmp.Index.Snapshots.ContainsKey("H_SLOT2"),
                "Phoenix: leftover interrupted .tmp file does not corrupt valid primary load");

            // Case 7: 14 distinct save slots all survive 600+ saves in Slot 1 + pruning
            var multiSlot = new ArmyLedgerIndex();
            for (int slot = 1; slot <= 14; slot++)
                ArmyProgressionRules.BindSnapshot(multiSlot, $"SLOT_{slot:D2}_INIT", new ArmyLedgerState { Commendations = slot * 10 }, 10 + slot, $"Data{slot:D2}");
            for (int i = 0; i < 600; i++)
                ArmyProgressionRules.BindSnapshot(multiSlot, $"SLOT_01_SAVE_{i:D4}", new ArmyLedgerState { Commendations = 1000 + i }, 100 + i, "Data01");
            ArmyProgressionRules.PruneExcessUnpinned(multiSlot, maxEntries: 64);
            bool all14Survived = true;
            for (int slot = 2; slot <= 14; slot++)
                if (ArmyProgressionRules.ResolveSnapshot(multiSlot, $"SLOT_{slot:D2}_INIT").Commendations != slot * 10)
                    all14Survived = false;
            Check(all14Survived && ArmyProgressionRules.ResolveSnapshot(multiSlot, "SLOT_01_SAVE_0599").Commendations == 1599,
                "Phoenix: all 14 distinct save slots survive 600+ saves & pruning in Slot 1");
        }
        finally { try { if (Directory.Exists(phoenixDir)) Directory.Delete(phoenixDir, true); } catch { } }

        // 26b. Experimental WarpTransitionGuard: rollback on exception, re-entry guard & save fencing
        var warpGuard = new WarpTransitionGuard();
        int gArea = 10, gTown = 6, gMap = 3, mArea = 10, mTown = 6, mMap = 3;
        int mCtyp = 2;
        bool dMode = false;
        int retA = 10, retV = 6, retM = 3;
        var snapBefore = new WarpCoordinateSnapshot(gArea, gTown, gMap, mArea, mTown, mMap, mCtyp, dMode, retA, retV, retM);
        bool warpFailed = warpGuard.TryExecute(
            snapBefore,
            () => { gArea = 4; gTown = 12; gMap = 0; mArea = 4; mTown = 12; mMap = 0; mCtyp = 0; dMode = true; retA = 10; retV = 6; retM = 3; },
            () => throw new InvalidOperationException("Simulated native MachiOutCom failure"),
            s => { gArea = s.GameArea; gTown = s.GameTown; gMap = s.GameMap; mArea = s.MachiArea; mTown = s.MachiTown; mMap = s.MachiMap; mCtyp = s.MachiCtyp; dMode = s.DungeonModeActive; retA = s.ReturnAno; retV = s.ReturnVno; retM = s.ReturnMno; },
            out var warpEx);
        Check(!warpFailed && warpEx != null && warpGuard.TransitionPending && warpGuard.Faulted && gArea == 10 && gTown == 6 && gMap == 3 && mArea == 10 && mTown == 6 && mMap == 3 && mCtyp == 2 && !dMode,
            "Native exception restores coordinates but retains fence for unknown teardown");

        warpGuard.ResetAfterCampaignLoad();
        bool warpOk = warpGuard.TryExecute(
            snapBefore,
            () => { gArea = 4; gTown = 12; gMap = 0; mArea = 4; mTown = 12; mMap = 0; mCtyp = 0; dMode = true; },
            () => { },
            _ => { },
            out _);
        Check(warpOk && warpGuard.TransitionPending, "Phoenix: active warp sets TransitionPending save-fence until map init settles");
        bool reentrant = warpGuard.TryExecute(snapBefore, () => { }, () => { }, _ => { }, out _);
        Check(!reentrant, "Phoenix: re-entrant warp rejected while transition is pending");
        warpGuard.TrySettle(true,true,true);
        Check(!warpGuard.TransitionPending, "Phoenix: MarkTransitionSettled clears save-fence");

        // 26c. Balance cap + Shield/Stagger composition & Superboss/Skirmish coverage sanity
        int cappedEndgame = Reforged2Rules.ApplyStackedPlayerDamageCap(200, 900, endgameOptional: true);
        int shieldedAfterCap = NightmareReworkRules.ApplyShieldAndStaggerDamage(cappedEndgame, shields: 4, staggered: false);
        int staggeredAfterCap = NightmareReworkRules.ApplyShieldAndStaggerDamage(cappedEndgame, shields: 0, staggered: true);
        Check(cappedEndgame == 550 && shieldedAfterCap == 358 && staggeredAfterCap == 825,
            "Phoenix: 2.75x endgame player damage cap composes cleanly with Shield (-35%) and Stagger (+50%)");
        Check(Reforged2Rules.Skirmishes.Length == 10 && Reforged2Rules.Skirmishes.All(s => !string.IsNullOrWhiteSpace(s.Name) && !string.IsNullOrWhiteSpace(s.Id)),
            "Phoenix: all 10 custom war skirmishes are well-formed");

        Console.WriteLine($"PASS: Reforged 9.0.0-phoenix.1 suite {checks} checks.");
    }
}
