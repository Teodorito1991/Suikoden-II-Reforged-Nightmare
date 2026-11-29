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
