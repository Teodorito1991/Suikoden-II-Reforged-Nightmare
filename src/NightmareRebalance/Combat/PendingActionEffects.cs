namespace NightmareRebalance;

internal readonly record struct NativeEffectKey(IntPtr Work, IntPtr Action, IntPtr Actor, IntPtr Target, int Turn, bool Magic);

internal sealed class PendingActionEffects<T>
{
    readonly Dictionary<NativeEffectKey,T> values=new();
    internal int Count => values.Count;
    internal T this[NativeEffectKey key]
    {
        set
        {
            if(key.Work==IntPtr.Zero || key.Action==IntPtr.Zero || key.Actor==IntPtr.Zero || key.Target==IntPtr.Zero) return;
            if(values.Count>=512 && !values.ContainsKey(key)) return;
            values[key]=value;
        }
    }
    internal bool Remove(NativeEffectKey key,out T value) => values.Remove(key,out value!);
    internal void Clear() => values.Clear();
    internal void Discard(IntPtr work,IntPtr action,IntPtr actor)
    {
        foreach(var key in values.Keys.Where(k=>k.Work==work && k.Action==action && k.Actor==actor).ToArray()) values.Remove(key);
    }
}
