using NightmareRebalance;
using System.Text.Json;

internal static class ExpeditionTests
{
    internal static void Run()
    {
        int checks=0;
        void Check(bool yes,string message){checks++;if(!yes)throw new Exception("Expedition: "+message);}
        var ledger=new ArmyLedgerState();var order=ExpeditionRules.Create("vg15_00","Tinto Mines",new[]{"vg15_00"},ExpeditionKind.Survey,3,4);ledger.Expeditions.Active=order;
        Check(!ExpeditionRules.Victory(ledger.Expeditions,"foreign","vg15_00","a",new[]{"zombie"}),"Foreign order cannot advance");
        Check(!ExpeditionRules.Victory(ledger.Expeditions,order.Id,"vc12_00","a",new[]{"nightmare"}),"Wrong region cannot advance");
        Check(!ExpeditionRules.Victory(ledger.Expeditions,order.Id,"vg15_00","a",Array.Empty<string>()),"No native defeated source cannot advance");
        Check(ExpeditionRules.Victory(ledger.Expeditions,order.Id,"vg15_00","a",new[]{"zombie","neclordia"}),"Eligible victory records distinct native species");
        Check(!ExpeditionRules.Victory(ledger.Expeditions,order.Id,"vg15_00","a",new[]{"zombie"})&&order.Wins==1,"Duplicate completion receipt cannot add another victory");
        Check(!ExpeditionRules.Report(ledger)&&ledger.Commendations==0,"Unfinished order cannot grant report rewards");
        ExpeditionRules.Victory(ledger.Expeditions,order.Id,"vg15_00","b",new[]{"zombie"});ExpeditionRules.Victory(ledger.Expeditions,order.Id,"vg15_00","c",new[]{"zombie"});
        Check(order.Complete&&ExpeditionRules.Report(ledger),"Three real-input victories and diversity permit report");
        Check(ledger.Commendations==6&&ledger.Expeditions.SupplyLines["vg15_00"].Reports==1,"Report grants exact earned Commendations and regional license");
        Check(!ExpeditionRules.Report(ledger)&&ledger.Commendations==6,"Duplicate report grants nothing");
        var recovery=ExpeditionRules.Create("vc12_00","Sindar Ruins",new[]{"vc12_00"},ExpeditionKind.Recovery,4,3);ledger.Expeditions.Active=recovery;
        for(int i=0;i<3;i++)ExpeditionRules.Victory(ledger.Expeditions,recovery.Id,"vc12_00",i.ToString(),new[]{"nightmare"});
        Check(!recovery.Complete,"Victories alone cannot fabricate a native treasure receipt");
        Check(!ExpeditionRules.Treasure(ledger.Expeditions,recovery.Id,"vg15_00"),"Unrelated treasure cannot advance recovery");
        Check(ExpeditionRules.Treasure(ledger.Expeditions,recovery.Id,"vc12_00")&&recovery.Complete,"Actual owned acceptance input completes recovery");
        Check(!ExpeditionRules.Treasure(ledger.Expeditions,recovery.Id,"vc12_00"),"Recovery receipt remains idempotent");
        var frozen=ledger.Clone();recovery.Tables[0]="wrong";recovery.Species.Clear();ledger.Expeditions.SupplyLines["vg15_00"].Reports=7;
        Check(frozen.Expeditions.Active!.Tables[0]=="vc12_00"&&frozen.Expeditions.Active.Species.Count>0&&frozen.Expeditions.SupplyLines["vg15_00"].Reports==1,"Snapshot deep-clones order arrays, species and licenses");
        var index=new ArmyLedgerIndex();ArmyProgressionRules.BindSnapshot(index,"PRE",new(),1,"Data1");ArmyProgressionRules.BindSnapshot(index,"POST",frozen,2,"Data2");
        var restored=ArmyProgressionRules.ParseIndex(ArmyProgressionRules.SerializeIndex(index));
        Check(ArmyProgressionRules.ResolveSnapshot(restored,"PRE").Expeditions.Active==null,"Earlier branch restores no new order");
        Check(ArmyProgressionRules.ResolveSnapshot(restored,"POST").Expeditions.Active!.Complete,"Later branch restores completed but unreported order");
        Check(ArmyProgressionRules.ResolveSnapshot(restored,"NEW").Expeditions.SupplyLines.Count==0,"Fresh campaign inherits no supply lines");
        var old=JsonSerializer.Deserialize<ArmyLedgerState>("{}")!;Check(old.Clone().Expeditions.SupplyLines.Count==0,"Old sidecar fields default empty");
        ledger.Commendations=10;int grants=0;
        Check(!GuildPurchaseRules.Complete(ledger,11,()=>{grants++;return true;})&&grants==0,"Insufficient funds never invoke native insertion");
        Check(!GuildPurchaseRules.Complete(ledger,3,()=>false)&&ledger.Commendations==10,"Native rejection/full bag cannot debit currency");
        Check(GuildPurchaseRules.Complete(ledger,3,()=>{grants++;return true;})&&grants==1&&ledger.Commendations==7,"Accepted native receipt debits once");
        Check(!GuildPurchaseRules.Complete(ledger,-1,()=>true)&&ledger.Commendations==7,"Invalid prices cannot create currency");
        foreach(var rarity in Enum.GetValues<TreasureRarity>())Check(ExpeditionRules.RequisitionCost(rarity,new(){MinimumTier=4,NativeValue=30000})>0,"Requisition has a positive native-value-backed price");
        Console.WriteLine($"PASS: Expedition & supply network {checks} rules/branch/transaction checks. Synthetic outcome inputs; no gameplay completion claim.");
    }
}
