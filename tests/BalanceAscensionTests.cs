using System.Reflection;
using System.Text.Json;
using NightmareRebalance;

internal static class BalanceAscensionTests
{
    internal static void Run()
    {
        int checks=0;
        void Check(bool yes,string message){checks++;if(!yes)throw new Exception("Ascension balance: "+message);}
        var guard=new DefendRecoveryTracker();
        Check(!guard.TryRecover(1,0,0,true),"Miss/zero damage cannot earn guard sustain");
        Check(!guard.TryRecover(1,0,40,false),"Unguarded hit cannot earn sustain");
        Check(guard.CanRecover(1,0,40,true)&&guard.CanRecover(50,0,40,true),"Queries including future turns do not claim state");
        Check(guard.TryRecover(1,0,40,true),"First real guarded hit claims recovery");
        for(int enemy=0;enemy<6;enemy++)Check(!guard.TryRecover(1,0,40,true),"Other enemy/hit cannot repeat same defender recovery");
        Check(guard.TryRecover(1,1,40,true),"Another actual AoE defender retains own recovery");
        Check(guard.CanRecover(20,0,40,true)&&!guard.TryRecover(1,0,40,true),"Future preview leaves current-turn receipt intact");
        Check(guard.TryRecover(2,0,40,true),"Next native turn permits one recovery");
        Check(!guard.TryRecover(1,2,40,true),"Stale prior turn is rejected");
        Check(!guard.TryRecover(2,6,40,true)&&!guard.TryRecover(-1,0,40,true),"Foreign slots and invalid turns rejected");
        guard.Clear();Check(guard.TryRecover(0,0,40,true),"New encounter clears prior defender ownership");

        Check(CombatSustainRules.Lifesteal(100,.05)==5,"Native hundred-damage Berserker receipt heals five");
        Check(CombatSustainRules.Lifesteal(65,.05)==3,"Shielded sixty-five-damage receipt does not heal from original hundred");
        Check(CombatSustainRules.Lifesteal(1,.36)==1,"Stacked minimums cannot heal five HP from one committed damage");
        Check(CombatSustainRules.Lifesteal(0,.36)==0&&CombatSustainRules.Lifesteal(-1,.36)==0,"Misses/cancelled damage cannot heal");
        Check(CombatSustainRules.Lifesteal(100,double.NaN)==0&&CombatSustainRules.Lifesteal(100,-1)==0,"Invalid rates cannot manufacture HP");
        Check(CombatSustainRules.Lifesteal(225,.18)==41,"Final capped damage is authoritative recovery basis");

        Check(!CombatSustainRules.IsBossCombatant(true,false,1700),"Audited ordinary Bronzem is not a boss by HP");
        Check(CombatSustainRules.IsBossCombatant(true,true,1700),"Owned optional boss retains explicit mechanics");
        Check(CombatSustainRules.IsBossCombatant(false,false,6500),"Unchanged admitted native boss fallback");
        Check(!CombatSustainRules.IsBossCombatant(false,false,100),"Low HP unknown cannot acquire boss mechanics");
        Check(NightmareReworkRules.BattleFatigueMultiplier(7,ZoneHazard.Calm)==1,"Ordinary recovery strategy gets seven-turn opening");
        Check(NightmareReworkRules.BattleFatigueMultiplier(5,ZoneHazard.BloodMist)==1&&NightmareReworkRules.BattleFatigueMultiplier(6,ZoneHazard.BloodMist)>1,"Blood Mist still escalates earlier");
        Check(Math.Abs(NightmareReworkRules.BattleFatigueMultiplier(10,ZoneHazard.Calm)-1.12)<1e-9,"Measured turn-ten fatigue budget");
        Check(NightmareReworkRules.BattleFatigueMultiplier(int.MaxValue,ZoneHazard.Calm)==1.30,"Long and extreme turn counts stay finite");
        double previous=1;
        for(int turn=0;turn<30;turn++){double next=NightmareReworkRules.BattleFatigueMultiplier(turn,ZoneHazard.Calm);Check(next>=previous&&next<=1.30,"Gradual bounded pressure");previous=next;}

        string Read(string name){using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("ReforgedContent."+name)!;using var reader=new StreamReader(stream);return reader.ReadToEnd();}
        using var pacing=JsonDocument.Parse(Read("combat-reforged.json"));
        var roles=pacing.RootElement.GetProperty("RolePacing").EnumerateArray().ToArray();
        var bulwark=roles.Single(x=>x.GetProperty("Role").GetString()=="Bulwark");
        var caster=roles.Single(x=>x.GetProperty("Role").GetString()=="FragilePressure");
        Check(bulwark.GetProperty("HpMultiplier").GetDouble()==1.45&&bulwark.GetProperty("DamageMultiplier").GetDouble()==1.25,"Armored pacing favors pressure over inflated durability");
        Check(caster.GetProperty("HpMultiplier").GetDouble()==1.15&&caster.GetProperty("DamageMultiplier").GetDouble()==1.30,"Caster pacing preserves fragile threat identity");
        using var enemies=JsonDocument.Parse(Read("enemy-profiles.json"));
        Check(enemies.RootElement.GetProperty("Profiles").EnumerateArray().Count(x=>x.GetProperty("ExpectedHp").GetInt32()>=1200)==8,"Eight native ordinary records require explicit classification");
        Console.WriteLine($"PASS: Dunan balance {checks} targeted checks; sustain ownership, final-damage healing, native ordinary identity and pressure budgets. Component evidence only.");
    }
}
