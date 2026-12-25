using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace OpenVibe.Core;

public enum State { Ok, Warn, Off, Missing }

public sealed record Check(string Id, string Title, State State, string Detail)
{
    public bool Blocks => State is State.Off or State.Missing;
    public string Icon => State switch { State.Ok => "✔", State.Warn => "!", _ => "✖" };
}

public sealed record Package(string File, string Version);

/// <summary>Where ViceHook and Kerosene come from. Replaced in the tests.</summary>
public interface IPackageSource { Task<Package> Get(string repo, Regex asset, IProgress<string> log, CancellationToken ct); }

public sealed class GitHubSource : IPackageSource
{
    static readonly HttpClient Http = Make();
    static HttpClient Make() { var h = new HttpClient { Timeout = TimeSpan.FromMinutes(10) }; h.DefaultRequestHeaders.UserAgent.ParseAdd("OpenVibe/1.0"); return h; }

    public async Task<Package> Get(string repo, Regex asset, IProgress<string> log, CancellationToken ct)
    {
        using var doc = JsonDocument.Parse(await Http.GetStringAsync($"https://api.github.com/repos/{repo}/releases/latest", ct));
        var tag = doc.RootElement.GetProperty("tag_name").GetString()!;
        var a = doc.RootElement.GetProperty("assets").EnumerateArray().FirstOrDefault(x => asset.IsMatch(x.GetProperty("name").GetString()!));
        if (a.ValueKind == JsonValueKind.Undefined) throw new InvalidOperationException($"Release {tag} of {repo} does not have the file we need.");
        var name = a.GetProperty("name").GetString()!;
        var digest = a.TryGetProperty("digest", out var d) ? d.GetString() : null;
        if (digest is null || !digest.StartsWith("sha256:")) throw new InvalidOperationException($"GitHub gives no SHA-256 digest for {name}: it will not be installed unchecked.");
        var url = new Uri(a.GetProperty("browser_download_url").GetString()!);
        if (url.Scheme != "https" || url.Host != "github.com") throw new InvalidOperationException("Unexpected download address: " + url.Host);
        log.Report($"Downloading {name} ({a.GetProperty("size").GetInt64() / 1048576.0:0.0} MB) from github.com/{repo}");
        var dir = Path.Combine(Path.GetTempPath(), "OpenVibe"); Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            await using (var src = await Http.GetStreamAsync(url, ct)) await using (var dst = File.Create(file)) await src.CopyToAsync(dst, ct);
            await using var check = File.OpenRead(file);
            var got = Convert.ToHexStringLower(await SHA256.HashDataAsync(check, ct));
            if (got != digest[7..].ToLowerInvariant()) throw new InvalidOperationException($"{name}: the digest does not match the official one. File discarded.");
        }
        catch { try { File.Delete(file); } catch (IOException) { } throw; }
        log.Report($"{name}: SHA-256 digest is correct");
        return new(file, tag.TrimStart('v'));
    }
}

public sealed class Setup(Vodka v, IPackageSource source, string? launcherConfigDir = null)
{
    // ViceLua.asi did not exist before this version.
    static readonly Version MinHook = new(0, 16, 0);
    static readonly string[] HookFiles = ["ViceHook.dll", "ViceLua.asi", "ViceLuau.asi", "ViceJS.asi", "ViceModSdk.asi"];
    readonly string _cfgDir = launcherConfigDir ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "app.skuza.vodka");
    string LauncherConfig => Path.Combine(_cfgDir, "launcher-config.json");
    string Profiles => Path.Combine(_cfgDir, "mod-profiles.json");

    string Mod(string f) => Path.Combine(v.Mods, f);
    static string? OffCopy(string file) => new[] { file + ".disabled", file + ".off" }.FirstOrDefault(File.Exists);
    State FileState(string f) => File.Exists(Mod(f)) ? State.Ok : OffCopy(Mod(f)) is null ? State.Missing : State.Off;

    static Version? VersionOf(string file)
    {
        var s = FileVersionInfo.GetVersionInfo(file).FileVersion;
        return s is null ? null : Version.TryParse(Regex.Match(s, @"^\d+(\.\d+)+").Value, out var r) ? r : null;
    }

    public List<Check> Inspect()
    {
        var list = new List<Check> { new("vodka", "Vodka", State.Ok, v.Folder) };

        list.Add(Directory.Exists(v.Mods) ? new("mods", "mods folder", State.Ok, v.Mods) : new("mods", "mods folder", State.Missing, "Will be created"));

        var hs = FileState("ViceHook.dll");
        var hv = hs == State.Ok ? VersionOf(Mod("ViceHook.dll")) : null;
        list.Add(hs switch
        {
            State.Ok when hv is null => new("hook", "ViceHook", State.Warn, "Present, but its version could not be read"),
            State.Ok when hv < MinHook => new("hook", "ViceHook", State.Missing, $"Version {hv} is too old: at least {MinHook} is needed"),
            State.Ok => new("hook", "ViceHook", State.Ok, $"Version {hv}, runs the mods"),
            State.Off => new("hook", "ViceHook", State.Off, "Present but turned off"),
            _ => new("hook", "ViceHook", State.Missing, "The program that runs mods is missing")
        });

        var menu = File.Exists(Mod("ViceMenu.asi"));
        var ls = FileState("ViceLua.asi");
        list.Add(ls == State.Ok ? new("lua", "Lua engine", State.Ok, "ViceLua.asi")
            : menu ? new("lua", "Lua engine", State.Ok, "ViceMenu runs the Lua mods")
            : new("lua", "Lua engine", ls, ls == State.Off ? "ViceLua.asi is turned off" : "ViceLua.asi is missing"));

        var ks = FileState("Kerosene.asi");
        var data = Directory.Exists(Mod("Kerosene"));
        list.Add(menu && ks != State.Ok ? new("menu", "In-game menu", State.Ok, "ViceMenu (opens with F4)")
            : ks == State.Ok && !data ? new("menu", "Kerosene", State.Missing, "Its data folder mods\\Kerosene is missing")
            : ks == State.Ok ? new("menu", "Kerosene", State.Ok, $"Version {VersionOf(Mod("Kerosene.asi"))}, opens with F4")
            : new("menu", "Kerosene", ks, ks == State.Off ? "Present but turned off" : "The menu is missing"));

        list.Add(Directory.Exists(v.Scripts) ? new("scripts", "Lua mods folder", State.Ok, v.Scripts) : new("scripts", "Lua mods folder", State.Missing, "Will be created"));
        list.Add(InspectLauncher());

        if (File.Exists(Path.Combine(v.Folder, "GTA6ModMenu.dll")))
            list.Add(new("other", "Another menu found", State.Warn, "GTA6-ModMenu-RU also uses F4: do not start it together with Kerosene"));
        return list;
    }

    JsonNode? ReadJson(string file)
    {
        try { return File.Exists(file) ? JsonNode.Parse(File.ReadAllText(file)) : null; }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException) { return null; }
    }

    Check InspectLauncher()
    {
        const string t = "Mods on in the launcher";
        var cfg = ReadJson(LauncherConfig);
        if (cfg is null) return new("launcher", t, State.Warn, "Start the Vodka launcher once, then check again");
        if (NativeOff(cfg)) return new("launcher", t, State.Off, "Native mods are turned off in the launcher settings");
        var exe = Text(cfg["paths"]?["larpExe"]);
        if (exe is { Length: > 0 } && !string.Equals(exe, v.Exe, StringComparison.OrdinalIgnoreCase))
            return new("launcher", t, State.Warn, "The launcher starts a different Vodka: " + exe);
        var prof = ReadJson(Profiles);
        if (Text(prof?["active"]) is { } a && prof!["saved"]?[a]?["native_off"] is JsonValue off && off.TryGetValue(out bool isOff) && isOff)
            return new("launcher", t, State.Warn, $"Profile \"{a}\" has mods turned off: choose another one in the launcher's Mods page");
        return new("launcher", t, State.Ok, "On");
    }

    static string? Text(JsonNode? n) => n is JsonValue x && x.TryGetValue(out string? s) ? s : null;
    static bool NativeOff(JsonNode cfg) => cfg["launch"]?["disableNativeMods"] is JsonValue x && x.TryGetValue(out bool b) && b;

    /// <summary>Installs or turns on only what is missing. If something goes wrong, puts the files back as they were.</summary>
    public async Task Install(IProgress<string> log, CancellationToken ct)
    {
        if (v.GameRunning) throw new InvalidOperationException("Close the game: while it is open the mod files are locked.");
        var checks = Inspect().ToDictionary(c => c.Id);
        if (checks["launcher"].State == State.Off && v.LauncherRunning)
            throw new InvalidOperationException("Close the Vodka launcher too: otherwise it would restore its own settings.");

        var temp = new List<string>();
        var tx = new Transaction(Path.Combine(v.BackupRoot, DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")));
        try
        {
            Directory.CreateDirectory(v.Mods);
            Directory.CreateDirectory(v.Scripts);

            foreach (var f in new[] { "ViceHook.dll", "ViceLua.asi", "Kerosene.asi" })
                if (FileState(f) == State.Off && !(f != "ViceHook.dll" && File.Exists(Mod("ViceMenu.asi"))))
                {
                    tx.Move(OffCopy(Mod(f))!, Mod(f));
                    log.Report($"{f}: turned on");
                }

            var now = Inspect().ToDictionary(c => c.Id);
            if (now["hook"].Blocks || now["lua"].Blocks)
            {
                var p = await source.Get("0x000NULL/vicehook", new(@"^ViceHook-[\d.]+-windows-x64\.zip$"), log, ct); temp.Add(p.File);
                using var zip = ZipFile.OpenRead(p.File);
                var have = File.Exists(Mod("ViceHook.dll")) ? VersionOf(Mod("ViceHook.dll")) : null;
                // ViceHook and its engines belong together: if the version differs, replace them all.
                var whole = have is null || !Version.TryParse(p.Version, out var rel) || have != rel;
                foreach (var f in HookFiles)
                {
                    var e = zip.GetEntry("bin/" + f);
                    if (e is null) { if (f is "ViceHook.dll" or "ViceLua.asi") throw new InvalidOperationException($"bin/{f} is missing from the ViceHook zip."); continue; }
                    if (FileState(f) == State.Off || (!whole && File.Exists(Mod(f)))) continue;
                    tx.Write(e, Mod(f));
                    log.Report($"{f}: installed ({p.Version})");
                }
            }
            if (now["menu"].Blocks)
            {
                var p = await source.Get("ACDevkit/Kerosene", new(@"^Kerosene-.*-larp\.zip$"), log, ct); temp.Add(p.File);
                using var zip = ZipFile.OpenRead(p.File);
                // Only the menu and its data: the ViceHook.dll inside the Kerosene zip is older.
                var files = zip.Entries.Where(e => e.Name != "" && (e.FullName == "mods/Kerosene.asi" || e.FullName.StartsWith("mods/Kerosene/"))).ToList();
                if (!files.Any(e => e.Name == "Kerosene.asi")) throw new InvalidOperationException("mods/Kerosene.asi is missing from the Kerosene zip.");
                var root = Path.GetFullPath(v.Mods) + Path.DirectorySeparatorChar;
                foreach (var e in files)
                {
                    var dst = Path.GetFullPath(Path.Combine(v.Mods, e.FullName["mods/".Length..]));
                    if (!dst.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Invalid path in the Kerosene zip.");
                    tx.Write(e, dst);
                }
                log.Report($"Kerosene: installed ({p.Version}, {files.Count} files)");
            }
            if (now["launcher"].State == State.Off)
            {
                var cfg = ReadJson(LauncherConfig)!;
                cfg["launch"]!["disableNativeMods"] = false;
                tx.WriteText(cfg.ToJsonString(new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }), LauncherConfig);
                tx.WriteText("OpenVibe turned on native mods in the launcher. Reset turns them off again.", LauncherMarker);
                log.Report("Launcher: native mods turned on");
            }
            log.Report("Done.");
        }
        catch
        {
            tx.Rollback();
            log.Report("Something went wrong: the files were put back as they were.");
            throw;
        }
        finally { foreach (var t in temp) try { File.Delete(t); } catch (IOException) { } }
    }

    string LauncherMarker => Path.Combine(v.BackupRoot, "launcher-mods-were-off.txt");

    /// <summary>Takes Vodka back to how it was without mods. Nothing is deleted: returns the folder that now holds everything.</summary>
    public string Reset()
    {
        if (v.GameRunning) throw new InvalidOperationException("Close the game: while it is open the mod files are locked.");
        if (!Directory.Exists(v.Mods)) throw new InvalidOperationException("There is no mods folder: Vodka is already without mods.");
        var cfg = File.Exists(LauncherMarker) ? ReadJson(LauncherConfig) : null;
        if (cfg?["launch"] is not JsonObject) cfg = null;
        if (cfg is not null && v.LauncherRunning) throw new InvalidOperationException("Close the Vodka launcher too: otherwise it would restore its own settings.");

        var backup = Path.Combine(v.BackupRoot, "reset-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
        var to = Path.Combine(backup, "mods");
        Directory.CreateDirectory(backup);
        // A rename: either the whole folder moves or nothing does.
        try { Directory.Move(v.Mods, to); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Directory.Delete(backup);
            throw new InvalidOperationException("Another program is using the mods folder, so nothing was changed. Close File Explorer windows, editors and Claude sessions opened in it, then try again.");
        }
        if (cfg is null) return backup;
        try
        {
            cfg["launch"]!["disableNativeMods"] = true;
            File.WriteAllText(LauncherConfig, cfg.ToJsonString(new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
            File.Delete(LauncherMarker);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Directory.Move(to, v.Mods); Directory.Delete(backup); throw; }
        return backup;
    }

    sealed class Transaction(string backup)
    {
        readonly Stack<Action> _undo = new();
        int _n;

        public void Move(string from, string to) { File.Move(from, to); _undo.Push(() => File.Move(to, from)); }

        void Keep(string file)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            if (!File.Exists(file)) { _undo.Push(() => File.Delete(file)); return; }
            Directory.CreateDirectory(backup);
            var copy = Path.Combine(backup, $"{++_n:000}-{Path.GetFileName(file)}");
            File.Copy(file, copy);
            _undo.Push(() => File.Copy(copy, file, true));
        }

        public void Write(ZipArchiveEntry e, string to) { Keep(to); e.ExtractToFile(to, true); }
        public void WriteText(string text, string to) { Keep(to); File.WriteAllText(to, text); }

        public void Rollback()
        {
            while (_undo.TryPop(out var u)) try { u(); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
    }
}
