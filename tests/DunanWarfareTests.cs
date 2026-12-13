using NightmareRebalance;
using System.Text.Json;

internal static class DunanWarfareTests
{
    internal static void Run()
    {
        int checks=0;
        void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("DunanWarfareTests: "+label);}
        var specs=Reforged2Rules.Skirmishes;
        Check(SkirmishRules.BaseReward(specs[1],true)==2970&&SkirmishRules.BaseReward(specs[1],false)==2200,"Fort Veteran briefing and receipt share the 35% premium");
        Check(specs.Length==10&&specs.Select(s=>s.Id).Distinct().Count()==10,"Ten stable, unique contracts");
        Check(specs.All(SkirmishRules.Valid),"Every contract has a bounded supported objective");
        Check(specs.Select(s=>s.BaseWarNumber).Distinct().Order().SequenceEqual(new byte[]{1,2,3}),"Only established original transition families");
        Check(specs.All(s=>!s.GrantEnemyCritical&&s.EnemyAtkBonus<=2&&s.EnemyDefBonus<=1),"No blanket critical/stat piles");
        Check(specs.Select(s=>s.Objective).Distinct().Count()>=7,"Objectives differ mechanically");
        List<WarUnitState> Board(int allies=4,int enemies=7)
        {
            var units=new List<WarUnitState>();
            for(int side=0;side<2;side++)for(int slot=0;slot<15;slot++)units.Add(new(side,slot,slot<(side==0?allies:enemies)?1:0,side==0?1:12,side==0?10:1));
            return units;
        }
        void Set(List<WarUnitState> b,int side,int slot,int? flag=null,int? x=null,int? y=null)
        {int at=side*15+slot;var old=b[at];b[at]=old with{Flag=flag??old.Flag,X=x??old.X,Y=y??old.Y};}
        var basic=specs[0];var board=Board();
        Check(SkirmishRules.Decide(basic,1,board)==SkirmishDecision.Continue,"No synthetic opening victory");
        Set(board,1,0,2);Check(SkirmishRules.Decide(basic,4,board)==SkirmishDecision.Victory,"Earned original command rout");
        Set(board,0,0,2);Check(SkirmishRules.Decide(basic,4,board)==SkirmishDecision.Defeat,"Own commander loss has priority");
        board=Board();var fort=specs[1];
        Check(SkirmishRules.Decide(fort,7,board)==SkirmishDecision.Continue,"Fort cannot pay early");
        Check(SkirmishRules.Decide(fort,8,board)==SkirmishDecision.Continue,"Current eighth turn is not eight fully completed rounds");
        Check(SkirmishRules.Decide(fort,9,board)==SkirmishDecision.Victory,"Fort held through eight full rounds");
        Set(board,1,1,x:4,y:7);Set(board,1,0,2);
        Check(SkirmishRules.Decide(fort,8,board)==SkirmishDecision.Withdrawal,"Native breach overrides simultaneous command rout");
        board=Board(allies:1);Check(SkirmishRules.Decide(fort,8,board)==SkirmishDecision.Continue,"Minimum surviving squads actually enforced");
        Check(SkirmishRules.Decide(fort,12,board)==SkirmishDecision.Continue,"Entire final fort turn remains available");
        Check(SkirmishRules.Decide(fort,13,board)==SkirmishDecision.Withdrawal,"Unfulfilled fort exercise ends after final turn without victory");
        board=Board();var passage=specs[2];Set(board,0,0,x:5,y:2);Set(board,1,1,2);
        Check(SkirmishRules.Decide(passage,4,board)==SkirmishDecision.Continue,"Geography alone cannot satisfy escort objective");
        Set(board,1,2,2);Check(SkirmishRules.Decide(passage,4,board)==SkirmishDecision.Victory,"Actual northern passage and two escorts satisfy breakthrough");
        Set(board,0,0,x:5,y:4);Check(SkirmishRules.Decide(passage,4,board)==SkirmishDecision.Continue,"Wrong position remains in battle");
        board=Board();var timed=specs[3];
        Check(SkirmishRules.Decide(timed,8,board)==SkirmishDecision.Continue,"A failed first action cannot consume the rest of the final deadline turn");
        Set(board,1,0,2);
        Check(SkirmishRules.Decide(timed,8,board)==SkirmishDecision.Victory,"Last permitted turn can earn victory");
        Check(SkirmishRules.Decide(timed,9,board)==SkirmishDecision.Withdrawal,"Late command rout cannot create a payout");
        board=Board();Set(board,1,1,2);Set(board,1,2,2);
        Check(SkirmishRules.Decide(specs[5],3,board)==SkirmishDecision.Victory,"Escort hunt can end without defeating command");
        Check(SkirmishRules.Decide(specs[4],3,board)==SkirmishDecision.Continue,"Larger escort objective differs on same board");
        Check(SkirmishRules.Decide(specs[8],8,board)==SkirmishDecision.Withdrawal,"Raid deadline is authoritative");
        board=Board();Set(board,1,0,2);Check(SkirmishRules.Decide(specs[6],5,board)==SkirmishDecision.Withdrawal,"Premature counterstroke explicitly earns no victory");
        Check(SkirmishRules.Decide(specs[6],6,board)==SkirmishDecision.Victory,"Prepared counterstroke succeeds");
        board=Board();Set(board,1,1,2);Set(board,1,2,2);
        Check(SkirmishRules.Decide(specs[7],9,board)==SkirmishDecision.Continue,"Command stand cannot end before survival objective");
        Check(SkirmishRules.Decide(specs[7],10,board)==SkirmishDecision.Continue,"Current tenth round has not completed");
        Check(SkirmishRules.Decide(specs[7],11,board)==SkirmishDecision.Victory,"Command stand combines full-round survival and attrition");
        board=Board();Set(board,1,0,2);for(int i=1;i<=3;i++)Set(board,1,i,2);
        Check(SkirmishRules.Decide(specs[9],10,board)==SkirmishDecision.Withdrawal,"Grand Trial requires four real escort routs");
        Set(board,1,4,2);Check(SkirmishRules.Decide(specs[9],10,board)==SkirmishDecision.Victory,"Grand Trial checks command, escorts and survivors");
        Set(board,0,0,0);Check(SkirmishRules.Decide(specs[9],10,board)==SkirmishDecision.Native,"Missing native command is unknown ownership");
        board=Board();board[29]=board[28];Check(SkirmishRules.Decide(basic,4,board)==SkirmishDecision.Native,"Duplicate native slots cannot invent a result");
        board=Board();Set(board,0,0,x:16);Check(SkirmishRules.Decide(basic,4,board)==SkirmishDecision.Native,"Invalid coordinates fall back to original");
        Check(SkirmishRules.Decide(basic,4,board.Take(29).ToArray())==SkirmishDecision.Native,"Incomplete native army retains original outcome");
        var actor=new TacticalUnit(1,1,1,0,3,1,false);
        var facts=new TacticalFacts(1,0,1,1,0,2,4,2,0,false,true,1);
        var maneuver=new WarManeuver(1,0,1,1,1,2,true);
        var scores=specs.Select(s=>SkirmishRules.PersonalityScore(100,s,false,actor,0,65,facts,maneuver)).Distinct().Count();
        Check(scores>=4,"Scenario personalities make distinct legal-candidate preferences");
        foreach(var spec in specs)foreach(int action in new[]{0,1,2})foreach(int score in new[]{-30000,-100,100,30000})
        {
            int after=SkirmishRules.PersonalityScore(score,spec,false,actor,action,65,facts,maneuver);
            Check(after is >=-30000 and <=30000&&Math.Abs(after-score)<=14,"Bounded preference never produces illegal/extreme scores");
        }
        Check(SkirmishRules.PersonalityScore(10,basic,false,actor,3,65,facts,maneuver)==10,"Unknown native action retains original score");
        var ledger=JsonSerializer.Deserialize<ArmyLedgerState>("{}")!;
        Check(ledger.Clone().TrainingRecords.Count==0,"Old ledger missing records stays readable");
        SkirmishRules.RecordVictory(ledger,basic.Id,8,false);var old=ledger.Clone();
        SkirmishRules.RecordVictory(ledger,basic.Id,6,true);
        Check(old.TrainingRecords[basic.Id].Victories==1&&ledger.TrainingRecords[basic.Id].Victories==2,"Victory history snapshots are deep copies");
        Check(ledger.TrainingRecords[basic.Id].VeteranVictories==1&&ledger.TrainingRecords[basic.Id].BestTurns==6,"Veteran history and best objective time persist");
        SkirmishRules.RecordVictory(ledger,"unknown",1,true);Check(ledger.TrainingRecords.Count==1,"Unknown contract cannot add history");
        var index=new ArmyLedgerIndex();ArmyProgressionRules.BindSnapshot(index,"PRE",old,10);ArmyProgressionRules.BindSnapshot(index,"POST",ledger,20);
        Check(ArmyProgressionRules.ResolveSnapshot(index,"PRE").TrainingRecords[basic.Id].Victories==1&&ArmyProgressionRules.ResolveSnapshot(index,"POST").TrainingRecords[basic.Id].Victories==2,"Earlier/later native-save associations retain corresponding history");
        Check(ArmyProgressionRules.ResolveSnapshot(index,"FRESH").TrainingRecords.Count==0,"Fresh campaign inherits no custom-war history");
        ledger.TrainingRecords=null!;Check(ledger.Clone().TrainingRecords.Count==0,"Explicit null optional history safely initializes");
        var p=new[]{new CommanderParticipation(3,"Flik",false,false),new CommanderParticipation(3,"Flik",true,true)};
        var xpA=new ArmyLedgerState();var xpB=new ArmyLedgerState();
        ArmyProgressionRules.AwardTrainingXp(xpA,p,false,DrillDirective.None,8,false);
        ArmyProgressionRules.AwardTrainingXp(xpB,p.Reverse().ToArray(),false,DrillDirective.None,8,false);
        Check(xpA.Commanders[3].Xp==70&&xpA.Commanders[3].Xp==xpB.Commanders[3].Xp,"Participation role order cannot discard leader/survival credit");
        xpA.Commanders[3].Xp=99999;ArmyProgressionRules.AwardTrainingXp(xpA,p,false,DrillDirective.None,8,false);
        Check(xpA.Commanders[3].Xp==100069,"Long-term optional training no longer has arbitrary 99999 XP ceiling");
        xpA.Commanders[3].Xp=int.MaxValue-5;ArmyProgressionRules.AwardTrainingXp(xpA,p,false,DrillDirective.None,8,false);
        Check(xpA.Commanders[3].Xp==int.MaxValue,"Numeric overflow cannot erase progression");
        Check(ArmyProgressionRules.PromotionSummary(new(){Xp=100}).Contains("250")&&ArmyProgressionRules.RankBenefits(ArmyRank.Marshal).Contains("+3 ATK"),"Visible next promotion matches implemented native stat bonuses");
        var officers=new[]{new CommanderParticipation(3,"Flik",true,true),new CommanderParticipation(4,"Viktor",false,true),new CommanderParticipation(4,"Viktor",false,true)};
        var college=new ArmyLedgerState();college.CastleUpgrades.Add("war-college");
        college.Commanders[3]=new(){NameId=3,Xp=20};
        var collegeSummary=ArmyProgressionRules.AwardTrainingXp(college,officers,false,DrillDirective.None,8,false);
        Check(college.Commanders[3].Xp==108&&college.Commanders[4].Xp==66,"College gives 25 percent per real role, never duplicate support flat bonus");
        Check(collegeSummary.LeaderXp==88&&collegeSummary.RanksGained==1,"College promotions and visible award include the full real bonus");
        var ordinary=new ArmyLedgerState();ArmyProgressionRules.AwardTrainingXp(ordinary,officers,false,DrillDirective.None,8,false);
        Check(ordinary.Commanders[3].Xp==70&&ordinary.Commanders[4].Xp==53,"No College retains baseline role awards");
        var story=new ArmyLedgerState();story.CastleUpgrades.Add("war-college");
        var storySummary=ArmyProgressionRules.AwardStoryWarXp(story,officers);
        Check(story.Commanders[3].Xp==100&&story.Commanders[4].Xp==75&&storySummary.LeaderXp==100,"College really applies to original story-war XP too");
        Check(storySummary.CommandersUpdated==2&&storySummary.RanksGained==1,"Story duplicates cannot double the College award or promotion count");
        story.Commanders[3].Xp=int.MaxValue-5;ArmyProgressionRules.AwardStoryWarXp(story,officers);
        Check(story.Commanders[3].Xp==int.MaxValue,"College cannot overflow long-term commander XP");
        Console.WriteLine($"PASS: Dunan warfare {checks} rules/ownership/objective/AI/history checks. Synthetic armies; not a rendered tactical battle.");
    }
}
