using HarmonyLib;

namespace NightmareRebalance;

internal static class TreasureRuntime
{
    internal static TreasureCatalogue Catalogue = new();
    static readonly Random rng = new(); // independent of original engine/story RNG
    internal sealed class Encounter
    {
        internal readonly GAME_WORK Game;
        internal readonly BATTLE_WORK Work;
        internal readonly BattleState State;
        internal readonly IntPtr Party, Table, CampaignParty;
        internal readonly Dictionary<string,TreasureProfile> Profiles = new(StringComparer.Ordinal);
        internal readonly TreasureReceipt Receipt = new();
        internal readonly string VictoryReceipt=Guid.NewGuid().ToString("N");
        internal readonly string ExpeditionOrder=ArmyProgressionRuntime.ExpeditionSnapshot().Active?.Id??"";
        internal TreasureProfile[] Defeated=Array.Empty<TreasureProfile>();
        internal bool Counted;
        internal IntPtr PreparedExit;
        internal Encounter(GAME_WORK game,BATTLE_WORK work,BattleState state)
        {Game=game;Work=work;State=state;Party=work.monster_party_data.Pointer;Table=work.battle_data.Pointer;CampaignParty=game.party_data.Pointer;}
    }
    internal static Encounter? Current;
    [ThreadStatic] internal static bool TransferScope;
    internal static bool DiscoveryEnabled => Plugin.Options?.EnableReforgedTreasures.Value==true && Plugin.Options.EnableBestiaryTreasureDiscovery.Value;
    internal static bool Enabled => Plugin.Options?.EnableReforgedTreasures.Value==true && Plugin.Options.EnableRegionalTreasureTables.Value;
    internal static void Initialize()
    {
        try { Catalogue=TreasureRules.Parse(ContentRuntime.Resource("treasure-catalogue.json"));Plugin.Logger.LogInfo($"Reforged Treasures: {Catalogue.Profiles.Length} regional monster profiles, {Catalogue.Regions.Length} habitats, {Catalogue.Items.Length} audited items; enabled={Enabled}."); }
        catch(Exception e){Catalogue=new();Plugin.Logger.LogError("Reforged Treasures unavailable; native rewards retained: "+e.Message);}
    }
    internal static void Clear(){Current=null;TransferScope=false;}
    internal static void Recalculation(BATTLE_WORK w)
    {if(Current is {} c&&c.Work.Pointer==w.Pointer&&!c.Receipt.PayoutStarted){c.Receipt.Prepared=false;c.PreparedExit=IntPtr.Zero;}}
    internal static TreasureProfile[] KnownProfiles()=>Catalogue.Profiles.Where(p=>ArmyProgressionRuntime.Current.TreasureJournal?.ContainsKey(p.Key)==true).OrderBy(p=>Catalogue.Regions.Single(r=>r.TableId==p.TableId).Name,StringComparer.Ordinal).ThenBy(p=>p.Name,StringComparer.Ordinal).ToArray();
    internal static bool Bound(BATTLE_WORK? w)=>Current is {} c && w?.Pointer==c.Work.Pointer &&
        ReferenceEquals(Combat.State,c.State) && Combat.Matches(w) &&
        Framework.Singleton<GAME_WORK>.instance?.Pointer==c.Game.Pointer &&
        c.Game.party_data?.Pointer==c.CampaignParty && w.battle_data?.Pointer==c.Table &&
        w.monster_party_data?.Pointer==c.Party && c.Game.sys_work?.battle_no==-1 &&
        HuntRuntime.Active==null && !HallFirstContact.UsesOriginalHp();
    internal static void Ready(BattleState state,BATTLE_WORK w)
    {
        Clear();
        if(!Enabled || !state.Ready || !state.Allowed || !HuntLaunchProof.Matches(w) || HuntLaunchProof.FixtureProof ||
            HuntRuntime.Active!=null || HallFirstContact.UsesOriginalHp() ||
            !DifficultyProvenance.AllowedForFeature(out _,out _) || !Plugin.CheckCompatibility() ||
            Framework.Singleton<GAME_WORK>.instance is not {} game || game.sys_work?.battle_no!=-1 ||
            game.sys_work.mcon is not {} field || w.pm_data==null || w.monster_data==null ||
            w.monster_bm_func!=null || w.monster_be_func!=null || w.monster_ps_func!=null || w.monster_pe_func!=null || w.monster_cm_func!=null ||
            w.monster_party_data?.party_flg!=0 || w.monster_party_data.item_no!=0) return;
        var region=Catalogue.Regions.SingleOrDefault(r=>r.TableId==w.battle_data?.id);
        if(region==null || MachiLoader.GetMachiID(field.ano,field.vno)!=region.FieldId || !region.WalkingVariants.Contains(field.mno))return;
        var c=new Encounter(game,w,state);
        foreach(var unit in w.pm_data)
        {
            if(unit==null || unit.IsPlayer || unit.TryCast<BattleMonsterCharacter>()==null || unit.monster_data is not {} data)continue;
            var profile=Catalogue.Profiles.SingleOrDefault(p=>p.TableId==region.TableId&&p.MonsterId==data.id);
            var source=CombatReforgedRuntime.Audit.Enemies.SingleOrDefault(p=>p.Id==data.id);
            if(profile==null||source==null||!DifficultyProvenance.Regular(w,data,source.Signature))return;
            c.Profiles[data.id]=profile;
        }
        if(c.Profiles.Count>0)Current=c;
    }
    internal static void Prepare(BATTLE_WORK w)
    {
        if(!Enabled || !Bound(w) || Current is not {} c || !c.State.SnapshotTaken ||
            CombatReforgedDiagnostics.Outcome!="VictorySignal" || w.exit_work is not {} exit ||
            w.dead_monster_data==null || w.monster_data==null) return;
        var defeated=new List<TreasureProfile>();
        for(int i=0;i<Math.Min((int)w.dead_monster,w.dead_monster_data.Length);i++)
        {
            int n=w.dead_monster_data[i]?.chara_id??-1;
            if(n>=0 && n<w.monster_data.Length && w.monster_data[n] is {} d && c.Profiles.TryGetValue(d.id,out var profile))defeated.Add(profile);
        }
        if(!c.Counted){c.Counted=true;c.Defeated=defeated.DistinctBy(p=>p.Key).ToArray();if(DiscoveryEnabled)foreach(var p in defeated)ArmyProgressionRuntime.RecordTreasureDefeat(p.Key);}
        if(c.Receipt.PayoutStarted || exit.item_work!=null || exit.monster_item==null)return;
        if(c.Receipt.Attempted)
        {
            if(c.Receipt.Offer is {} prior && exit.monster_item.item_no==0)WriteOffer(c,exit,prior);
            return;
        }
        // Never displace a rolled native item or a specialized encounter reward.
        if(exit.monster_item.item_no!=0 || defeated.Count==0)return;
        c.Receipt.Attempted=true;
        var choices=defeated.DistinctBy(p=>p.Key).OrderBy(p=>p.Key,StringComparer.Ordinal).ToArray();
        var selected=choices[rng.Next(choices.Length)];
        double elite=Plugin.Options.EnableApexTreasureBonuses.Value
            ? Reforged2Runtime.NemesisBattleActive || (Reforged2Runtime.ApexBattleActive&&Reforged2Runtime.ActiveApexAffix==ApexAffix.Golden)?2:Reforged2Runtime.ApexBattleActive?1.5:1 : 1;
        c.Receipt.Offer=TreasureRules.Roll(selected,rng.NextDouble(),rng.Next(int.MaxValue),
            Plugin.Options.TreasureDropRateMultiplier.Value,Plugin.Options.RareTreasureWeightMultiplier.Value,Plugin.Options.ExceptionalTreasureWeightMultiplier.Value,elite);
        if(c.Receipt.Offer is {} offer)
        {
            if(Plugin.Options.EnableApexTreasureBonuses.Value && (Reforged2Runtime.ApexBattleActive||Reforged2Runtime.NemesisBattleActive))
                c.Receipt.Offer=offer=TreasureRules.Bias(Catalogue,selected,offer,Reforged2Runtime.ActiveApexAffix,rng.Next(int.MaxValue));
            WriteOffer(c,exit,offer);
        }
    }
    static void WriteOffer(Encounter c,EXIT_WORK exit,TreasureOffer offer)
    {
        var item=Catalogue.Items.Single(x=>x.Id==offer.ItemId);
        if(!Plugin.CheckCompatibility() || NativeSignature(G2_SYS.G2_data_get(c.Game.ovit_data,item.Kind,item.Number),item)!=item.Signature)return;
        exit.monster_item.item_no=(byte)item.Number;exit.monster_item.use_cnt=(byte)item.UseCount;
        c.Receipt.Prepared=true;c.PreparedExit=exit.Pointer;
    }
    internal static string? NativeSignature(UNI_DATA? raw,TreasureItem item)
    {
        if(raw==null)return null;
        string S<T>(IEnumerable<T>? a)=>a==null?"null":string.Join(",",a);
        object[]? values=item.Kind switch {
            0 when raw.TryCast<DOGU_DATA>() is {} d => new object[]{0,item.Number,d.name,d.text,S(d.info),d.cnt,d.eff_val,d.atrb,S(d.status),d.botch},
            1 when raw.TryCast<BOGU_DATA>() is {} b => new object[]{1,item.Number,b.name,b.text,S(b.info),b.def_val,S(b.atrb),S(b.bonus),S(b.set_status),S(b.blk_status),b.botch},
            2 when raw.TryCast<EMBL_DATA>() is {} r => new object[]{2,item.Number,r.name,r.text,S(r.info),r.bonus,S(r.magic_no),r.botch},_=>null};
        return values==null?null:TreasureRules.Hash(string.Join("|",values));
    }
    static TreasureItem? PreparedItem(BATTLE_WORK? w)
    {
        if(!Bound(w)||Current is not {} c || !c.Receipt.Prepared || c.PreparedExit!=w?.exit_work?.Pointer || c.Receipt.Offer is not {} offer || c.Receipt.Received ||
            !c.State.SnapshotTaken || CombatReforgedDiagnostics.Outcome!="VictorySignal")return null;
        var item=Catalogue.Items.Single(x=>x.Id==offer.ItemId);
        return w?.exit_work?.monster_item is {} slot && slot.item_no==item.Number && slot.use_cnt==item.UseCount?item:null;
    }
    internal static void Payout(BATTLE_WORK w){if(PreparedItem(w)!=null)Current!.Receipt.PayoutStarted=true;}
    internal static bool CanTransfer(BattleManager manager,ADD_ITEM_WIN ui)=>
        Current?.Receipt.PayoutStarted==true && PreparedItem(manager.battle_work)!=null && manager.battle_work.exit_work?.item_work?.ai_win?.Pointer==ui.Pointer;
    internal sealed record Sample(Encounter Owner,int Slots,int Uses);
    static (int Slots,int Uses)? Inventory(Encounter c,TreasureItem item)
    {
        var bag=c.Game.party_data?.party_item;if(bag?.Length!=30)return null;
        var matching=bag.Where(x=>x!=null&&x.item_no==item.Number&&((x.use_cnt>>4)&7)==item.Kind).ToArray();
        return(matching.Length,matching.Sum(x=>x.use_cnt&15));
    }
    internal static Sample? BeforeTransfer(int kind,int no,int place,int from)
    {
        if(!TransferScope || place!=0 || from!=0 || Current is not {} c || PreparedItem(c.Work) is not {} item || item.Kind!=kind || item.Number!=no || Inventory(c,item) is not {} before)return null;
        return new(c,before.Slots,before.Uses);
    }
    internal static void AfterTransfer(Sample? sample)
    {
        if(sample==null || Current is not {} c || !ReferenceEquals(c,sample.Owner) || PreparedItem(c.Work) is not {} item || Inventory(c,item) is not {} after)return;
        if(!c.Receipt.Accept(Bound(c.Work),true,after.Slots>sample.Slots||after.Uses>sample.Uses))return;
        var offer=c.Receipt.Offer!;
        if(DiscoveryEnabled)ArmyProgressionRuntime.RecordTreasureDiscovery(offer.ProfileKey,item.Id);
        ExpeditionRuntime.OnTreasure(c.ExpeditionOrder,offer.ProfileKey.Split('/')[0]);
        Plugin.Logger.LogInfo($"Treasure accepted by native inventory: {offer.Rarity} {item.Name}; source={offer.ProfileKey}.");
        if(Plugin.Options.EnableRareTreasureNotifications.Value && offer.Rarity>=TreasureRarity.Rare)
            Reforged2Runtime.FlashBanner($"{offer.Rarity.ToString().ToUpperInvariant()} TREASURE · {item.Name} obtained!",4200,"gold");
    }
}

[HarmonyPatch(typeof(BattleManager),nameof(BattleManager.BattleItemGet))]
internal static class TreasurePayoutObserver { [HarmonyPrefix]static void Prefix(BattleManager __instance){try{TreasureRuntime.Payout(__instance.battle_work);}catch(Exception e){TreasureRuntime.Clear();Plugin.Debug("Treasure handoff unavailable: "+e.Message);}} }
[HarmonyPatch(typeof(BattleManager),nameof(BattleManager.b_AddItemWinMain))]
internal static class TreasureTransferScope
{
    [HarmonyPrefix]static void Prefix(BattleManager __instance,ADD_ITEM_WIN ai_win,out bool __state){__state=TreasureRuntime.TransferScope;TreasureRuntime.TransferScope=false;try{TreasureRuntime.TransferScope=TreasureRuntime.CanTransfer(__instance,ai_win);}catch(Exception e){Plugin.Debug("Treasure transfer scope unavailable: "+e.Message);}}
    [HarmonyFinalizer]static Exception? Finalizer(bool __state,Exception? __exception){TreasureRuntime.TransferScope=__state;return __exception;}
}
[HarmonyPatch(typeof(G2_SYS),nameof(G2_SYS.G2_min_item_move))]
internal static class TreasureNativeReceipt
{
    [HarmonyPrefix]static void Prefix(int kind,int no,int place,int f_place,out TreasureRuntime.Sample? __state){__state=null;try{__state=TreasureRuntime.BeforeTransfer(kind,no,place,f_place);}catch(Exception e){Plugin.Debug("Treasure inventory sample unavailable: "+e.Message);}}
    [HarmonyPostfix]static void Postfix(TreasureRuntime.Sample? __state){try{TreasureRuntime.AfterTransfer(__state);}catch(Exception e){TreasureRuntime.Clear();Plugin.Debug("Treasure receipt unavailable: "+e.Message);}}
}
