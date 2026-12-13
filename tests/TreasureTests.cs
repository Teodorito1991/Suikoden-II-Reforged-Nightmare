using NightmareRebalance;
using System.Text.Json;
using System.Reflection;

internal static class TreasureTests
{
    internal static void Run()
    {
        int checks=0;
        void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Treasure: "+why);}
        string Resource(string name){using var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("ReforgedContent."+name)!;return new StreamReader(s).ReadToEnd();}
        var c=TreasureRules.Parse(Resource("treasure-catalogue.json"));
        Check(c.Profiles.Length==212&&c.Regions.Length==43&&c.Items.Length==76,"Curated native coverage");
        var native=JsonDocument.Parse(Resource("enemy-profiles.json")).RootElement.GetProperty("Profiles").EnumerateArray().Select(p=>p.GetProperty("Id").GetString()).ToHashSet();
        Check(c.Profiles.All(p=>native.Contains(p.MonsterId)),"All treasure monsters belong to the audited ordinary catalogue");
        Check(c.Items.All(i=>i.Kind<=2&&i.MinimumTier>=1),"Only curated consumables, equipment and orbs");
        Check(!c.Items.Any(i=>i.Name.Contains("Hammer")||i.Name.Contains("Recipe")||i.Name.Contains("Bright Shield")||i.Name.Contains("Black Sword")||i.Name.Contains("Soul Eater")||i.Name.Contains("Blinking Mirror")),"Story/recruitment/key items excluded");
        foreach(var bad in new[]{(0,29),(0,47),(0,50),(0,56),(1,100),(2,11),(2,13),(2,14),(2,39),(2,89),(4,1)})Check(!TreasureRules.ItemIdentityAllowed(bad.Item1,bad.Item2),"Excluded native namespace cannot become a reward");
        var invalid=JsonSerializer.Deserialize<TreasureCatalogue>(JsonSerializer.Serialize(c))!;invalid.Items[0].Number=29;bool rejected=false;try{TreasureRules.Parse(JsonSerializer.Serialize(invalid));}catch(JsonException){rejected=true;}Check(rejected,"Parser rejects a source-shaped plot item, not just malformed JSON");
        foreach(var p in c.Profiles)Check(p.Rewards.All(pool=>pool.All(id=>c.Items.Single(i=>i.Id==id).MinimumTier<=p.Tier)),"Fixed source progression floor "+p.Key);
        var profile=c.Profiles.First();
        Check(TreasureRules.Roll(profile,0,0)!.Rarity==TreasureRarity.Common,"Common lower boundary");
        Check(TreasureRules.Roll(profile,.30,0)!.Rarity==TreasureRarity.Uncommon,"Uncommon lower boundary");
        Check(TreasureRules.Roll(profile,.43,0)!.Rarity==TreasureRarity.Rare,"Rare interval");
        Check(TreasureRules.Roll(profile,.465,0)!.Rarity==TreasureRarity.Exceptional,"Exceptional interval");
        Check(TreasureRules.Roll(profile,.5,0)==null&&TreasureRules.Roll(profile,1,0)==null&&TreasureRules.Roll(profile,double.NaN,0)==null&&TreasureRules.Roll(profile,-.1,0)==null,"No offer and invalid roll boundaries");
        Check(TreasureRules.Weights(profile,0,1,1,1).Sum()==0,"Zero rate disables offers");
        Check(TreasureRules.Weights(profile,5,5,5,2).Sum()<=.90000000001,"High configuration retains no-extra outcome");
        Check(TreasureRules.SafeMultiplier(double.PositiveInfinity)==1&&TreasureRules.SafeMultiplier(-1)==1,"Invalid multipliers fail to safe baseline");
        foreach(var p in c.Profiles)foreach(var affix in Enum.GetValues<ApexAffix>())
        {
            var offer=TreasureRules.Roll(p,.43,0)!;var biased=TreasureRules.Bias(c,p,offer,affix,2);
            Check(p.Rewards[(int)offer.Rarity].Contains(biased.ItemId)&&biased.Rarity==offer.Rarity,"Affix preference stays inside the audited regional rarity pool");
        }
        var receipt=new TreasureReceipt{Attempted=true,Prepared=true,PayoutStarted=true,Offer=TreasureRules.Roll(profile,0,0)};
        Check(!receipt.Accept(false,true,true)&&!receipt.Accept(true,false,true)&&!receipt.Accept(true,true,false),"Foreign owner/item and full/rejected inventory never discover");
        Check(receipt.Accept(true,true,true)&&!receipt.Accept(true,true,true),"Actual inventory increase credited exactly once");
        Check(!new TreasureReceipt{Offer=receipt.Offer}.Accept(true,true,true),"Forecast/cancel/unprepared offer is not receipt");
        Check(TreasureRules.DiscoveryLines(c,profile,null).All(l=>!profile.Rewards.SelectMany(p=>p).Any(id=>l.Contains(c.Items.Single(i=>i.Id==id).Name))),"Undiscovered names concealed");
        var old=JsonSerializer.Deserialize<ArmyLedgerState>("{\"SchemaVersion\":1}")!;
        Check(old.Clone().TreasureJournal.Count==0,"Old sidecar without treasure remains readable");
        old.TreasureJournal=null!;Check(old.Clone().TreasureJournal.Count==0,"Null optional journal initializes safely");
        var index=new ArmyLedgerIndex();var a=new ArmyLedgerState();a.TreasureJournal[profile.Key]=new(){Defeated=3};
        ArmyProgressionRules.BindSnapshot(index,"PRE",a,1,"Data1");
        a.TreasureJournal[profile.Key].Obtained.Add(profile.Rewards[0][0]);a.TreasureJournal[profile.Key].Defeated=4;
        ArmyProgressionRules.BindSnapshot(index,"POST",a,2,"Data2");
        Check(ArmyProgressionRules.ResolveSnapshot(index,"PRE").TreasureJournal[profile.Key].Obtained.Count==0&&ArmyProgressionRules.ResolveSnapshot(index,"POST").TreasureJournal[profile.Key].Obtained.Count==1,"Earlier/later saves restore corresponding discoveries");
        Check(ArmyProgressionRules.ResolveSnapshot(index,"NEW").TreasureJournal.Count==0,"Unrelated/fresh campaign inherits nothing");
        var copy=a.Clone();copy.TreasureJournal[profile.Key].Obtained.Clear();Check(a.TreasureJournal[profile.Key].Obtained.Count==1,"Frozen discovery sets are deep copies");
        string tmp=Path.Combine(Path.GetTempPath(),"treasure-save-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(tmp);
        string ledgerFile=Path.Combine(tmp,"ledger.json");IntPtr owner=(IntPtr)77;
        var pending=ArmyProgressionRules.CapturePendingSaveSnapshot("Save/test/gsd2/Data3","DISCOVERY",owner,a,3)!;
        Directory.CreateDirectory(ledgerFile);
        try
        {
            Check(!ArmyProgressionRules.TryPersistPendingSave(ledgerFile,ref index,pending,ref owner,true,false,out _)&&!index.Snapshots.ContainsKey("DISCOVERY"),"Failed sidecar write cannot publish durable discoveries");
            Directory.Delete(ledgerFile);
            Check(!ArmyProgressionRules.TryPersistPendingSave(ledgerFile,ref index,pending,ref owner,false,false,out _)&&!index.Snapshots.ContainsKey("DISCOVERY"),"Failed native save cannot publish discovery association");
            a.TreasureJournal[profile.Key].Obtained.Clear();
            Check(ArmyProgressionRules.TryPersistPendingSave(ledgerFile,ref index,pending,ref owner,true,false,out _)&&ArmyProgressionRules.ResolveSnapshot(ArmyProgressionRules.LoadIndexFromDisk(ledgerFile).Index,"DISCOVERY").TreasureJournal[profile.Key].Obtained.Count==1,"Successful durable publication uses frozen discovery, not later live mutation");
        }
        finally{if(Directory.Exists(ledgerFile))Directory.Delete(ledgerFile);if(File.Exists(ledgerFile))File.Delete(ledgerFile);if(File.Exists(ledgerFile+".bak"))File.Delete(ledgerFile+".bak");Directory.Delete(tmp);}
        var menu=new GuildMenuNavigation{TreasureRowCount=212,TreasureRegions=new[]{"Tinto Mines"}};menu.OpenDirect(GuildPage.Codex,10);for(int i=0;i<3;i++)menu.Move(false,true);menu.Confirm(false,false,GuildQuestState.NoContract,true);
        menu.Confirm(true,true,GuildQuestState.NoContract,true);Check(menu.Page==GuildPage.TreasureRegions,"Native-control Codex route opens habitat selection");
        menu.Confirm(false,false,GuildQuestState.NoContract,true);menu.Confirm(true,true,GuildQuestState.NoContract,true);Check(menu.Page==GuildPage.TreasureJournal&&menu.RowCount==212&&menu.TreasureRegion=="Tinto Mines","Selected habitat opens the matching journal");
        menu.MovePage(false,true);Check(menu.Focus==GuildRebornScreen.RowsPerPage&&menu.Back()&&menu.Page==GuildPage.TreasureRegions&&menu.Focus==0&&menu.Back()&&menu.Page==GuildPage.Codex&&menu.Focus==3,"Journal pagination and cancellation restore habitat then archive context");
        foreach(double elite in new[]{1d,1.5,2})
        {
            var random=new Random(9020);var counts=new int[5];const int n=200000;
            for(int i=0;i<n;i++){var offer=TreasureRules.Roll(profile,random.NextDouble(),random.Next(100),elite:elite);counts[offer==null?4:(int)offer.Rarity]++;}
            var expected=TreasureRules.Weights(profile,1,1,1,elite);
            for(int i=0;i<4;i++)Check(Math.Abs((double)counts[i]/n-expected[i])<.003,"Seeded distribution matches shared rarity weight");
            Console.WriteLine($"TREASURE ESTIMATE per100 empty-slot victories elite={elite}: Common={counts[0]*100d/n:F2}, Uncommon={counts[1]*100d/n:F2}, Rare={counts[2]*100d/n:F2}, Exceptional={counts[3]*100d/n:F2}, None={counts[4]*100d/n:F2}. Simulation, not gameplay.");
        }
        Console.WriteLine($"PASS: Reforged Treasures {checks} targeted checks; identity/progression, weighted distribution, receipt/discovery, branch restoration and controller journal. Synthetic evidence.");
    }
}
