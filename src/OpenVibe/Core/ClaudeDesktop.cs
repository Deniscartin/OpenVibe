using System.Diagnostics;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace OpenVibe.Core;

public enum LinkState { NotInstalled, NotLinked, Outdated, Linked }

/// <summary>Adds this app to Claude Desktop's MCP servers without touching the rest of its file.</summary>
public sealed class ClaudeDesktop(string? configDir = null)
{
    const string Key = "openvibe";
    readonly string? _dir = configDir ?? FindDir();
    public string? ConfigFile => _dir is null ? null : Path.Combine(_dir, "claude_desktop_config.json");

    static string? FindDir() => FindDir(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)) ?? FindOldDir();

    /// <summary>Recent versions keep their data in Local\Claude-Data\claude_*; the Roaming\Claude folder may still be there, old and no longer read.</summary>
    public static string? FindDir(string local)
    {
        var data = Path.Combine(local, "Claude-Data");
        return Directory.Exists(data) ? Directory.GetDirectories(data, "claude_*").Where(d => File.Exists(Path.Combine(d, "Local State")))
            .OrderByDescending(d => File.GetLastWriteTimeUtc(Path.Combine(d, "claude_desktop_config.json"))).FirstOrDefault() : null;
    }

    /// <summary>Claude has been open since before the link, so it has not read the tools yet.</summary>
    public static bool NeedsRestart(DateTime linkedAt)
    {
        foreach (var p in Process.GetProcessesByName("claude"))
            using (p)
                try { if (p.MainModule?.FileName is { } f && (f.Contains(@"\WindowsApps\") || f.Contains(@"\AnthropicClaude\")) && p.StartTime < linkedAt) return true; }
                catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException) { }
        return false;
    }

    static string? FindOldDir()
    {
        var a = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Claude");
        if (Directory.Exists(a)) return a;
        var pk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Packages");
        return Directory.Exists(pk) ? Directory.GetDirectories(pk, "Claude_*").Select(d => Path.Combine(d, "LocalCache", "Roaming", "Claude")).FirstOrDefault(Directory.Exists) : null;
    }

    JsonObject ReadConfig()
    {
        if (!File.Exists(ConfigFile)) return [];
        var text = File.ReadAllText(ConfigFile!);
        if (text.Trim() == "") return [];
        try { return JsonNode.Parse(text) as JsonObject ?? throw new JsonException(); }
        catch (JsonException) { throw new InvalidOperationException("Claude Desktop's settings file cannot be read, so it will not be changed: " + ConfigFile); }
    }

    static JsonObject Entry(string exe, string vodka) => new() { ["command"] = exe, ["args"] = new JsonArray("--mcp", "--vodka", vodka) };

    /// <summary>The same link as text, for any other app that can start a local MCP server.</summary>
    public static string McpJson(string exe, string vodka) => new JsonObject { ["mcpServers"] = new JsonObject { [Key] = Entry(exe, vodka) } }
            .ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    public LinkState State(string exe, string vodka)
    {
        if (_dir is null) return LinkState.NotInstalled;
        try
        {
            var e = ReadConfig()["mcpServers"]?[Key];
            return e is null ? LinkState.NotLinked : JsonNode.DeepEquals(e, Entry(exe, vodka)) ? LinkState.Linked : LinkState.Outdated;
        }
        catch (InvalidOperationException) { return LinkState.NotLinked; }
    }

    public void Link(string exe, string vodka)
    {
        if (_dir is null) throw new InvalidOperationException("Claude Desktop is not installed.");
        var c = ReadConfig();
        if (c["mcpServers"] is not JsonObject servers) c["mcpServers"] = servers = [];
        servers[Key] = Entry(exe, vodka);
        if (File.Exists(ConfigFile)) File.Copy(ConfigFile!, ConfigFile + ".backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), true);
        var tmp = ConfigFile + ".tmp";
        File.WriteAllText(tmp, c.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        File.Move(tmp, ConfigFile!, true);
    }

    /// <summary>A new session in the Code tab (not the chat), with the message and folder filled in.</summary>
    public static string CodeLink(string prompt, string folder) =>
        "claude://code/new?q=" + Uri.EscapeDataString(prompt) + "&folder=" + Uri.EscapeDataString(folder);

    public static void OpenCode(string prompt, string folder) =>
        Process.Start(new ProcessStartInfo(CodeLink(prompt, folder)) { UseShellExecute = true });
}
