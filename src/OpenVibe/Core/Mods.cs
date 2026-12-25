using System.IO;
using System.Text.RegularExpressions;

namespace OpenVibe.Core;

public enum ModKind { Lua, Native }
public sealed record ModInfo(string Id, string Name, string Description, ModKind Kind, bool Enabled, ModStatus Status, string Path);

public sealed class ModStore(Vodka v)
{
    public static readonly Regex GoodName = new(@"^[A-Za-z0-9_-]{1,40}$");
    static readonly string[] WriteExt = [".lua", ".ini", ".json", ".txt", ".md", ".csv"];
    static readonly string[] Reserved = ["lib", "con", "nul", "prn", "aux"];
    static string BackupRoot => Path.Combine(Settings.DataDir, "versions");

    public static string Manifest(string dir, string key)
    {
        var f = Path.Combine(dir, "manifest.ini");
        if (!File.Exists(f)) return "";
        foreach (var l in File.ReadLines(f))
        {
            var m = Regex.Match(l, $@"^\s*{key}\s*=\s*(.*?)\s*$", RegexOptions.IgnoreCase);
            if (m.Success) return m.Groups[1].Value.Trim('"');
        }
        return "";
    }

    public List<ModInfo> List()
    {
        var list = new List<ModInfo>();
        if (!Directory.Exists(v.Mods)) return list;
        var log = new GameLog(v.LogFile).Entries();
        if (Directory.Exists(v.Scripts))
            foreach (var d in Directory.GetDirectories(v.Scripts).Order(StringComparer.OrdinalIgnoreCase))
            {
                var id = Path.GetFileName(d);
                var on = File.Exists(Path.Combine(d, "main.lua"));
                if (!on && !File.Exists(Path.Combine(d, "main.lua.disabled"))) continue;
                var name = Manifest(d, "name");
                list.Add(new(id, name == "" ? id : name, Manifest(d, "description"), ModKind.Lua, on,
                    on ? GameLog.Status(log, id) : new(ModRun.Unknown, "Off"), d));
            }
        foreach (var f in Directory.GetFiles(v.Mods).Order(StringComparer.OrdinalIgnoreCase))
        {
            var m = Regex.Match(Path.GetFileName(f), @"^(.+\.(asi|dll))(\.disabled|\.off)?$", RegexOptions.IgnoreCase);
            if (!m.Success) continue;
            var on = !m.Groups[3].Success;
            var file = m.Groups[1].Value;
            var desc = file.ToLowerInvariant() switch
            {
                "vicehook.dll" => "Runs all the other mods", "vicelua.asi" => "Lua mod engine", "viceluau.asi" => "Luau mod engine",
                "vicejs.asi" => "JavaScript mod engine", "vicemodsdk.asi" => "Library used by other mods", "kerosene.asi" => "In-game menu (F4)", _ => "Native mod"
            };
            list.Add(new(file, Path.GetFileNameWithoutExtension(file), desc, ModKind.Native, on, new(ModRun.Unknown, on ? "On" : "Off"), f));
        }
        return list;
    }

    public void Toggle(ModInfo m)
    {
        if (m.Kind == ModKind.Lua)
        {
            var a = Path.Combine(m.Path, "main.lua"); var b = a + ".disabled";
            if (m.Enabled) File.Move(a, b); else File.Move(b, a);
            return;
        }
        if (v.GameRunning) throw new InvalidOperationException("Close the game before turning this file on or off.");
        var on = Path.Combine(v.Mods, m.Id);
        if (m.Enabled) File.Move(m.Path, on + ".disabled"); else File.Move(m.Path, on);
    }

    public string Dir(string mod, bool create = false)
    {
        var dir = Path.Combine(v.Scripts, mod);
        var exists = mod.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && mod.Trim(' ', '.') == mod && mod != "" && Directory.Exists(dir);
        if (!exists && (!GoodName.IsMatch(mod) || Reserved.Contains(mod.ToLowerInvariant())))
            throw new ToolError("Invalid mod name: use only letters, numbers, - and _ (40 at most).");
        if (!exists && !create) throw new ToolError($"The mod \"{mod}\" does not exist.");
        return dir;
    }

    public string FileIn(string mod, string path, bool write)
    {
        var dir = Path.GetFullPath(Dir(mod, write));
        var full = Path.GetFullPath(Path.Combine(dir, path));
        if (!full.StartsWith(dir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || full[dir.Length..].Contains(':'))
            throw new ToolError("The file must be inside the mod folder.");
        for (var p = full; p.Length > dir.Length; p = Path.GetDirectoryName(p)!)
            if (Path.Exists(p) && File.GetAttributes(p).HasFlag(FileAttributes.ReparsePoint)) throw new ToolError("Links are not allowed.");
        if (write && !WriteExt.Contains(Path.GetExtension(full).ToLowerInvariant()))
            throw new ToolError("You can only write these files: " + string.Join(", ", WriteExt));
        return full;
    }

    /// <summary>Copies the current text files, so that "Previous version" can go back.</summary>
    public void Snapshot(string mod)
    {
        var dir = Dir(mod, true);
        if (!Directory.Exists(dir)) return;
        var files = Directory.GetFiles(dir).Where(f => WriteExt.Contains(Path.GetExtension(f).ToLowerInvariant())).ToList();
        if (files.Count == 0) return;
        var to = Path.Combine(BackupRoot, mod, DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
        Directory.CreateDirectory(to);
        foreach (var f in files) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
    }

    public bool HasPrevious(string mod) => Directory.Exists(Path.Combine(BackupRoot, mod)) && Directory.EnumerateDirectories(Path.Combine(BackupRoot, mod)).Any();

    public string RestorePrevious(string mod)
    {
        var root = Path.Combine(BackupRoot, mod);
        var last = Directory.Exists(root) ? Directory.GetDirectories(root).Order().LastOrDefault() : null;
        if (last is null) throw new InvalidOperationException("There is no previous version.");
        var dir = Dir(mod);
        foreach (var f in Directory.GetFiles(last)) File.Copy(f, Path.Combine(dir, Path.GetFileName(f)), true);
        Directory.Move(last, Path.Combine(Directory.CreateDirectory(Path.Combine(Settings.DataDir, "restored")).FullName, mod + "-" + Path.GetFileName(last)));
        return Path.GetFileName(last);
    }
}

/// <summary>An error Claude can read and fix.</summary>
public sealed class ToolError(string m) : Exception(m);
