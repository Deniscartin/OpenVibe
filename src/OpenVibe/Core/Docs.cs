using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace OpenVibe.Core;

/// <summary>ViceHook guides, the list of game functions and animations, bundled with the app.</summary>
public static class Docs
{
    static readonly Lazy<Dictionary<string, string[]>> All = new(() =>
    {
        var asm = Assembly.GetExecutingAssembly();
        return asm.GetManifestResourceNames().Where(n => n.StartsWith("doc/")).ToDictionary(n => n[4..], n =>
        {
            using var r = new StreamReader(asm.GetManifestResourceStream(n)!);
            return r.ReadToEnd().ReplaceLineEndings("\n").Split('\n');
        }, StringComparer.OrdinalIgnoreCase);
    });
    static readonly Lazy<HashSet<string>> NativeSet = new(() =>
    {
        var s = new HashSet<string>();
        foreach (var l in All.Value["natives.lua"])
            if (Regex.Match(l, @"\[""([^""]+)""\]") is { Success: true } m) { s.Add(m.Groups[1].Value); s.Add(m.Groups[1].Value.Split("::")[^1]); }
        return s;
    });

    public static IEnumerable<string> Names => All.Value.Keys.Order();
    public static bool IsNative(string n) => NativeSet.Value.Contains(n);
    static string Short(string s, int n) => s.Length <= n ? s : s[..n] + "…";

    // One animation line has hundreds of names: show the dictionary and only the matching ones.
    static string Excerpt(string name, string line, string[] words)
    {
        if (name != "animation-clips.txt") return Short(line, 260);
        var q = line.Split('"');
        if (q.Length < 4) return Short(line, 260);
        var clips = q[3].Split('|');
        var hit = clips.Where(c => words.Any(w => c.Contains(w, StringComparison.OrdinalIgnoreCase))).Take(12).ToList();
        return $"dict {q[1]} -> {string.Join(", ", hit.Count > 0 ? hit : clips.Take(12))} ({clips.Length} clips)";
    }

    public static string Search(string query, string? source)
    {
        var words = query.Split([' ', ',', '|'], StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (words.Length == 0) throw new ToolError("query is empty.");
        Func<string, bool> pick = (source ?? "guide").ToLowerInvariant() switch
        {
            "natives" => n => n == "natives.lua",
            "api" => n => n is "vh.d.lua" or "lua-api.md",
            "animations" => n => n == "animation-clips.txt",
            "guide" => n => n.EndsWith(".md") || n.StartsWith("example"),
            _ => throw new ToolError("source must be guide, api, natives or animations.")
        };
        var hits = new List<(int score, string text)>();
        foreach (var (name, lines) in All.Value.Where(d => pick(d.Key)))
            for (var i = 0; i < lines.Length; i++)
            {
                var c = words.Count(w => lines[i].Contains(w, StringComparison.OrdinalIgnoreCase));
                if (c > 0) hits.Add((c, $"{name}:{i + 1}: {Excerpt(name, lines[i].Trim(), words)}"));
            }
        if (hits.Count == 0) return "No results. Try simpler English words.";
        var best = hits.Max(h => h.score);
        var top = hits.Where(h => h.score == best).Concat(hits.Where(h => h.score < best).OrderByDescending(h => h.score)).Take(40);
        return $"{hits.Count} lines found, the best ones:\n" + string.Join("\n", top.Select(h => h.text));
    }

    public static string Read(string name, int start, int count)
    {
        name = name.Replace('\\', '/').Split('/')[^1];
        if (!All.Value.TryGetValue(name, out var l)) throw new ToolError("Unknown document. Available: " + string.Join(", ", Names));
        start = Math.Clamp(start, 1, l.Length); count = Math.Clamp(count, 1, 400);
        var sb = new StringBuilder($"{name}, lines {start}-{Math.Min(l.Length, start + count - 1)} of {l.Length}\n");
        foreach (var x in l.Skip(start - 1).Take(count)) sb.Append(Short(x, 1200)).Append('\n');
        return sb.ToString();
    }
}
