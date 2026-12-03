using NightmareRebalance;

internal static class S2TowerDependencyTests
{
    internal static void Run()
    {
        bool Allowed(bool verified, bool noCheat, string target, string method, string stage) =>
            S2TowerDependencyRules.AllowsPatch(verified, noCheat, target, method, stage);
        void Check(bool value, string message) { if (!value) throw new Exception("S2Tower dependency: " + message); }
        Check(Allowed(true,true,"MACHICON.EventInit","S2Tower.EventInjector.Prefix","prefix"),"reviewed field hook");
        Check(Allowed(true,true,"EVENTCON.EventMain","S2Tower.Orbs+LiveObjects.Prefix","prefix"),"reviewed tower object hook");
        Check(Allowed(true,true,"BattleMonsterCharacter.Init","S2Tower.OneHitKills.Postfix","postfix"),"inactive debug postfix");
        Check(!Allowed(false,true,"MACHICON.EventInit","S2Tower.EventInjector.Prefix","prefix"),"unverified package must remain conflicting");
        Check(!Allowed(true,false,"BattleMonsterCharacter.Init","S2Tower.OneHitKills.Postfix","postfix"),"one-hit cheat must remain conflicting");
        Check(!Allowed(true,true,"MACHICON.EventInit","S2Tower.Unknown.Prefix","prefix"),"owner ID cannot authorize unknown method");
        Check(!Allowed(true,true,"MACHICON.EventInit","S2Tower.EventInjector.Prefix","postfix"),"wrong patch stage");
        Check(!Allowed(true,true,"EVENTCON.EventEnd","S2Tower.EventInjector.Prefix","prefix"),"wrong target");
        Check(!Allowed(true,true,"MACHICON.EventInit","S2Tower.EventInjector.Prefix","transpiler"),"no native body rewriting exemption");
        string root=Path.Combine(Path.GetTempPath(),"reforged-s2tower-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            for(int i=0;i<20;i++)File.WriteAllText(Path.Combine(root,i+".txt"),"fixture "+i);
            string before=S2TowerDependencyRules.PackageFingerprint(root);
            Check(before.Length==64 && before!=S2TowerDependencyRules.PackageSha256,"same file count does not establish trusted package");
            File.AppendAllText(Path.Combine(root,"3.txt"),"changed");
            Check(S2TowerDependencyRules.PackageFingerprint(root)!=before,"tampered resource changes package identity");
            File.Delete(Path.Combine(root,"3.txt"));
            Check(S2TowerDependencyRules.PackageFingerprint(root)=="","incomplete package cannot be admitted");
        }
        finally {Directory.Delete(root,true);}
        Console.WriteLine("PASS: S2Tower dependency rejects altered packages, missing assets, cheats, unknown methods and patch stages. Component evidence only.");
    }
}
