using NightmareRebalance;

internal static class OperationResurrectionTests
{
    internal static void Run()
    {
        int checks=0;
        void Check(bool value,string message) {checks++;if(!value)throw new Exception(message);}
        // Actual temporary disk files, never native saves or installed sidecars.
        string root=Path.Combine(Path.GetTempPath(),"reforged-repair-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            string path=Path.Combine(root,"ledger.json");
            var index=new ArmyLedgerIndex();
            Check(ArmyProgressionRules.SaveIndexToDisk(path,index,false,out _),"prepare primary");
            string valid=File.ReadAllText(path);
            File.WriteAllText(path+".bak",valid);
            File.WriteAllText(path,"corrupt");
            using(var locked=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
            {
                var recovered=ArmyProgressionRules.LoadIndexFromDisk(path);
                Check(recovered.RecoveredFromBackup && recovered.WriteBlocked,"locked repair must report in-memory recovery and block writes");
                Check(recovered.Note.Contains("repair failed"),"repair error observable");
                Check(!ArmyProgressionRules.SaveIndexToDisk(path,recovered.Index,recovered.WriteBlocked,out _),"failed repair cannot authorize later writes");
                Check(File.ReadAllText(path+".bak")==valid,"repair preserves valid backup");
            }
            var retry=ArmyProgressionRules.LoadIndexFromDisk(path);
            Check(retry.RecoveredFromBackup && !retry.WriteBlocked,"repair retries after lock released");
            Check(ArmyProgressionRules.TryParseIndex(File.ReadAllText(path),out _,out _),"repaired primary parses");
            string directory=Path.Combine(root,"blocked-primary");Directory.CreateDirectory(directory);
            File.WriteAllText(directory+".bak",valid);
            var denied=ArmyProgressionRules.LoadIndexFromDisk(directory);
            Check(denied.RecoveredFromBackup && denied.WriteBlocked,"nonreplaceable primary blocks writes");
            Check(File.ReadAllText(directory+".bak")==valid,"nonreplaceable primary preserves backup");
            Check(!Directory.EnumerateFiles(root,"*.repair.*.tmp").Any(),"owned repair temporaries cleaned");
            if (OperatingSystem.IsWindows())
            {
                string transaction=Path.Combine(root,"transaction.json");
                ArmyLedgerIndex At(int value)
                {
                    var state=new ArmyLedgerState{Commendations=value};var result=new ArmyLedgerIndex();
                    ArmyProgressionRules.BindSnapshot(result,new string((char)('A'+value),64),state,value,"Data1");
                    return result;
                }
                Check(ArmyProgressionRules.SaveIndexToDisk(transaction,At(1),false,out _),"prepare oldest transaction snapshot");
                Check(ArmyProgressionRules.SaveIndexToDisk(transaction,At(2),false,out _),"prepare distinct primary and backup");
                string primaryBefore=File.ReadAllText(transaction),backupBefore=File.ReadAllText(transaction+".bak");
                using(var held=new FileStream(transaction,FileMode.Open,FileAccess.Read,FileShare.Read))
                    Check(!ArmyProgressionRules.SaveIndexToDisk(transaction,At(3),false,out _),"locked primary replacement fails visibly");
                Check(File.ReadAllText(transaction)==primaryBefore,"failed replacement preserves primary");
                Check(File.ReadAllText(transaction+".bak")==backupBefore,"IRONCLAD: failed replacement must not clobber the previous valid backup");
                Check(!Directory.EnumerateFiles(root,"transaction.json.tmp.*").Any(),"failed write retires its own temporary payload");
                var committed=At(2);var same=committed;IntPtr owner=(IntPtr)51;
                var pending=ArmyProgressionRules.CapturePendingSaveSnapshot("gsd2/Data2",new string('F',64),owner,new ArmyLedgerState{Commendations=3},20);
                using(var held=new FileStream(transaction,FileMode.Open,FileAccess.Read,FileShare.Read))
                    Check(!ArmyProgressionRules.TryPersistPendingSave(transaction,ref committed,pending,ref owner,true,false,out var writeFailure)&&writeFailure!=null,"sidecar failure is reported after native success");
                Check(ReferenceEquals(same,committed)&&!committed.Snapshots.ContainsKey(new string('F',64)),"failed disk commit cannot publish a memory-only snapshot");
                Check(ArmyProgressionRules.TryPersistPendingSave(transaction,ref committed,pending,ref owner,true,false,out _)&&committed.Snapshots.ContainsKey(new string('F',64)),"retry publishes the frozen snapshot after disk success");
                Check(ArmyProgressionRules.TryParseIndex(File.ReadAllText(transaction),out var disk,out _)&&disk.Snapshots[new string('F',64)].Commendations==3,"published frozen state matches durable state");
            }
        }
        finally {Directory.Delete(root,true);}
        var guard=new WarpTransitionGuard();
        var snap=new WarpCoordinateSnapshot(10,6,3,10,6,3,0,false,10,6,3,255,255,9,40000,-40000,true,255);
        WarpCoordinateSnapshot restored=default;
        Check(!guard.TryExecute(snap,()=>throw new Exception("prepare"),()=>{},s=>restored=s,out _),"preparation failure reported");
        Check(restored==snap && !guard.TransitionPending,"all snapshot values restored");
        Check(guard.TryExecute(snap,()=>{},()=>{},_=>{},out _),"begin guarded transition");
        Check(!guard.TrySettle(false,true,true) && guard.TransitionPending,"unrelated map cannot release fence");
        Check(!guard.TrySettle(true,false,true) && guard.TransitionPending,"uninitialized owner cannot release fence");
        Check(!guard.TrySettle(true,true,false) && guard.TransitionPending,"unusable field cannot release fence");
        Check(guard.TrySettle(true,true,true) && !guard.TransitionPending,"verified destination settles");
        Check(!guard.TryExecute(snap,()=>throw new Exception(),()=>{},_=>throw new IOException(),out var failure),"rollback failure reported");
        Check(failure is AggregateException && guard.Faulted && guard.TransitionPending,"failed rollback retains fault and fence");
        Check(!guard.TrySettle(true,true,true),"fault cannot masquerade as settlement");
        guard.ResetAfterCampaignLoad();Check(!guard.Faulted && !guard.TransitionPending,"campaign reload clears abandoned transition");
        var visit = new PortalVisitRules();
        Check(!visit.BlocksSave && !visit.QueueEntry(false),"ordinary saves and rejected entry remain unfenced");
        Check(visit.QueueEntry(true) && visit.BlocksSave,"selection fences saves before native launch");
        long session=visit.Session;
        Check(!visit.QueueEntry(true) && !visit.Launch(session+1,true,true,true),"duplicate selection and stale launch rejected");
        Check(!visit.Launch(session,true,true,false) && visit.NativeRequests==0,"held confirmation cannot launch");
        Check(visit.CancelQueued(session) && !visit.BlocksSave,"cancel before native handoff releases fence");
        Check(visit.QueueEntry(true),"entry after cancellation");session=visit.Session;
        Check(!visit.Launch(session,false,true,true) && !visit.Launch(session,true,false,true),"changed owner or scripted field cannot launch");
        Check(visit.Launch(session,true,true,true) && !visit.Launch(session,true,true,true) && visit.NativeRequests==1,"one native request per accepted handoff");
        Check(!visit.CancelQueued(session) && !visit.Settle(session,true,true,false,true),"native handoff cannot be cancelled or settled without source ownership");
        Check(visit.Settle(session,true,true,true,true) && visit.Phase==PortalVisitPhase.Visiting && visit.BlocksSave,"session-only return is not persistable while away");
        Check(!visit.QueueReturn(session,false) && visit.QueueReturn(session,true),"return requires current ownership");
        Check(visit.CancelQueued(session) && visit.BlocksSave && visit.Phase==PortalVisitPhase.Visiting,"cancel return preserves away-visit fence");
        Check(visit.QueueReturn(session,true) && visit.Launch(session,true,true,true),"native return launch");
        Check(!visit.Settle(session+1,true,true,true,true) && !visit.Settle(session,true,false,true,true),"stale and wrong destination cannot unlock saves");
        Check(visit.Settle(session,true,true,true,true) && !visit.BlocksSave && visit.NativeRequests==2,"verified castle settlement releases save fence");
        Check(visit.QueueEntry(true),"repeat visit");session=visit.Session;
        visit.Launch(session,true,true,true);visit.Fault(session);
        Check(visit.BlocksSave && !visit.Settle(session,true,true,true,true),"interrupted native transition retains fence even after plausible field observation");
        visit.ResetAfterNativeLoad();
        Check(!visit.BlocksSave && visit.Phase==PortalVisitPhase.None && visit.Session!=session,"actual native load retires old session identity");
        const string payload="""
            {"version":1,"game_data":{"play_time":[1,2,3]},"war_data":{},"chara_data":{},"party_data":{"gold":25},"chara_flag":[1,2],"town_flag":[],"event_flag":[],"scpoi_flag":[],"t_box_flag":[],"date_time_now":"saved timestamp"}
            """;
        string? payloadHash=ArmyProgressionRules.NativeSaveFingerprint(payload);
        Check(payloadHash?.Length==64,"complete native payload identity");
        string reordered="""
            { "date_time_now":"saved timestamp", "t_box_flag":[],"scpoi_flag":[],"event_flag":[],"town_flag":[],"chara_flag":[1,2],"party_data":{"gold":25},"chara_data":{},"war_data":{},"game_data":{"play_time":[1,2,3]},"version":1 }
            """;
        Check(payloadHash==ArmyProgressionRules.NativeSaveFingerprint(reordered),"JSON formatting and property order cannot orphan the same native snapshot");
        Check(payloadHash!=ArmyProgressionRules.NativeSaveFingerprint(payload.Replace("gold\":25","gold\":26")),"native inventory/currency content remains part of identity");
        Check(payloadHash!=ArmyProgressionRules.NativeSaveFingerprint(payload.Replace("saved timestamp","other timestamp")),"native snapshot metadata is not discarded to guess campaign ownership");
        Check(payloadHash!=ArmyProgressionRules.NativeSaveFingerprint(payload.Replace("[1,2]","[2,1]")),"flag array order remains significant");
        Check(ArmyProgressionRules.NativeSaveFingerprint("{}") == null && ArmyProgressionRules.NativeSaveFingerprint("broken") == null,"non-campaign/corrupt payload cannot bind progression");
        Check(ArmyProgressionRules.NativeSaveFingerprint(payload.Replace("\"gold\":25","\"gold\":25,\"gold\":26"))==null,"ambiguous duplicate JSON fields rejected");
        var start=new ReachablePlacement.Tile(3,3);
        var plan=ReachablePlacement.Find(25,25,start,4,(_,_)=>true,(_,_)=>true);
        Check(plan?.Objects.Length==4 && plan.Approaches.Length==4,"complete reachable plan");
        Check(ReachablePlacement.Find(25,25,start,4,(_,_)=>false,(_,_)=>true)==null,"no guessed start");
        Check(ReachablePlacement.Find(25,25,start,4,(x,y)=>x<6&&y<6 || x>12,(_,_)=>true)==null,"disconnected island cannot supply objects");
        Check(ReachablePlacement.Find(25,25,start,4,(_,_)=>true,(_,_)=>false)==null,"unknown event mask rejects placement");
        Check(ReachablePlacement.Find(4000,4000,start,4,(_,_)=>true,(_,_)=>true)==null,"oversized graph rejected before allocation");
        Check(GuildMenuNavigation.Services.Contains(GuildPage.Codex) && GuildMenuNavigation.Services.Contains(GuildPage.Quartermaster),"main services retain specialist access");
        var menu=new GuildMenuNavigation();menu.Open(false,10);
        int secret=Array.IndexOf(GuildMenuNavigation.Services,GuildPage.Secrets);
        for(int i=0;i<secret;i++)menu.Move(false,true);
        menu.Confirm(false,false,GuildQuestState.NoContract,false);
        Check(menu.Confirm(true,true,GuildQuestState.NoContract,false)==GuildChoice.OpenSecrets,"main service routes logical Spire without experimental NPCs");
        var effects=new PendingActionEffects<int>();
        var key=new NativeEffectKey((IntPtr)1,(IntPtr)2,(IntPtr)3,(IntPtr)4,5,false);
        effects[key]=10;effects[key]=11;
        Check(effects.Remove(key,out var value)&&value==11&&!effects.Remove(key,out _),"recalculation replaces pending estimate; consumption is exact once");
        effects[key]=10;effects[key with{Action=(IntPtr)6}]=20;effects[key with{Magic=true}]=30;
        Check(effects.Remove(key with{Action=(IntPtr)6},out value)&&value==20,"same-target separate action retained");
        Check(!effects.Remove(key with{Work=(IntPtr)7},out _)&&!effects.Remove(key with{Turn=6},out _),"stale work/turn cannot consume pending effect");
        effects.Discard(key.Work,key.Action,key.Actor);
        Check(effects.Count==0,"cancellation clears all targets/kinds owned by action");
        for(int i=0;i<900;i++)effects[key with{Target=(IntPtr)(100+i)}]=i;
        Check(effects.Count==512,"pending growth is bounded");
        effects.Clear();Check(effects.Count==0,"battle clear retires pending associations");
        Console.WriteLine($"PASS: Operation Resurrection {checks} repair checks; disk/component evidence only.");
    }
}
