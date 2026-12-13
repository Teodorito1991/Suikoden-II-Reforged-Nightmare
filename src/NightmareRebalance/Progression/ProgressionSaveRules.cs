namespace NightmareRebalance;

// Capture and completion must agree. Independent treasure tracking must not
// require opting into commander progression or cross-theater rewards.
internal static class ProgressionSaveRules
{
    internal static bool IsEnabled(bool army, bool synergy, bool treasure) => army || synergy || treasure;
    // Ledger totals use storage capacity, not an arbitrary farming ceiling.
    // Native character, inventory and currency limits are independent.
    internal static int AwardTotal(int current,int award) => (int)Math.Min(int.MaxValue,(long)Math.Max(0,current)+Math.Max(0,award));
}
