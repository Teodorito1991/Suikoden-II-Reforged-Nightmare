using HarmonyLib;

namespace NightmareRebalance;

// Synchronous native invocation, not an invented battle/action number. Strong
// wrappers stay alive until its finalizer. Never allocate an action to obtain ID.
internal sealed class NativeActionEffects
{
    [ThreadStatic] internal static NativeActionEffects? Current;
    internal readonly BATTLE_WORK? Work;
    internal readonly BattlePlayerCharacter Actor;
    internal readonly bool Magic;
    internal readonly int Command;
    internal readonly NativeActionEffects? Previous;
    internal ACTION_DATA? Action;
    NativeActionEffects(BattlePlayerCharacter actor,bool magic,ACTION_DATA? action)
    { Actor=actor; Command=actor.c_koudou; Magic=magic; Action=action; Work=Framework.Singleton<BATTLE_WORK>.instance; Previous=Current; Current=this; }
    internal static NativeActionEffects Begin(BattlePlayerCharacter actor,bool magic,ACTION_DATA? action=null) => new(actor,magic,action);
    internal static bool TryKey(BATTLE_WORK? work,PM_DATA actor,PM_DATA? target,bool magic,out NativeEffectKey key)
    {
        key=default;
        var scope=Current;
        if(scope?.Action==null || scope.Previous!=null || target==null || work==null || !Combat.Matches(work) ||
           scope.Work?.Pointer!=work.Pointer || scope.Actor.Pointer!=actor.Pointer || scope.Actor.c_koudou!=scope.Command || scope.Magic!=magic ||
           work.pm_data==null || !work.pm_data.Any(p=>p?.Pointer==actor.Pointer) || !work.pm_data.Any(p=>p?.Pointer==target.Pointer)) return false;
        key=new(work.Pointer,scope.Action.Pointer,actor.Pointer,target.Pointer,work.battle_kaisuu,magic);
        return true;
    }
    internal void ObserveAction(ACTION_DATA? action)
    {
        if(Action!=null && Action.Pointer!=action?.Pointer) ClearPending();
        Action=action;
    }
    void ClearPending()
    {
        if(Work==null || Action==null || Previous!=null)return;
        Reforged2Runtime.DiscardActionEffects(Work.Pointer,Action.Pointer,Actor.Pointer);
        NightmareReworkRuntime.DiscardActionEffects(Work.Pointer,Action.Pointer,Actor.Pointer);
    }
    internal void End() {ClearPending();Current=Previous;NativeIntegrationEvidence.ScopeEnded();}
}

[HarmonyPatch(typeof(PM_DATA),nameof(PM_DATA.GetActionData))]
internal static class NativeAllocatedActionWitness
{
    [HarmonyPostfix] static void Postfix(PM_DATA __instance,ACTION_DATA __result)
    {
        if(NativeActionEffects.Current is {Magic:true} scope && scope.Actor.Pointer==__instance.Pointer)
            scope.ObserveAction(__result);
    }
}
