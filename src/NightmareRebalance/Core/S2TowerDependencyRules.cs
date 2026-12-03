using System.Security.Cryptography;
using System.Text;

namespace NightmareRebalance;

// Only metadata/hashes for the separately distributed, unmodified dependency.
// No S2Tower code, event data or artwork is included in this repository.
internal static class S2TowerDependencyRules
{
    internal const string Guid = "dimir.s2tower";
    internal const string Version = "0.9.0";
    internal const string DllSha256 = "2B09C4DDD543E651E86BD9AFF1B265EEB9DB63F2D16A6EC2491C15FDF6BB6732";
    internal const string ArchiveSha256 = "48C36C9712560AFCE28558086549F2462121782FF236A09F84B87A47B7F155FF";
    internal const string PackageSha256 = "892E8E4E88F19B0E1D889C5AA02FC950E36B074AAA390EEB3802FD18E0D113FF";
    internal const string Url = "https://www.nexusmods.com/suikoden1and2hdremaster/mods/34";

    internal static string PackageFingerprint(string directory)
    {
        var files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
        if (files.Length != 20) return "";
        var rows = files.Select(path => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))) + "  " +
            Path.GetRelativePath(directory, path).Replace('\\', '/')).OrderBy(s => s, StringComparer.Ordinal);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", rows) + "\n")));
    }

    internal static bool AllowsPatch(bool packageVerified, bool oneHitKillsOff,
        string target, string patchMethod, string stage)
    {
        if (!packageVerified || !oneHitKillsOff) return false;
        return (target, patchMethod, stage) switch
        {
            ("MACHICON.EventInit", "S2Tower.EventInjector.Prefix", "prefix") => true,
            ("EVENTCON.EventMain", "S2Tower.DebugWarpKeys.Prefix", "prefix") => true,
            ("EVENTCON.EventMain", "S2Tower.Orbs+LiveObjects.Prefix", "prefix") => true,
            ("EVENTCON.EventMain", "S2Tower.Trace.Postfix", "postfix") => true,
            ("BattleMonsterCharacter.Init", "S2Tower.OneHitKills.Postfix", "postfix") => true,
            ("BattleMonsterCharacter.MakeNewMonster", "S2Tower.OneHitKills.Postfix", "postfix") => true,
            _ => false
        };
    }
}
