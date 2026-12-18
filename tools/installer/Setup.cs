using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.Win32;

[assembly: AssemblyTitle("Reforged Nightmare • Windows setup")]
[assembly: AssemblyVersion("10.0.0.0")]
[assembly: AssemblyProduct("Reforged Nightmare — Dunan Ascension")]

namespace ReforgedSetup
{
    internal static class Steam
    {
        public const string Game = "Suikoden I and II HD Remaster";
        public static string Find()
        {
            foreach (string key in new[] { @"HKEY_CURRENT_USER\Software\Valve\Steam", @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam" })
            {
                try
                {
                    string root = Registry.GetValue(key, key.Contains("CURRENT_USER") ? "SteamPath" : "InstallPath", null) as string;
                    if (String.IsNullOrEmpty(root)) continue;
                    string result = FindLibrary(root);
                    if (result != null) return result;
                }
                catch (Exception) { /* Manual selection stays available. */ }
            }
            return "";
        }

        public static string FindLibrary(string root)
        {
            var libraries = new List<string> { root };
            string vdf = Path.Combine(root, "steamapps", "libraryfolders.vdf");
            if (File.Exists(vdf))
                foreach (string line in File.ReadLines(vdf))
                {
                    Match m = Regex.Match(line, "^\\s*\"path\"\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase);
                    if (m.Success) libraries.Add(m.Groups[1].Value.Replace(@"\\", @"\"));
                }
            foreach (string lib in libraries)
            {
                if (!Regex.IsMatch(lib, @"^[A-Za-z]:[\\/]")) continue;
                string dir = Path.GetFullPath(Path.Combine(lib, "steamapps", "common", Game));
                if (File.Exists(Path.Combine(dir, Game + ".exe"))) return dir;
            }
            return null;
        }
    }

    internal sealed class Setup
    {
        internal const string LoaderUrl = "https://builds.bepinex.dev/projects/bepinex_be/697/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.697+5362580.zip";
        const string LoaderHash = "616EC7EB06CF11B2A0000E8FCEF04D1B12BB58E84A2E0BDAC9523234FC193CEB";
        const string TowerHash = "48C36C9712560AFCE28558086549F2462121782FF236A09F84B87A47B7F155FF";
        const string Plugin = "BepInEx/plugins/ReforgedNightmare/ReforgedNightmare.dll";
        const string Tower = "BepInEx/plugins/S2Tower/S2Tower.dll";
        static readonly Assembly Self = typeof(Setup).Assembly;
        static readonly StringComparer Same = StringComparer.OrdinalIgnoreCase;
        readonly string root;
        readonly Action<string> status;

        sealed class Entry
        {
            public string Kind, Hash, Name, Target;
            public readonly string TemporaryName = Path.GetRandomFileName();
            public bool Needed;
        }

        public Setup(string directory, Action<string> progress)
        {
            if (!Regex.IsMatch(directory, @"^[A-Za-z]:[\\/]")) throw new IOException("Choose a local Steam game folder.");
            root = Path.GetFullPath(directory).TrimEnd('\\');
            status = progress;
        }

        static string Hash(Stream input)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(input)).Replace("-", "");
        }

        static bool Matches(string path, string expected)
        {
            if (!File.Exists(path)) return false;
            using (var input = File.OpenRead(path)) return Hash(input) == expected;
        }

        static void CheckPath(string full)
        {
            for (string at = full; at != null; at = Path.GetDirectoryName(at))
            {
                try
                {
                    if ((File.GetAttributes(at) & FileAttributes.ReparsePoint) != 0)
                        throw new IOException("A linked folder or file was found. Use a standard local Steam library.");
                }
                catch (FileNotFoundException) { }
                catch (DirectoryNotFoundException) { }
            }
        }

        string Target(string name)
        {
            string path = Path.GetFullPath(Path.Combine(root, name));
            if (!path.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase) || name.Contains(":"))
                throw new IOException("Invalid setup path.");
            CheckPath(path);
            return path;
        }

        static void Closed()
        {
            if (Process.GetProcessesByName(Steam.Game).Length != 0)
                throw new IOException("Close the game and its launcher, then try again.");
        }

        void ValidateGame()
        {
            Closed();
            if (!File.Exists(Target(Steam.Game + ".exe")) ||
                !Matches(Target("GameAssembly.dll"), "E093F175EAF3734D293CA0A236C652DD7FCC72EA5FA10D7B21103EDF12F11C3A") ||
                !Matches(Target(Steam.Game + "_Data/il2cpp_data/Metadata/global-metadata.dat"), "ABB6489CA1EF1728F9DE74F64A64D9C109F5DDD5BA9046226EA964B15B62F964"))
                throw new IOException("Select the Windows Steam game folder for build 20278991. The required game files did not match.");
            string plugins = Target("BepInEx/plugins");
            if (Directory.Exists(plugins)) CheckPlugins(plugins);
        }

        void CheckPlugins(string dir)
        {
            foreach (string path in Directory.EnumerateFileSystemEntries(dir))
            {
                CheckPath(path);
                if (Directory.Exists(path)) { CheckPlugins(path); continue; }
                if (!Same.Equals(Path.GetExtension(path), ".dll")) continue;
                string file = Path.GetFileNameWithoutExtension(path);
                string identity = file;
                try { identity = AssemblyName.GetAssemblyName(path).Name; }
                catch (BadImageFormatException) { /* Native DLL. */ }
                if (((Same.Equals(identity, "ReforgedNightmare") || Same.Equals(file, "ReforgedNightmare")) && !Same.Equals(path, Target(Plugin))) ||
                    ((Same.Equals(identity, "S2Tower") || Same.Equals(file, "S2Tower")) && !Same.Equals(path, Target(Tower))))
                    throw new IOException("Move this duplicate plugin outside BepInEx/plugins first:\n" + path);
            }
        }

        List<Entry> Inventory()
        {
            var files = new List<Entry>();
            var paths = new HashSet<string>(Same);
            using (var reader = new StreamReader(Self.GetManifestResourceStream("files")))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(new[] { ' ' }, 3);
                    string target = Target(parts[2]);
                    if (!paths.Add(target)) throw new IOException("Duplicate setup file.");
                    files.Add(new Entry { Kind = parts[0], Hash = parts[1], Name = parts[2], Target = target });
                }
            }
            return files;
        }

        static byte[] ReadTower(string path)
        {
            using (var stream = File.OpenRead(path))
            {
                if (Hash(stream) != TowerHash) throw new IOException("Choose the original, unmodified S2Tower 0.9.0 ZIP from dimirkoden.");
                stream.Position = 0;
                using (var reader = new BinaryReader(stream)) return reader.ReadBytes(checked((int)stream.Length));
            }
        }

        byte[] GetLoader()
        {
            const string filename = "BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.697+5362580.zip";
            string local = Path.Combine(Path.GetDirectoryName(Self.Location), filename);
            if (File.Exists(local))
            {
                using (var input = File.OpenRead(local))
                {
                    if (Hash(input) != LoaderHash) throw new IOException("The BepInEx ZIP beside setup does not match build 697. Move it away and retry.");
                    input.Position = 0;
                    using (var reader = new BinaryReader(input)) return reader.ReadBytes(checked((int)input.Length));
                }
            }

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var request = (HttpWebRequest)WebRequest.Create(LoaderUrl);
            request.Timeout = 35000;
            request.ReadWriteTimeout = 30000;
            request.UserAgent = "ReforgedNightmareSetup/10.0";
            try
            {
                using (var response = request.GetResponse())
                using (var input = response.GetResponseStream())
                using (var data = new MemoryStream())
                {
                    byte[] buffer = new byte[65536];
                    int read, shown = 0;
                    while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        data.Write(buffer, 0, read);
                        if (data.Length > 64 * 1024 * 1024) throw new IOException("Unexpected loader size.");
                        int mb = (int)(data.Length / 1048576);
                        if (mb > shown)
                        {
                            shown = mb;
                            status("Downloading BepInEx 697…  " + mb + " MB");
                        }
                    }
                    data.Position = 0;
                    if (Hash(data) != LoaderHash) throw new IOException("BepInEx download failed verification.");
                    return data.ToArray();
                }
            }
            catch (Exception e)
            {
                if (!(e is IOException || e is WebException)) throw;
                throw new IOException(e.Message + "\nRetry or download the official loader using the BepInEx link. Put this ZIP beside setup and try again:\n" + filename);
            }
        }

        static void Stage(Entry file, Stream data, string dir)
        {
            // Keep staging flat so a long Steam library path also works under Framework.
            string path = Path.Combine(dir, file.TemporaryName);
            using (var output = File.Open(path, FileMode.CreateNew, FileAccess.Write)) data.CopyTo(output);
            if (!Matches(path, file.Hash)) throw new IOException("Setup data failed verification: " + file.Name);
        }

        static void StageZip(IEnumerable<Entry> files, byte[] data, string dir)
        {
            using (var zip = new ZipArchive(new MemoryStream(data), ZipArchiveMode.Read))
                foreach (var file in files)
                    using (var stream = zip.GetEntry(file.Name).Open()) Stage(file, stream, dir);
        }

        public string Install(string towerZip)
        {
            status("Checking the game and existing plugins…");
            ValidateGame();
            var files = Inventory();
            bool addTower = !String.IsNullOrEmpty(towerZip);
            bool tower = addTower || Directory.Exists(Target("BepInEx/plugins/S2Tower"));
            bool custom = false;
            foreach (var file in files)
            {
                if (file.Kind == "tower" && !tower) continue;
                if (Directory.Exists(file.Target)) throw new IOException("A folder blocks this file: " + file.Name);
                if (Matches(file.Target, file.Hash)) continue;
                if (File.Exists(file.Target))
                {
                    if (file.Name.StartsWith("BepInEx/config/")) { custom = true; continue; }
                    throw new IOException("Existing file differs: " + file.Name + "\nSetup won't overwrite it. See the manual upgrade guide.");
                }
                if (file.Kind == "tower" && !addTower)
                    throw new IOException("S2Tower is incomplete. Select the original 0.9.0 ZIP to repair it.");
                file.Needed = true;
            }

            var needed = files.Where(f => f.Needed).ToList();
            byte[] towerData = addTower ? ReadTower(towerZip) : null;
            bool cleanupWarning = false;
            if (needed.Count > 0)
            {
                byte[] loader = null;
                if (needed.Any(f => f.Kind == "loader"))
                {
                    status("Downloading and verifying BepInEx 697…");
                    loader = GetLoader();
                }
                status("Preparing verified files…");
                string staging = Target(".reforged-setup-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(staging);
                try
                {
                    if (loader != null) StageZip(needed.Where(f => f.Kind == "loader"), loader, staging);
                    if (towerData != null) StageZip(needed.Where(f => f.Kind == "tower"), towerData, staging);
                    foreach (var file in needed.Where(f => f.Kind == "mod"))
                        using (var input = Self.GetManifestResourceStream(file.Name)) Stage(file, input, staging);
                    ValidateGame();
                    status("Installing and checking files…");
                    Commit(needed, staging);
                }
                finally
                {
                    try { Directory.Delete(staging, true); }
                    catch (IOException) { cleanupWarning = true; }
                    catch (UnauthorizedAccessException) { cleanupWarning = true; }
                }
            }
            return (needed.Count == 0 ? "Already installed." : "Installation complete.") +
                (tower ? " S2Tower verified." : " Sajah dungeon skipped.") +
                (custom ? "\nKept existing settings. Review them before playing." : "\nDunan Ascension settings verified.") +
                (cleanupWarning ? "\nTemporary files remain in the .reforged-setup folder." :
                    "\nLaunch via Steam → Suikoden II → New Game → Normal.");
        }

        // Renames on the same volume never overwrite an existing destination.
        // Expose the mod and bootstrap only after installing their dependencies.
        static void Commit(IEnumerable<Entry> files, string staging)
        {
            var added = new Stack<Entry>();
            try
            {
                foreach (var file in files.OrderBy(f => f.Name == "winhttp.dll" ? 3 : f.Name == Plugin ? 2 : f.Name == Tower ? 1 : 0))
                {
                    CheckPath(file.Target);
                    Directory.CreateDirectory(Path.GetDirectoryName(file.Target));
                    File.Move(Path.Combine(staging, file.TemporaryName), file.Target);
                    added.Push(file);
                    if (!Matches(file.Target, file.Hash)) throw new IOException("Verification failed: " + file.Name);
                }
            }
            catch (Exception ex)
            {
                var kept = new List<string>();
                foreach (var file in added)
                {
                    try
                    {
                        CheckPath(file.Target);
                        if (Matches(file.Target, file.Hash)) File.Delete(file.Target);
                        else kept.Add(file.Name);
                    }
                    catch (Exception) { kept.Add(file.Name); }
                }
                throw new IOException(ex.Message + (kept.Count == 0 ? "\nSetup rolled back." : "\nCheck remaining files: " + String.Join(", ", kept)));
            }
        }
    }
}
