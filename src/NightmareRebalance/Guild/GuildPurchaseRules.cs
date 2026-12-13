namespace NightmareRebalance;

internal static class GuildPurchaseRules
{
    // Called under the campaign ledger lock. Debit only an accepted native item,
    // never a forecast, rejected full bag, or failed source validation.
    internal static bool Complete(ArmyLedgerState state,int cost,Func<bool> nativeDelivery)
    {
        if(cost<=0||state.Commendations<cost)return false;
        if(!nativeDelivery())return false;
        state.Commendations-=cost;return true;
    }
}
