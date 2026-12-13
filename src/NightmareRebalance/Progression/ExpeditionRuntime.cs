namespace NightmareRebalance;

internal static class ExpeditionRuntime
{
    internal sealed record Region(string Id,string Name,string[] Tables,int Species,int Tier);
    internal sealed record Requisition(TreasureItem Item,TreasureRarity Rarity,int Cost,string Region);
    static ExpeditionKind kind;
    static bool supplies;
    static Region? pendingRegion;
    static Requisition? pendingItem;
    static bool pendingWithdraw;
    internal static bool Enabled=>Plugin.Options?.EnableDunanExpeditions.Value==true&&TreasureRuntime.Enabled&&TreasureRuntime.DiscoveryEnabled;
    internal static void ClearUi(){kind=ExpeditionKind.Survey;supplies=false;pendingRegion=null;pendingItem=null;pendingWithdraw=false;}
    internal static bool Back()
    {
        if(pendingRegion!=null||pendingItem!=null||pendingWithdraw){pendingRegion=null;pendingItem=null;pendingWithdraw=false;return true;}
        if(supplies){supplies=false;return true;}
        return false;
    }
    static Region[] Regions(bool preview=false)
    {
        var known=preview?TreasureRuntime.Catalogue.Profiles:TreasureRuntime.KnownProfiles();
        var tables=known.Select(p=>p.TableId).ToHashSet(StringComparer.Ordinal);
        // The native registry leaves two unrelated fields unnamed. Do not merge
        // them into a cross-world route merely because their display labels match.
        return TreasureRuntime.Catalogue.Regions.GroupBy(r=>r.Name=="Unnamed wilderness"?$"{r.Name} ({r.FieldId})":r.Name,StringComparer.Ordinal)
            .Where(g=>g.Any(r=>tables.Contains(r.TableId)))
            .Select(g=>{var ids=g.Select(r=>r.TableId).OrderBy(n=>n,StringComparer.Ordinal).ToArray();var profiles=TreasureRuntime.Catalogue.Profiles.Where(p=>ids.Contains(p.TableId,StringComparer.Ordinal)).ToArray();return new Region(ids[0],g.Key,ids,profiles.Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count(),profiles.Min(p=>p.Tier));})
            .OrderBy(r=>r.Tier).ThenBy(r=>r.Name,StringComparer.Ordinal).ToArray();
    }
    internal static Requisition[] Supplies()
    {
        var catalogue=TreasureRuntime.Catalogue;var state=ArmyProgressionRuntime.ExpeditionSnapshot();var found=new List<Requisition>();
        var fixedStock=Reforged2Rules.QuartermasterStock.Select(o=>HuntGuildRuntime.Items.FirstOrDefault(i=>i.Id==o.ItemId)).Where(i=>i!=null).Select(i=>(i!.Kind,i.Number)).ToHashSet();
        foreach(var region in Regions())
        {
            if(state.SupplyLines?.GetValueOrDefault(region.Id)?.Reports is not >0)continue;
            foreach(var p in catalogue.Profiles.Where(p=>region.Tables.Contains(p.TableId,StringComparer.Ordinal)))
            {
                var journal=ArmyProgressionRuntime.TreasureSnapshot(p.Key);
                for(int rarity=0;rarity<4;rarity++)foreach(var id in p.Rewards[rarity])
                {
                    if(!journal.Obtained.Contains(id))continue;
                    var item=catalogue.Items.Single(i=>i.Id==id);
                    if(fixedStock.Contains((item.Kind,item.Number)))continue;
                    found.Add(new(item,(TreasureRarity)rarity,ExpeditionRules.RequisitionCost((TreasureRarity)rarity,item),region.Name));
                }
            }
        }
        return found.GroupBy(x=>x.Item.Id,StringComparer.Ordinal).Select(g=>g.OrderBy(x=>x.Cost).First()).OrderBy(x=>x.Cost).ThenBy(x=>x.Item.Name,StringComparer.Ordinal).ToArray();
    }
    internal static int RowCount=>!Enabled?1:pendingRegion!=null||pendingItem!=null||pendingWithdraw?2:supplies?1+Supplies().Length:ArmyProgressionRuntime.ExpeditionSnapshot().Active!=null?3:2+Regions().Length;
    internal static GuildMenuView View(int focus,bool preview,string status,string back)
    {
        GuildMenuView Screen(GuildMenuRow[] rows,string title,string area,string description,string reward,string condition,string action="Confirm",float? progress=null)=>GuildRebornScreen.Paginate(new("EXPEDITION & SUPPLY NETWORK",rows,Math.Clamp(focus,0,Math.Max(0,rows.Length-1)),title,area,description,reward,condition,status,action,back,preview,"Headquarters  >  Expedition Board",progress));
        if(!Enabled&&!preview)return Screen(new[]{new GuildMenuRow("Expeditions unavailable","Enable the Ascension campaign profile")},"The Expedition Board","Regional field service","Requires Dunan Expeditions, Regional Treasures and Treasure Discovery. Existing saves and native loot remain unchanged.","No charge or reward","Regions appear after genuine ordinary victories.");
        if(pendingRegion is {} region)
            return Screen(new[]{new GuildMenuRow("Not yet","Return to the board"),new GuildMenuRow("Accept expedition",region.Name)},$"{kind} Expedition",region.Name,kind==ExpeditionKind.Survey?$"Win three ordinary walking battles and defeat {Math.Min(2,region.Species)} different local species. Hunts and boss rematches do not count.":"Win three ordinary walking battles and actually receive one regional Reforged treasure. Full bags and refused offers do not count.",$"{2+region.Tier+(kind==ExpeditionKind.Recovery?1:0)} Commendations · establish a supply line", "Travel normally. Progress is retained by normal saves. No story flags change.","Choose");
        if(pendingItem is {} item)
            return Screen(new[]{new GuildMenuRow("Not yet","Keep your Commendations"),new GuildMenuRow("Requisition one item",$"{item.Cost} Commendations")},item.Item.Name,item.Region,$"A genuinely discovered {item.Rarity.ToString().ToLowerInvariant()} treasure from an established supply line. Original equipment restrictions and inventory rules apply.",$"Cost: {item.Cost} · Available: {ArmyProgressionRuntime.Current.Commendations}","One native item per explicit confirmation. No charge if the native inventory rejects it.","Choose");
        if(pendingWithdraw)return Screen(new[]{new GuildMenuRow("Keep expedition","Return without changes"),new GuildMenuRow("Withdraw","Discard this order's progress")},"Withdraw this expedition?","Existing supply lines are retained","The current order will end without a reward. You may accept another at any time.","No reward or currency charge","Previously established supply lines remain available.","Choose");
        if(supplies)
        {
            var offers=Supplies();var rows=new[]{new GuildMenuRow("Return to expedition board","Survey, recover and report")}.Concat(offers.Select(x=>new GuildMenuRow(x.Item.Name,$"{x.Cost} Commendations · {x.Region}"))).ToArray();
            var selected=focus>0&&focus<=offers.Length?offers[focus-1]:null;
            return Screen(rows,selected?.Item.Name??"Established supply lines",selected?.Region??"Earned discoveries only",selected==null?"Report an expedition to establish its regional supply line. Treasures you actually obtained there become available for repeat requisition; unknown items remain concealed. The regular Quartermaster retains its own supplies and prices.":$"{selected.Rarity} treasure · native inventory and equipment restrictions retained. Requisition a further copy of a treasure you already discovered.",selected==null?$"{offers.Length} discovered requisitions · {ArmyProgressionRuntime.Current.Commendations} Commendations":$"Cost: {selected.Cost} · Available: {ArmyProgressionRuntime.Current.Commendations}","No daily limit or diminishing returns. Each item requires explicit confirmation.",focus==0?"Return":"Review");
        }
        var active=preview?null:ArmyProgressionRuntime.ExpeditionSnapshot().Active;
        if(active!=null)
            return Screen(new[]{new GuildMenuRow(active.Complete?"Report expedition":"Expedition in progress",active.RegionName),new GuildMenuRow("Review supply catalogue","Requisition discovered treasures"),new GuildMenuRow("Withdraw expedition","Confirmation required")},$"{active.Kind} Expedition",active.RegionName,$"Victories: {Math.Min(3,active.Wins)}/3\n"+(active.Kind==ExpeditionKind.Survey?$"Different species: {active.Species.Count}/{active.RequiredSpecies}":$"Native treasure receipts: {Math.Min(1,active.Treasures)}/1")+(active.Complete?"\nReady to report at Headquarters.":"\nOnly ordinary local walking victories count."),$"Report: {active.Reward} Commendations + regional supply access","Reporting pays once. Save normally to retain the order and new supply lines.",active.Complete?"Report":"Review",Math.Min(1,active.Wins/3f));
        var regions=Regions(preview);var selections=new[]{new GuildMenuRow($"Mission: {kind}","Confirm to switch Survey / Recovery"),new GuildMenuRow("Supply catalogue","Known treasures from established routes")}.Concat(regions.Select(r=>new GuildMenuRow(r.Name,$"Tier {r.Tier} · {r.Species} native species"))).ToArray();
        var chosen=focus>=2&&focus-2<regions.Length?regions[focus-2]:null;
        return Screen(selections,chosen?.Name??"Explore, secure, supply","Dunan Expedition Service",kind==ExpeditionKind.Survey?"Survey: earn three walking victories and record two different local species (or one where only one exists). Report to establish a supply line.":"Recovery: earn three walking victories and receive one genuine regional treasure. Report to establish a supply line.","Earn Commendations · requisition further copies of genuinely discovered treasures",regions.Length==0?"Win an ordinary battle to chart your first region. No teleport or story unlock is provided.":"Choose a known region, then confirm. All existing contracts remain independent.",focus>=2?"Review":"Choose");
    }
    internal static bool Choose(int focus,out string message)
    {
        message="";
        if(!Enabled||!CastleGuildRuntime.Context){message="This service is unavailable right now.";return false;}
        if(pendingRegion is {} r){pendingRegion=null;if(focus==1){var stillKnown=Regions().FirstOrDefault(x=>x.Id==r.Id);if(stillKnown==null||!ArmyProgressionRuntime.BeginExpedition(ExpeditionRules.Create(r.Id,r.Name,r.Tables,kind,r.Species,r.Tier)))message="An expedition is already active or the region is unavailable.";else message=$"{kind} expedition accepted: {r.Name}.";}return false;}
        if(pendingItem is {} offer){pendingItem=null;if(focus==1){var current=Supplies().FirstOrDefault(x=>x.Item.Id==offer.Item.Id&&x.Cost==offer.Cost);if(current==null)message="That requisition is no longer available.";else GuildPurchaseRuntime.TryBuy(offer.Item.Kind,offer.Item.Number,offer.Cost,offer.Item.Name,raw=>TreasureRuntime.NativeSignature(raw,offer.Item)==offer.Item.Signature,out message);}return false;}
        if(pendingWithdraw){pendingWithdraw=false;if(focus==1){ArmyProgressionRuntime.WithdrawExpedition();message="Expedition withdrawn; established supply lines remain.";}return false;}
        if(supplies){if(focus==0)supplies=false;else{var offers=Supplies();if(focus<=offers.Length)pendingItem=offers[focus-1];}return false;}
        if(ArmyProgressionRuntime.ExpeditionSnapshot().Active is {} active){if(focus==0)message=ArmyProgressionRuntime.ReportExpedition()?$"Expedition reported: +{active.Reward} Commendations. Supply line established.":"The expedition is still in progress.";else if(focus==1)supplies=true;else pendingWithdraw=true;return false;}
        if(focus==0)kind=kind==ExpeditionKind.Survey?ExpeditionKind.Recovery:ExpeditionKind.Survey;
        else if(focus==1)supplies=true;
        else{var regions=Regions();if(focus-2<regions.Length)pendingRegion=regions[focus-2];}
        return false;
    }
    internal static void OnVictory(BATTLE_WORK work)
    {
        if(!Enabled||!TreasureRuntime.Bound(work)||TreasureRuntime.Current is not{Counted:true} encounter)return;
        if(ArmyProgressionRuntime.AdvanceExpedition(encounter.ExpeditionOrder,work.battle_data.id,encounter.VictoryReceipt,encounter.Defeated.Select(p=>p.Name))&&ArmyProgressionRuntime.ExpeditionSnapshot().Active is{Complete:true})Reforged2Runtime.FlashBanner("EXPEDITION COMPLETE · Report at Headquarters",3600,"gold");
    }
    internal static void OnTreasure(string orderId,string table){if(Enabled)ArmyProgressionRuntime.ExpeditionTreasure(orderId,table);}
}
