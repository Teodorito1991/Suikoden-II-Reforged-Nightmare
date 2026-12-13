using HarmonyLib;
using System.Text.Json;
using UnityEngine;

namespace NightmareRebalance;

internal static class TrainingWar
{
    internal enum Drill { Standard, FortDefense, CommanderRout, War3, War6, War13, SkirmishCrimson, SkirmishIronSiege, SkirmishGrandArmy, SkirmishBlitz, SkirmishNightmare, SkirmishIronVanguard, SkirmishBastion, SkirmishImperialApex, SkirmishTwinBlades, SkirmishDunanFinale }

    sealed class Session(GAME_WORK game, SYS_WORK system, MACHICON field, EVENTCON events, EVENT_HUMAN player, Drill drill, bool veteran)
    {
        internal readonly Guid Identity=Guid.NewGuid();
        internal readonly IntPtr DataOwner=game.game_data.Pointer;
        internal readonly bool NormalContract=Plugin.Options.EnableTrainingNormalBuild.Value;
        internal readonly Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte>[] OriginalFlags=ReadFlags(game);
        internal Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte>[]? PrivateFlags;
        internal readonly GAME_WORK Game = game;
        internal readonly SYS_WORK System = system;
        internal readonly MACHICON Field = field;
        internal readonly EVENTCON Events = events;
        internal readonly long Epoch = NativeWarBoundary.Epoch;
        internal readonly int Area = field.ano, Town = field.vno, Map = field.mno, Memory = field.memtyp;
        internal readonly string MapId = CastleGuildRuntime.Audit.MapId;
        internal readonly int X = player.x.ss.inte, Y = player.y.ss.inte;
        internal readonly byte[][] Flags = ReadFlags(game).Select(a => a.ToArray()).ToArray();
        internal readonly string[] Data = Serialize(game);
        internal readonly int FadeFrame = Time.frameCount;
        internal readonly IntPtr PartyOwner = game.party_data.Pointer;
        internal readonly bool Veteran = veteran;
        internal readonly DrillDirective Directive = ArmyProgressionRuntime.DirectivesEnabled ? ArmyProgressionRuntime.ActiveDirective : DrillDirective.None;
        internal WarChapter? War;
        internal int NativeResult, Ending, GameOver;
        internal long TurnCount;
        internal List<CommanderParticipation> Participants = new();
        internal bool CommanderRouted, AlliesRemain, FortVictory;
        internal readonly Drill SelectedDrill = drill;
        internal readonly SkirmishSpec? Skirmish = TrainingWar.Skirmish(drill);
        internal readonly sbyte[]? OriginalSubToLeader = game.war_data?.sub_to_leader?.ToArray();
        internal readonly byte WarNumber = NativeWarFor(drill);
        internal bool ScenarioReady, ScenarioEnded, ScenarioEarned;
        internal SkirmishDecision ScenarioDecision = SkirmishDecision.Native;
        internal bool Committed, Destroyed;
        internal int Result, SaveCalls;
    }

    // protectedSession owns the campaign save fence from arming until a verified
    // return (or a native load). While it is set, campaign saves are refused.
    static Session? current, protectedSession;
    static bool requested, faulted, faultNoticePending, refusalLogged;
    internal const string SaveLockMessage = "Training could not be verified. Saving is disabled until you load a save.";
    static Drill requestedDrill;
    static bool requestedVeteran;
    internal static bool Active => current is { Committed: true };
    internal static bool HasTransitionHarness => StockWarTransitionTrace.Enabled && !Application.isBatchMode &&
        Harmony.GetPatchInfo(AccessTools.Method(typeof(SteamService), nameof(SteamService.GetAppInstallDir)))?
            .Prefixes.Any(p => p.owner == "private.reforged.stocktrace.root") == true;
    // Defeat return is optional: without it a training defeat is an ordinary
    // Game Over, the save fence stays up and the next native load clears it.
    internal static bool NormalContractEnabled=>Plugin.Options?.EnableTrainingNormalBuild.Value==true &&
        !Application.isBatchMode && NativeWarRemix.DefinitionsVerified;
    internal static bool Enabled => Plugin.Options?.EnableTrainingWar.Value == true && (HasTransitionHarness||NormalContractEnabled);
    internal static bool Available => Enabled && !faulted && current == null && !requested &&
        Framework.Singleton<GAME_WORK>.instance?.eventFlgCHK(0xA9, 0x40) == true;

    internal static bool ChallengeAvailable => Available && Plugin.Options.EnableTrainingChallenge.Value &&
        NativeWarRemix.DefinitionsVerified;
    internal static bool FortDefenseAvailable => Available && Plugin.Options.EnableTrainingWar2.Value &&
        War2Runtime.DefinitionsVerified && Framework.Singleton<GAME_WORK>.instance?.eventFlgCHK(0xAA, 0x02) == true;
    internal static bool War3Available => Available && Plugin.Options.EnableTrainingWar3.Value &&
        TotalWarRuntime.Verified.Contains(3) && Framework.Singleton<GAME_WORK>.instance?.eventFlgCHK(0x0C, 0x80) == true;
    // War 6/13 dispatch remains unavailable until its live return and original
    // story-completion boundaries are verified. Custom contracts use 1/2/3.
    internal static bool ExtendedWarAvailable(int war) => false;
    internal static SkirmishSpec? Skirmish(Drill drill)
    {
        int index=(int)drill-(int)Drill.SkirmishCrimson;
        return index>=0&&index<Reforged2Rules.Skirmishes.Length?Reforged2Rules.Skirmishes[index]:null;
    }
    internal static byte NativeWarFor(Drill drill) => Skirmish(drill)?.BaseWarNumber ?? (drill switch
    { Drill.Standard or Drill.CommanderRout=>(byte)1, Drill.FortDefense=>2, Drill.War3=>3, Drill.War6=>6, Drill.War13=>13, _=>0 });
    internal static SkirmishSpec? ActiveSkirmish => current is { Committed: true } s ? s.Skirmish : null;
    internal static bool ChallengeActive => current is { Committed: true } s && s.WarNumber==1 &&
        (s.SelectedDrill==Drill.CommanderRout||s.Skirmish!=null);
    internal static bool VeteranActive => current is { Committed: true, Veteran: true };
    internal static bool VeteranAvailable(Drill drill)
    {
        int war=NativeWarFor(drill);
        return war is 1 or 2 or 3 && Plugin.Options.EnableTrainingVeteran.Value && Plugin.Options.EnableNativeWarAI.Value &&
            Plugin.Options.EnableWarTactics.Value && WarTacticsRuntime.Config.Enabled &&
            WarTacticsRuntime.Config.EnabledWars.Contains(war) && WarTacticsRuntime.Verified.Contains(war);
    }

    internal static bool FortDefenseActive => current is { Committed: true, WarNumber: 2 };

    internal static string Unavailable(Drill drill)
    {
        if (Plugin.Options?.EnableTrainingWar.Value!=true) return "Army Training is disabled in settings.";
        if (!HasTransitionHarness&&!NormalContractEnabled) return "Enable the experimental normal-build return contract, or use the protected training copy.";
        if (faulted && protectedSession != null) return SaveLockMessage;
        if (faulted || current != null || requested) return "A drill cannot start right now.";
        if (CastleGuildRuntime.Quest.State is GuildQuestState.Accepted or GuildQuestState.AwaitingReport)
            return "Settle your Hunt contract first.";
        if (!Available) return "Complete the original War 1 first.";
        if(Skirmish(drill) is {} spec)
        {
            if(!SkirmishRules.Valid(spec))return "This contract does not match a supported battlefield objective.";
            return spec.BaseWarNumber switch
            {
                1 when !ChallengeAvailable => "Requires Commander Rout and verified War 1 formations.",
                2 when !FortDefenseAvailable => "Complete original War 2 and enable Fort Defense first.",
                3 when !War3Available => "Complete original War 3 and enable War 3 Training first.",
                1 or 2 or 3 => "", _ => "This native return path is not yet supported."
            };
        }
        return drill switch
        {
            Drill.Standard => "",
            Drill.FortDefense when !Plugin.Options.EnableTrainingWar2.Value => "Fort Defense is disabled.",
            Drill.FortDefense when !FortDefenseAvailable => "Requires completed War 2 and its original battlefield.",
            Drill.CommanderRout when !ChallengeAvailable => "Requires an enabled drill and verified War 1 formations.",
            Drill.War3 when !Plugin.Options.EnableTrainingWar3.Value => "War 3 Training is disabled.",
            Drill.War3 when !War3Available => "Requires completed War 3 and its original battlefield.",
            Drill.War6 when !Plugin.Options.EnableTrainingExtendedWars.Value => "Extended war drills are disabled in settings.",
            Drill.War6 when !ExtendedWarAvailable(6) => "War 6 training needs a verified story-completion and field-return contract.",
            Drill.War13 when !Plugin.Options.EnableTrainingExtendedWars.Value => "Extended war drills are disabled in settings.",
            Drill.War13 when !ExtendedWarAvailable(13) => "War 13 training needs a verified story-completion and field-return contract.",
            Drill.FortDefense or Drill.CommanderRout or Drill.War3 => "",
            _ => "This drill is unavailable."
        };
    }

    internal static bool Request(Drill drill, bool veteran)
    {
        string reason = Unavailable(drill);
        if (reason.Length == 0 && veteran && !VeteranAvailable(drill)) reason = "Veteran tactics are unavailable.";
        if (reason.Length != 0)
        {
            CastleGuildRuntime.Status = reason;
            return false;
        }
        requested = true;
        requestedDrill = drill;
        requestedVeteran = veteran;
        CastleGuildRuntime.TrainingFeedback("Assembling the training squads.");
        return true;
    }

    static Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte>[] ReadFlags(GAME_WORK game) =>
        [game.chara_flag, game.town_flag, game.event_flag, game.scpoi_flag, game.t_box_flag];

    static string[] Serialize(GAME_WORK game) =>
        [LitJson.JsonMapper.ToJson(game.game_data), LitJson.JsonMapper.ToJson(game.war_data),
         LitJson.JsonMapper.ToJson(game.chara_data), LitJson.JsonMapper.ToJson(game.party_data)];

    static EVENT_HUMAN? Player(EVENTCON events) =>
        events.ehuman is { Count: > 0 } actors ? actors[0] : null;

    static bool Owns(Session session, MACHICON field)
    {
        var game = Framework.Singleton<GAME_WORK>.instance;
        return session.Epoch == NativeWarBoundary.Epoch && game?.Pointer == session.Game.Pointer &&
            game.sys_work?.Pointer == session.System.Pointer && field.Pointer == session.Field.Pointer &&
            session.System.mcon?.Pointer == field.Pointer;
    }

    static void SetFlags(GAME_WORK game,Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte>[] flags)
    {game.chara_flag=flags[0];game.town_flag=flags[1];game.event_flag=flags[2];game.scpoi_flag=flags[3];game.t_box_flag=flags[4];}
    static void ForkFlags(Session session)
    {
        if(!session.NormalContract)return;
        if(session.OriginalFlags.Any(a=>a==null||a.Length==0||a.Length>4096))throw new InvalidOperationException("Incomplete training flag ownership.");
        session.PrivateFlags=session.OriginalFlags.Select(a=>new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte>(a.ToArray())).ToArray();
        protectedSession=session;
        refusalLogged=false;
        SetFlags(session.Game,session.PrivateFlags);
    }
    // Reinstalls the original arrays. Returns false if they are not ours to
    // restore (a load replaced them) or if anything wrote past the fork; in the
    // latter case the snapshot values are copied back too.
    static bool RestoreFlags(Session session)
    {
        if(!session.NormalContract)return true;
        if(Framework.Singleton<GAME_WORK>.instance?.Pointer!=session.Game.Pointer||session.Epoch!=NativeWarBoundary.Epoch||
           session.PrivateFlags==null||!ReadFlags(session.Game).Select((a,i)=>a.Pointer==session.PrivateFlags[i].Pointer).All(x=>x))return false;
        bool unchanged=session.OriginalFlags.Select((a,i)=>a.ToArray().SequenceEqual(session.Flags[i])).All(x=>x);
        if(!unchanged)
            for(int i=0;i<session.OriginalFlags.Length;i++)
                for(int j=0;j<session.OriginalFlags[i].Length;j++)session.OriginalFlags[i][j]=session.Flags[i][j];
        SetFlags(session.Game,session.OriginalFlags);session.PrivateFlags=null;
        return unchanged;
    }

    // Keeps the save fence up after a fault. The player is told on the next idle
    // field tick and on every refused save; refusals themselves log once.
    static void LockSaves(string reason)
    {
        faulted=true;
        if(protectedSession==null)return;
        Plugin.Logger.LogWarning($"Training {protectedSession.Identity}: campaign saving locked until a native load ({reason}).");
        faultNoticePending=true;
    }

    static void Reject(string reason)
    {
        Plugin.Logger.LogWarning("Training war stopped. " + reason);
        CastleGuildRuntime.TrainingFeedback(reason);
        requested = false;
        faulted |= current is { Committed: true };
        if(current is {NormalContract:true} owner)
        {
            // A running war may still use the private arrays; WarEnd restores them.
            if(owner.Committed&&!owner.Destroyed){LockSaves(reason);return;}
            if(owner.PrivateFlags!=null&&!RestoreFlags(owner))faulted=true;
            if(!owner.Committed&&!faulted)protectedSession=null;
            else LockSaves(reason);
        }
        current = null;
    }

    internal static void FieldTick(MACHICON field)
    {
        // A genuine New Game can replace the campaign without loading a slot.
        // Reuse the existing data/party/flag ownership proof, never a title name.
        if(current!=null||protectedSession!=null)NativeLoadCompleted();
        if(faultNoticePending&&field._mstep==20)
        {
            faultNoticePending=false;
            CastleGuildRuntime.TrainingFeedback(SaveLockMessage);
        }
        if (!requested && current == null) return;
        // Eligibility guards admission. Once committed, teardown must still
        // restore the field even if the option or external guard changes.
        if (current is not {Committed:true} && !Enabled)
        {
            if (current!=null) G2_BACK.FilterBlackIn(2,15);
            Reject("Training prerequisites changed before the battle.");
            return;
        }
        try
        {
            if (requested)
            {
                if (!CastleGuildRuntime.Idle || CastleGuildRuntime.Modal ||
                    CastleGuildRuntime.Owner?.Pointer != field.Pointer)
                {
                    Reject("Castle field is no longer idle.");
                    return;
                }
                if (CastleGuildRuntime.ReleaseFence) return;

                requested = false;
                var game = Framework.Singleton<GAME_WORK>.instance;
                var system = game?.sys_work;
                var events = field.econ;
                if (game == null || system == null || events == null || system.mcon?.Pointer != field.Pointer ||
                    Player(events) is not {} player || !CastleGuildRuntime.Near ||
                    system.game_mode != 1 || system.game_step?[1] != 1 || system.filter_timer != 0 ||
                    !game.eventFlgCHK(0xA9, 0x40))
                {
                    Reject("Castle field did not match the training prerequisites.");
                    return;
                }

                byte requestedWar=NativeWarFor(requestedDrill);
                bool originalComplete=requestedWar switch
                { 1=>game.eventFlgCHK(0xA9,0x40),2=>game.eventFlgCHK(0xAA,0x02),3=>game.eventFlgCHK(0x0C,0x80),_=>false };
                bool source=requestedWar switch
                { 1=>NativeWarRemix.AuditDefinitions(),2=>War2Runtime.Audit(),3=>TotalWarRuntime.Audit(3),_=>false };
                if(!originalComplete||!source||!Plugin.CheckCompatibility()||
                    ((requestedVeteran||Skirmish(requestedDrill)!=null)&&!WarTacticsRuntime.Audit(requestedWar)))
                {
                    Reject("The selected battlefield's original completion, roster or script audit no longer matches.");
                    return;
                }

                if(!Plugin.CheckCompatibility()||system.now_save!=0)throw new InvalidOperationException("Training compatibility/save boundary changed.");
                current = new Session(game, system, field, events, player, requestedDrill, requestedVeteran);
                ForkFlags(current);
                G2_BACK.FilterSetRGB(255, 0);
                G2_BACK.FilterBlackOut(2, 15, false);
                return;
            }

            var session = current!;
            if (!session.Committed)
            {
                if (!Owns(session, field) || !CastleGuildRuntime.Idle ||
                    field.econ?.Pointer != session.Events.Pointer ||
                    field.ano != session.Area || field.vno != session.Town || field.mno != session.Map ||
                    Player(session.Events) is not {} livePlayer || livePlayer.x.ss.inte != session.X || livePlayer.y.ss.inte != session.Y ||
                    session.SaveCalls != 0 || Time.frameCount - session.FadeFrame > 180)
                {
                    G2_BACK.FilterBlackIn(2, 15);
                    Reject("Field changed while preparing training.");
                    return;
                }
                if (session.System.filter_timer != 0 || session.Events.EventWindowChk() != 0) return;

                StockWarTransitionTrace.Record("Training.Before", begin: true);
                session.Committed = true;
                field._mstep = 45;
                session.System.war_no = session.WarNumber;
                field.ano = session.Area;
                field.vno = session.Town;
                field.mno = session.Map;
                field.memtyp = session.Memory;
                field.px = session.X;
                field.py = session.Y;
                session.Events.EventGameWorkSet(field);
                OldSrcBase.SD_call(15, null);
                Plugin.Logger.LogInfo($"Training War {session.WarNumber} handed to MachiMain step 45. Return position {session.X},{session.Y}. Drill={session.SelectedDrill}, veteran={session.Veteran}.");
                return;
            }

            if (!session.Destroyed) return;
            if (session.Result != 1 || !Owns(session, field) || field._mstep != 48 ||
                field.econ != null || session.System.game_mode != 1 || session.SaveCalls != 0)
            {
                Reject("Return boundary did not match the armed training session.");
                return;
            }

            var flags = ReadFlags(session.Game);
            if (flags.Where((a, i) => a == null || a.Length != session.Flags[i].Length).Any())
            {
                Reject("Campaign flag storage changed during training.");
                return;
            }
            if(session.NormalContract)
            {
                if(!RestoreFlags(session))throw new InvalidOperationException("Training original flag references changed.");
                flags=ReadFlags(session.Game);
            }
            else for (int i = 0; i < flags.Length; i++)
                for (int j = 0; j < flags[i].Length; j++) flags[i][j] = session.Flags[i][j];

            bool equal = flags.Select((a, i) => a.ToArray().SequenceEqual(session.Flags[i])).All(x => x);
            // Restore campaign subcommander table if the war scenario touched it during a drill.
            if (session.OriginalSubToLeader != null && session.Game.war_data?.sub_to_leader is {} liveSub &&
                liveSub.Length == session.OriginalSubToLeader.Length)
            {
                for (int i = 0; i < liveSub.Length; i++) liveSub[i] = session.OriginalSubToLeader[i];
            }
            var after = Serialize(session.Game);
            string[] names = ["game_data", "war_data", "chara_data", "party_data"];
            var diff = new List<string>();
            for (int i = 0; i < names.Length; i++)
            {
                using var beforeJson = JsonDocument.Parse(session.Data[i]);
                using var afterJson = JsonDocument.Parse(after[i]);
                Compare(beforeJson.RootElement, afterJson.RootElement, names[i], diff);
            }
            Plugin.Logger.LogInfo($"Training War {session.WarNumber} return prefix. Flags equal={equal}, save calls={session.SaveCalls}.");
            Plugin.Logger.LogInfo($"Training War {session.WarNumber} data differences: " + JsonSerializer.Serialize(diff));
            var destination = session.Game.game_data.deru_pos;
            bool destinationMatches = MachiLoader.GetMachiID(session.Area, session.Town)==session.MapId &&
                CastleGuildRuntime.Audit.SupportedIndices.Contains(session.Map) &&
                destination is { Length: >= 2 } &&
                destination[0] == session.X && destination[1] == session.Y;
            faulted = !equal || !destinationMatches || diff.Count >= 256 ||
                diff.Any(path => !ExpectedDifference(path)) || session.Game.party_data.Pointer != session.PartyOwner;
            Plugin.Logger.LogInfo($"Training War {session.WarNumber} destination matches={destinationMatches}, repeat available={!faulted}.");
            // Consume before crediting, so a repeated field tick can never pay twice.
            current = null;
            if (!faulted)
            {
                try { Finish(session); }
                catch (Exception exception)
                {
                    faulted = true;
                    Plugin.Logger.LogWarning("Training reward status could not be confirmed. " + exception.Message);
                }
            }
            if (session.NormalContract && protectedSession == session)
            {
                // The live campaign now equals the verified restored state, so
                // there is nothing left to protect: lift the fence here.
                if (faulted) LockSaves("return verification failed");
                else
                {
                    protectedSession = null;
                    Plugin.Logger.LogInfo($"Training {session.Identity}: verified return; campaign saving restored.");
                }
            }
        }
        catch (Exception exception) { Reject(exception.Message); }
    }

    static void Finish(Session session)
    {
        int reward = TrainingResultRules.VictoryPotch(session.WarNumber, session.Veteran,
            session.NativeResult, session.Ending, session.GameOver, session.CommanderRouted,
            session.AlliesRemain, session.FortVictory);
        if(session.Skirmish is {} spec)
            reward = session.ScenarioReady && session.ScenarioEarned && session.NativeResult==1 && session.GameOver==0 &&
                session.AlliesRemain && session.Ending==(session.WarNumber==2?4:1)
                ? SkirmishRules.BaseReward(spec,session.Veteran) : 0;
        if (reward > 0 && ArmyProgressionRuntime.DirectivesEnabled)
            reward = ArmyProgressionRules.AdjustedPotch(reward, session.Directive, session.TurnCount);
        uint before = session.Game.party_data.gold;
        if (reward > 0 && Plugin.Options.EnableTrainingRewards.Value)
            G2_SYS.G2_party_gold(1, reward);
        long credited = (long)session.Game.party_data.gold - before;

        XpAwardSummary xpSummary = default;
        int commendations = 0;
        if (reward > 0)
        {
            xpSummary = ArmyProgressionRuntime.RecordTrainingVictory(session.Participants, session.Veteran, session.Directive, session.TurnCount);
            commendations = session.Skirmish != null ? session.Skirmish.Commendations : (session.Veteran ? 2 : 1);
            if (ArmyProgressionRuntime.ActiveMutator != WarMutator.Standard) commendations++;
            ArmyProgressionRuntime.AwardCommendations(commendations);
            if(session.Skirmish is {} contract)
                ArmyProgressionRuntime.RecordSkirmishVictory(contract.Id,session.TurnCount,session.Veteran);
        }

        string xpNote = xpSummary.CommandersUpdated > 0
            ? $" +{xpSummary.LeaderXp} XP" + (xpSummary.RanksGained > 0 ? $" ({xpSummary.RanksGained} promoted!)" : "")
            : "";
        string commNote = commendations > 0 ? $" +{commendations} Commendation(s)." : "";

        string message = session.NativeResult == 2 || session.GameOver != 0
            ? "Training defeat. Your troops have returned to the castle."
            : reward == 0 ? session.Skirmish!=null?"Exercise ended without its objective. No training spoils awarded.":"Drill complete. Route the enemy commander to earn Potch."
            : credited > 0 ? $"Victory! +{credited:N0} Potch.{xpNote}{commNote}"
            : Plugin.Options.EnableTrainingRewards.Value ? $"Victory! Purse full.{xpNote}{commNote}"
            : $"Victory!{xpNote}{commNote}";
        CastleGuildRuntime.TrainingFeedback(message);
        Plugin.Logger.LogInfo($"Training War {session.WarNumber} receipt: ending={session.Ending}, gameOver={session.GameOver}, commanderRouted={session.CommanderRouted}, alliesRemain={session.AlliesRemain}, fortVictory={session.FortVictory}, directive={session.Directive}, turns={session.TurnCount}, earned={reward}, credited={credited}, xpUpdated={xpSummary.CommandersUpdated}.");
    }

    internal static string ScenarioObjective => ActiveSkirmish is {} s ? SkirmishRules.ObjectiveText(s) : "";
    internal static string ScenarioProgress => current is { Committed:true, Skirmish:not null } s && s.ScenarioReady
        ? SkirmishRules.Progress(s.Skirmish,war_sys.turn,War2Runtime.States()) : "";

    internal static void BeginScenario()
    {
        if(current is not { Committed:true, Destroyed:false, Skirmish:not null, War:not null } s)return;
        var spec=s.Skirmish;
        if(!SkirmishRules.Valid(spec)||!Owns(s,s.Field)||s.System.game_mode!=5||war_h.g_w_war_no!=s.WarNumber||
            war_h.g_w_map_no!=war_h.war2map[s.WarNumber]||!Plugin.CheckCompatibility())return;
        bool verified=s.WarNumber switch
        {
            1=>NativeWarRemix.Active,
            2=>War2Runtime.Ready,
            3=>TotalWarRuntime.Verified.Contains(3)&&TotalWarRuntime.Audit(3)&&
                w_unit.GetUnitChara(1,0,0)==61&&w_chara.chara(61)?.name==143&&w_chara.GetCharaZenmetu(61)==0,
            _=>false
        };
        if(!verified||!WarTacticsRuntime.Audit(s.WarNumber))return;
        s.ScenarioReady=true;
        Plugin.Logger.LogInfo($"Training contract {spec.Id}: original War {s.WarNumber}, objective={spec.Objective}, AI={spec.Personality}, deadline={spec.MaximumTurn}. Original endings and campaign fence retained.");
    }
    internal static void AssignScenarioControls()
    {
        if(current is { Committed:true, ScenarioReady:false, Skirmish:not null })BeginScenario();
        if(current is not { Committed:true, Destroyed:false, ScenarioReady:true, Skirmish:not null } s||
            !Owns(s,s.Field)||s.System.game_mode!=5||war_h.g_w_war_no!=s.WarNumber||
            w_unit.unit is not { Length:2 } rows||rows[0] is not { Length:15 } allies)return;
        for(int i=0;i<allies.Length;i++)
            if(allies[i] is { flag:1 } u&&u.control!=war_h.CONTROL_PLAYER)
                w_unit.SetUnitControl(0,i,war_h.CONTROL_PLAYER);
    }
    internal static bool CheckScenarioOutcome(ref int result)
    {
        if(current is not { Committed:true, Destroyed:false, ScenarioReady:true, Skirmish:not null, War:not null } s||
            !Owns(s,s.Field)||s.System.game_mode!=5||war_h.g_w_war_no!=s.WarNumber||
            war_h.g_w_map_no!=war_h.war2map[s.WarNumber]||war_sys.game_over_flag!=0)return true;
        if(s.ScenarioEnded){result=-1;return false;}
        var decision=SkirmishRules.Decide(s.Skirmish,war_sys.turn,War2Runtime.States());
        if(decision==SkirmishDecision.Native)return true;
        s.TurnCount=war_sys.turn;s.ScenarioDecision=decision;
        if(decision==SkirmishDecision.Continue){result=0;return false;}
        if(!s.ScenarioEnded)
        {
            s.ScenarioEnded=true;s.ScenarioEarned=decision==SkirmishDecision.Victory;
            // These are the audited original common loss/normal return endings,
            // consumed by native warmain, interpreter, callbacks and WarChapter.
            // War 2's native allied loss returns without Game Over.
            war_sys.end_event_no=decision==SkirmishDecision.Defeat
                ?s.WarNumber==2?(byte)1:(byte)3:s.WarNumber==2?(byte)4:(byte)1;
            if(decision==SkirmishDecision.Defeat&&s.WarNumber!=2)war_sys.game_over_flag=-1;
            Plugin.Logger.LogInfo($"Training contract {s.Skirmish.Id}: {decision} at turn {s.TurnCount}; native ending {war_sys.end_event_no}.");
        }
        result=-1;return false;
    }
    [HarmonyPatch(typeof(w_battle),nameof(w_battle.InitBattle))]
    static class ScenarioInitialization
    { [HarmonyPostfix,HarmonyPriority(Priority.Last)]static void Postfix()=>BeginScenario(); }
    [HarmonyPatch(typeof(w_battle),nameof(w_battle.CheckControlStepCheck))]
    static class ScenarioPlayerControls
    { [HarmonyPrefix,HarmonyPriority(Priority.Last)]static void Prefix()=>AssignScenarioControls(); }
    [HarmonyPatch(typeof(w_syouha),nameof(w_syouha.CheckSyouhai))]
    static class ScenarioOutcome
    { [HarmonyPrefix,HarmonyPriority(Priority.First)]static bool Prefix(ref int __result)=>CheckScenarioOutcome(ref __result); }

    // Read the original outcome at the decision point, before ending scripts can clear the roster.
    [HarmonyPatch(typeof(w_syouha), nameof(w_syouha.CheckSyouhai))]
    static class OutcomeWitness
    {
        [HarmonyPostfix, HarmonyPriority(Priority.Last)]
        static void Postfix(int __result)
        {
            if (__result != -1 || current is not { Committed: true, War: not null } session ||
                session.System.game_mode != 5 || war_h.g_w_war_no != session.WarNumber ||
                w_unit.unit is not { Length: 2 } units || units[0] is not { Length: 15 } allies ||
                units[1] is not { Length: 15 } enemies)
                return;

            session.CommanderRouted = enemies[0]?.flag == 2;
            session.AlliesRemain = allies.Any(unit => unit?.flag == 1);
            session.FortVictory = War2Runtime.Outcome == War2Outcome.TacticalVictory;
            session.Ending = war_sys.end_event_no;
            session.GameOver = war_sys.game_over_flag;
            session.TurnCount = war_sys.turn;
            if (ArmyProgressionRuntime.Enabled || ArmyProgressionRuntime.SynergyEnabled)
                session.Participants = ArmyProgressionRuntime.CaptureAlliedParticipants();
        }
    }

    static bool ExpectedDifference(string path) =>
        path is "game_data.deru_pos[0]" or "game_data.deru_pos[1]" or "game_data.hon_time" or "game_data.hon_time2" ||
        System.Text.RegularExpressions.Regex.IsMatch(path,
            @"\Agame_data\.(play_time\[\d+\]|event_time\[\d+\]\[[12]\])\z",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    static void Compare(JsonElement before, JsonElement after, string path, List<string> diff)
    {
        if (diff.Count >= 256 || before.GetRawText() == after.GetRawText()) return;
        if (before.ValueKind == JsonValueKind.Object && after.ValueKind == JsonValueKind.Object)
        {
            foreach (var item in before.EnumerateObject())
            {
                if (after.TryGetProperty(item.Name, out var value)) Compare(item.Value, value, path + "." + item.Name, diff);
                else if (diff.Count < 256) diff.Add(path + "." + item.Name);
            }
            foreach (var item in after.EnumerateObject())
                if (!before.TryGetProperty(item.Name, out _) && diff.Count < 256) diff.Add(path + "." + item.Name);
            return;
        }
        if (before.ValueKind == JsonValueKind.Array && after.ValueKind == JsonValueKind.Array &&
            before.GetArrayLength() == after.GetArrayLength())
        {
            for (int i = 0; i < before.GetArrayLength() && diff.Count < 256; i++)
                Compare(before[i], after[i], path + "[" + i + "]", diff);
            return;
        }
        diff.Add(path);
    }

    [HarmonyPatch(typeof(MACHICON), nameof(MACHICON.MachiMain))]
    static class FieldHook
    {
        [HarmonyPrefix] static void Prefix(MACHICON __instance) => FieldTick(__instance);
    }

    [HarmonyPatch(typeof(WarChapter), nameof(WarChapter.Start))]
    static class WarStart
    {
        [HarmonyPrefix] static void Prefix(WarChapter __instance)
        {
            if (current is not { Committed: true } session) return;
            if (session.War != null || session.System.game_mode != 5 || session.System.war_no != session.WarNumber)
                Reject("Unexpected war chapter start.");
            else session.War = __instance;
        }
    }

    [HarmonyPatch(typeof(WarChapter), nameof(WarChapter.Update))]
    static class WarUpdate
    {
        [HarmonyPostfix, HarmonyPriority(Priority.Last)]
        static void Postfix(WarChapter __instance, ref int __result)
        {
            if (__result == 0 || current is not {} session || session.War?.Pointer != __instance.Pointer) return;

            int nativeResult = __result;
            session.NativeResult = nativeResult;
            if (Plugin.Options.EnableTrainingDefeatReturn.Value &&
                TrainingResultRules.CanRedirectDefeat(session.WarNumber, nativeResult, session.Ending, session.GameOver) &&
                Owns(session, session.Field) && session.System.game_mode == 5 &&
                session.System.war_no == session.WarNumber && session.Field._mstep == 48 &&
                session.Field.econ == null && session.SaveCalls == 0)
                __result = 1;

            session.Result = __result;
            Plugin.Logger.LogInfo($"Training War {session.WarNumber} completed. Native result={nativeResult}, manager result={__result}.");
        }
    }

    // Training only: convert a staged permanent death into the native retreat
    // outcome the same check produces on its other branch. CheckDead's return
    // value does not depend on the staged type (verified in the native code).
    [HarmonyPatch(typeof(w_dead), nameof(w_dead.CheckDead))]
    static class CasualtyGuard
    {
        [HarmonyPostfix, HarmonyPriority(Priority.Last)]
        static void Postfix()
        {
            if (current is not { Committed: true, War: not null } session || session.System.game_mode != 5 ||
                war_h.g_w_war_no != session.WarNumber) return;
            byte staged = war_sys.sibou_flag;
            byte safe = TrainingResultRules.TrainingCasualty(staged);
            if (safe == staged) return;
            war_sys.sibou_flag = safe;
            Plugin.Logger.LogInfo($"Training War {session.WarNumber}: permanent casualty converted to retreat (force {war_sys.danmatu_force}, unit {war_sys.danmatu_unit_number}).");
        }
    }

    [HarmonyPatch(typeof(WarChapter), nameof(WarChapter.OnDestroy))]
    static class WarEnd
    {
        [HarmonyPostfix] static void Postfix(WarChapter __instance)
        {
            if (current is not { Committed: true } session) return;
            if(session.War?.Pointer!=__instance.Pointer||session.Destroyed)
            {
                // Only one chapter runs at a time, so this teardown ends the war
                // either way. Put the original arrays back; saves stay locked.
                session.Destroyed=true;
                if(session.NormalContract&&session.PrivateFlags!=null)RestoreFlags(session);
                Reject("Training teardown owner did not match the armed war.");
                return;
            }
            session.Destroyed=true;
            if(session.Result!=1)
            {
                if(session.NormalContract&&session.PrivateFlags!=null&&!RestoreFlags(session))faulted=true;
                Reject($"Training teardown observed result {session.Result}. A normal return is required.");
            }
        }
    }

    // LoadDataCore assigns freshly deserialized records and flag arrays to
    // GAME_WORK (verified in the native code), so new owners prove a real load.
    internal static void NativeLoadCompleted()
    {
        if(Framework.Singleton<GAME_WORK>.instance is not {} live)return;
        bool Fresh(Session s)=>live.game_data?.Pointer!=s.DataOwner&&live.party_data?.Pointer!=s.PartyOwner&&
            s.PrivateFlags?.All(old=>ReadFlags(live).All(now=>now.Pointer!=old.Pointer))!=false;
        if(current is {} old&&Fresh(old)){current=null;requested=false;} // Never restore old arrays over a newly loaded campaign.
        if(protectedSession is {} owner&&Fresh(owner))
        {
            protectedSession=null;faulted=false;faultNoticePending=false;requested=false;
            Plugin.Logger.LogInfo($"Training {owner.Identity}: save protection retired after a native load.");
        }
    }
    internal static bool AllowSaveIntent()
    {
        if(protectedSession is not {} s)return true;
        if(!refusalLogged){refusalLogged=true;Plugin.Logger.LogWarning($"Training {s.Identity}: campaign save refused while training owns the campaign state.");}
        if(faulted)CastleGuildRuntime.TrainingFeedback(SaveLockMessage);
        return false;
    }
    internal static bool AllowNativeSave(string path)=>!TrainingPersistenceRules.IsCampaignPath(path)||AllowSaveIntent();

    [HarmonyPatch(typeof(GSD2SaveData), nameof(GSD2SaveData.SaveFile))]
    static class SaveWitness
    {
        [HarmonyPrefix] static bool Prefix(Il2CppSystem.Action<bool, GSD2SaveData.TmpSave>? callback, ref bool __result)
        {
            // Rejected intent is not a disk write and must not invalidate an
            // otherwise intact native training return.
            if (!AllowSaveIntent())
            {
                __result=false;
                TrainingSaveFailure.Complete(callback);
                return false;
            }
            if(current is {} session) session.SaveCalls++;
            return true;
        }
    }
}
