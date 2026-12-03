using System.Reflection;
using System.Security.Cryptography;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace NightmareRebalance;

internal static class S2TowerCompatibility
{
    static Assembly? verifiedAssembly;
    static Type? entry;
    internal static bool Installed { get; private set; }
    internal static bool PackageVerified => verifiedAssembly != null;
    internal static string Status { get; private set; } = "S2Tower is not installed. Download it separately for the walkable Sajah dungeon.";
    static bool DebugOff => ReadBool("OneHitKills") == false && ReadBool("DebugWarps") == false && ReadBool("DebugTrace") == false;
    internal static bool Ready => PackageVerified && ReadBool("TowerArt") == true && DebugOff;
    static bool? ReadBool(string name) => entry?.GetField(name, BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) is ConfigEntry<bool> option ? option.Value : null;

    internal static void Initialize()
    {
        try
        {
            var matches = AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name == "S2Tower").ToArray();
            Installed = matches.Length != 0;
            if (!Installed) return;
            if (matches.Length != 1) throw new InvalidDataException("Multiple S2Tower assemblies.");
            var assembly = matches[0];
            var type = assembly.GetType("S2Tower.S2TowerPlugin", throwOnError: true)!;
            entry = type;
            var metadata = type.GetCustomAttributesData().SingleOrDefault(a => a.AttributeType == typeof(BepInPlugin));
            string directory = Path.GetFullPath(Path.Combine(Paths.PluginPath, "S2Tower"));
            if (metadata?.ConstructorArguments.Count != 3 || (string?)metadata.ConstructorArguments[0].Value != S2TowerDependencyRules.Guid ||
                (string?)metadata.ConstructorArguments[2].Value != S2TowerDependencyRules.Version ||
                Path.GetFullPath(assembly.Location) != Path.Combine(directory, "S2Tower.dll") ||
                Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))) != S2TowerDependencyRules.DllSha256 ||
                S2TowerDependencyRules.PackageFingerprint(directory) != S2TowerDependencyRules.PackageSha256 ||
                type.GetField("Pack", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) == null)
                throw new InvalidDataException("S2Tower identity, complete package or initialization does not match the reviewed 0.9.0 archive.");
            verifiedAssembly = assembly;
            Status = Ready ? "S2Tower 0.9.0 installed. Walk into the cave in Sajah to enter the real dungeon." :
                "S2Tower requires RoomArt ON and debug options OFF for supported play.";
            Plugin.Logger.LogInfo(Status + " Separate dependency by dimirkoden; no dungeon assets bundled with Reforged.");
        }
        catch (Exception error)
        {
            verifiedAssembly = null;
            Status = "S2Tower compatibility unavailable: " + error.Message;
            Plugin.Logger.LogWarning(Status);
        }
    }

    // Review individual methods and stages, never trust an owner GUID alone.
    // EventInjector/Orbs are restricted by S2Tower to its original map list.
    // The global monster postfix is a no-op only while OneHitKills remains OFF.
    internal static bool Allows(MethodBase target, Patch patch, string stage) =>
        patch.owner == S2TowerDependencyRules.Guid && patch.PatchMethod.DeclaringType?.Assembly == verifiedAssembly &&
        S2TowerDependencyRules.AllowsPatch(PackageVerified, DebugOff,
            target.DeclaringType?.Name + "." + target.Name,
            patch.PatchMethod.DeclaringType?.FullName + "." + patch.PatchMethod.Name, stage);

    internal static string[] ForeignConflicts(MethodBase target, string ownId)
    {
        var info = Harmony.GetPatchInfo(target);
        if (info == null) return Array.Empty<string>();
        IEnumerable<(Patch Patch, string Stage)> all = info.Prefixes.Select(p => (p, "prefix"))
            .Concat(info.Postfixes.Select(p => (p, "postfix")))
            .Concat(info.Transpilers.Select(p => (p, "transpiler")))
            .Concat(info.Finalizers.Select(p => (p, "finalizer")));
        return all.Where(p => p.Patch.owner != ownId && !Allows(target, p.Patch, p.Stage))
            .Select(p => p.Patch.owner).Distinct().ToArray();
    }
}
