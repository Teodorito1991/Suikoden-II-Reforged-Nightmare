using NightmareRebalance;

internal static class GuildAscensionTests
{
    internal static void Run(Action<bool,string> check)
    {
        var menu=new GuildMenuNavigation{TreasureRegions=new[]{"Greenhill City","Tinto Mines"},TreasureRowCount=7};
        GuildChoice Confirm(){menu.Confirm(false,false,GuildQuestState.NoContract,true);return menu.Confirm(true,true,GuildQuestState.NoContract,true);}
        void OpenService(GuildPage page){menu.Open(false,10);int index=Array.IndexOf(GuildMenuNavigation.Services,page);check(index>=0,"Headquarters service exists");for(int i=0;i<index;i++)menu.Move(false,true);Confirm();}
        OpenService(GuildPage.Quartermaster);
        check(menu.Page==GuildPage.Quartermaster&&menu.RowCount==Reforged2Rules.QuartermasterStock.Length,"Supplies open directly, without castle upgrades ahead of them");
        for(int i=0;i<Reforged2Rules.QuartermasterStock.Length;i++)
        {
            OpenService(GuildPage.Quartermaster);for(int j=0;j<i;j++)menu.Move(false,true);
            check(Confirm()==GuildChoice.None&&menu.Page==GuildPage.PurchaseConfirm&&menu.Focus==0,"Each supply starts a decline-first transaction confirmation");
            check(menu.PurchaseIndex==Reforged2Rules.CastleUpgrades.Length+i,"Supply confirmation retains exact original audited transaction identity");
            check(menu.Confirm(true,true,GuildQuestState.NoContract,true)==GuildChoice.None,"Held first confirm cannot spend currency");
            check(Confirm()==GuildChoice.None&&menu.Page==GuildPage.Quartermaster&&menu.Focus==i,"Default confirmation declines without changing selected supply");
            Confirm();menu.Move(false,true);
            check(Confirm()==GuildChoice.BuyQuartermaster&&menu.Page==GuildPage.Quartermaster&&menu.Focus==i,"Explicit second confirmation yields one purchase request and returns to selected supply");
            check(menu.Confirm(true,true,GuildQuestState.NoContract,true)==GuildChoice.None,"Holding accepted confirmation cannot queue another purchase");
        }
        for(int i=0;i<Reforged2Rules.CastleUpgrades.Length;i++)
        {
            OpenService(GuildPage.CastleDevelopment);for(int j=0;j<i;j++)menu.Move(false,true);Confirm();
            check(menu.PurchaseIndex==i&&menu.Page==GuildPage.PurchaseConfirm,"Castle improvements retain their original transaction indices");
            check(menu.Back()&&menu.Page==GuildPage.CastleDevelopment&&menu.Focus==i,"Cancelling a castle purchase restores its exact selection");
        }
        OpenService(GuildPage.ArmyCommand);Confirm();
        check(menu.Page==GuildPage.Training&&menu.RowCount==4,"Native drill list excludes management settings and unsupported extended records");
        menu.Back();menu.Move(false,true);Confirm();
        check(menu.Page==GuildPage.Training&&menu.RowCount==10,"Custom scenarios have their own selection list");
        for(int i=0;i<7;i++)menu.Move(false,true);Confirm();
        check(menu.Page==GuildPage.Difficulty&&menu.Drill==13,"Custom selection maps visible row to preserved native drill ID");
        check(menu.Back()&&menu.Page==GuildPage.Training&&menu.Focus==7&&menu.Back()&&menu.Page==GuildPage.ArmyCommand&&menu.Focus==1,"Battle cancellation restores both selected scenario and army category");
        OpenService(GuildPage.Codex);for(int i=0;i<3;i++)menu.Move(false,true);Confirm();
        check(menu.Page==GuildPage.TreasureRegions&&menu.RowCount==2,"Treasure archive starts with recorded habitats");
        menu.Move(false,true);Confirm();
        check(menu.Page==GuildPage.TreasureJournal&&menu.TreasureRegion=="Tinto Mines","Habitat selection retains its identity for the filtered runtime journal");
        menu.MovePage(false,true);
        check(menu.Focus==6&&menu.Back()&&menu.Page==GuildPage.TreasureRegions&&menu.Focus==1,"Large journal page movement and cancel retain habitat focus");
        check(menu.Back()&&menu.Page==GuildPage.Codex&&menu.Focus==3,"Habitat cancel returns to the archive route");
        var cards=GuildMenuNavigation.Services.Select(p=>new GuildMenuRow(p.ToString(),"Native service")).Append(new("Leave","Return to castle")).ToArray();
        for(int focus=0;focus<cards.Length;focus++)
        {
            var view=new GuildMenuView("COMMAND CENTER",cards,focus,"Selected service","Rank and balance","Active contract and service information","Earned army progress","Save normally","Welcome","Open","Close",false,Layout:GuildLayout.CommandCenter);
            check(ReferenceEquals(GuildRebornScreen.Paginate(view),view),"Command dashboard keeps all category cards visible");
            var row=GuildRebornScreen.Row(view,focus);
            check(row.X>=0&&row.Y>=92&&row.X+row.W<=748&&row.Y+row.H<=546,"Every dashboard focus highlight stays inside its card panel");
            check(GuildRebornScreen.Text(view).All(t=>t.Box.X>=0&&t.Box.Y>=0&&t.Box.X+t.Box.W<=GuildRebornScreen.Width&&t.Box.Y+t.Box.H<=GuildRebornScreen.Height),"Dashboard text bounds remain inside the shared logical viewport");
        }
        foreach(var (w,h) in new[]{(1280,720),(1920,1080),(2560,1440),(3440,1440),(3840,2160)})
        {
            float scale=GuildRebornScreen.Scale(w,h);
            check(scale>0&&GuildRebornScreen.Width*scale<=w-47&&GuildRebornScreen.Height*scale<=h-47,"Headquarters viewport fits required resolution without aspect-ratio stretching");
        }
        var many=Enumerable.Range(0,212).Select(i=>new GuildMenuRow("Known monster "+i,"Recorded habitat")).ToArray();
        for(int focus=0;focus<many.Length;focus++)
        {
            var view=GuildRebornScreen.Paginate(new("TREASURE BESTIARY",many,focus,"","","","","","","","",false));
            check(view.Rows[view.Focus]==many[focus]&&view.Rows.Length<=6,"All 212 journal selections remain visible through pagination");
        }
        Console.WriteLine("PASS: Dunan headquarters categories, exact transaction confirmation, battle ID mapping, habitat browsing and five-resolution layout. Component evidence, not rendered acceptance.");
    }
}
