using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OpenVibe.Core;

public sealed record Param(string Name, string Type, string Description, bool Required = true);
public sealed record ToolDef(string Name, string Description, Param[] Params)
{
    public Dictionary<string, JsonElement> Properties => Params.ToDictionary(p => p.Name, p => JsonSerializer.SerializeToElement(new { type = p.Type, description = p.Description }));
    public string[] Required => Params.Where(p => p.Required).Select(p => p.Name).ToArray();
}

public sealed record PlayOutcome(string Verdict, string Note);

/// <summary>The tools Claude uses, the same with the API and with Claude Desktop.</summary>
public sealed class Tools(Vodka v, GamePipe? pipe = null)
{
    readonly ModStore _mods = new(v);
    readonly GameLog _log = new(v.LogFile);
    readonly GamePipe _pipe = pipe ?? new(v);
    readonly Dictionary<string, LogMark> _marks = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>When set, Claude can only write to this mod.</summary>
    public string? OnlyMod { get; set; }
    /// <summary>With the API: waits for the user to try the mod. When missing (Claude Desktop), the test ends with test_result.</summary>
    public Func<string, string, CancellationToken, Task<PlayOutcome>>? AskToPlay { get; set; }

    static readonly Param ModP = new("mod", "string", "Folder name of the mod inside mods\\scripts");

    public List<ToolDef> Definitions()
    {
        var l = new List<ToolDef>
        {
            new("list_mods", "List the installed mods with their state in the running game.", []),
            new("read_mod_file", "Read a text file of a mod. Leave path out to list the mod's files.", [ModP, new("path", "string", "File name, for example main.lua", false)]),
            new("write_mod_file", "Create or replace a whole text file of a mod (creates the mod folder too). Saves the previous version and checks the Lua. The running game reloads a known mod by itself about a second after a .lua file is saved.", [ModP, new("path", "string", "File name: main.lua, manifest.ini, ..."), new("content", "string", "The complete new content")]),
            new("edit_mod_file", "Replace one exact piece of text in a mod file. old_text must occur exactly once. Prefer this for small changes.", [ModP, new("path", "string", "File name"), new("old_text", "string", "Text to replace"), new("new_text", "string", "New text")]),
            new("check_mod", "Check a mod without the game: Lua 5.4 syntax, native names that do not exist, functions mods do not have.", [ModP]),
            new("search_docs", "Search the bundled documentation, in English. source: guide (how-to pages and a working example), api (every vh function), natives (6,800 game functions with signature letters), animations (clip names).", [new("query", "string", "Words to look for"), new("source", "string", "guide, api, natives or animations", false)]),
            new("read_doc", "Read lines of a documentation file found with search_docs, for example lua-basics.md.", [new("name", "string", "File name"), new("start_line", "integer", "First line, from 1", false), new("lines", "integer", "How many lines, at most 400", false)]),
            new("list_voices", "List the Windows voices that create_voice can use.", []),
            new("create_voice", "Make a spoken WAV line in the mod folder with a Windows voice. With stereo_pair it also makes _l and _r files for left/right spatial sound. Returns the loudness every 40 ms, useful to move a jaw.", [ModP, new("file", "string", "WAV file name, such as hello.wav"), new("text", "string", "What to say"), new("voice", "string", "Voice name from list_voices", false), new("speed", "integer", "-10 to 10, 0 is normal", false), new("stereo_pair", "boolean", "Also make the _l and _r files", false)]),
            new("game_status", "Whether the game is running, whether it has loaded the mod and the last error of the mod.", [ModP]),
            new("read_log", "Last entries of ViceHook.log, optionally only those with a text in them.", [new("contains", "string", "Only entries with this text, such as the mod name", false), new("entries", "integer", "How many, at most 200", false)]),
            new("reload_game_mods", "Make the running game load new mod folders. Works only when the user turned on the direct link.", []),
            new("run_lua_in_game", "Run a short read-only diagnostic Lua snippet inside the running mod. Never use it to change money, missions or saves. Works only when the user turned on the direct link.", [ModP, new("code", "string", "Lua code, at most about 2500 characters")]),
            new("test_in_game", AskToPlay is null
                ? "Start a play test. Returns at once: then tell the user the steps, end your turn, and call test_result when they answer."
                : "Ask the user to try the mod in the game and wait. Returns what they saw plus the new log entries. It returns early when the mod fails.",
                [ModP, new("instructions", "string", "Short numbered steps in the player's language: what to do in the game and what should happen")]),
        };
        if (AskToPlay is null) l.Add(new("test_result", "What the game logged for the mod since test_in_game or the last change.", [ModP]));
        return l;
    }

    public async Task<(string text, bool error)> Run(string name, IReadOnlyDictionary<string, JsonElement> a, CancellationToken ct)
    {
        try
        {
            var def = Definitions().FirstOrDefault(d => d.Name == name) ?? throw new ToolError("Unknown tool: " + name);
            foreach (var p in def.Params)
            {
                var has = a.TryGetValue(p.Name, out var x) && x.ValueKind != JsonValueKind.Null;
                if (!has) { if (p.Required) throw new ToolError($"{p.Name} is missing."); continue; }
                var good = p.Type switch { "string" => x.ValueKind == JsonValueKind.String, "integer" => x.ValueKind == JsonValueKind.Number && x.TryGetInt32(out _), _ => x.ValueKind is JsonValueKind.True or JsonValueKind.False };
                if (!good) throw new ToolError($"{p.Name} must be of type {p.Type}.");
            }
            string? S(string k) => a.TryGetValue(k, out var x) && x.ValueKind == JsonValueKind.String ? x.GetString() : null;
            int I(string k, int d) => a.TryGetValue(k, out var x) && x.ValueKind == JsonValueKind.Number ? x.GetInt32() : d;
            bool B(string k) => a.TryGetValue(k, out var x) && x.ValueKind == JsonValueKind.True;

            return (name switch
            {
                "list_mods" => string.Join("\n", _mods.List().Select(m => $"{m.Id} | {m.Kind} | {(m.Enabled ? "on" : "off")} | {m.Status.Detail.Split('\n')[0]} | {m.Description}")),
                "read_mod_file" => ReadFile(S("mod")!, S("path")),
                "write_mod_file" => Save(S("mod")!, S("path")!, S("content")!),
                "edit_mod_file" => Edit(S("mod")!, S("path")!, S("old_text")!, S("new_text")!),
                "check_mod" => Report(S("mod")!),
                "search_docs" => Docs.Search(S("query")!, S("source")),
                "read_doc" => Docs.Read(S("name")!, I("start_line", 1), I("lines", 150)),
                "list_voices" => Voice.List(),
                "create_voice" => MakeVoice(S("mod")!, S("file")!, S("text")!, S("voice"), I("speed", 0), B("stereo_pair")),
                "game_status" => Status(S("mod")!),
                "read_log" => ReadLog(S("contains"), I("entries", 40)),
                "reload_game_mods" => await _pipe.Send("reload", ct),
                "run_lua_in_game" => await _pipe.Send($"lua @{Path.GetFileName(_mods.Dir(S("mod")!))} b64:{Convert.ToBase64String(Encoding.UTF8.GetBytes(S("code")!))}", ct),
                "test_in_game" => await Test(S("mod")!, S("instructions")!, ct),
                "test_result" => Since(S("mod")!),
                _ => throw new ToolError("Unknown tool.")
            }, false);
        }
        catch (Exception e) when (e is ToolError or IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { return (e.Message, true); }
    }

    void CanWrite(string mod)
    {
        if (OnlyMod is not null && !string.Equals(OnlyMod, mod, StringComparison.OrdinalIgnoreCase)) throw new ToolError($"In this session you can only change the mod \"{OnlyMod}\".");
    }

    string ReadFile(string mod, string? path)
    {
        var dir = _mods.Dir(mod);
        if (string.IsNullOrEmpty(path)) return string.Join("\n", Directory.GetFiles(dir, "*", SearchOption.AllDirectories).Select(f => $"{Path.GetRelativePath(dir, f)} ({new FileInfo(f).Length} bytes)"));
        var full = _mods.FileIn(mod, path, false);
        if (new FileInfo(full).Length > 400_000 || Path.GetExtension(full).ToLowerInvariant() is ".wav" or ".png" or ".dll" or ".asi") throw new ToolError("This is not a text file that can be read here.");
        return File.ReadAllText(full);
    }

    string Save(string mod, string path, string content)
    {
        CanWrite(mod);
        var full = _mods.FileIn(mod, path, true);
        _mods.Snapshot(mod);
        _marks[mod] = _log.Mark();
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, content.TrimStart('\uFEFF'), new UTF8Encoding(false));
        return $"Saved {path}. " + (full.EndsWith(".lua", StringComparison.OrdinalIgnoreCase) ? Report(mod) : "");
    }

    string Edit(string mod, string path, string from, string to)
    {
        var text = File.ReadAllText(_mods.FileIn(mod, path, true));
        if (from == "") throw new ToolError("old_text is empty.");
        if (text.Contains("\r\n") && !from.Contains('\r')) { from = from.Replace("\n", "\r\n"); to = to.ReplaceLineEndings("\r\n"); }
        var i = text.IndexOf(from, StringComparison.Ordinal);
        if (i < 0) throw new ToolError("old_text is not in the file: read it again.");
        if (text.IndexOf(from, i + 1, StringComparison.Ordinal) >= 0) throw new ToolError("old_text occurs more than once: add context.");
        return Save(mod, path, text[..i] + to + text[(i + from.Length)..]);
    }

    string Report(string mod)
    {
        var p = Lint.Check(_mods.Dir(mod));
        return p.Count == 0 ? "Check without the game: no errors." : "Problems to fix:\n" + string.Join("\n", p);
    }

    string MakeVoice(string mod, string file, string text, string? voice, int speed, bool pair)
    {
        CanWrite(mod);
        if (!Regex.IsMatch(file, @"^[A-Za-z0-9_-]{1,40}\.wav$")) throw new ToolError("file must be a simple name ending in .wav");
        if (text.Length > 500) throw new ToolError("Text too long: 500 characters at most.");
        var dir = _mods.Dir(mod, true);
        return Voice.Create(Path.Combine(dir, file), text, voice, speed, pair);
    }

    public ModStatus StatusOf(string mod) => GameLog.Status(_log.Entries(), mod);

    /// <summary>The state after the last change: Unknown if the game has not reloaded the mod yet.</summary>
    public ModStatus StatusSinceChange(string mod) => GameLog.Status(_log.Entries(_marks.GetValueOrDefault(mod)), mod);

    string Status(string mod)
    {
        var s = StatusOf(mod);
        var r = $"Game: {(v.GameRunning ? "open" : "closed")}\nMod: {s.Run}: {s.Detail}\nDirect link: {(_pipe.Enabled ? "on" : "off")}";
        if (s.Run == ModRun.Unknown) r += "\nThe game has not seen this folder yet: it needs INS in the game, reload_game_mods or a restart.";
        return r;
    }

    string ReadLog(string? contains, int n)
    {
        var e = _log.Entries().Where(x => string.IsNullOrEmpty(contains) || x.Contains(contains, StringComparison.OrdinalIgnoreCase)).TakeLast(Math.Clamp(n, 1, 200)).ToList();
        return e.Count == 0 ? "No entries." : Clip(string.Join("\n", e));
    }

    static string Clip(string s) => s.Length <= 20000 ? s : "[… beginning removed …]\n" + s[^20000..];

    string Since(string mod)
    {
        var e = _log.Entries(_marks.GetValueOrDefault(mod));
        var mine = e.Where(x => GameLog.About(x, mod)).TakeLast(120).ToList();
        var bad = e.Where(x => !GameLog.About(x, mod) && Regex.IsMatch(x, @"\b(fault|crash|exception)\b", RegexOptions.IgnoreCase)).TakeLast(15).ToList();
        var s = GameLog.Status(e, mod);
        var sb = new StringBuilder($"Game: {(v.GameRunning ? "open" : "closed")}\n");
        sb.Append(s.Run == ModRun.Unknown ? "The game has not reloaded the mod since the last change (closed, paused or new folder).\n" : $"Mod state: {s.Run}: {s.Detail}\n");
        sb.Append(mine.Count == 0 ? "No log entries about this mod.\n" : "Entries of the mod:\n" + string.Join("\n", mine) + "\n");
        if (bad.Count > 0) sb.Append("Other entries with serious errors (may be unrelated):\n" + string.Join("\n", bad));
        return Clip(sb.ToString());
    }

    async Task<string> Test(string mod, string steps, CancellationToken ct)
    {
        var problems = Lint.Check(_mods.Dir(mod));
        if (problems.Count > 0) throw new ToolError("Fix these before asking the user to play:\n" + string.Join("\n", problems));
        if (!_marks.ContainsKey(mod)) _marks[mod] = _log.Mark();
        if (AskToPlay is null)
            return "Test started. Write these steps to the user, ask them to come back here and say what they saw, and end your turn. When they answer, call test_result.\n" + steps
                + (StatusOf(mod).Run == ModRun.Unknown ? "\nAdd that the game does not know the folder yet: they must press INS in the game or restart it." : "");
        var o = await AskToPlay(mod, steps, ct);
        var r = $"Result according to the user: {o.Verdict}\nThe user's words: {(o.Note == "" ? "(none)" : o.Note)}\n\n" + Since(mod);
        _marks[mod] = _log.Mark();
        return r;
    }
}
