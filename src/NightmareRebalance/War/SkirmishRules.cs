namespace NightmareRebalance;

internal enum SkirmishObjective { CommanderRout, HoldFort, Breakthrough, TimedRout, EscortHunt, Counterstroke, HoldCommand, GrandTrial }
internal enum SkirmishPersonality { Balanced, Aggressive, Defensive, Flanking, Objective, Support, Attrition, CommanderHunter }
internal enum SkirmishDecision { Native, Continue, Victory, Withdrawal, Defeat }
internal sealed class SkirmishRecord
{
    public int Victories { get; set; }
    public int VeteranVictories { get; set; }
    public long BestTurns { get; set; }
    internal SkirmishRecord Clone() => new() { Victories=Victories, VeteranVictories=VeteranVictories, BestTurns=BestTurns };
}

// Evaluates facts observed from original native UNIT_TYPE records. It never
// moves a unit, invents an attack, modifies a flag or directly calls an ending.
internal static class SkirmishRules
{
    internal static int BaseReward(SkirmishSpec? contract,bool veteran) =>
        contract == null ? TrainingResultRules.Potch(veteran) :
        veteran ? (int)Math.Round(contract.BasePotch * 1.35, MidpointRounding.AwayFromZero) : contract.BasePotch;

    internal static bool Valid(SkirmishSpec s) => s.BaseWarNumber is 1 or 2 or 3 &&
        Enum.IsDefined(typeof(SkirmishObjective),s.Objective) && Enum.IsDefined(typeof(SkirmishPersonality),s.Personality) &&
        s.RequiredRouts is >=0 and <=7 && s.MinimumTurn is >=0 and <=30 &&
        s.MaximumTurn is >=4 and <=40 && s.MinimumTurn<=s.MaximumTurn &&
        s.MinimumAllies is >=1 and <=15 && s.EnemyAtkBonus is >=0 and <=3 && s.EnemyDefBonus is >=0 and <=3 &&
        (s.Objective is not (SkirmishObjective.HoldFort or SkirmishObjective.Counterstroke) || s.BaseWarNumber==2) &&
        (s.Objective!=SkirmishObjective.Breakthrough || s.BaseWarNumber==3);

    internal static SkirmishDecision Decide(SkirmishSpec s, long turn, IReadOnlyList<WarUnitState> units)
    {
        if(!Valid(s)||turn<1||units.Count!=30)return SkirmishDecision.Native;
        var keys=new HashSet<(int,int)>();
        foreach(var u in units)
            if(u.Force is <0 or >1||u.Slot is <0 or >14||u.Flag is <0 or >2||!keys.Add((u.Force,u.Slot))||
                (u.Flag==1&&(u.X is <0 or >15||u.Y is <0 or >11)))return SkirmishDecision.Native;
        var hero=units.Single(u=>u.Force==0&&u.Slot==0);
        var command=units.Single(u=>u.Force==1&&u.Slot==0);
        // Missing original command identities cannot authorize a replacement.
        if(hero.Flag==0||command.Flag==0)return SkirmishDecision.Native;
        int alive=units.Count(u=>u.Force==0&&u.Flag==1);
        // Preserve the native fort-breach priority even on a simultaneous rout.
        if(s.BaseWarNumber==2 && units.Any(u=>u.Force==1&&u.Flag==1&&u.X is >=3 and <=5&&u.Y is >=6 and <=8))
            return SkirmishDecision.Withdrawal;
        if(hero.Flag==2||alive==0)return SkirmishDecision.Defeat;
        int escorts=units.Count(u=>u.Force==1&&u.Slot!=0&&u.Flag==2);
        bool commander=command.Flag==2;
        bool enough=alive>=s.MinimumAllies;
        // At the deadline the player still receives a final valid completion
        // check. Beyond it no late rout can turn a withdrawal into a payout.
        bool won=turn<=s.MaximumTurn && (s.Objective switch
        {
            SkirmishObjective.CommanderRout or SkirmishObjective.TimedRout => commander,
            SkirmishObjective.HoldFort => commander || turn>s.MinimumTurn&&enough,
            SkirmishObjective.Breakthrough => commander || turn>=s.MinimumTurn&&escorts>=s.RequiredRouts&&hero.X is >=4 and <=6&&hero.Y is >=1 and <=3,
            SkirmishObjective.EscortHunt => commander || escorts>=s.RequiredRouts,
            SkirmishObjective.Counterstroke => commander&&turn>=s.MinimumTurn,
            SkirmishObjective.HoldCommand => commander || turn>s.MinimumTurn&&escorts>=s.RequiredRouts&&enough,
            SkirmishObjective.GrandTrial => commander&&escorts>=s.RequiredRouts&&enough,
            _ => false
        });
        if(won)return SkirmishDecision.Victory;
        // A routed commander removes the remaining opposition's original
        // command owner; do not extend an already ended native battle forever.
        if(commander||turn>s.MaximumTurn)return SkirmishDecision.Withdrawal;
        return SkirmishDecision.Continue;
    }

    internal static string ObjectiveText(SkirmishSpec s) => s.Objective switch
    {
        SkirmishObjective.HoldFort => $"Hold the fort through turn {s.MinimumTurn} with {s.MinimumAllies}+ squads, or rout the commander",
        SkirmishObjective.Breakthrough => $"Rout {s.RequiredRouts} escorts + command to northern passage, or rout commander",
        SkirmishObjective.EscortHunt => $"Rout {s.RequiredRouts} escorts or the enemy commander by turn {s.MaximumTurn}",
        SkirmishObjective.Counterstroke => $"Hold to turn {s.MinimumTurn}; rout commander by turn {s.MaximumTurn}",
        SkirmishObjective.HoldCommand => $"Hold through turn {s.MinimumTurn}: {s.MinimumAllies}+ squads, {s.RequiredRouts} escorts; or commander rout",
        SkirmishObjective.GrandTrial => $"Rout commander + {s.RequiredRouts} escorts; retain {s.MinimumAllies}+ squads",
        SkirmishObjective.TimedRout => $"Rout the enemy commander by turn {s.MaximumTurn}",
        _ => "Rout the enemy commander"
    };
    internal static string Readiness(SkirmishSpec s) => s.Objective==SkirmishObjective.GrandTrial?
        "Advanced army · doctrines and mutual support recommended":s.BaseWarNumber==3?
        "Developed army · protect your command and support units":"Foundational training · all original allied squads controllable";
    internal static string Progress(SkirmishSpec s,long turn,IReadOnlyList<WarUnitState> units)
    {
        int allies=units.Count(u=>u.Force==0&&u.Flag==1),enemies=units.Count(u=>u.Force==1&&u.Flag==1),routs=units.Count(u=>u.Force==1&&u.Slot>0&&u.Flag==2);
        return $"Turn {turn}/{s.MaximumTurn} · Allies {allies} · Enemies {enemies}"+(s.RequiredRouts>0?$" · Escorts {routs}/{s.RequiredRouts}":"");
    }

    internal static int PersonalityScore(int before,SkirmishSpec s,bool veteran,TacticalUnit actor,int action,int chance,TacticalFacts f,WarManeuver m)
    {
        if(!Valid(s)||action is <0 or >2||chance is <0 or >100||actor.Hp<=actor.Damage||actor.Damage<0)return before;
        bool strike=action==0&&chance>=35;
        int delta=s.Personality switch
        {
            SkirmishPersonality.Aggressive => (strike?6:0)+(action==1&&f.Progress?4:0),
            SkirmishPersonality.Defensive => Math.Clamp(m.CommanderGuardGain,-1,1)*7-(actor.Damage>0?Math.Min(3,f.ImmediateThreat)*2:0),
            SkirmishPersonality.Flanking => (strike&&f.CommanderExposure>=2?7:0)+(action==1&&f.Progress?3:0)-(action==1&&f.NearbyAllies>2?4:0),
            SkirmishPersonality.Objective => action==1?Math.Clamp(m.Approach,-2,2)*5:strike?3:0,
            SkirmishPersonality.Support => (action==2&&f.Utility>0&&f.FriendlyVictims==0?8:0)+Math.Clamp(m.ScreenGain,-2,2)*3,
            SkirmishPersonality.Attrition => (strike&&f.NeededHits==1?8:0)-(m.TargetCounters&&actor.Hp-actor.Damage<=1?7:0),
            SkirmishPersonality.CommanderHunter => (strike?Math.Min(3,f.CommanderExposure)*3:0)+Math.Clamp(m.CommanderGuardGain,-1,1)*4,
            _ => 0
        };
        int limit=veteran?20:14; if(veteran)delta=delta*5/4;
        return (int)Math.Clamp((long)before+Math.Clamp(delta,-limit,limit),-30000,30000);
    }

    internal static void RecordVictory(ArmyLedgerState ledger,string id,long turns,bool veteran)
    {
        if(!Reforged2Rules.Skirmishes.Any(s=>s.Id==id)||turns<1)return;
        ledger.TrainingRecords??=new(StringComparer.Ordinal);
        if(!ledger.TrainingRecords.TryGetValue(id,out var record)||record==null)ledger.TrainingRecords[id]=record=new();
        record.Victories=Math.Min(int.MaxValue-1,Math.Max(0,record.Victories))+1;
        if(veteran)record.VeteranVictories=Math.Min(int.MaxValue-1,Math.Max(0,record.VeteranVictories))+1;
        if(record.BestTurns<=0||turns<record.BestTurns)record.BestTurns=turns;
    }
}
