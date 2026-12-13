namespace NightmareRebalance;

internal static class GuildPurchaseRuntime
{
    static (int Slots,int Uses) Inventory(GAME_WORK game,int kind,int number)
    {
        var matching=game.party_data.party_item.Where(p=>p!=null&&p.item_no==number&&((p.use_cnt>>4)&7)==kind).ToArray();
        return(matching.Length,matching.Sum(p=>p.use_cnt&15));
    }
    // Also used by the private native component fixture with an owned scratch
    // GAME_WORK. Production callers still require the real Guild context below.
    internal static bool Deliver(GAME_WORK game,int kind,int number,Func<UNI_DATA,bool> sourceMatches)
    {
        if(game.ovit_data==null||game.party_data?.party_item is not {Length:30} bag||!bag.Any(p=>p!=null&&p.item_no==0))return false;
        var native=G2_SYS.G2_data_get(game.ovit_data,kind,number);
        if(native==null||!sourceMatches(native))return false;
        var before=Inventory(game,kind,number);
        G2_SYS.G2_min_item_move(game.ovit_data,native,0,0,kind,number,0,0);
        var after=Inventory(game,kind,number);
        return after.Slots>before.Slots||after.Uses>before.Uses;
    }
    internal static bool TryBuy(int kind,int number,int cost,string name,Func<UNI_DATA,bool> sourceMatches,out string feedback)
    {
        feedback="The Quartermaster is unavailable right now.";
        if(!CastleGuildRuntime.Context||Combat.State!=null||WarRuntime.Active||!Plugin.CheckCompatibility()||Framework.Singleton<GAME_WORK>.instance is not {} game||game.game_data==null||game.party_data?.party_item is not{Length:30})return false;
        if(!ArmyProgressionRuntime.TryPurchaseItem(cost,()=>Deliver(game,kind,number,sourceMatches),out feedback))return false;
        feedback=$"{name} received · -{cost} Commendations. Save normally to retain progress.";
        return true;
    }
}
