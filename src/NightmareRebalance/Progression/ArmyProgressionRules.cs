using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace NightmareRebalance;

internal enum ArmyRank { Recruit = 0, Lieutenant = 1, Captain = 2, General = 3, Marshal = 4 }

internal enum ArmyDoctrine { None = 0, Vanguard = 1, Bulwark = 2, Tactician = 3 }

internal enum DrillDirective { None = 0, IronWall = 1, NoMedicine = 2, ForcedMarch = 3 }

internal enum HuntRiskModifier { None = 0, FrenziedQuarry = 1, IroncladQuarry = 2 }

internal sealed class HallBossRecord
{
    public bool OriginalCleared { get; set; }
    public bool NightmareCleared { get; set; }
    public int BestOriginalTurns { get; set; }
    public int BestNightmareTurns { get; set; }
    public bool NoKoOriginal { get; set; }
    public bool NoKoNightmare { get; set; }

    internal HallBossRecord Clone() => new()
    {
        OriginalCleared = OriginalCleared,
        NightmareCleared = NightmareCleared,
        BestOriginalTurns = BestOriginalTurns,
        BestNightmareTurns = BestNightmareTurns,
        NoKoOriginal = NoKoOriginal,
        NoKoNightmare = NoKoNightmare
    };
}

internal sealed record WarSynergyPair(int FirstNameId, int SecondNameId, string Title, int AtkBonus, int DefBonus, int AssistAtkBonus, int AssistDefBonus, bool BoostActiveUse);

internal sealed class CommanderProgress
{
    public int NameId { get; set; }
    public string Name { get; set; } = "";
    public int Xp { get; set; }
    public ArmyDoctrine Doctrine { get; set; } = ArmyDoctrine.None;
    public WarBranchOverride BranchOverride { get; set; } = WarBranchOverride.Default;
    public int DrillsWon { get; set; }
    public int StoryWarsWon { get; set; }
    public int NightmareClears { get; set; }

    internal CommanderProgress Clone() => new()
    {
        NameId = NameId,
        Name = Name,
        Xp = Xp,
        Doctrine = Doctrine,
        BranchOverride = BranchOverride,
        DrillsWon = DrillsWon,
        StoryWarsWon = StoryWarsWon,
        NightmareClears = NightmareClears
    };
}

internal sealed class BestiaryEntry
{
    public string Name { get; set; } = "";
    public int Kills { get; set; }
    public int ApexKills { get; set; }
    public int HighestLevel { get; set; }
    public string WeaknessHint { get; set; } = "Balanced";

    internal BestiaryEntry Clone() => new()
    {
        Name = Name,
        Kills = Kills,
        ApexKills = ApexKills,
        HighestLevel = HighestLevel,
        WeaknessHint = WeaknessHint
    };
}

internal sealed class ArmyLedgerState
{
    public int SchemaVersion { get; set; } = 1;
    public Dictionary<int, CommanderProgress> Commanders { get; set; } = new();
    public Dictionary<string, SkirmishRecord> TrainingRecords { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<int, CharacterMastery> PartyMastery { get; set; } = new();
    public Dictionary<string, HallBossRecord> HallRecords { get; set; } = new(StringComparer.Ordinal);
    public HashSet<string> CastleUpgrades { get; set; } = new(StringComparer.Ordinal);
    public HashSet<string> UnlockedHonors { get; set; } = new(StringComparer.Ordinal);
    public HashSet<string> DefeatedSuperbosses { get; set; } = new(StringComparer.Ordinal);
    public int CirculatingCycleRank { get; set; }
    public int CirculatingClears { get; set; }
    public Dictionary<string, BestiaryEntry> Bestiary { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, TreasureJournalEntry> TreasureJournal { get; set; } = new(StringComparer.Ordinal);
    public ExpeditionCampaign Expeditions { get; set; } = new();
    public NemesisRecord? ActiveNemesis { get; set; }
    public int NemesesSlain { get; set; }
    public int HighestTowerFloor { get; set; }
    public int BestiaryMilestonesClaimed { get; set; }
    public int ApexPacksCleared { get; set; }
    public int TotalCombosLanded { get; set; }
    public int TotalOverdrivesTriggered { get; set; }
    public int TotalSRanks { get; set; }
    public int ActiveBountyIndex { get; set; }
    public int ActiveBountyProgress { get; set; }
    public int BountiesCompleted { get; set; }
    public int TotalDrillsWon { get; set; }
    public int TotalVeteranDrillsWon { get; set; }
    public int TotalStoryWarsWon { get; set; }
    public int HallNightmareClears { get; set; }
    public int MoraleBonusCharges { get; set; }
    public int Commendations { get; set; }
    public int HuntsCompleted { get; set; }
    public string LastSaveSlot { get; set; } = "";
    public long UpdatedUtcTicks { get; set; }

    internal ArmyLedgerState Clone()
    {
        var copy = new ArmyLedgerState
        {
            SchemaVersion = SchemaVersion,
            Expeditions = Expeditions?.Clone() ?? new(),
            ActiveNemesis = ActiveNemesis?.Clone(),
            NemesesSlain = NemesesSlain,
            HighestTowerFloor = HighestTowerFloor,
            CirculatingCycleRank = CirculatingCycleRank,
            CirculatingClears = CirculatingClears,
            BestiaryMilestonesClaimed = BestiaryMilestonesClaimed,
            ApexPacksCleared = ApexPacksCleared,
            TotalCombosLanded = TotalCombosLanded,
            TotalOverdrivesTriggered = TotalOverdrivesTriggered,
            TotalSRanks = TotalSRanks,
            ActiveBountyIndex = ActiveBountyIndex,
            ActiveBountyProgress = ActiveBountyProgress,
            BountiesCompleted = BountiesCompleted,
            TotalDrillsWon = TotalDrillsWon,
            TotalVeteranDrillsWon = TotalVeteranDrillsWon,
            TotalStoryWarsWon = TotalStoryWarsWon,
            HallNightmareClears = HallNightmareClears,
            MoraleBonusCharges = MoraleBonusCharges,
            Commendations = Commendations,
            HuntsCompleted = HuntsCompleted,
            LastSaveSlot = LastSaveSlot,
            UpdatedUtcTicks = UpdatedUtcTicks
        };
        foreach (var kv in Commanders)
            copy.Commanders[kv.Key] = kv.Value.Clone();
        if(TrainingRecords!=null)
            foreach(var kv in TrainingRecords)
                if(kv.Value!=null)copy.TrainingRecords[kv.Key]=kv.Value.Clone();
        if (PartyMastery != null)
            foreach (var kv in PartyMastery)
                copy.PartyMastery[kv.Key] = kv.Value.Clone();
        if (HallRecords != null)
            foreach (var kv in HallRecords)
                copy.HallRecords[kv.Key] = kv.Value.Clone();
        if (CastleUpgrades != null)
            foreach (var id in CastleUpgrades)
                copy.CastleUpgrades.Add(id);
        if (UnlockedHonors != null)
            foreach (var id in UnlockedHonors)
                copy.UnlockedHonors.Add(id);
        if (DefeatedSuperbosses != null)
            foreach (var id in DefeatedSuperbosses)
                copy.DefeatedSuperbosses.Add(id);
        if (Bestiary != null)
            foreach (var kv in Bestiary)
                copy.Bestiary[kv.Key] = kv.Value.Clone();
        if (TreasureJournal != null)
            foreach (var kv in TreasureJournal)
                if(kv.Value!=null)copy.TreasureJournal[kv.Key]=kv.Value.Clone();
        return copy;
    }
}

internal sealed class ArmyLedgerIndex
{
    public int SchemaVersion { get; set; } = 1;
    public Dictionary<string, ArmyLedgerState> Snapshots { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

internal readonly record struct CommanderParticipation(int NameId, string Name, bool Leader, bool Survived);

internal readonly record struct XpAwardSummary(int CommandersUpdated, int RanksGained, int LeaderXp, bool DirectiveFulfilled);

internal static class ArmyProgressionRules
{
    internal const int MaxLedgerEntries = 4096;
    internal const int MaxLedgerJsonBytes = 32 * 1024 * 1024;
    internal const int ForcedMarchMaxTurns = 6;
    internal static readonly int[] RankThresholds = { 0, 100, 250, 500, 900 };

    internal static ArmyRank RankForXp(int xp)
    {
        if (xp >= RankThresholds[4]) return ArmyRank.Marshal;
        if (xp >= RankThresholds[3]) return ArmyRank.General;
        if (xp >= RankThresholds[2]) return ArmyRank.Captain;
        if (xp >= RankThresholds[1]) return ArmyRank.Lieutenant;
        return ArmyRank.Recruit;
    }

    internal static int NextRankXp(ArmyRank rank) => rank switch
    {
        ArmyRank.Recruit => RankThresholds[1],
        ArmyRank.Lieutenant => RankThresholds[2],
        ArmyRank.Captain => RankThresholds[3],
        ArmyRank.General => RankThresholds[4],
        _ => RankThresholds[4]
    };

    internal static string RankTitle(ArmyRank rank) => rank switch
    {
        ArmyRank.Lieutenant => "Lieutenant",
        ArmyRank.Captain => "Captain",
        ArmyRank.General => "General",
        ArmyRank.Marshal => "Marshal",
        _ => "Recruit"
    };

    internal static string RankBenefits(ArmyRank rank) => rank switch
    {
        ArmyRank.Lieutenant => "+1 ATK",
        ArmyRank.Captain => "+1 ATK / +1 DEF; doctrine specialization",
        ArmyRank.General => "+2 ATK / +1 DEF; doctrine support bonus",
        ArmyRank.Marshal => "+3 ATK / +2 DEF; full doctrine benefits",
        _ => "Native base stats; promotion starts at 100 XP"
    };
    internal static string PromotionSummary(CommanderProgress p)
    {
        var rank=RankForXp(p.Xp);
        return rank==ArmyRank.Marshal?$"Marshal · {p.Xp:N0} XP · {RankBenefits(rank)}":
            $"{RankTitle(rank)} · {p.Xp}/{NextRankXp(rank)} XP · Next: {RankBenefits(rank+1)}";
    }

    internal static string DoctrineTitle(ArmyDoctrine doctrine) => doctrine switch
    {
        ArmyDoctrine.Vanguard => "Vanguard",
        ArmyDoctrine.Bulwark => "Bulwark",
        ArmyDoctrine.Tactician => "Tactician",
        _ => "Unassigned"
    };

    internal static string DoctrineDescription(ArmyDoctrine doctrine) => doctrine switch
    {
        ArmyDoctrine.Vanguard => "Captain: Mounted ability (or Critical if already present). General: +1 support ATK and Critical, or +1 ATK if unavailable.",
        ArmyDoctrine.Bulwark => "Captain: extra durability (or +1 DEF if already present). General: +1 support DEF and Bodyguard, or +1 DEF if unavailable.",
        ArmyDoctrine.Tactician => "Captain: +1 use of a native active ability, or Scout if none. General: +1 support DEF and See Through, or another available active use.",
        _ => "Balanced rank stats only. Choose a Doctrine at Captain or higher."
    };

    internal static string DirectiveTitle(DrillDirective directive) => directive switch
    {
        DrillDirective.IronWall => "Iron Wall",
        DrillDirective.NoMedicine => "No Field Medicine",
        DrillDirective.ForcedMarch => "Forced March",
        _ => "Standard Rules"
    };

    internal static string DirectiveDescription(DrillDirective directive) => directive switch
    {
        DrillDirective.IronWall => "Enemy war units gain +2 DEF. Awards 1.35x Commander XP and 1.25x Potch.",
        DrillDirective.NoMedicine => "Allied SP_MEDICAL abilities disabled. Awards 1.40x Commander XP and 1.25x Potch.",
        DrillDirective.ForcedMarch => $"Rout the enemy commander within {ForcedMarchMaxTurns} turns. Awards 1.50x XP and 1.35x Potch.",
        _ => "No extra tactical restriction. Standard Commander XP and Potch."
    };

    internal static double DirectiveXpMultiplier(DrillDirective directive) => directive switch
    {
        DrillDirective.IronWall => 1.35,
        DrillDirective.NoMedicine => 1.40,
        DrillDirective.ForcedMarch => 1.50,
        _ => 1.0
    };

    internal static double DirectivePotchMultiplier(DrillDirective directive) => directive switch
    {
        DrillDirective.IronWall => 1.25,
        DrillDirective.NoMedicine => 1.25,
        DrillDirective.ForcedMarch => 1.35,
        _ => 1.0
    };

    internal static bool IsDirectiveFulfilled(DrillDirective directive, long turnCount) => directive switch
    {
        DrillDirective.ForcedMarch => turnCount > 0 && turnCount <= ForcedMarchMaxTurns,
        _ => true
    };

    internal static int AdjustedPotch(int basePotch, DrillDirective directive, long turnCount)
    {
        if (basePotch <= 0 || directive == DrillDirective.None || !IsDirectiveFulfilled(directive, turnCount))
            return basePotch;
        return (int)Math.Round(basePotch * DirectivePotchMultiplier(directive), MidpointRounding.AwayFromZero);
    }

    internal static string ComputeFingerprint(IReadOnlyList<string> serializedRecords, IReadOnlyList<byte[]> flagArrays)
    {
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] sep = { (byte)'|' };
        for (int i = 0; i < serializedRecords.Count; i++)
        {
            if (i > 0) sha.AppendData(sep);
            sha.AppendData(Encoding.UTF8.GetBytes(serializedRecords[i] ?? ""));
        }
        for (int i = 0; i < flagArrays.Count; i++)
        {
            sha.AppendData(sep);
            if (flagArrays[i] != null) sha.AppendData(flagArrays[i]);
        }
        return Convert.ToHexString(sha.GetHashAndReset());
    }

    // Identity of the native serialized snapshot, never the filename/slot/name
    // or the subsequently initialized runtime. Every payload field participates.
    // This only reads JSON at original callbacks; it does not change save bytes.
    internal static string? NativeSaveFingerprint(string? json)
    {
        if (string.IsNullOrWhiteSpace(json) || Encoding.UTF8.GetByteCount(json) > MaxLedgerJsonBytes) return null;
        try
        {
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 64 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return null;
            foreach (string name in new[] { "game_data", "war_data", "chara_data", "party_data" })
                if (!root.TryGetProperty(name, out var record) || record.ValueKind != JsonValueKind.Object) return null;
            foreach (string name in new[] { "chara_flag", "town_flag", "event_flag", "scpoi_flag", "t_box_flag" })
                if (!root.TryGetProperty(name, out var flags) || flags.ValueKind != JsonValueKind.Array) return null;
            using var buffer = new MemoryStream();
            using (var writer = new Utf8JsonWriter(buffer))
                WriteCanonical(root, writer);
            using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            sha.AppendData(Encoding.UTF8.GetBytes("ReforgedNativeSavePayload/v1\n"));
            sha.AppendData(buffer.GetBuffer().AsSpan(0, checked((int)buffer.Length)));
            return Convert.ToHexString(sha.GetHashAndReset());
        }
        catch (Exception error) when (error is JsonException or InvalidDataException or ArgumentException or OverflowException)
        { return null; }
    }
    static void WriteCanonical(JsonElement value, Utf8JsonWriter writer)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var properties = value.EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal).ToArray();
            if (properties.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() != properties.Length)
                throw new InvalidDataException("Ambiguous native save payload.");
            writer.WriteStartObject();
            foreach (var property in properties) { writer.WritePropertyName(property.Name); WriteCanonical(property.Value, writer); }
            writer.WriteEndObject();
        }
        else if (value.ValueKind == JsonValueKind.Array)
        {
            writer.WriteStartArray();
            foreach (var item in value.EnumerateArray()) WriteCanonical(item, writer);
            writer.WriteEndArray();
        }
        else value.WriteTo(writer);
    }

    internal static void BindSnapshot(ArmyLedgerIndex index, string saveHash, ArmyLedgerState state, long utcTicks, string? saveSlot = null)
    {
        if (string.IsNullOrWhiteSpace(saveHash)) return;
        var clone = state.Clone();
        clone.UpdatedUtcTicks = utcTicks;
        if (!string.IsNullOrWhiteSpace(saveSlot)) clone.LastSaveSlot = saveSlot.Trim();
        index.Snapshots[saveHash] = clone;
        PruneExcessUnpinned(index, MaxLedgerEntries);
    }

    internal static void PruneExcessUnpinned(ArmyLedgerIndex index, int maxEntries)
    {
        if (index.Snapshots.Count <= maxEntries) return;
        // Protect the latest snapshot of every distinct save slot so existing older save files
        // are never evicted by repeated saves in another slot.
        var pinned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var grp in index.Snapshots
            .Where(kv => !string.IsNullOrWhiteSpace(kv.Value?.LastSaveSlot))
            .GroupBy(kv => kv.Value.LastSaveSlot, StringComparer.OrdinalIgnoreCase))
        {
            var latest = grp.OrderByDescending(kv => kv.Value.UpdatedUtcTicks).First();
            pinned.Add(latest.Key);
        }
        int excess = index.Snapshots.Count - maxEntries;
        var removable = index.Snapshots
            .Where(kv => !pinned.Contains(kv.Key))
            .OrderBy(kv => kv.Value.UpdatedUtcTicks)
            .Take(excess)
            .Select(kv => kv.Key)
            .ToArray();
        foreach (var key in removable) index.Snapshots.Remove(key);
    }

    internal static ArmyLedgerState ResolveSnapshot(ArmyLedgerIndex index, string? saveHash)
    {
        if (!string.IsNullOrWhiteSpace(saveHash) && index.Snapshots.TryGetValue(saveHash, out var found) && found != null)
            return found.Clone();
        return new ArmyLedgerState();
    }

    internal enum LedgerParseStatus { Ok, Empty, Oversized, Corrupt }

    internal static bool TryParseIndex(string? json, out ArmyLedgerIndex index, out LedgerParseStatus status)
    {
        index = new ArmyLedgerIndex();
        if (string.IsNullOrWhiteSpace(json))
        {
            status = LedgerParseStatus.Empty;
            return true;
        }
        if (Encoding.UTF8.GetByteCount(json) > MaxLedgerJsonBytes)
        {
            status = LedgerParseStatus.Oversized;
            return false;
        }
        try
        {
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 64 });
            if (HasDuplicateProperties(document.RootElement))
            {
                status = LedgerParseStatus.Corrupt;
                return false;
            }
            var parsed = JsonSerializer.Deserialize<ArmyLedgerIndex>(json);
            if (parsed == null || parsed.SchemaVersion != 1 || parsed.Snapshots == null)
            {
                status = LedgerParseStatus.Corrupt;
                return false;
            }
            if (parsed.Snapshots.Any(kv => string.IsNullOrWhiteSpace(kv.Key) ||
                kv.Value == null || kv.Value.SchemaVersion != 1 || kv.Value.Commanders == null ||
                kv.Value.Commanders.Any(c => c.Value == null) ||
                kv.Value.PartyMastery?.Any(c => c.Value == null) == true ||
                kv.Value.HallRecords?.Any(c => c.Value == null) == true ||
                kv.Value.Bestiary?.Any(c => c.Value == null) == true) ||
                parsed.Snapshots.Keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != parsed.Snapshots.Count)
            {
                status = LedgerParseStatus.Corrupt;
                return false;
            }
            parsed.Snapshots = new(parsed.Snapshots, StringComparer.OrdinalIgnoreCase);
            index = parsed;
            status = LedgerParseStatus.Ok;
            return true;
        }
        catch
        {
            status = LedgerParseStatus.Corrupt;
            return false;
        }
    }

    static bool HasDuplicateProperties(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in value.EnumerateObject())
                if (!names.Add(property.Name) || HasDuplicateProperties(property.Value)) return true;
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray())
                if (HasDuplicateProperties(item)) return true;
        return false;
    }

    internal static ArmyLedgerIndex ParseIndex(string json) =>
        TryParseIndex(json, out var idx, out _) ? idx : new ArmyLedgerIndex();

    internal static string SerializeIndex(ArmyLedgerIndex index) =>
        JsonSerializer.Serialize(index, new JsonSerializerOptions { WriteIndented = false });

    internal static bool TrySerializeIndex(ArmyLedgerIndex index, out string json, out string? error)
    {
        json = SerializeIndex(index);
        int bytes = Encoding.UTF8.GetByteCount(json);
        if (bytes > MaxLedgerJsonBytes)
        {
            error = $"Ledger payload ({bytes} bytes) exceeds MaxLedgerJsonBytes ({MaxLedgerJsonBytes}).";
            json = "";
            return false;
        }
        error = null;
        return true;
    }

    internal static string ExtractSaveSlot(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "";
        try { return Path.GetFileNameWithoutExtension(path.Replace('\\', '/')) ?? ""; }
        catch { return ""; }
    }

    // Immutable snapshot frozen at save-start so later mutations or interleaved saves
    // cannot corrupt an in-flight async save completion.
    internal sealed record PendingCampaignSave(
        string Path,
        string SaveSlot,
        string SaveHash,
        IntPtr CampaignOwner,
        ArmyLedgerState FrozenSnapshot,
        long CapturedUtcTicks,
        long CampaignEpoch = 0);

    internal static PendingCampaignSave? CapturePendingSaveSnapshot(
        string path, string? saveHash, IntPtr campaignOwner, ArmyLedgerState liveCurrent, long utcTicks, long campaignEpoch = 0)
    {
        if (string.IsNullOrWhiteSpace(saveHash) || campaignOwner == IntPtr.Zero || liveCurrent == null)
            return null;
        return new PendingCampaignSave(
            path, ExtractSaveSlot(path), saveHash, campaignOwner, liveCurrent.Clone(), utcTicks, campaignEpoch);
    }

    internal static bool TryCommitPendingSave(
        ArmyLedgerIndex index,
        PendingCampaignSave? pending,
        ref IntPtr boundCampaignOwner,
        bool succeeded, long expectedEpoch = 0)
    {
        if (!succeeded || pending == null || string.IsNullOrWhiteSpace(pending.SaveHash) || pending.CampaignOwner == IntPtr.Zero)
            return false;
        if (pending.CampaignEpoch != expectedEpoch) return false;
        if (boundCampaignOwner != IntPtr.Zero && pending.CampaignOwner != boundCampaignOwner)
            return false;
        // A delayed completion cannot replace a newer snapshot of identical native
        // bytes. Slot/name guessing is deliberately not used to resolve identity.
        if (index.Snapshots.TryGetValue(pending.SaveHash, out var newer) &&
            newer != null && newer.UpdatedUtcTicks > pending.CapturedUtcTicks) return false;
        boundCampaignOwner = pending.CampaignOwner;
        BindSnapshot(index, pending.SaveHash, pending.FrozenSnapshot, pending.CapturedUtcTicks, pending.SaveSlot);
        return true;
    }

    internal const string SaveFailureNotice = "Reforged progression save failed. Native save is valid; see log.";

    // Publish the in-memory association only after its frozen snapshot is durable.
    // A failed sidecar write must not appear restored merely because this process
    // still holds an index entry that never reached disk.
    internal static bool TryPersistPendingSave(string path, ref ArmyLedgerIndex index,
        PendingCampaignSave? pending, ref IntPtr owner, bool nativeSucceeded,
        bool writeBlocked, out string? error, long expectedEpoch = 0)
    {
        error = null;
        var candidate = new ArmyLedgerIndex {
            SchemaVersion = index.SchemaVersion,
            Snapshots = new(index.Snapshots, index.Snapshots.Comparer)
        };
        IntPtr candidateOwner = owner;
        if (!TryCommitPendingSave(candidate, pending, ref candidateOwner, nativeSucceeded, expectedEpoch)) return false;
        if (!SaveIndexToDisk(path, candidate, writeBlocked, out error)) return false;
        index = candidate;
        owner = candidateOwner;
        return true;
    }

    internal readonly record struct LedgerDiskLoadResult(ArmyLedgerIndex Index, LedgerParseStatus Status, bool RecoveredFromBackup, bool WriteBlocked, string Note);

    internal readonly record struct LedgerRepairResult(bool Succeeded, string? Error);

    internal static LedgerRepairResult TryRepairPrimaryFromBackup(string ledgerPath, string validBackupRaw)
    {
        string tmp = ledgerPath + ".repair." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            if (!TryParseIndex(validBackupRaw, out _, out var status) || status != LedgerParseStatus.Ok)
                return new(false, "Backup payload failed validation.");
            File.WriteAllText(tmp, validBackupRaw, Encoding.UTF8);
            File.Move(tmp, ledgerPath, overwrite: true);
            return new(true, null);
        }
        catch (Exception error) { return new(false, error.GetType().Name); }
        finally { try { if (File.Exists(tmp)) File.Delete(tmp); } catch { } }
    }

    static LedgerDiskLoadResult RecoverBackup(string path, string raw, ArmyLedgerIndex recovered, string reason)
    {
        var repair = TryRepairPrimaryFromBackup(path, raw);
        return new(recovered, LedgerParseStatus.Ok, true, !repair.Succeeded,
            repair.Succeeded
                ? $"Recovered {recovered.Snapshots.Count} snapshot(s) {reason}; primary repaired."
                : $"Recovered {recovered.Snapshots.Count} snapshot(s) in memory {reason}; primary repair failed ({repair.Error}); ledger writes blocked. Valid backup preserved.");
    }

    internal static LedgerDiskLoadResult LoadIndexFromDisk(string ledgerPath)
    {
        string backupPath = ledgerPath + ".bak";
        if (!File.Exists(ledgerPath))
        {
            if (File.Exists(backupPath))
            {
                try
                {
                    string bakRaw = File.ReadAllText(backupPath, Encoding.UTF8);
                    if (TryParseIndex(bakRaw, out var bakParsed, out var bakStatus) && bakStatus == LedgerParseStatus.Ok)
                    {
                        return RecoverBackup(ledgerPath, bakRaw, bakParsed, $"after missing primary");
                    }
                    return new(new ArmyLedgerIndex(), bakStatus, false, true, $"Primary ledger missing and backup is {bakStatus}; writes blocked to prevent overwriting progression.");
                }
                catch (Exception ex)
                {
                    return new(new ArmyLedgerIndex(), LedgerParseStatus.Corrupt, false, true, $"Primary ledger missing and backup read failed ({ex.GetType().Name}); writes blocked.");
                }
            }
            return new(new ArmyLedgerIndex(), LedgerParseStatus.Empty, false, false, "No existing ledger; starting fresh.");
        }
        try
        {
            string raw = File.ReadAllText(ledgerPath, Encoding.UTF8);
            if (TryParseIndex(raw, out var parsed, out var status))
                return new(parsed, status, false, false, $"Loaded {parsed.Snapshots.Count} snapshot(s).");

            // Preserve unreadable primary file without clobbering any prior backup.
            try
            {
                string quarantine = $"{ledgerPath}.corrupt.{DateTime.UtcNow.Ticks}.bak";
                File.Copy(ledgerPath, quarantine, overwrite: false);
            }
            catch { }

            if (File.Exists(backupPath))
            {
                try
                {
                    string bakRaw = File.ReadAllText(backupPath, Encoding.UTF8);
                    if (TryParseIndex(bakRaw, out var bakParsed, out var bakStatus) && bakStatus == LedgerParseStatus.Ok)
                    {
                        return RecoverBackup(ledgerPath, bakRaw, bakParsed, $"after {status} primary");
                    }
                }
                catch { }
            }
            return new(new ArmyLedgerIndex(), status, false, true, $"Primary ledger {status} and backup unavailable; writes blocked to prevent overwriting progression.");
        }
        catch (Exception ex)
        {
            if (File.Exists(backupPath))
            {
                try
                {
                    string bakRaw = File.ReadAllText(backupPath, Encoding.UTF8);
                    if (TryParseIndex(bakRaw, out var bakParsed, out var bakStatus) && bakStatus == LedgerParseStatus.Ok)
                    {
                        return RecoverBackup(ledgerPath, bakRaw, bakParsed, $"after read error");
                    }
                }
                catch { }
            }
            return new(new ArmyLedgerIndex(), LedgerParseStatus.Corrupt, false, true, $"Ledger read failed ({ex.GetType().Name}); writes blocked.");
        }
    }

    internal static bool SaveIndexToDisk(string ledgerPath, ArmyLedgerIndex index, bool writeBlocked, out string? error)
    {
        if (writeBlocked)
        {
            error = "Ledger writes are blocked because the on-disk ledger failed validation; refusing to overwrite.";
            return false;
        }
        if (!TrySerializeIndex(index, out string payload, out error))
            return false;
        string tmp = ledgerPath + ".tmp." + Guid.NewGuid().ToString("N");
        try
        {
            string dir = Path.GetDirectoryName(ledgerPath)!;
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            string bak = ledgerPath + ".bak";
            File.WriteAllText(tmp, payload, Encoding.UTF8);
            if (File.Exists(ledgerPath))
            {
                // Only promote the existing primary to .bak if it parses cleanly,
                // so a corrupt/oversized primary can never overwrite a known-good backup.
                bool validPrimary = false;
                try
                {
                    string existingRaw = File.ReadAllText(ledgerPath, Encoding.UTF8);
                    validPrimary = TryParseIndex(existingRaw, out _, out var existingStatus) && existingStatus == LedgerParseStatus.Ok;
                }
                catch { }
                // Replace primary and promote its old contents as one native
                // operation. A failed replacement must not first clobber .bak.
                if (validPrimary) File.Replace(tmp, ledgerPath, bak);
                else File.Move(tmp, ledgerPath, overwrite: true);
            }
            else File.Move(tmp, ledgerPath);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
        finally { try { if (File.Exists(tmp)) File.Delete(tmp); } catch { } }
    }

    internal static XpAwardSummary AwardTrainingXp(
        ArmyLedgerState state,
        IReadOnlyList<CommanderParticipation> participants,
        bool veteran,
        DrillDirective directive,
        long turnCount,
        bool enableCrossTheaterSynergy)
    {
        bool fulfilled = IsDirectiveFulfilled(directive, turnCount);
        double mult = fulfilled ? DirectiveXpMultiplier(directive) : 1.0;
        int baseXp = veteran ? 90 : 50;
        int updated = 0, ranksGained = 0, leaderSample = 0;
        var seen = new HashSet<int>();

        foreach (var p in participants.Where(p=>p.NameId>0).GroupBy(p=>p.NameId).Select(g=>
            new CommanderParticipation(g.Key,g.Select(p=>p.Name).FirstOrDefault(n=>!string.IsNullOrEmpty(n))??"",g.Any(p=>p.Leader),g.Any(p=>p.Survived))))
        {
            if (!seen.Add(p.NameId)) continue;
            int raw = baseXp + (p.Survived ? 20 : 0);
            int awarded = (int)Math.Round(raw * mult * (p.Leader ? 1.0 : 0.75) *
                (state.CastleUpgrades?.Contains("war-college")==true?1.25:1), MidpointRounding.AwayFromZero);
            if (p.Leader && leaderSample == 0) leaderSample = awarded;

            if (!state.Commanders.TryGetValue(p.NameId, out var entry))
            {
                entry = new CommanderProgress { NameId = p.NameId, Name = p.Name };
                state.Commanders[p.NameId] = entry;
            }
            else if (string.IsNullOrEmpty(entry.Name) && !string.IsNullOrEmpty(p.Name))
            {
                entry.Name = p.Name;
            }

            var before = RankForXp(entry.Xp);
            entry.Xp = (int)Math.Min(int.MaxValue,(long)Math.Max(0,entry.Xp)+Math.Max(0,awarded));
            entry.DrillsWon++;
            if (RankForXp(entry.Xp) > before) ranksGained++;
            updated++;
        }

        state.TotalDrillsWon++;
        if (veteran)
        {
            state.TotalVeteranDrillsWon++;
            if (enableCrossTheaterSynergy)
                state.MoraleBonusCharges = Math.Min(3, state.MoraleBonusCharges + 1);
        }

        return new XpAwardSummary(updated, ranksGained, leaderSample, fulfilled);
    }

    internal static XpAwardSummary AwardStoryWarXp(ArmyLedgerState state, IReadOnlyList<CommanderParticipation> participants)
    {
        int updated = 0, ranksGained = 0, leaderSample = 0;
        var seen = new HashSet<int>();
        foreach (var p in participants.Where(p=>p.NameId>0).GroupBy(p=>p.NameId).Select(g=>
            new CommanderParticipation(g.Key,g.Select(p=>p.Name).FirstOrDefault(n=>!string.IsNullOrEmpty(n))??"",g.Any(p=>p.Leader),g.Any(p=>p.Survived))))
        {
            if (!seen.Add(p.NameId)) continue;
            int raw = 60 + (p.Survived ? 20 : 0);
            int awarded = (int)Math.Round(raw * (p.Leader ? 1.0 : 0.75) *
                (state.CastleUpgrades?.Contains("war-college")==true?1.25:1), MidpointRounding.AwayFromZero);
            if(p.Leader&&leaderSample==0)leaderSample=awarded;
            if (!state.Commanders.TryGetValue(p.NameId, out var entry))
            {
                entry = new CommanderProgress { NameId = p.NameId, Name = p.Name };
                state.Commanders[p.NameId] = entry;
            }
            var before = RankForXp(entry.Xp);
            entry.Xp = (int)Math.Min(int.MaxValue,(long)Math.Max(0,entry.Xp)+Math.Max(0,awarded));
            entry.StoryWarsWon++;
            if (RankForXp(entry.Xp) > before) ranksGained++;
            updated++;
        }
        state.TotalStoryWarsWon++;
        return new XpAwardSummary(updated, ranksGained, leaderSample, true);
    }

    internal static XpAwardSummary AwardHallNightmareXp(ArmyLedgerState state, IReadOnlyList<(int NameId, string Name)> partyCommanders)
    {
        int updated = 0, ranksGained = 0;
        var seen = new HashSet<int>();
        foreach (var (nameId, name) in partyCommanders)
        {
            if (nameId <= 0 || !seen.Add(nameId)) continue;
            if (!state.Commanders.TryGetValue(nameId, out var entry))
            {
                entry = new CommanderProgress { NameId = nameId, Name = name };
                state.Commanders[nameId] = entry;
            }
            var before = RankForXp(entry.Xp);
            entry.Xp = (int)Math.Min(int.MaxValue,(long)Math.Max(0,entry.Xp)+35);
            entry.NightmareClears++;
            if (RankForXp(entry.Xp) > before) ranksGained++;
            updated++;
        }
        state.HallNightmareClears++;
        return new XpAwardSummary(updated, ranksGained, 35, true);
    }

    internal static CommanderProfile ApplyProgression(CommanderProfile source, CommanderProgress? progress)
    {
        if (progress == null) return source;
        var rank = RankForXp(progress.Xp);
        if (rank == ArmyRank.Recruit) return source;

        int atk = source.Attack;
        int def = source.Defense;
        int assistAtk = source.AssistAttack;
        int assistDef = source.AssistDefense;
        var abilities = new List<string>(source.Abilities);
        var uses = new List<byte>(source.Uses);

        // Rank stat bonuses (strictly bounded within OverhaulRules 0..20 / 0..5).
        if (rank >= ArmyRank.Lieutenant) atk++;
        if (rank >= ArmyRank.Captain) def++;
        if (rank >= ArmyRank.General) atk++;
        if (rank >= ArmyRank.Marshal) { atk++; def++; }

        static bool TryAddAbility(List<string> list, List<byte> useList, string ability, byte useCount)
        {
            int id = Array.IndexOf(OverhaulRules.Abilities, ability);
            if (!OverhaulRules.SafeAbility(id) || list.Contains(ability) || list.Count >= 3) return false;
            byte boundedUses = OverhaulRules.ActiveAbility(id) ? (byte)Math.Clamp((int)useCount, 1, 3) : (byte)0;
            list.Add(ability);
            useList.Add(boundedUses);
            return true;
        }

        static bool TryBoostActiveUse(List<string> list, List<byte> useList)
        {
            for (int i = 0; i < list.Count; i++)
            {
                int id = Array.IndexOf(OverhaulRules.Abilities, list[i]);
                if (OverhaulRules.ActiveAbility(id) && useList[i] < 3)
                {
                    useList[i]++;
                    return true;
                }
            }
            return false;
        }

        if (rank >= ArmyRank.Captain)
        {
            switch (progress.Doctrine)
            {
                case ArmyDoctrine.Vanguard:
                    if (!TryAddAbility(abilities, uses, "SP_MOUNT", 0))
                        TryAddAbility(abilities, uses, "SP_CRITICAL", 0);
                    break;
                case ArmyDoctrine.Bulwark:
                    if (!TryAddAbility(abilities, uses, "SP_HP_PLUS", 0))
                        def++;
                    break;
                case ArmyDoctrine.Tactician:
                    if (!TryBoostActiveUse(abilities, uses))
                        TryAddAbility(abilities, uses, "SP_SCOUT", 1);
                    break;
            }
        }

        if (rank >= ArmyRank.General)
        {
            switch (progress.Doctrine)
            {
                case ArmyDoctrine.Vanguard:
                    assistAtk++;
                    if (!TryAddAbility(abilities, uses, "SP_CRITICAL", 0))
                        atk++;
                    break;
                case ArmyDoctrine.Bulwark:
                    assistDef++;
                    if (!TryAddAbility(abilities, uses, "SP_BODY_GUARD", 0))
                        def++;
                    break;
                case ArmyDoctrine.Tactician:
                    assistDef++;
                    if (!TryAddAbility(abilities, uses, "SP_SEE_THROUGH", 0))
                        TryBoostActiveUse(abilities, uses);
                    break;
            }
        }

        return new CommanderProfile
        {
            NameId = source.NameId,
            Name = source.Name,
            Branch = source.Branch,
            Attack = (byte)Math.Clamp(atk, 0, 20),
            Defense = (byte)Math.Clamp(def, 0, 20),
            AssistAttack = (byte)Math.Clamp(assistAtk, 0, 5),
            AssistDefense = (byte)Math.Clamp(assistDef, 0, 5),
            Abilities = abilities.ToArray(),
            Uses = uses.ToArray()
        };
    }

    internal static CommanderProfile ApplyDirective(CommanderProfile source, DrillDirective directive, bool isEnemy)
    {
        if (directive == DrillDirective.None) return source;
        if (directive == DrillDirective.IronWall && isEnemy)
        {
            return new CommanderProfile
            {
                NameId = source.NameId,
                Name = source.Name,
                Branch = source.Branch,
                Attack = source.Attack,
                Defense = (byte)Math.Clamp(source.Defense + 2, 0, 20),
                AssistAttack = source.AssistAttack,
                AssistDefense = source.AssistDefense,
                Abilities = source.Abilities.ToArray(),
                Uses = source.Uses.ToArray()
            };
        }
        if (directive == DrillDirective.NoMedicine && !isEnemy)
        {
            var uses = source.Uses.ToArray();
            for (int i = 0; i < source.Abilities.Length && i < uses.Length; i++)
            {
                if (source.Abilities[i] is "SP_MEDICAL1" or "SP_MEDICAL2")
                    uses[i] = 0;
            }
            return new CommanderProfile
            {
                NameId = source.NameId,
                Name = source.Name,
                Branch = source.Branch,
                Attack = source.Attack,
                Defense = source.Defense,
                AssistAttack = source.AssistAttack,
                AssistDefense = source.AssistDefense,
                Abilities = source.Abilities.ToArray(),
                Uses = uses
            };
        }
        return source;
    }

    internal static readonly WarSynergyPair[] WarSynergies =
    {
        new(3, 4, "Mercenary Command", AtkBonus: 1, DefBonus: 0, AssistAtkBonus: 1, AssistDefBonus: 0, BoostActiveUse: false),
        new(90, 86, "Strategist Council", AtkBonus: 0, DefBonus: 1, AssistAtkBonus: 0, AssistDefBonus: 1, BoostActiveUse: false),
        new(54, 62, "Arcane Barrage", AtkBonus: 1, DefBonus: 0, AssistAtkBonus: 0, AssistDefBonus: 0, BoostActiveUse: true),
        new(11, 12, "Iron Vanguard", AtkBonus: 1, DefBonus: 1, AssistAtkBonus: 0, AssistDefBonus: 0, BoostActiveUse: false)
    };

    internal static WarSynergyPair? FindWarSynergy(int nameId, IReadOnlyCollection<int> unitMemberNameIds)
    {
        foreach (var pair in WarSynergies)
        {
            if (pair.FirstNameId == nameId && unitMemberNameIds.Contains(pair.SecondNameId)) return pair;
            if (pair.SecondNameId == nameId && unitMemberNameIds.Contains(pair.FirstNameId)) return pair;
        }
        return null;
    }

    internal static CommanderProfile ApplyWarSynergy(CommanderProfile source, WarSynergyPair? synergy)
    {
        if (synergy == null) return source;
        var uses = source.Uses.ToArray();
        if (synergy.BoostActiveUse)
        {
            for (int i = 0; i < source.Abilities.Length && i < uses.Length; i++)
            {
                int id = Array.IndexOf(OverhaulRules.Abilities, source.Abilities[i]);
                if (OverhaulRules.ActiveAbility(id) && uses[i] < 3)
                {
                    uses[i]++;
                    break;
                }
            }
        }
        return new CommanderProfile
        {
            NameId = source.NameId,
            Name = source.Name,
            Branch = source.Branch,
            Attack = (byte)Math.Clamp(source.Attack + synergy.AtkBonus, 0, 20),
            Defense = (byte)Math.Clamp(source.Defense + synergy.DefBonus, 0, 20),
            AssistAttack = (byte)Math.Clamp(source.AssistAttack + synergy.AssistAtkBonus, 0, 5),
            AssistDefense = (byte)Math.Clamp(source.AssistDefense + synergy.AssistDefBonus, 0, 5),
            Abilities = source.Abilities.ToArray(),
            Uses = uses
        };
    }

    internal static void RecordHallClear(ArmyLedgerState state, string bossId, bool nightmare, int turns, bool noKo)
    {
        if (string.IsNullOrWhiteSpace(bossId)) return;
        state.HallRecords ??= new Dictionary<string, HallBossRecord>(StringComparer.Ordinal);
        if (!state.HallRecords.TryGetValue(bossId, out var rec))
        {
            rec = new HallBossRecord();
            state.HallRecords[bossId] = rec;
        }
        int safeTurns = Math.Max(1, turns);
        if (nightmare)
        {
            rec.NightmareCleared = true;
            if (rec.BestNightmareTurns == 0 || safeTurns < rec.BestNightmareTurns) rec.BestNightmareTurns = safeTurns;
            if (noKo) rec.NoKoNightmare = true;
        }
        else
        {
            rec.OriginalCleared = true;
            if (rec.BestOriginalTurns == 0 || safeTurns < rec.BestOriginalTurns) rec.BestOriginalTurns = safeTurns;
            if (noKo) rec.NoKoOriginal = true;
        }
    }

    internal static string HallMedalTag(HallBossRecord? rec)
    {
        if (rec == null) return "";
        if (rec.NightmareCleared)
            return $"★ NM {rec.BestNightmareTurns}T" + (rec.NoKoNightmare ? " No-KO" : "");
        if (rec.OriginalCleared)
            return $"✓ {rec.BestOriginalTurns}T" + (rec.NoKoOriginal ? " No-KO" : "");
        return "";
    }

    internal static string HuntModifierTitle(HuntRiskModifier mod) => mod switch
    {
        HuntRiskModifier.FrenziedQuarry => "Frenzied Quarry",
        HuntRiskModifier.IroncladQuarry => "Ironclad Quarry",
        _ => "Standard Hunt"
    };

    internal static string HuntModifierDescription(HuntRiskModifier mod) => mod switch
    {
        HuntRiskModifier.FrenziedQuarry => "Quarry deals +20% damage. Victory bonus Potch +35%.",
        HuntRiskModifier.IroncladQuarry => "Quarry gains +25% HP. Victory bonus Potch +35%.",
        _ => "No extra Hunt modifier. Standard contract spoils."
    };

    internal static double HuntModifierStatFactor(HuntRiskModifier mod, bool hp) => mod switch
    {
        HuntRiskModifier.IroncladQuarry when hp => 1.25,
        HuntRiskModifier.FrenziedQuarry when !hp => 1.20,
        _ => 1.0
    };

    internal static int HuntModifierBonusPotch(int baseBonus, HuntRiskModifier mod) =>
        baseBonus <= 0 || mod == HuntRiskModifier.None
            ? baseBonus
            : (int)Math.Round(baseBonus * 1.35, MidpointRounding.AwayFromZero);
}
