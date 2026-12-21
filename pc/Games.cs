using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Win32;

namespace TabPanel;

/// <summary>An installed game discovered through a supported launcher.</summary>
sealed record Game(string Id, string Name, string Src, string Art, string? CoverFile, string? Exe, string? LaunchUri, string? WorkDir, string? Args = null, string? InstallPath = null);

/// <summary>Finds installed games (Steam, Epic, EA app and GOG) and starts them. Only games found by the scan can be started:
/// the client sends an id, never a path or a command.</summary>
static class Games
{
    static readonly object Lock = new();
    static List<Game> _cache = new();
    static DateTime _cacheTime = DateTime.MinValue;
    static DateTime _lastLaunch = DateTime.MinValue;

    static readonly Regex SteamTools = new(
        @"Proton|Steam Linux Runtime|Steamworks Common|Redistributable|Steam Controller Configs|SteamVR Media Player",
        RegexOptions.IgnoreCase);

    public static List<Game> All()
    {
        lock (Lock)
        {
            if ((DateTime.UtcNow - _cacheTime).TotalSeconds > 30)
            {
                try { _cache = Scan(); } catch { _cache = new(); }
                _cacheTime = DateTime.UtcNow;
            }
            return _cache;
        }
    }

    public static Game? Find(string id) => All().FirstOrDefault(g => g.Id == id);

    static List<Game> Scan()
    {
        var list = new List<Game>();
        try { list.AddRange(ScanSteam()); } catch { }
        try { list.AddRange(ScanEpic()); } catch { }
        try { list.AddRange(ScanEa()); } catch { }
        try { list.AddRange(ScanGog()); } catch { }
        return list.OrderBy(g => g.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    // ------------------------------------------------------------ Steam
    static IEnumerable<string> SteamPaths()
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void Add(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            string path = value.Trim().Replace('/', '\\');
            try
            {
                path = Path.GetFullPath(path);
                if (Directory.Exists(path)) paths.Add(path);
            }
            catch { }
        }

        try
        {
            using var user = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
            Add(user?.GetValue("SteamPath") as string);
            Add(user?.GetValue("InstallPath") as string);
        }
        catch { }

        foreach (var view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
        {
            try
            {
                using var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
                using var key = root.OpenSubKey(@"SOFTWARE\Valve\Steam");
                Add(key?.GetValue("InstallPath") as string);
                Add(key?.GetValue("SteamPath") as string);
            }
            catch { }
        }
        return paths;
    }

    // Parse library paths independently from the registry and filesystem so the VDF handling can be tested.
    internal static List<string> ParseSteamLibraryPaths(string vdf)
    {
        var paths = new List<string>();
        if (string.IsNullOrWhiteSpace(vdf)) return paths;
        foreach (Match m in Regex.Matches(vdf, "\"path\"\\s+\"((?:\\\\.|[^\"])*)\""))
        {
            string path = Regex.Unescape(m.Groups[1].Value).Replace('/', '\\').Trim();
            if (path.Length == 0) continue;
            try
            {
                path = Path.GetFullPath(path);
                if (!paths.Contains(path, StringComparer.OrdinalIgnoreCase))
                    paths.Add(path);
            }
            catch { }
        }
        return paths;
    }

    static IEnumerable<Game> ScanSteam()
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string steam in SteamPaths())
        {
            var libs = new List<string> { steam };
            string vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
            if (File.Exists(vdf))
            {
                try { libs.AddRange(ParseSteamLibraryPaths(File.ReadAllText(vdf))); }
                catch { }
            }

            foreach (var lib in libs.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                string apps = Path.Combine(lib, "steamapps");
                if (!Directory.Exists(apps)) continue;
                IEnumerable<string> manifests;
                try { manifests = Directory.EnumerateFiles(apps, "appmanifest_*.acf").ToArray(); }
                catch { continue; }

                foreach (var f in manifests)
                {
                    string txt;
                    try { txt = File.ReadAllText(f); } catch { continue; }
                    var id = Regex.Match(txt, "\"appid\"\\s+\"(\\d+)\"");
                    var name = Regex.Match(txt, "\"name\"\\s+\"([^\"]*)\"");
                    var flags = Regex.Match(txt, "\"StateFlags\"\\s+\"(\\d+)\"");
                    var installDir = Regex.Match(txt, "\"installdir\"\\s+\"([^\"]+)\"");
                    if (!id.Success || !name.Success || !installDir.Success) continue;
                    if (flags.Success && (!long.TryParse(flags.Groups[1].Value, out long state) || (state & 4) == 0)) continue;
                    if (SteamTools.IsMatch(name.Groups[1].Value)) continue;
                    string installedPath = Path.Combine(apps, "common", installDir.Groups[1].Value);
                    if (!Directory.Exists(installedPath)) continue;
                    string appid = id.Groups[1].Value;
                    if (!seen.Add(appid)) continue;
                    string? cover = SteamCover(steam, appid);
                    yield return new Game("steam:" + appid, name.Groups[1].Value, "steam", cover != null ? "img" : "none",
                        cover, null, "steam://rungameid/" + appid, installedPath, InstallPath: installedPath);
                }
            }
        }
    }

    /// <summary>Cover art kept by the Steam client: wide header first, then the portrait poster, then any image.</summary>
    static string? SteamCover(string steam, string appid)
    {
        string cache = Path.Combine(steam, "appcache", "librarycache");
        foreach (var n in new[] { appid + "_header.jpg", appid + "_library_600x900.jpg" })
        {
            string p = Path.Combine(cache, n);
            if (File.Exists(p)) return p;
        }
        string dir = Path.Combine(cache, appid);
        if (!Directory.Exists(dir)) return null;
        var files = Directory.EnumerateFiles(dir, "*.jpg", SearchOption.AllDirectories).ToList();
        return files.FirstOrDefault(x => Path.GetFileName(x) == "header.jpg")
            ?? files.FirstOrDefault(x => Path.GetFileName(x) == "library_600x900.jpg")
            ?? files.FirstOrDefault();
    }

    // ------------------------------------------------------------ Epic
    // Epic has used both the legacy ProgramData manifest folder and the newer
    // per-user import-scan manifest folder (Epic Games Launcher / EGLv2).
    internal static Game? ParseEpicManifest(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
        using var doc = JsonDocument.Parse(json);
        var r = doc.RootElement;
        string S(string k) => r.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        bool B(string k) => r.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.True;

        string app = S("AppName"), main = S("MainGameAppName"), name = S("DisplayName");
        string loc = S("InstallLocation"), exe = S("LaunchExecutable");
        if (app.Length == 0 || name.Length == 0 || loc.Length == 0 || B("bIsIncompleteInstall")) return null;
        if (main.Length > 0 && main != app) return null; // add-on, not a game

        string? exePath = null;
        if (exe.Length > 0 && !Path.IsPathRooted(exe))
        {
            string root = Path.GetFullPath(loc);
            string candidate = Path.GetFullPath(Path.Combine(root, exe));
            string prefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                exePath = candidate;
        }

        string ns = S("CatalogNamespace"), item = S("CatalogItemId");
        string? uri = ns.Length > 0 && item.Length > 0
            ? $"com.epicgames.launcher://apps/{Uri.EscapeDataString(ns)}%3A{Uri.EscapeDataString(item)}%3A{Uri.EscapeDataString(app)}?action=launch&silent=true" : null;
        if (uri == null && exePath == null) return null;

        return new Game("epic:" + app, name, "epic", exePath != null ? "icon" : "none",
            null, exePath, uri, loc, InstallPath: loc);
        }
        catch (Exception) { return null; }
    }

    static IEnumerable<Game> ScanEpic()
    {
        string programData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Epic", "EpicGamesLauncher", "Data", "Manifests");
        string localData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "com.epicgames.eglv2", "import-scan", "v1-items");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string dir in new[] { programData, localData }.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Directory.Exists(dir)) continue;
            IEnumerable<string> files;
            try { files = Directory.EnumerateFiles(dir, "*.item").ToArray(); }
            catch { continue; }

            foreach (string f in files)
            {
                Game? game = null;
                try
                {
                    game = ParseEpicManifest(File.ReadAllText(f));
                    if (game == null || !Directory.Exists(game.WorkDir)) continue;
                    if (game.Exe != null && !File.Exists(game.Exe)) game = game with { Exe = null, Art = "none" };
                    if (game.LaunchUri == null && game.Exe == null) continue;
                }
                catch { continue; }

                if (seen.Add(game.Id)) yield return game;
            }
        }
    }

    // ------------------------------------------------------------ EA app
    // EA/Origin records installed products under machine registry keys. The install
    // directory comes from each record, never from an assumed default games folder.
    internal static Game? ParseEaRegistryGame(string keyName, string? displayName,
        string? installDir, string? executable)
    {
        string name = string.IsNullOrWhiteSpace(displayName) ? keyName.Trim() : displayName.Trim();
        string location = (installDir ?? "").Trim().Trim('"');
        if (name.Length == 0 || location.Length == 0 || !Path.IsPathRooted(location)) return null;

        string? exePath = null;
        if (!string.IsNullOrWhiteSpace(executable))
        {
            string exe = executable.Trim().Trim('"');
            try
            {
                string root = Path.GetFullPath(location);
                string candidate = Path.IsPathRooted(exe) ? Path.GetFullPath(exe) : Path.GetFullPath(Path.Combine(root, exe));
                string prefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                if (candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && candidate.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                    exePath = candidate;
            }
            catch { }
        }

        string? uri = Regex.IsMatch(keyName, @"^\d+$")
            ? "origin2://game/launch?offerIds=" + Uri.EscapeDataString(keyName)
            : null;
        if (uri == null && exePath == null) return null;
        return new Game("ea:" + keyName, name, "ea", exePath != null ? "icon" : "none",
            null, exePath, uri, location, InstallPath: location);
    }

    // EA DiP manifests (used by EA app for some titles, including Titanfall 2)
    // store the launcher executable as a registry reference rather than a literal path.
    internal static Game? ParseEaDipManifest(string xml, string keyName, string installDir)
    {
        if (string.IsNullOrWhiteSpace(keyName) || string.IsNullOrWhiteSpace(installDir) || !Path.IsPathRooted(installDir)) return null;
        try
        {
            using var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
            });
            var doc = XDocument.Load(reader);
            string? title = doc.Descendants("gameTitle")
                .FirstOrDefault(x => (string?)x.Attribute("locale") == "it_IT")?.Value;
            title = string.IsNullOrWhiteSpace(title)
                ? doc.Descendants("gameTitle").FirstOrDefault()?.Value
                : title;
            if (string.IsNullOrWhiteSpace(title)) return null;

            var launcher = doc.Descendants("launcher")
                .FirstOrDefault(x => (string?)x.Element("trial") != "1");
            string? filePath = launcher?.Element("filePath")?.Value.Trim();
            if (string.IsNullOrWhiteSpace(filePath)) return null;

            // DiPManifest syntax: [HKEY_LOCAL_MACHINE\\SOFTWARE\\Vendor\\Game\\Install Dir]Game.exe
            var match = Regex.Match(filePath,
                @"^\[HKEY_LOCAL_MACHINE\\SOFTWARE\\.+\\Install Dir\]([^\\/]+(?:[\\/][^\\/]+)*)$",
                RegexOptions.IgnoreCase);
            if (!match.Success) return null;

            string root = Path.GetFullPath(installDir);
            string candidate = Path.GetFullPath(Path.Combine(root, match.Groups[1].Value));
            string prefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                !candidate.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return null;

            return new Game("ea:" + keyName, title.Trim(), "ea", "icon", null, candidate, null, root, InstallPath: root);
        }
        catch { return null; }
    }

    static IEnumerable<Game> ScanEaDipManifests()
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
        {
            RegistryKey? baseKey = null;
            try { baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view); }
            catch { continue; }
            using (baseKey)
            {
                RegistryKey? vendor = null;
                try { vendor = baseKey.OpenSubKey(@"SOFTWARE\Respawn"); }
                catch { continue; }
                using (vendor)
                {
                    if (vendor == null) continue;
                    string[] ids;
                    try { ids = vendor.GetSubKeyNames(); } catch { continue; }
                    foreach (string id in ids)
                    {
                        Game? game = null;
                        try
                        {
                            using var entry = vendor.OpenSubKey(id);
                            string? install = entry?.GetValue("Install Dir") as string;
                            if (!string.IsNullOrWhiteSpace(install) && Path.IsPathRooted(install) && Directory.Exists(install))
                            {
                                string manifest = Path.Combine(install, "__Installer", "installerdata.xml");
                                if (File.Exists(manifest))
                                {
                                    var parsed = ParseEaDipManifest(File.ReadAllText(manifest), id, install);
                                    if (parsed?.Exe != null && File.Exists(parsed.Exe)) game = parsed;
                                }
                            }
                        }
                        catch { }
                        if (game != null && seen.Add(game.Id)) yield return game;
                    }
                }
            }
        }
    }

    static IEnumerable<Game> ScanEa()
    {
        foreach (var game in ScanEaDipManifests()) yield return game;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
        {
            RegistryKey? baseKey = null;
            try { baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view); }
            catch { continue; }
            using (baseKey)
            {
                foreach (string subKey in new[] { @"SOFTWARE\Origin Games", @"SOFTWARE\EA Games" })
                {
                    RegistryKey? games = null;
                    try { games = baseKey.OpenSubKey(subKey); }
                    catch { continue; }
                    using (games)
                    {
                        if (games == null) continue;
                        string[] ids;
                        try { ids = games.GetSubKeyNames(); } catch { continue; }
                        foreach (string id in ids)
                        {
                            Game? game = null;
                            try
                            {
                                using var entry = games.OpenSubKey(id);
                                if (entry == null) continue;
                                string? Read(params string[] names)
                                {
                                    foreach (string n in names)
                                        if (entry.GetValue(n) is string value && !string.IsNullOrWhiteSpace(value)) return value;
                                    return null;
                                }
                                string? install = Read("Install Dir", "InstallDir", "InstallPath", "InstallLocation", "Path");
                                string? name = Read("DisplayName", "GameName", "Title");
                                string? exe = Read("EXEPath", "Executable", "GameExecutable", "LaunchExecutable");
                                game = ParseEaRegistryGame(id, name, install, exe);
                                if (game != null && !Directory.Exists(game.WorkDir)) game = null;
                                if (game?.Exe != null && !File.Exists(game.Exe)) game = game with { Exe = null, Art = "none" };
                                if (game?.LaunchUri == null && game?.Exe == null) game = null;
                            }
                            catch { game = null; }
                            if (game != null && seen.Add(game.Id)) yield return game;
                        }
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------ GOG
    /// <summary>GOG Galaxy registers every installed game under HKLM\SOFTWARE\WOW6432Node\GOG.com\Games.</summary>
    static IEnumerable<Game> ScanGog()
    {
        using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
        using var games = baseKey.OpenSubKey(@"SOFTWARE\GOG.com\Games");
        if (games == null) yield break;
        foreach (var id in games.GetSubKeyNames())
        {
            Game? g = null;
            try
            {
                using var k = games.OpenSubKey(id);
                if (k == null) continue;
                string name = k.GetValue("gameName") as string ?? "";
                string exe = k.GetValue("exe") as string ?? "";
                string path = k.GetValue("path") as string ?? "";
                string depends = k.GetValue("dependsOn") as string ?? "";  // set for add-ons (DLC)
                string work = k.GetValue("workingDir") as string ?? "";
                string args = k.GetValue("launchParam") as string ?? "";
                if (name.Length == 0 || exe.Length == 0 || depends.Length > 0 || !File.Exists(exe)) continue;
                if (work.Length == 0 || !Directory.Exists(work)) work = path.Length > 0 && Directory.Exists(path) ? path : Path.GetDirectoryName(exe)!;
                g = new Game("gog:" + id, name, "gog", "icon", null, exe, null, work, args.Length > 0 ? args : null, InstallPath: path.Length > 0 && Directory.Exists(path) ? path : work);
            }
            catch { }
            if (g != null) yield return g;
        }
    }

    // ------------------------------------------------------------ cover / start
    /// <summary>Image bytes and content type for a game's tile, or null.</summary>
    public static (byte[] data, string type)? Cover(Game g)
    {
        try
        {
            if (g.CoverFile != null && File.Exists(g.CoverFile))
                return (File.ReadAllBytes(g.CoverFile), g.CoverFile.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg");
            if (g.Exe != null && File.Exists(g.Exe))
            {
                using var icon = Icon.ExtractAssociatedIcon(g.Exe);
                if (icon == null) return null;
                using var bmp = icon.ToBitmap();
                using var ms = new MemoryStream();
                bmp.Save(ms, ImageFormat.Png);
                return (ms.ToArray(), "image/png");
            }
        }
        catch { }
        return null;
    }

    /// <summary>Starts a game from the scan. Returns false if it is rate limited or fails.</summary>
    public static bool Launch(Game g)
    {
        lock (Lock)
        {
            if ((DateTime.UtcNow - _lastLaunch).TotalSeconds < 3) return false;
            _lastLaunch = DateTime.UtcNow;
        }
        try
        {
            if (g.LaunchUri != null)
                Process.Start(new ProcessStartInfo(g.LaunchUri) { UseShellExecute = true });
            else if (g.Exe != null)
                Process.Start(new ProcessStartInfo(g.Exe)
                {
                    UseShellExecute = true,
                    WorkingDirectory = g.WorkDir ?? Path.GetDirectoryName(g.Exe)!,
                    Arguments = g.Args ?? "",
                });
            else return false;
            return true;
        }
        catch { return false; }
    }
}
