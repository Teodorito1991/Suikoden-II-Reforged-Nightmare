using System.Reflection;
using BepInEx;

namespace NightmareRebalance;

internal static class SindarPortalRuntime
{
    static readonly PortalVisitRules rules = new();
    static GAME_WORK? game;
    static SYS_WORK? system;
    static MACHICON? owner;
    static EVENTCON? queuedEvents;
    static MACHIDAT? queuedMap;
    static IntPtr party;
    static NativeMapDestination home, target;
    static int refusedIntents, refusedWrites;
    internal static bool SaveBlocked => rules.BlocksSave;
    internal static bool TransitionPending => rules.TransitionPending;
    internal static PortalVisitPhase Phase => rules.Phase;
    internal static void SaveRefused(bool intent) { if (rules.BlocksSave) { if (intent) refusedIntents++; else refusedWrites++; } }

    // Only a marked copied campaign runtime can offer the integration candidate.
    // The normal-installation scene gate and all actor admission stay closed.
    internal static bool IntegrationAllowed
    {
        get
        {
            try
            {
                if (!Environment.GetCommandLineArgs().Contains("--reforged-sindar-guild-integration") ||
                    !Environment.GetCommandLineArgs().Contains("--reforged-private-hall-stock") ||
                    !Path.GetFullPath(Paths.GameRootPath).EndsWith(Path.Combine("github-private-staging", "isolated-game"), StringComparison.OrdinalIgnoreCase) ||
                    !File.Exists(Path.Combine(Paths.GameRootPath, "PRIVATE_HALL_COPY_ARMED")) ||
                    Plugin.Options.RunCombatSelfTest.Value || Plugin.Options.RunNativeWarSelfTest.Value) return false;
                var guard = AppDomain.CurrentDomain.GetAssemblies().SingleOrDefault(a => a.GetName().Name == "HallCampaignGuard")?.GetType("HallGuard");
                return guard?.GetMethod("FirstContactIsolated", BindingFlags.Static | BindingFlags.NonPublic)?.Invoke(null, null) is true;
            }
            catch { return false; }
        }
    }
    internal static bool Available => IntegrationAllowed && WalkableDungeonRuntime.ExperimentalWarpEnabled &&
        CastleGuildRuntime.Compatible && !rules.BlocksSave;

    internal static bool QueueEntry(out string feedback)
    {
        feedback = "The Sindar entrance is unavailable.";
        var g = Framework.Singleton<GAME_WORK>.instance;
        var s = g?.sys_work; var m = s?.mcon;
        if (!Available || !CastleGuildRuntime.Context || g?.game_data == null || s == null || m?.econ is not {} e ||
            CastleGuildRuntime.Owner?.Pointer != m.Pointer || CastleGuildRuntime.Field?.Pointer != e.Pointer ||
            CastleGuildRuntime.Copy?.Pointer != m.mdat?.Pointer || m.ano != 10 || m.vno != 6 || m.mno != 3 ||
            TrainingWar.Active || HallLucaSession.Active || HuntAccess.Ticket.Armed || Combat.State != null ||
            WarRuntime.Active || !NativeIdle(s, m, e) || e.ehuman is not { Count: > 0 } humans || humans[0] is not {} player)
            return false;
        NativeMapDestination arrival;
        try { arrival = NativeFieldMapChange.DefaultArrival(2, 11); }
        catch (Exception error) { feedback = "Sindar arrival unavailable: " + error.Message; return false; }
        if (MachiLoader.GetMachiID(arrival.Area, arrival.Town) != "vc12" || !rules.QueueEntry(true)) return false;
        game = g; system = s; owner = m; party = g.party_data.Pointer;
        refusedIntents = refusedWrites = 0;
        queuedEvents = e; queuedMap = m.mdat;
        home = new(m.ano, m.vno, m.mno, player.x.ss.inte, player.y.ss.inte);
        target = arrival;
        feedback = "The portal is ready. Close the dialogue to depart.";
        Record("entry queued; save fence armed");
        return true;
    }

    internal static bool QueueReturn(out string feedback)
    {
        feedback = "The return portal is unavailable.";
        var e = owner?.econ;
        if (!IntegrationAllowed || e == null || !SameOwner() || owner == null || system == null ||
            Combat.State != null || WarRuntime.Active || TrainingWar.Active || HallLucaSession.Active ||
            !NativeIdle(system, owner, e) || !At(target) || !WalkableDungeonRuntime.SourceMatchesDestination(owner) ||
            !rules.QueueReturn(rules.Session, true)) return false;
        queuedEvents = e; queuedMap = owner.mdat;
        feedback = "Returning to Dunan Castle.";
        Record("return queued");
        return true;
    }

    static bool SameOwner() => game != null && system != null && owner != null &&
        Framework.Singleton<GAME_WORK>.instance?.Pointer == game.Pointer && game.sys_work?.Pointer == system.Pointer &&
        system.mcon?.Pointer == owner.Pointer && game.party_data?.Pointer == party;
    static bool At(NativeMapDestination d) => owner?.ano == d.Area && owner.vno == d.Town && owner.mno == d.Variant;
    static bool NativeIdle(SYS_WORK s, MACHICON m, EVENTCON e) =>
        s.game_mode == 1 && s.now_save == 0 && m._mstep == 20 && m.ctyp == 0 && m.loadw != 0 &&
        m.econ?.Pointer == e.Pointer && m.mdat != null && e.mdat?.Pointer == m.mdat.Pointer && e.mstep == 2 &&
        !EVENTCON.noScriptRunning && e.coml != null && e.coml.All(c => c == null || c.flg == 0) &&
        e.ehuman is { Count: > 0 } humans && humans[0] != null && !HuntGuildRuntime.PartyMenuOpen &&
        WindowManager.instance != null && !WindowManager.instance.IsUseMessageWindow && !WindowManager.instance.IsOpenCommonDialogWindow();
    static bool Released => !CastleGuildRuntime.Modal && !CastleGuildRuntime.ReleaseFence &&
        !CastleGuildRuntime.Dialogue.Active && !HuntGuildRuntime.Visible &&
        (!GRInputManager.IsInstantiated || GRInputManager.Instance.keys == null ||
            new[] { GRInputManager.Type.Decide, GRInputManager.Type.Cancel }.All(t =>
                !GRInputManager.Instance.keys.TryGetValue(t, out var k) || k == null || !k.press));

    // Runs inside the existing EventMain hook after the Guild has released input.
    // False skips that obsolete source interpreter after a native change request.
    internal static bool Tick(EVENTCON e)
    {
        if (!rules.BlocksSave || rules.Phase == PortalVisitPhase.Faulted) return true;
        try
        {
            if (!SameOwner())
            {
                if (!rules.CancelQueued(rules.Session)) rules.Fault(rules.Session);
                Record("owner changed; request rejected or fault retained"); return true;
            }
            if (owner!.econ?.Pointer != e.Pointer) return true;
            if (rules.Phase is PortalVisitPhase.EntryQueued or PortalVisitPhase.ReturnQueued)
            {
                if (queuedEvents?.Pointer != e.Pointer || queuedMap?.Pointer != owner.mdat?.Pointer || !IntegrationAllowed ||
                    (rules.Phase == PortalVisitPhase.EntryQueued && !WalkableDungeonRuntime.ExperimentalWarpEnabled) ||
                    Combat.State != null || WarRuntime.Active || !NativeIdle(system!, owner, e))
                {
                    rules.CancelQueued(rules.Session); Record("queued request rejected before native call"); return true;
                }
                if (!Released) return true;
                bool entering = rules.Phase == PortalVisitPhase.EntryQueued;
                if (!rules.Launch(rules.Session, true, true, true)) return true;
                Record("native request " + rules.NativeRequests);
                NativeFieldMapChange.Begin(game!, owner, e, entering ? target : home);
                queuedEvents = null; queuedMap = null;
                return false;
            }
            if (rules.Phase is PortalVisitPhase.Entering or PortalVisitPhase.Returning)
            {
                bool entering = rules.Phase == PortalVisitPhase.Entering;
                bool source = entering ? WalkableDungeonRuntime.SourceMatchesDestination(owner) :
                    CastleGuildRuntime.Owner?.Pointer == owner.Pointer && CastleGuildRuntime.Field?.Pointer == e.Pointer &&
                    CastleGuildRuntime.Copy != null && CastleGuildRuntime.Copy.Pointer == owner.mdat?.Pointer && CastleGuildRuntime.Idle;
                if (rules.Settle(rules.Session, true, At(entering ? target : home), source, NativeIdle(system!, owner, e)))
                    Record(entering ? "Sindar idle; session-only return retained, saves fenced" : "castle idle; save fence released");
            }
        }
        catch (Exception error)
        {
            rules.Fault(rules.Session);
            Plugin.Logger.LogWarning("Sindar portal interrupted; reload before saving: " + error.Message);
        }
        return true;
    }
    internal static void ResetAfterLoad()
    {
        rules.ResetAfterNativeLoad(); game = null; system = null; owner = null; queuedEvents = null; queuedMap = null; party = IntPtr.Zero;
    }
    static void Record(string stage) => Plugin.Logger.LogInfo($"Sindar portal session {rules.Session}: {stage}; phase={rules.Phase}; saveFence={rules.BlocksSave}.");
    internal static object Snapshot() => new { rules.Session, Phase = rules.Phase.ToString(), rules.BlocksSave, rules.TransitionPending, rules.NativeRequests, SameOwner = SameOwner(), RefusedIntents = refusedIntents, RefusedWrites = refusedWrites, ProductionActorsEnabled = false };
}
