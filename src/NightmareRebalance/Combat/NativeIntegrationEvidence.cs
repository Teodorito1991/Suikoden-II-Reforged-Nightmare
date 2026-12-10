namespace NightmareRebalance;

// Bounded read-only evidence for the explicitly marked copied integration run.
// No new Harmony target and no effect on damage, native results or outcomes.
internal static class NativeIntegrationEvidence
{
    static readonly bool requested = Environment.GetCommandLineArgs().Contains("--reforged-sindar-guild-integration");
    static readonly List<object> rows = new();
    internal static void Pending(string stage, NativeEffectKey key, int damage)
    {
        if (!requested || rows.Count >= 512 || !SindarPortalRuntime.IntegrationAllowed) return;
        rows.Add(new { Stage = stage, Work = key.Work.ToInt64(), Action = key.Action.ToInt64(), Actor = key.Actor.ToInt64(),
            Target = key.Target.ToInt64(), key.Turn, key.Magic, Damage = damage });
    }
    internal static void Reaction(BATTLE_WORK w, PM_DATA actor, ACTION_DATA action, PM_DATA? target, int damage, bool magic)
    {
        if (!requested || rows.Count >= 512 || !SindarPortalRuntime.IntegrationAllowed) return;
        bool owned=actor.IsPlayer && actor.TryCast<BattlePlayerCharacter>() is {} player &&
            NativeActionEffects.TryKey(w,player,target,magic,out var key) && key.Action==action.Pointer;
        rows.Add(new { Stage = "native-reaction", Work = w.Pointer.ToInt64(), Action = action.Pointer.ToInt64(),
            Actor = actor.Pointer.ToInt64(), Target = target?.Pointer.ToInt64(), Turn = w.battle_kaisuu,
            Magic = magic, Player = actor.IsPlayer, Owned = owned, Damage = damage,
            Command = actor.c_koudou, ActionType = action.action_type,
            TargetHpAfterNative = target?.hp, Pending = Reforged2Runtime.PendingEffectCount });
    }
    internal static void ScopeEnded()
    {
        if (!requested || rows.Count >= 512 || !SindarPortalRuntime.IntegrationAllowed) return;
        rows.Add(new { Stage = "scope-cleanup", Pending = Reforged2Runtime.PendingEffectCount });
    }
    internal static object Snapshot() => new { Records = rows.ToArray(), GameplayOutcomeInjected = false };
}
