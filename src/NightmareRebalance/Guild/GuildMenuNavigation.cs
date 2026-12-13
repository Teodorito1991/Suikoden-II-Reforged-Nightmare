namespace NightmareRebalance;

internal enum GuildPage { Services, Hunts, Training, Difficulty, Status, Strategy, Echoes, EchoDifficulty, SpoilerWarning, LucaParties, ArmyRoster, Codex, Quartermaster, PartyTalents, TowerOfDunan, WarSquads, Secrets, TreasureJournal, ArmyCommand, CastleDevelopment, PurchaseConfirm, TreasureRegions, Expeditions }
internal enum GuildChoice { None, Accept, Start, Report, Withdraw, Leave, StartEcho, SetSpoilers, RestoreStory, ChooseLuca, CycleDoctrine, CycleDirective, CycleHuntModifier, BuyQuartermaster, CycleStance, CycleMutator, CycleTalent, CycleBranch, TowerAction, ExportChronicle, OpenSecrets, ExpeditionAction }
internal enum CastleNpcRole { GuildAttendant, DrillSergeant, EchoArchivist, Quartermaster, TowerKeeper, FieldScout, WarChronicler, SuperbossSeer }

internal static class GuildApproach
{
    // Native field coordinates use eight units per EVENT_OBJ coordinate.
    internal static bool AtCounter(int playerX, int playerY, int clerkX, int clerkY) =>
        Math.Abs(playerX - clerkX) <= 7 && playerY - clerkY is >= 12 and <= 22;

    internal static bool FacingClerk(int animation) => animation is 1 or 5 or 9;
}

internal static class GuildGauntletInput
{
    // EventMain also advances native return/fade work: never fence transitional map steps.
    internal static bool CanHold(bool active,bool idle,bool release,int mapStep,int eventStep)=>
        active&&idle&&!release&&mapStep==20&&eventStep==2;
}

internal sealed class MenuRepeatTimer
{
    internal const int InitialDelayFrames = 20;
    internal const int RepeatIntervalFrames = 6;
    int heldFrames;

    internal void Reset() => heldFrames = 0;

    internal bool Step(bool pressed, bool held)
    {
        if (pressed)
        {
            heldFrames = 1;
            return true;
        }
        if (!held)
        {
            heldFrames = 0;
            return false;
        }
        heldFrames++;
        return heldFrames >= InitialDelayFrames && (heldFrames - InitialDelayFrames) % RepeatIntervalFrames == 0;
    }
}

internal sealed class GuildMenuNavigation
{
    internal GuildPage Page { get; private set; }
    internal int Focus { get; private set; }
    internal int Drill { get; private set; }
    internal int HuntCount { get; private set; }
    internal bool ConfirmReleased { get; private set; }

    internal static readonly GuildPage[] Services = { GuildPage.Hunts, GuildPage.ArmyCommand, GuildPage.Status, GuildPage.Strategy, GuildPage.Echoes, GuildPage.Codex, GuildPage.Quartermaster, GuildPage.Secrets, GuildPage.CastleDevelopment, GuildPage.Expeditions };

    internal int Echo { get; private set; }
    internal int EchoCount { get; set; } = 1;
    internal int SpoilerRow {get;set;}=-1;

    internal const int TrainingDrillCount = 16;
    internal const int RosterRow = 16;
    internal const int DirectiveRow = 17;
    internal const int QuartermasterRow = 18;
    internal const int CodexRow = 19;
    internal int ArmyRosterCount { get; set; } = 1;
    internal int PartyMasteryCount { get; set; } = 1;
    internal int TreasureRowCount { get; set; } = 1;
    internal string[] TreasureRegions { get; set; } = Array.Empty<string>();
    internal string TreasureRegion { get; private set; } = "";
    internal int ExpeditionRowCount { get; set; } = 1;
    // Mode zero retains historical direct-entry tools. Normal Guild routes separate
    // four proven native drills and ten custom scenarios from army management.
    internal int TrainingBrowseMode { get; private set; }
    internal int PurchaseIndex { get; private set; } = -1;
    readonly Dictionary<GuildPage,(GuildPage Page,int Row)> parents = new();
    internal int TrainingDrillAt(int focus) => TrainingBrowseMode == 2 ? 6 + focus : focus;
    internal int PurchaseTransactionIndex => Page == GuildPage.CastleDevelopment ? Focus : Reforged2Rules.CastleUpgrades.Length + Focus;
    internal int TowerRowCount { get; set; } = 2;

    internal int LucaChoiceCount;
    internal void BeginLuca(int count){LucaChoiceCount=count;Enter(GuildPage.LucaParties,0);}
    internal int RowCount => Page switch
    {
        GuildPage.Services => Services.Length + 1,
        GuildPage.Training => TrainingBrowseMode == 1 ? 4 : TrainingBrowseMode == 2 ? 10 : 20,
        GuildPage.ArmyCommand => 8,
        GuildPage.CastleDevelopment => Reforged2Rules.CastleUpgrades.Length,
        GuildPage.PurchaseConfirm => 2,
        GuildPage.TreasureRegions => Math.Max(1,TreasureRegions.Length),
        GuildPage.Expeditions => Math.Max(1,ExpeditionRowCount),
        GuildPage.ArmyRoster or GuildPage.WarSquads => Math.Max(1, ArmyRosterCount),
        GuildPage.PartyTalents => Math.Max(1, PartyMasteryCount),
        GuildPage.TreasureJournal => Math.Max(1, TreasureRowCount),
        GuildPage.TowerOfDunan => Math.Max(1, TowerRowCount),
        GuildPage.Quartermaster => Reforged2Rules.QuartermasterStock.Length,
        GuildPage.Codex => 9,
        GuildPage.Strategy => StarBondRules.Catalogue.Length,
        GuildPage.Hunts => HuntCount,
        GuildPage.LucaParties=>LucaChoiceCount,
        GuildPage.Difficulty or GuildPage.EchoDifficulty or GuildPage.SpoilerWarning => 2,
        GuildPage.Echoes => EchoCount,
        _ => 1
    };

    internal void Open(bool awaitingReport, int hunts)
    {
        HuntCount = Math.Max(0, hunts);
        parents.Clear(); TrainingBrowseMode=0;
        Enter(awaitingReport ? GuildPage.Status : GuildPage.Services, 0);
    }

    internal void OpenDirect(GuildPage page, int hunts)
    {
        HuntCount = Math.Max(0, hunts);
        parents.Clear(); TrainingBrowseMode=0;
        Enter(page, 0);
    }

    void Push(GuildPage page, int row)
    {
        parents[page]=(Page,Focus);
        Enter(page,row);
    }

    void Enter(GuildPage page, int row)
    {
        Page = page;
        Focus = row;
        ConfirmReleased = false;
    }

    internal void Move(bool up, bool down)
    {
        Focus = MoveFocus(Focus, RowCount, up, down);
    }

    internal void MovePage(bool left, bool right, int pageSize = GuildRebornScreen.RowsPerPage)
    {
        Focus = MovePageFocus(Focus, RowCount, pageSize, left, right);
    }

    internal static int MoveFocus(int focus, int count, bool up, bool down) =>
        count <= 0 ? 0 : up == down ? focus : (focus + (down ? 1 : count - 1)) % count;

    internal static int MovePageFocus(int focus, int count, int pageSize, bool left, bool right)
    {
        if (count <= pageSize || pageSize <= 0 || left == right) return count <= 0 ? 0 : Math.Clamp(focus, 0, count - 1);
        int pages = (count + pageSize - 1) / pageSize;
        int currentPage = Math.Clamp(focus, 0, count - 1) / pageSize;
        int nextPage = (currentPage + (right ? 1 : pages - 1)) % pages;
        return Math.Min(nextPage * pageSize, count - 1);
    }

    internal static string Breadcrumb(GuildPage page) => page switch
    {
        GuildPage.Hunts => "Dunan Castle  ·  Hunts",
        GuildPage.Training => "Warfare  >  Battle Selection",
        GuildPage.ArmyCommand => "Headquarters  ·  Army Command",
        GuildPage.CastleDevelopment => "Headquarters  ·  Castle Development",
        GuildPage.PurchaseConfirm => "Quartermaster  >  Confirm Exchange",
        GuildPage.TreasureRegions => "Archives  >  Hunting Grounds",
        GuildPage.Expeditions => "Headquarters  ·  Expeditions",
        GuildPage.Difficulty => "Army Training  >  Difficulty",
        GuildPage.ArmyRoster => "Army Training  >  Roster",
        GuildPage.Quartermaster => "Headquarters  ·  Quartermaster",
        GuildPage.Codex => "Headquarters  ·  Archives",
        GuildPage.PartyTalents => "Tactician's Codex  >  Party Talents",
        GuildPage.TreasureJournal => "Tactician's Codex  >  Treasure Bestiary",
        GuildPage.TowerOfDunan => "Tactician's Codex  >  Tower of Dunan",
        GuildPage.WarSquads => "Tactician's Codex  >  War Squads",
        GuildPage.Status => "Dunan Castle  ·  Guild Status",
        GuildPage.Strategy => "Dunan Castle  ·  Party Strategy",
        GuildPage.Echoes => "Dunan Castle  ·  Hall of Echoes",
        GuildPage.EchoDifficulty => "Hall of Echoes  >  Tier",
        GuildPage.SpoilerWarning => "Hall of Echoes  >  Spoiler Mode",
        GuildPage.LucaParties => "Hall of Echoes  >  Luca Teams",
        _ => "Dunan Castle"
    };

    internal bool Back()
    {
        if(parents.Remove(Page,out var parent)){Enter(parent.Page,parent.Row);return true;}
        switch (Page)
        {
            case GuildPage.Services: return false;
            case GuildPage.ArmyCommand: Enter(GuildPage.Services,1);break;
            case GuildPage.CastleDevelopment: Enter(GuildPage.Services,8);break;
            case GuildPage.PurchaseConfirm: Enter(GuildPage.Quartermaster,0);break;
            case GuildPage.TreasureRegions: Enter(GuildPage.Codex,3);break;
            case GuildPage.Expeditions: Enter(GuildPage.Services,9);break;
            case GuildPage.LucaParties: Enter(GuildPage.EchoDifficulty,0);break;
            case GuildPage.EchoDifficulty: Enter(GuildPage.Echoes, Echo); break;
            case GuildPage.SpoilerWarning: Enter(GuildPage.Echoes, EchoCount-1); break;
            case GuildPage.Difficulty: Enter(GuildPage.Training, Drill); break;
            case GuildPage.ArmyRoster: Enter(GuildPage.Training, RosterRow); break;
            case GuildPage.Quartermaster: Enter(GuildPage.Training, QuartermasterRow); break;
            case GuildPage.Codex: Enter(GuildPage.Training, CodexRow); break;
            case GuildPage.PartyTalents: Enter(GuildPage.Codex, 6); break;
            case GuildPage.TreasureJournal: Enter(GuildPage.Codex, 3); break;
            case GuildPage.TowerOfDunan: Enter(GuildPage.Codex, 7); break;
            case GuildPage.WarSquads: Enter(GuildPage.Codex, 8); break;
            case GuildPage.Hunts: Enter(GuildPage.Services, 0); break;
            case GuildPage.Training: Enter(GuildPage.Services, 1); break;
            case GuildPage.Status: Enter(GuildPage.Services, 2); break;
            case GuildPage.Strategy: Enter(GuildPage.Services, 3); break;
            case GuildPage.Echoes: Enter(GuildPage.Services, 4); break;
        }
        return true;
    }

    internal GuildChoice Confirm(bool pressed, bool held, GuildQuestState state, bool drillAvailable, bool echoAvailable = false, bool nightmareAvailable = false)
    {
        if (!pressed)
        {
            if (!held) ConfirmReleased = true;
            return GuildChoice.None;
        }
        if (!ConfirmReleased) return GuildChoice.None;
        ConfirmReleased = false;
        switch (Page)
        {
            case GuildPage.Services:
                if (Focus == Services.Length) return GuildChoice.Leave;
                if (Services[Focus] == GuildPage.Secrets) return GuildChoice.OpenSecrets;
                Push(Services[Focus], 0);
                return GuildChoice.None;
            case GuildPage.Hunts when HuntCount>0: return GuildChoice.Accept;
            case GuildPage.ArmyCommand:
                if(Focus==0||Focus==1){TrainingBrowseMode=Focus==0?1:2;Push(GuildPage.Training,0);}
                else if(Focus==2)Push(GuildPage.ArmyRoster,0);
                else if(Focus==3)Push(GuildPage.WarSquads,0);
                else if(Focus==4)return GuildChoice.CycleStance;
                else if(Focus==5)return GuildChoice.CycleDirective;
                else if(Focus==6)return GuildChoice.CycleMutator;
                else return GuildChoice.ExportChronicle;
                return GuildChoice.None;
            case GuildPage.Expeditions:return GuildChoice.ExpeditionAction;
            case GuildPage.Training when TrainingBrowseMode==0 && Focus == RosterRow:
                Enter(GuildPage.ArmyRoster, 0);
                return GuildChoice.None;
            case GuildPage.Training when TrainingBrowseMode==0 && Focus == DirectiveRow:
                return GuildChoice.CycleDirective;
            case GuildPage.Training when TrainingBrowseMode==0 && Focus == QuartermasterRow:
                Enter(GuildPage.Quartermaster, 0);
                return GuildChoice.None;
            case GuildPage.Training when TrainingBrowseMode==0 && Focus == CodexRow:
                Enter(GuildPage.Codex, 0);
                return GuildChoice.None;
            case GuildPage.Training when Focus < TrainingDrillCount && drillAvailable:
                Drill = TrainingDrillAt(Focus);
                Push(GuildPage.Difficulty, 0);
                return GuildChoice.None;
            case GuildPage.ArmyRoster:
                return GuildChoice.CycleDoctrine;
            case GuildPage.Quartermaster:
            case GuildPage.CastleDevelopment:
                PurchaseIndex=PurchaseTransactionIndex;
                Push(GuildPage.PurchaseConfirm,0);
                return GuildChoice.None;
            case GuildPage.PurchaseConfirm:
                if(Focus==1){var result=GuildChoice.BuyQuartermaster;Back();return result;}
                Back();return GuildChoice.None;
            case GuildPage.PartyTalents:
                return GuildChoice.CycleTalent;
            case GuildPage.WarSquads:
                return GuildChoice.CycleBranch;
            case GuildPage.TowerOfDunan:
                return GuildChoice.TowerAction;
            case GuildPage.Codex when Focus == 1:
                return GuildChoice.CycleStance;
            case GuildPage.Codex when Focus == 2:
                return GuildChoice.CycleHuntModifier;
            case GuildPage.Codex when Focus == 3:
                Push(GuildPage.TreasureRegions,0);
                return GuildChoice.None;
            case GuildPage.TreasureRegions when TreasureRegions.Length>0:
                TreasureRegion=TreasureRegions[Math.Clamp(Focus,0,TreasureRegions.Length-1)];
                Push(GuildPage.TreasureJournal,0);
                return GuildChoice.None;
            case GuildPage.Codex when Focus == 4:
                return GuildChoice.CycleMutator;
            case GuildPage.Codex when Focus == 5:
                return GuildChoice.ExportChronicle;
            case GuildPage.Codex when Focus == 6:
                Enter(GuildPage.PartyTalents, 0);
                return GuildChoice.None;
            case GuildPage.Codex when Focus == 7:
                Enter(GuildPage.TowerOfDunan, 0);
                return GuildChoice.None;
            case GuildPage.Codex when Focus == 8:
                Enter(GuildPage.WarSquads, 0);
                return GuildChoice.None;
            case GuildPage.Codex:
                Back();
                return GuildChoice.None;
            case GuildPage.Difficulty: return GuildChoice.Start;
            case GuildPage.Echoes when Focus==SpoilerRow:
                Enter(GuildPage.SpoilerWarning,0); return GuildChoice.None;
            case GuildPage.SpoilerWarning:
                if(Focus==1)return GuildChoice.SetSpoilers; Back();return GuildChoice.None;
            case GuildPage.Echoes when echoAvailable:
                Echo=Focus; Enter(GuildPage.EchoDifficulty,0); return GuildChoice.None;
            case GuildPage.LucaParties:return GuildChoice.ChooseLuca;
            case GuildPage.EchoDifficulty when echoAvailable && (Focus==0||nightmareAvailable): return GuildChoice.StartEcho;
            case GuildPage.EchoDifficulty: return GuildChoice.None;
            case GuildPage.Status when state == GuildQuestState.Accepted: return GuildChoice.Withdraw;
            case GuildPage.Status when state == GuildQuestState.AwaitingReport: return GuildChoice.Report;
            case GuildPage.Status:
            case GuildPage.Strategy:
            case GuildPage.Echoes: Back(); break;
        }
        return GuildChoice.None;
    }
}
