using BepInEx;

namespace NightmareRebalance;

// Content-addressed save-bound army progression ledger.
// Native gsd2/DataXX save files are never modified; snapshots are keyed by the
// SHA256 fingerprint of the exact native campaign records at save/load time.
internal static class ArmyProgressionRuntime
{
    static readonly object Sync = new();
    static ArmyLedgerIndex index = new();
    static IntPtr boundCampaignOwner = IntPtr.Zero;
    static bool ledgerWriteBlocked;
    static long campaignEpoch, lastSaveTicks;
    static bool purchaseInProgress;
    internal static ArmyLedgerState Current { get; private set; } = new();
    internal static DrillDirective ActiveDirective { get; set; } = DrillDirective.None;
    internal static HuntRiskModifier ActiveHuntModifier { get; set; } = HuntRiskModifier.None;
    internal static ArmyStance ActiveStance { get; set; } = ArmyStance.Balanced;
    internal static WarMutator ActiveMutator { get; set; } = WarMutator.Standard;
    internal static string LastAwardNotice { get; private set; } = "";
    internal static string PersistenceNotice { get; private set; } = "";
    static string LedgerPath => Path.Combine(Paths.BepInExRootPath, "NightmareRebalance", "army-ledger.json");

    internal static bool Enabled => Plugin.Options?.EnableArmyProgression.Value == true;
    internal static bool DirectivesEnabled => Plugin.Options?.EnableDrillDirectives.Value == true;
    internal static bool SynergyEnabled => Plugin.Options?.EnableCrossTheaterSynergy.Value == true;
    internal static bool HuntModifiersEnabled => Plugin.Options?.EnableHuntModifiers.Value == true;

    internal static bool TryPurchaseItem(int cost,Func<bool> nativeDelivery,out string feedback)
    {
        lock(Sync)
        {
            feedback="That transaction is not available.";
            if(purchaseInProgress||cost<=0)return false;
            if(Current.Commendations<cost){feedback=$"Need {cost} Commendations; available {Current.Commendations}.";return false;}
            purchaseInProgress=true;
            try
            {
                if(!GuildPurchaseRules.Complete(Current,cost,nativeDelivery)){feedback="No item received. Check bag space and item availability; no Commendations spent.";return false;}
                feedback="Item received.";return true;
            }
            catch(Exception e){Plugin.Logger.LogWarning("Quartermaster native transaction could not be confirmed: "+e.GetType().Name);feedback="The native transaction could not be confirmed. Stop shopping and reload your last save.";return false;}
            finally{purchaseInProgress=false;}
        }
    }

    internal static ExpeditionCampaign ExpeditionSnapshot(){lock(Sync)return Current.Expeditions?.Clone()??new();}
    internal static bool BeginExpedition(ExpeditionOrder order)
    {lock(Sync){Current.Expeditions??=new();if(Current.Expeditions.Active!=null)return false;Current.Expeditions.Active=order.Clone();return true;}}
    internal static bool AdvanceExpedition(string order,string table,string receipt,IEnumerable<string> defeated)
    {lock(Sync){Current.Expeditions??=new();return ExpeditionRules.Victory(Current.Expeditions,order,table,receipt,defeated);}}
    internal static bool ExpeditionTreasure(string order,string table)
    {lock(Sync){Current.Expeditions??=new();return ExpeditionRules.Treasure(Current.Expeditions,order,table);}}
    internal static bool ReportExpedition(){lock(Sync)return ExpeditionRules.Report(Current);}
    internal static void WithdrawExpedition(){lock(Sync){Current.Expeditions??=new();Current.Expeditions.Active=null;}}

    internal static void Initialize()
    {
        lock (Sync)
        {
            Current = new ArmyLedgerState();
            campaignEpoch++;
            boundCampaignOwner = IntPtr.Zero;
            ActiveDirective = DrillDirective.None;
            ActiveHuntModifier = HuntRiskModifier.None;
            ActiveStance = ArmyStance.Balanced;
            ActiveMutator = WarMutator.Standard;
            LastAwardNotice = "";
            var load = ArmyProgressionRules.LoadIndexFromDisk(LedgerPath);
            index = load.Index;
            ledgerWriteBlocked = load.WriteBlocked;
            PersistenceNotice = load.WriteBlocked ? ArmyProgressionRules.SaveFailureNotice : "";
            if (load.WriteBlocked || load.RecoveredFromBackup)
                Plugin.Logger.LogWarning("Army progression ledger: " + load.Note);
        }
    }

    internal static void Clear()
    {
        TreasureRuntime.Clear();
        ExpeditionRuntime.ClearUi();
        lock (Sync)
        {
            Current = new ArmyLedgerState();
            campaignEpoch++;
            boundCampaignOwner = IntPtr.Zero;
            ActiveDirective = DrillDirective.None;
            ActiveHuntModifier = HuntRiskModifier.None;
            ActiveStance = ArmyStance.Balanced;
            ActiveMutator = WarMutator.Standard;
        }
    }

    static string? ComputeLiveFingerprint(GAME_WORK? game)
    {
        if (game?.game_data == null || game.war_data == null || game.chara_data == null || game.party_data == null)
            return null;
        string[] records =
        {
            LitJson.JsonMapper.ToJson(game.game_data),
            LitJson.JsonMapper.ToJson(game.war_data),
            LitJson.JsonMapper.ToJson(game.chara_data),
            LitJson.JsonMapper.ToJson(game.party_data)
        };
        byte[][] flags =
        {
            game.chara_flag?.ToArray() ?? Array.Empty<byte>(),
            game.town_flag?.ToArray() ?? Array.Empty<byte>(),
            game.event_flag?.ToArray() ?? Array.Empty<byte>(),
            game.scpoi_flag?.ToArray() ?? Array.Empty<byte>(),
            game.t_box_flag?.ToArray() ?? Array.Empty<byte>()
        };
        return ArmyProgressionRules.ComputeFingerprint(records, flags);
    }

    internal static ArmyProgressionRules.PendingCampaignSave? CapturePendingSave(string path, string? nativeJson = null)
    {
        if (!ProgressionSaveRules.IsEnabled(Enabled, SynergyEnabled, TreasureRuntime.DiscoveryEnabled)) return null;
        if (!TrainingPersistenceRules.IsCampaignPath(path)) return null;
        var game = Framework.Singleton<GAME_WORK>.instance;
        string? hash = nativeJson == null ? ComputeLiveFingerprint(game) : ArmyProgressionRules.NativeSaveFingerprint(nativeJson);
        if (hash == null || game?.game_data == null) return null;
        IntPtr owner = game.game_data.Pointer;
        lock (Sync)
        {
            if (boundCampaignOwner != IntPtr.Zero && owner != boundCampaignOwner)
                return null;
            lastSaveTicks = Math.Max(DateTime.UtcNow.Ticks, lastSaveTicks + 1);
            return ArmyProgressionRules.CapturePendingSaveSnapshot(path, hash, owner, Current, lastSaveTicks, campaignEpoch);
        }
    }

    internal static void CommitObservedCampaignSave(ArmyProgressionRules.PendingCampaignSave? pending, bool succeeded)
    {
        if (!succeeded || pending == null) return;
        if (!ProgressionSaveRules.IsEnabled(Enabled, SynergyEnabled, TreasureRuntime.DiscoveryEnabled)) return;
        if (!TrainingPersistenceRules.IsCampaignPath(pending.Path)) return;
        lock (Sync)
        {
            if (!ArmyProgressionRules.TryPersistPendingSave(LedgerPath, ref index, pending,
                ref boundCampaignOwner, succeeded, ledgerWriteBlocked, out string? error, campaignEpoch))
            {
                if (error != null)
                {
                    PersistenceNotice = ArmyProgressionRules.SaveFailureNotice;
                    Plugin.Logger.LogWarning("Army progression ledger write skipped/failed: " + error);
                }
                return;
            }
            PersistenceNotice = "";
            ExportChronicleLocked();
        }
        Plugin.Debug($"Army progression ledger bound frozen snapshot to save fingerprint {pending.SaveHash[..12]}... (slot={pending.SaveSlot})");
    }

    internal static void ObserveCampaignSave(string path)
    {
        var pending = CapturePendingSave(path);
        if (pending != null)
            CommitObservedCampaignSave(pending, succeeded: true);
    }

    internal static string ExportChronicle()
    {
        lock (Sync)
            return ExportChronicleLocked();
    }

    static string ExportChronicleLocked()
    {
        try
        {
            string dir = Path.GetDirectoryName(LedgerPath)!;
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "chronicle.md");
            File.WriteAllText(path, Reforged5Rules.BuildChronicleMarkdown(Current));
            return "Campaign Chronicle exported to BepInEx/NightmareRebalance/chronicle.md!";
        }
        catch (Exception ex)
        {
            return "Chronicle export failed: " + ex.Message;
        }
    }

    internal static void ObserveCampaignLoad(string? nativePayloadHash = null)
    {
        TreasureRuntime.Clear();
        ExpeditionRuntime.ClearUi();
        var game = Framework.Singleton<GAME_WORK>.instance;
        string? hash = nativePayloadHash;
        string? legacyHash = ComputeLiveFingerprint(game);
        bool nativeMatch;
        lock (Sync)
        {
            campaignEpoch++;
            nativeMatch = hash != null && index.Snapshots.ContainsKey(hash);
            if (!nativeMatch) hash = legacyHash; // Exact legacy match only; never slot/name fallback.
            boundCampaignOwner = game?.game_data?.Pointer ?? IntPtr.Zero;
            Current = ArmyProgressionRules.ResolveSnapshot(index, hash);
            LastAwardNotice = "";
        }
        TowerOfDunanRuntime.ResetRun();
        SuperbossRuntime.ClearBattle();
        CirculatingPathsRuntime.ResetRun();
        WalkableDungeonRuntime.ClearOnCampaignLoad();
        if (Enabled || SynergyEnabled)
            Plugin.Logger.LogInfo(nativeMatch ? "Army progression: native save payload snapshot restored." :
                "Army progression: no native-payload association; exact legacy lookup retained. No other slot imported.");
        if (hash != null && (Enabled || SynergyEnabled))
            Plugin.Debug($"Army progression loaded for {hash[..12]}...: {Current.Commanders.Count} commanders, {Current.TotalDrillsWon} drills won.");
    }

    internal static CommanderProfile BuildBaseProfile(WAR_CHARA_TYPE original)
    {
        var abilities = new List<string>(3);
        var uses = new List<byte>(3);
        if (original.nouryoku != null)
        {
            for (int i = 0; i < original.nouryoku.Length && i < 3; i++)
            {
                int id = (int)original.nouryoku[i];
                if (id <= 0 || id >= OverhaulRules.Abilities.Length) continue;
                abilities.Add(OverhaulRules.Abilities[id]);
                byte u = original.kaisu_max != null && i < original.kaisu_max.Length ? original.kaisu_max[i] : (byte)0;
                uses.Add(u);
            }
        }
        string branch = original.force_type == war_data_h.INFANTRY ? "Infantry"
            : original.force_type == war_data_h.ARCHER ? "Archer"
            : original.force_type == war_data_h.MAGICIANS ? "Magicians" : "Unknown";
        return new CommanderProfile
        {
            NameId = original.name,
            Name = OverhaulRuntime.Commanders.Profiles.FirstOrDefault(p => p.NameId == original.name)?.Name ?? ("Commander #" + original.name),
            Branch = branch,
            Attack = original.attack,
            Defense = original.defense,
            AssistAttack = original.assist_attack,
            AssistDefense = original.assist_defense,
            Abilities = abilities.ToArray(),
            Uses = uses.ToArray()
        };
    }

    static WarSynergyPair? ActiveUnitSynergy(int nameId)
    {
        var units = w_unit.unit;
        var chars = TotalWarRuntime.Characters(war_h.g_w_war_no);
        if (units is not { Length: 2 } || units[0] is not { Length: 15 } allies || chars == null) return null;
        for (int i = 0; i < allies.Length; i++)
        {
            var u = allies[i];
            if (u == null || u.flag != 1) continue;
            var members = new List<int>(3);
            for (int slot = 0; slot < 3; slot++)
            {
                int idx = w_unit.GetUnitChara(0, i, slot);
                if (idx < 0 || idx >= chars.Length) continue;
                var ch = chars[idx];
                if (ch != null && ch.name > 0) members.Add(ch.name);
            }
            if (members.Contains(nameId))
                return ArmyProgressionRules.FindWarSynergy(nameId, members);
        }
        return null;
    }

    internal static CommanderProfile? Enhance(WAR_CHARA_TYPE original, CommanderProfile? existingProfile, bool isEnemy)
    {
        bool training = TrainingWar.Active;
        var skirmish = TrainingWar.ActiveSkirmish;
        bool applySkirmish = training && isEnemy && skirmish != null;
        bool applyDirective = training && DirectivesEnabled && ActiveDirective != DrillDirective.None;
        bool applyStance = !isEnemy && ActiveStance != ArmyStance.Balanced;
        bool applyMutator = training && ActiveMutator != WarMutator.Standard;
        bool applyProg = Enabled && !isEnemy && Current.Commanders.TryGetValue(original.name, out var progress) && ArmyProgressionRules.RankForXp(progress.Xp) > ArmyRank.Recruit;
        var synergy = Enabled && !isEnemy ? ActiveUnitSynergy(original.name) : null;
        if (!applySkirmish && !applyDirective && !applyStance && !applyMutator && !applyProg && synergy == null) return existingProfile;

        var profile = existingProfile ?? BuildBaseProfile(original);
        if (applyProg && Current.Commanders.TryGetValue(original.name, out var prog))
        {
            profile = ArmyProgressionRules.ApplyProgression(profile, prog);
            if (training && prog.BranchOverride != WarBranchOverride.Default)
                profile = Reforged5Rules.ApplyBranchOverride(profile, prog.BranchOverride);
        }
        if (synergy != null)
            profile = ArmyProgressionRules.ApplyWarSynergy(profile, synergy);
        if (applyStance)
            profile = Reforged2Rules.ApplyStance(profile, ActiveStance);
        if (applySkirmish)
            profile = Reforged2Rules.ApplySkirmishEnemyBoost(profile, skirmish!);
        if (applyMutator)
            profile = Reforged2Rules.ApplyMutator(profile, ActiveMutator);
        if (applyDirective)
            profile = ArmyProgressionRules.ApplyDirective(profile, ActiveDirective, isEnemy);
        return profile;
    }

    internal static List<CommanderParticipation> CaptureAlliedParticipants()
    {
        var result = new List<CommanderParticipation>();
        var units = w_unit.unit;
        if (units is not { Length: 2 } || units[0] is not { Length: 15 } allies) return result;
        for (int i = 0; i < allies.Length; i++)
        {
            var u = allies[i];
            if (u == null || u.flag == 0) continue;
            bool survived = u.flag == 1;
            for (int slot = 0; slot < 3; slot++)
            {
                int charaIndex = w_unit.GetUnitChara(0, i, slot);
                if (charaIndex < 0) continue;
                var ch = w_chara.chara(charaIndex);
                if (ch == null || ch.name <= 0) continue;
                string name = OverhaulRuntime.Commanders.Profiles.FirstOrDefault(p => p.NameId == ch.name)?.Name ?? ("Commander #" + ch.name);
                result.Add(new CommanderParticipation(ch.name, name, slot == 0, survived));
            }
        }
        return result;
    }

    internal static XpAwardSummary RecordTrainingVictory(IReadOnlyList<CommanderParticipation> participants, bool veteran, DrillDirective directive, long turnCount)
    {
        if (!Enabled && !SynergyEnabled) return default;
        lock (Sync)
        {
            var game = Framework.Singleton<GAME_WORK>.instance;
            if (game?.game_data != null) boundCampaignOwner = game.game_data.Pointer;
            var summary = ArmyProgressionRules.AwardTrainingXp(Current, participants, veteran, directive, turnCount, SynergyEnabled);
            EvaluateHonorsLocked();
            LastAwardNotice = summary.CommandersUpdated > 0
                ? $"Commanders earned +{summary.LeaderXp} XP" + (summary.RanksGained > 0 ? $" ({summary.RanksGained} promoted!)" : "") + "."
                : "";
            Plugin.Logger.LogInfo($"Army Progression: training victory recorded; commanders={summary.CommandersUpdated}, leaderXp={summary.LeaderXp}, promotions={summary.RanksGained}, directive={directive}, fulfilled={summary.DirectiveFulfilled}, moraleCharges={Current.MoraleBonusCharges}.");
            return summary;
        }
    }

    internal static void RecordSkirmishVictory(string id,long turns,bool veteran)
    {
        if(!Enabled&&!SynergyEnabled)return;
        lock(Sync)SkirmishRules.RecordVictory(Current,id,turns,veteran);
    }

    internal static XpAwardSummary RecordStoryWarVictory()
    {
        if (!Enabled || TrainingWar.Active) return default;
        var participants = CaptureAlliedParticipants();
        if (participants.Count == 0) return default;
        lock (Sync)
        {
            var game = Framework.Singleton<GAME_WORK>.instance;
            if (game?.game_data != null) boundCampaignOwner = game.game_data.Pointer;
            var summary = ArmyProgressionRules.AwardStoryWarXp(Current, participants);
            Plugin.Logger.LogInfo($"Army Progression: story war victory recorded; commanders={summary.CommandersUpdated}, promotions={summary.RanksGained}.");
            return summary;
        }
    }

    internal static XpAwardSummary RecordHallNightmareVictory(BATTLE_WORK? work)
    {
        if (!SynergyEnabled || work?.pm_data == null) return default;
        var commanders = new List<(int NameId, string Name)>();
        foreach (var unit in work.pm_data)
        {
            if (unit == null || !unit.IsPlayer || unit.hp <= 0 || unit.IsDead || unit.chara_id <= 0) continue;
            // RPG chara_id and War commander NameId are separate namespaces: match by canonical name.
            string rpgName = G2_SYS.G2_name_get(unit.chara_id)?.Trim() ?? "";
            if (rpgName.Length == 0) continue;
            var profile = OverhaulRuntime.Commanders.Profiles.FirstOrDefault(p => string.Equals(p.Name, rpgName, StringComparison.OrdinalIgnoreCase));
            if (profile != null) commanders.Add((profile.NameId, profile.Name));
        }
        lock (Sync)
        {
            var summary = ArmyProgressionRules.AwardHallNightmareXp(Current, commanders);
            if (summary.CommandersUpdated > 0)
                Plugin.Logger.LogInfo($"Cross-Theater Synergy: Hall Nightmare clear granted +35 War XP to {summary.CommandersUpdated} party commander(s).");
            return summary;
        }
    }

    internal static bool ConsumeMoraleBonus()
    {
        if (!SynergyEnabled) return false;
        lock (Sync)
        {
            if (Current.MoraleBonusCharges <= 0) return false;
            Current.MoraleBonusCharges--;
            return true;
        }
    }

    internal static CommanderProgress[] RosterSnapshot()
    {
        lock (Sync)
        {
            return Current.Commanders.Values
                .OrderByDescending(c => c.Xp)
                .ThenBy(c => c.Name, StringComparer.Ordinal)
                .Select(c => c.Clone())
                .ToArray();
        }
    }

    internal static ArmyDoctrine CycleDoctrine(int nameId)
    {
        lock (Sync)
        {
            if (!Current.Commanders.TryGetValue(nameId, out var entry)) return ArmyDoctrine.None;
            entry.Doctrine = (ArmyDoctrine)(((int)entry.Doctrine + 1) % 4);
            return entry.Doctrine;
        }
    }

    internal static WarBranchOverride CycleBranchOverride(int nameId)
    {
        lock (Sync)
        {
            if (!Current.Commanders.TryGetValue(nameId, out var entry)) return WarBranchOverride.Default;
            entry.BranchOverride = (WarBranchOverride)(((int)entry.BranchOverride + 1) % 4);
            return entry.BranchOverride;
        }
    }

    internal static CharacterMastery[] PartyMasterySnapshot()
    {
        lock (Sync)
        {
            Current.PartyMastery ??= new Dictionary<int, CharacterMastery>();
            int[] party = StarBondRuntime.FieldParty();
            foreach (int id in party)
            {
                if (id <= 0 || Current.PartyMastery.ContainsKey(id)) continue;
                string name = G2_SYS.G2_name_get(id)?.Trim() ?? ("Hero #" + id);
                Current.PartyMastery[id] = new CharacterMastery { CharaId = id, Name = name };
            }
            return Current.PartyMastery.Values
                .OrderByDescending(m => party.Contains(m.CharaId) ? 1 : 0)
                .ThenByDescending(m => m.Xp)
                .ThenBy(m => m.Name, StringComparer.Ordinal)
                .Select(m => m.Clone())
                .ToArray();
        }
    }

    internal static (CharacterTalent Talent, int MasteryRank) GetCharacterTalent(int charaId)
    {
        if (charaId <= 0) return (CharacterTalent.None, 1);
        lock (Sync)
        {
            if (Current.PartyMastery != null && Current.PartyMastery.TryGetValue(charaId, out var m))
                return (m.Talent, Reforged5Rules.MasteryRankForXp(m.Xp));
            return (CharacterTalent.None, 1);
        }
    }

    internal static CharacterTalent CycleCharacterTalent(int charaId, string name)
    {
        lock (Sync)
        {
            Current.PartyMastery ??= new Dictionary<int, CharacterMastery>();
            if (!Current.PartyMastery.TryGetValue(charaId, out var m))
            {
                m = new CharacterMastery { CharaId = charaId, Name = name };
                Current.PartyMastery[charaId] = m;
            }
            m.Talent = (CharacterTalent)(((int)m.Talent + 1) % 5);
            return m.Talent;
        }
    }

    internal static void AwardPartyMastery(int charaId, string name, int xp)
    {
        if (charaId <= 0 || xp <= 0) return;
        lock (Sync)
        {
            Current.PartyMastery ??= new Dictionary<int, CharacterMastery>();
            if (!Current.PartyMastery.TryGetValue(charaId, out var m))
            {
                m = new CharacterMastery { CharaId = charaId, Name = name };
                Current.PartyMastery[charaId] = m;
            }
            if (!string.IsNullOrWhiteSpace(name)) m.Name = name;
            m.Xp = ProgressionSaveRules.AwardTotal(m.Xp, xp);
        }
    }

    internal static NemesisRecord PromoteNemesis(string speciesId, string name, int seed)
    {
        lock (Sync)
        {
            Current.ActiveNemesis = Reforged5Rules.PromoteNemesis(Current.ActiveNemesis, speciesId, name, seed);
            return Current.ActiveNemesis.Clone();
        }
    }

    internal static int ClearNemesis()
    {
        lock (Sync)
        {
            if (Current.ActiveNemesis == null) return 0;
            int comm = Reforged5Rules.NemesisCommendationReward(Current.ActiveNemesis.Tier);
            Current.ActiveNemesis = null;
            Current.NemesesSlain++;
            Current.Commendations = ProgressionSaveRules.AwardTotal(Current.Commendations, comm);
            return comm;
        }
    }

    internal static void RecordTowerFloor(int floorsCleared)
    {
        lock (Sync)
        {
            if (floorsCleared > Current.HighestTowerFloor)
                Current.HighestTowerFloor = floorsCleared;
        }
    }

    internal static bool RecordSuperbossVictory(string superbossId, out bool allFourCleared)
    {
        lock (Sync)
        {
            Current.DefeatedSuperbosses ??= new HashSet<string>(StringComparer.Ordinal);
            Current.UnlockedHonors ??= new HashSet<string>(StringComparer.Ordinal);
            bool firstClear = Current.DefeatedSuperbosses.Add(superbossId);
            Current.UnlockedHonors.Add("superboss-" + superbossId);
            allFourCleared = SuperbossRules.AllCleared(Current.DefeatedSuperbosses) &&
                             Current.UnlockedHonors.Add("superboss-all");
            return firstClear;
        }
    }

    internal static int RecordCirculatingPathsClear(bool newCycle)
    {
        lock (Sync)
        {
            Current.CirculatingClears++;
            if (newCycle && Current.CirculatingCycleRank < CirculatingPathsRules.MaxCycleRank)
                Current.CirculatingCycleRank++;
            Current.UnlockedHonors ??= new HashSet<string>(StringComparer.Ordinal);
            Current.UnlockedHonors.Add("circulating-paths");
            return Current.CirculatingCycleRank;
        }
    }

    internal static DrillDirective CycleDirective()
    {
        ActiveDirective = (DrillDirective)(((int)ActiveDirective + 1) % 4);
        return ActiveDirective;
    }

    internal static HuntRiskModifier CycleHuntModifier()
    {
        ActiveHuntModifier = (HuntRiskModifier)(((int)ActiveHuntModifier + 1) % 3);
        return ActiveHuntModifier;
    }

    internal static ArmyStance CycleStance()
    {
        ActiveStance = (ArmyStance)(((int)ActiveStance + 1) % 4);
        return ActiveStance;
    }

    internal static WarMutator CycleMutator()
    {
        ActiveMutator = (WarMutator)(((int)ActiveMutator + 1) % 3);
        return ActiveMutator;
    }

    internal static bool HasUpgrade(string upgradeId)
    {
        lock (Sync)
            return Current.CastleUpgrades != null && Current.CastleUpgrades.Contains(upgradeId);
    }

    internal static bool TryUnlockUpgrade(CastleUpgradeSpec spec, out string feedback)
    {
        lock (Sync)
        {
            Current.CastleUpgrades ??= new HashSet<string>(StringComparer.Ordinal);
            if (Current.CastleUpgrades.Contains(spec.Id))
            {
                feedback = $"{spec.Name} is already unlocked.";
                return false;
            }
            if (Current.Commendations < spec.CostCommendations)
            {
                feedback = $"Need {spec.CostCommendations} Commendation(s) (you have {Current.Commendations}).";
                return false;
            }
            Current.Commendations -= spec.CostCommendations;
            Current.CastleUpgrades.Add(spec.Id);
            var honors = EvaluateHonorsLocked();
            var game = Framework.Singleton<GAME_WORK>.instance;
            if (game?.game_data != null) boundCampaignOwner = game.game_data.Pointer;
            feedback = $"Unlocked {spec.Name}!" + (honors.Count > 0 ? $" Honor: {honors[0].Title} (+2 Comm)!" : " Save at an inn or orb to bind.");
            return true;
        }
    }

    internal static (bool IsNewSpecies, int MilestoneCommendations) RecordBestiaryKill(string speciesKey, string displayName, int level, string weaknessHint, bool apex)
    {
        if (string.IsNullOrWhiteSpace(speciesKey)) return (false, 0);
        lock (Sync)
        {
            Current.Bestiary ??= new Dictionary<string, BestiaryEntry>(StringComparer.Ordinal);
            bool isNew = false;
            if (!Current.Bestiary.TryGetValue(speciesKey, out var entry))
            {
                entry = new BestiaryEntry { Name = displayName, WeaknessHint = weaknessHint };
                Current.Bestiary[speciesKey] = entry;
                isNew = true;
            }
            entry.Kills++;
            if (apex) entry.ApexKills++;
            if (level > entry.HighestLevel) entry.HighestLevel = level;
            if (!string.IsNullOrWhiteSpace(weaknessHint)) entry.WeaknessHint = weaknessHint;

            int milestones = Reforged2Rules.BestiaryMilestonesFor(Current.Bestiary.Count);
            int delta = Math.Max(0, milestones - Current.BestiaryMilestonesClaimed);
            if (delta > 0)
            {
                Current.BestiaryMilestonesClaimed = milestones;
                Current.Commendations = ProgressionSaveRules.AwardTotal(Current.Commendations, delta);
            }
            return (isNew, delta);
        }
    }

    internal static BestiaryEntry[] BestiarySnapshot()
    {
        lock (Sync)
        {
            if (Current.Bestiary == null || Current.Bestiary.Count == 0) return Array.Empty<BestiaryEntry>();
            return Current.Bestiary.Values
                .OrderByDescending(e => e.Kills)
                .ThenBy(e => e.Name, StringComparer.Ordinal)
                .Select(e => e.Clone())
                .ToArray();
        }
    }

    internal static void RecordTreasureDefeat(string key)
    {
        lock(Sync){Current.TreasureJournal??=new(StringComparer.Ordinal);if(!Current.TreasureJournal.TryGetValue(key,out var entry)||entry==null)Current.TreasureJournal[key]=entry=new();entry.Defeated=Math.Min(int.MaxValue-1,entry.Defeated)+1;}
    }
    internal static void RecordTreasureDiscovery(string key,string item)
    {
        lock(Sync){Current.TreasureJournal??=new(StringComparer.Ordinal);if(!Current.TreasureJournal.TryGetValue(key,out var entry)||entry==null)Current.TreasureJournal[key]=entry=new();entry.Obtained??=new(StringComparer.Ordinal);entry.Obtained.Add(item);}
    }
    internal static TreasureJournalEntry TreasureSnapshot(string key)
    {lock(Sync)return Current.TreasureJournal?.TryGetValue(key,out var entry)==true&&entry!=null?entry.Clone():new();}

    internal static string? AdvanceBounty(FieldBountyKind kind, int amount = 1)
    {
        if (amount <= 0 || Plugin.Options?.EnableFieldBounties.Value != true) return null;
        lock (Sync)
        {
            var spec = Reforged2Rules.ActiveBounty(Current.ActiveBountyIndex);
            if (spec.Kind != kind) return null;
            Current.ActiveBountyProgress += amount;
            if (Current.ActiveBountyProgress < spec.Target) return null;
            Current.BountiesCompleted++;
            Current.Commendations = ProgressionSaveRules.AwardTotal(Current.Commendations, 1);
            Current.ActiveBountyIndex = (Current.ActiveBountyIndex + 1) % Reforged2Rules.FieldBounties.Length;
            Current.ActiveBountyProgress = 0;
            EvaluateHonorsLocked();
            return $"Bounty Complete: {spec.Title}! (+1 Commendation)";
        }
    }

    internal static void RecordApexClear()
    {
        lock (Sync)
            Current.ApexPacksCleared++;
    }

    internal static void RecordBattleStats(int combos, int overdrives, bool sRank)
    {
        lock (Sync)
        {
            if (combos > 0) Current.TotalCombosLanded += combos;
            if (overdrives > 0) Current.TotalOverdrivesTriggered += overdrives;
            if (sRank) Current.TotalSRanks++;
        }
    }

    internal static List<Reforged2Rules.HonorSpec> CheckHonors(int winStreak)
    {
        lock (Sync)
            return EvaluateHonorsLocked(winStreak);
    }

    static List<Reforged2Rules.HonorSpec> EvaluateHonorsLocked(int winStreak = 0) =>
        Reforged2Rules.EvaluateNewHonors(Current, Math.Max(winStreak, Reforged2Runtime.WinStreak));

    internal static void RecordHallClear(string bossId, bool nightmare, int turns, bool noKo)
    {
        if (!Enabled && !SynergyEnabled) return;
        lock (Sync)
        {
            var game = Framework.Singleton<GAME_WORK>.instance;
            if (game?.game_data != null) boundCampaignOwner = game.game_data.Pointer;
            ArmyProgressionRules.RecordHallClear(Current, bossId, nightmare, turns, noKo);
            Current.Commendations = ProgressionSaveRules.AwardTotal(Current.Commendations, (nightmare ? 2 : 1));
        }
    }

    internal static void AwardCommendations(int count)
    {
        if (count <= 0) return;
        lock (Sync)
        {
            var game = Framework.Singleton<GAME_WORK>.instance;
            if (game?.game_data != null) boundCampaignOwner = game.game_data.Pointer;
            Current.Commendations = ProgressionSaveRules.AwardTotal(Current.Commendations, count);
        }
    }

    internal static void SpendCommendations(int count)
    {
        if (count <= 0) return;
        lock (Sync)
        {
            Current.Commendations = Math.Max(0, Current.Commendations - count);
        }
    }

    internal static void RecordHuntCompletion()
    {
        lock (Sync)
        {
            var game = Framework.Singleton<GAME_WORK>.instance;
            if (game?.game_data != null) boundCampaignOwner = game.game_data.Pointer;
            Current.HuntsCompleted++;
            Current.Commendations = ProgressionSaveRules.AwardTotal(Current.Commendations, 1);
        }
    }

    internal static string HallMedalFor(string bossId)
    {
        lock (Sync)
        {
            if (Current.HallRecords == null || !Current.HallRecords.TryGetValue(bossId, out var rec)) return "";
            return ArmyProgressionRules.HallMedalTag(rec);
        }
    }
}
