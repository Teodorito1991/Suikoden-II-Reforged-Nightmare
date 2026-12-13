namespace NightmareRebalance;

internal enum ExpeditionKind { Survey, Recovery }

internal sealed class ExpeditionOrder
{
    public string Id { get; set; } = "";
    public string RegionId { get; set; } = "";
    public string RegionName { get; set; } = "";
    public string[] Tables { get; set; } = Array.Empty<string>();
    public ExpeditionKind Kind { get; set; }
    public int RequiredSpecies { get; set; } = 2;
    public int Wins { get; set; }
    public int Treasures { get; set; }
    public int Reward { get; set; }
    public string LastBattle { get; set; } = "";
    public HashSet<string> Species { get; set; } = new(StringComparer.Ordinal);
    internal bool Complete => Wins >= 3 && (Kind == ExpeditionKind.Survey ? Species.Count >= RequiredSpecies : Treasures >= 1);
    internal ExpeditionOrder Clone() => new() { Id=Id, RegionId=RegionId, RegionName=RegionName, Tables=Tables?.ToArray()??Array.Empty<string>(),Kind=Kind,RequiredSpecies=RequiredSpecies,Wins=Wins,Treasures=Treasures,Reward=Reward,LastBattle=LastBattle,Species=Species==null?new(StringComparer.Ordinal):new(Species,StringComparer.Ordinal) };
}
internal sealed class SupplyLineRecord
{
    public int Reports { get; set; }
    internal SupplyLineRecord Clone()=>new(){Reports=Reports};
}
internal sealed class ExpeditionCampaign
{
    public ExpeditionOrder? Active { get; set; }
    public Dictionary<string,SupplyLineRecord> SupplyLines { get; set; } = new(StringComparer.Ordinal);
    internal ExpeditionCampaign Clone()=>new(){Active=Active?.Clone(),SupplyLines=SupplyLines?.Where(kv=>kv.Value!=null).ToDictionary(kv=>kv.Key,kv=>kv.Value.Clone(),StringComparer.Ordinal)??new(StringComparer.Ordinal)};
}

internal static class ExpeditionRules
{
    internal static ExpeditionOrder Create(string regionId,string regionName,string[] tables,ExpeditionKind kind,int species,int tier)
    {
        if(string.IsNullOrWhiteSpace(regionId)||tables.Length==0||species<=0||!Enum.IsDefined(typeof(ExpeditionKind),kind))throw new ArgumentException("Unsupported expedition region.");
        return new(){Id=Guid.NewGuid().ToString("N"),RegionId=regionId,RegionName=regionName,Tables=tables.Distinct(StringComparer.Ordinal).ToArray(),Kind=kind,RequiredSpecies=Math.Min(2,species),Reward=2+Math.Clamp(tier,1,5)+(kind==ExpeditionKind.Recovery?1:0)};
    }
    internal static bool Victory(ExpeditionCampaign state,string orderId,string table,string battleReceipt,IEnumerable<string> defeated)
    {
        if(state.Active is not {} order||order.Id!=orderId||order.Complete||string.IsNullOrEmpty(battleReceipt)||order.LastBattle==battleReceipt||!order.Tables.Contains(table,StringComparer.Ordinal))return false;
        var species=defeated.Where(s=>!string.IsNullOrWhiteSpace(s)).Distinct(StringComparer.Ordinal).ToArray();
        if(species.Length==0)return false;
        order.LastBattle=battleReceipt;order.Wins=Math.Min(int.MaxValue-1,order.Wins)+1;
        foreach(var id in species)order.Species.Add(id);
        return true;
    }
    internal static bool Treasure(ExpeditionCampaign state,string orderId,string table)
    {
        if(state.Active is not {} order||order.Id!=orderId||order.Kind!=ExpeditionKind.Recovery||order.Treasures>=1||order.Complete||!order.Tables.Contains(table,StringComparer.Ordinal))return false;
        order.Treasures=Math.Min(int.MaxValue-1,order.Treasures)+1;return true;
    }
    internal static bool Report(ArmyLedgerState ledger)
    {
        var state=ledger.Expeditions;
        if(state?.Active is not {Complete:true} order||order.Reward<=0)return false;
        state.SupplyLines??=new(StringComparer.Ordinal);
        if(!state.SupplyLines.TryGetValue(order.RegionId,out var record)||record==null)state.SupplyLines[order.RegionId]=record=new();
        if(ledger.Commendations>int.MaxValue-order.Reward)return false;
        ledger.Commendations+=order.Reward;record.Reports=Math.Min(int.MaxValue-1,record.Reports)+1;state.Active=null;
        return true;
    }
    internal static int RequisitionCost(TreasureRarity rarity,TreasureItem item)
    {
        int floor=rarity switch{TreasureRarity.Common=>2,TreasureRarity.Uncommon=>4,TreasureRarity.Rare=>10,_=>20};
        return Math.Max(floor,Math.Max(1,item.MinimumTier)*2+(int)Math.Ceiling(item.NativeValue/2500d));
    }
}
