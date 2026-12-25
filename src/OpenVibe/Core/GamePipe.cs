using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OpenVibe.Core;

/// <summary>ViceHook's control pipe ([pipe] in ViceHook.ini), called "direct link" in the app. Off until the user turns it on.</summary>
public sealed class GamePipe(Vodka v, string name = "ViceHook")
{
    static readonly Regex OnLine = new(@"(?mi)^\s*on\s*=\s*(\w+)");

    static (int from, int to) Section(string ini)
    {
        var m = Regex.Match(ini, @"(?mi)^\s*\[pipe\][^\n]*(\n|$)");
        if (!m.Success) return (-1, -1);
        var s = m.Index + m.Length;
        var n = Regex.Match(ini[s..], @"(?m)^\s*\[");
        return (s, n.Success ? s + n.Index : ini.Length);
    }

    public bool Enabled
    {
        get
        {
            if (!File.Exists(v.Ini)) return false;
            var ini = File.ReadAllText(v.Ini); var (a, b) = Section(ini);
            return a >= 0 && OnLine.Match(ini[a..b]) is { Success: true } m && m.Groups[1].Value == "1";
        }
    }

    public void SetEnabled(bool on)
    {
        var ini = File.Exists(v.Ini) ? File.ReadAllText(v.Ini) : "";
        var (a, b) = Section(ini);
        var val = "on = " + (on ? "1" : "0");
        if (a < 0) ini = ini.TrimEnd() + (ini.Trim() == "" ? "" : "\r\n\r\n") + "[pipe]\r\n" + val + "\r\n";
        else if (OnLine.IsMatch(ini[a..b])) ini = ini[..a] + OnLine.Replace(ini[a..b], val, 1) + ini[b..];
        else ini = ini[..a].TrimEnd() + "\r\n" + val + "\r\n" + ini[a..];
        File.WriteAllText(v.Ini, ini);
    }

    public async Task<string> Send(string line, CancellationToken ct)
    {
        if (!Enabled) throw new ToolError("The direct link is off. The user can turn it on in the Setup page; otherwise ask them to press INS in the game.");
        if (Encoding.UTF8.GetByteCount(line) > 4000 || line.Contains('\n')) throw new ToolError("Command too long.");
        try
        {
            await using var p = new NamedPipeClientStream(".", name, PipeDirection.InOut, PipeOptions.Asynchronous);
            await p.ConnectAsync(2000, ct);
            await p.WriteAsync(Encoding.UTF8.GetBytes(line + "\n"), ct);
            using var r = new StreamReader(p, Encoding.UTF8);
            var ans = await r.ReadLineAsync(ct).AsTask().WaitAsync(TimeSpan.FromSeconds(15), ct) ?? throw new IOException();
            using var d = JsonDocument.Parse(ans);
            var text = string.Join("\n", d.RootElement.GetProperty("lines").EnumerateArray().Select(x => x.GetString()));
            return d.RootElement.GetProperty("ok").GetBoolean() ? text : "ERROR: " + text;
        }
        catch (Exception e) when (e is IOException or TimeoutException or JsonException) { throw new ToolError("The game does not answer: it is closed, paused, or was started before the direct link was turned on."); }
    }
}
