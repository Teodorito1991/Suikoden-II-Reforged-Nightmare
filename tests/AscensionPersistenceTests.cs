using NightmareRebalance;

internal static class AscensionPersistenceTests
{
    internal static void Run()
    {
        int checks=0;
        void Check(bool yes,string message){checks++;if(!yes)throw new Exception(message);}
        for(int mask=0;mask<8;mask++)
            Check(ProgressionSaveRules.IsEnabled((mask&1)!=0,(mask&2)!=0,(mask&4)!=0)==(mask!=0),"Independent save consumers share capture/completion admission");
        var index=new ArmyLedgerIndex();IntPtr owner=(IntPtr)77;
        var old=ArmyProgressionRules.CapturePendingSaveSnapshot("gsd2/Data1","OLD",owner,new(){Commendations=3},10,4);
        Check(!ArmyProgressionRules.TryCommitPendingSave(index,old,ref owner,true,5),"Reload with reused native address rejects old async completion");
        Check(index.Snapshots.Count==0,"Rejected stale callback publishes no association");
        var fresh=ArmyProgressionRules.CapturePendingSaveSnapshot("gsd2/Data1","NEW",owner,new(){Commendations=9},11,5);
        Check(ArmyProgressionRules.TryCommitPendingSave(index,fresh,ref owner,true,5),"Current epoch accepts original save completion");
        var late=ArmyProgressionRules.CapturePendingSaveSnapshot("gsd2/Data2","NEW",owner,new(){Commendations=1},9,5);
        Check(!ArmyProgressionRules.TryCommitPendingSave(index,late,ref owner,true,5)&&index.Snapshots["NEW"].Commendations==9,"Out-of-order completion cannot replace newer same-payload progression");
        foreach(var json in new[]{
            "{\"SchemaVersion\":1,\"Snapshots\":{\"X\":null}}",
            "{\"SchemaVersion\":1,\"Snapshots\":{\"X\":{\"Commanders\":null}}}",
            "{\"SchemaVersion\":1,\"Snapshots\":{\"X\":{\"Commanders\":{\"3\":null}}}}",
            "{\"SchemaVersion\":1,\"Snapshots\":{},\"Snapshots\":{}}",
            "{\"SchemaVersion\":1,\"Snapshots\":{\"X\":{},\"x\":{}}}"
        })Check(!ArmyProgressionRules.TryParseIndex(json,out _,out var status)&&status==ArmyProgressionRules.LedgerParseStatus.Corrupt,"Ambiguous or null nested state fails closed before load hooks");
        Check(ArmyProgressionRules.TryParseIndex("{\"SchemaVersion\":1,\"Snapshots\":{\"X\":{}}}",out var legacy,out _)&&legacy.Snapshots["x"].Clone().TreasureJournal.Count==0,"Old omitted optional fields remain backward compatible");
        Check(ProgressionSaveRules.AwardTotal(998,8)==1006,"Earned Commendations are not discarded at999");
        Check(ProgressionSaveRules.AwardTotal(int.MaxValue-1,8)==int.MaxValue,"Storage capacity saturates without overflow");
        Console.WriteLine($"PASS: Dunan persistence {checks} checks; standalone consumers, async epochs, ordering and malformed-state rejection. Component evidence.");
    }
}
