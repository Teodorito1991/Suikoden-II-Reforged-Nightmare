namespace NightmareRebalance;

// Healing is earned by committed damage, never the pre-shield/capped forecast.
internal static class CombatSustainRules
{
    // High native HP alone does not turn an admitted ordinary species into a
    // scripted boss. Owned optional boss contexts retain their existing rules.
    internal static bool IsBossCombatant(bool verifiedOrdinary, bool ownedOptionalBoss, int maxHp) =>
        ownedOptionalBoss || (!verifiedOrdinary && maxHp >= 1200);

    internal static int Lifesteal(int committedDamage, double fraction)
    {
        if (committedDamage <= 0 || !double.IsFinite(fraction) || fraction <= 0) return 0;
        return Math.Min(committedDamage, Math.Max(1, (int)Math.Round(
            committedDamage * Math.Min(1, fraction), MidpointRounding.AwayFromZero)));
    }
}

// At most one guard recovery per living defender per native turn, irrespective
// of how many enemies or reaction hits attack them. Queries never claim recovery.
internal sealed class DefendRecoveryTracker
{
    int turn = -1;
    readonly HashSet<int> recovered = new();
    internal void Clear() { turn = -1; recovered.Clear(); }
    internal bool CanRecover(int currentTurn, int slot, int committedDamage, bool guarding) =>
        currentTurn >= 0 && currentTurn >= turn && slot is >= 0 and < 6 &&
        committedDamage > 0 && guarding && (currentTurn > turn || !recovered.Contains(slot));
    internal bool TryRecover(int currentTurn, int slot, int committedDamage, bool guarding)
    {
        if (!CanRecover(currentTurn, slot, committedDamage, guarding)) return false;
        if (currentTurn > turn) { turn = currentTurn; recovered.Clear(); }
        return recovered.Add(slot);
    }
}
