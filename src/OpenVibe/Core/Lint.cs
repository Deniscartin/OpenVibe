using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using KeraLua;

namespace OpenVibe.Core;

/// <summary>Finds, before playing, the errors that can be seen without the game.</summary>
public static class Lint
{
    static readonly (Regex re, string why)[] Banned =
    [
        (new(@"(?<![\w.:])io\."), "io does not exist: use vh.read_file and vh.write_file"),
        (new(@"(?<![\w.:])os\.(execute|remove|rename|getenv|exit|tmpname)"), "this os function does not exist in mods"),
        (new(@"(?<![\w.:])(dofile|loadfile)\b"), "dofile and loadfile do not exist: use require"),
        (new(@"(?<![\w.:])(debug|package)\."), "debug and package do not exist in mods"),
    ];

    public static List<string> Check(string dir)
    {
        var p = new List<string>();
        if (!File.Exists(Path.Combine(dir, "main.lua"))) p.Add("main.lua is missing");
        foreach (var f in Directory.Exists(dir) ? Directory.GetFiles(dir, "*.lua", SearchOption.AllDirectories) : [])
        {
            var name = Path.GetRelativePath(dir, f).Replace('\\', '/');
            var bytes = File.ReadAllBytes(f);
            if (bytes.AsSpan().StartsWith((byte[])[0xEF, 0xBB, 0xBF])) { p.Add($"{name}: starts with a BOM, the game will not load it"); bytes = bytes[3..]; }
            using (var lua = new Lua(false))
                if (lua.LoadBuffer(bytes, "@" + name, "t") != LuaStatus.OK) p.Add("Syntax: " + lua.ToString(-1));
            var code = StripComments(Encoding.UTF8.GetString(bytes));
            foreach (Match m in Regex.Matches(code, @"vh\.native\s*\(\s*(['""])([^'""]+)\1"))
                if (!Docs.IsNative(m.Groups[2].Value)) p.Add($"{name}:{LineOf(code, m.Index)}: native {m.Groups[2].Value} does not exist (look it up with search_docs, source natives)");
            var bare = Regex.Replace(code, @"""(?:\\.|[^""\\\n])*""|'(?:\\.|[^'\\\n])*'", s => new string(' ', s.Length));
            foreach (var (re, why) in Banned)
                foreach (Match m in re.Matches(bare)) p.Add($"{name}:{LineOf(code, m.Index)}: {why}");
        }
        return p;
    }

    static int LineOf(string s, int i) => s.AsSpan(0, i).Count('\n') + 1;

    // Removes comments but keeps strings and line numbers.
    static string StripComments(string s) => Regex.Replace(s,
        @"--\[(=*)\[.*?\]\1\]|--[^\n]*|""(?:\\.|[^""\\\n])*""|'(?:\\.|[^'\\\n])*'",
        m => m.Value.StartsWith("--") ? new string('\n', m.Value.Count(c => c == '\n')) : m.Value, RegexOptions.Singleline);
}
