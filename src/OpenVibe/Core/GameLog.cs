using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace OpenVibe.Core;

public enum ModRun { Unknown, Running, Error, OldVersion }
public sealed record ModStatus(ModRun Run, string Detail);
/// <summary>A point in the log. Start identifies the game run, because the log starts again from zero each time.</summary>
public sealed record LogMark(string Start, long Length);

public sealed class GameLog(string file)
{
    static readonly Regex Stamp = new(@"^\[\d\d:\d\d:\d\d\.\d+\] ?", RegexOptions.Compiled);

    (string text, string start, long length) Read(long from)
    {
        if (!File.Exists(file)) return ("", "", 0);
        try
        {
            using var s = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var head = new byte[(int)Math.Min(200, s.Length)];
            s.ReadExactly(head);
            var start = Encoding.UTF8.GetString(head).Split('\n')[0];
            if (from > s.Length) from = 0;
            from = Math.Max(from, s.Length - 8 * 1024 * 1024);
            s.Position = from;
            using var r = new StreamReader(s, Encoding.UTF8);
            return (r.ReadToEnd(), start, s.Length);
        }
        catch (IOException) { return ("", "", 0); }
    }

    public LogMark Mark() { var (_, st, len) = Read(0); return new(st, len); }

    /// <summary>Log entries after the mark; an entry with several lines stays together.</summary>
    public List<string> Entries(LogMark? since = null)
    {
        var (text, start, _) = since is null ? Read(0) : Read(since.Length);
        if (since is not null && start != since.Start) text = Read(0).text;
        var list = new List<string>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            if (Stamp.IsMatch(line) || list.Count == 0) { if (line.Length > 0) list.Add(line); }
            else if (line.Trim().Length > 0) list[^1] += "\n" + line;
        }
        return list;
    }

    public static bool About(string entry, string mod) => Regex.IsMatch(entry, $@"(?<![\w-]){Regex.Escape(mod)}(?![\w-])", RegexOptions.IgnoreCase);

    public static ModStatus Status(IEnumerable<string> entries, string mod)
    {
        var st = new ModStatus(ModRun.Unknown, "Not loaded by the game yet");
        var m = Regex.Escape(mod);
        foreach (var e in entries)
        {
            if (!e.Contains(mod, StringComparison.OrdinalIgnoreCase)) continue;
            var body = Stamp.Replace(e, "");
            if (Regex.IsMatch(body, $@"Lua mod {m} turned off: ", RegexOptions.IgnoreCase)) st = new(ModRun.Error, After(body, "turned off: "));
            else if (Regex.IsMatch(body, $@"Lua mod {m}: the edit(ed files)? did not load", RegexOptions.IgnoreCase)) st = new(ModRun.OldVersion, After(body, "keeps running: "));
            else if (Regex.IsMatch(body, $@"^\S*\s*(Refused|Skipped)\s+{m}(?![\w-])", RegexOptions.IgnoreCase)) st = new(ModRun.Error, body);
            else if (Regex.IsMatch(body, $@"^\S*\s*Loaded\s+{m}\s*(\n|$)|Lua mod {m} (reloaded after|loaded again:|is running now)", RegexOptions.IgnoreCase)) st = new(ModRun.Running, "Running");
        }
        return st;
    }

    static string After(string s, string mark) { var i = s.IndexOf(mark, StringComparison.Ordinal); return i < 0 ? s : s[(i + mark.Length)..]; }
}
