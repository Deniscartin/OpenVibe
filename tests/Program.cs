using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.IO.Pipes;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using OpenVibe;
using OpenVibe.Core;

static class T
{
    // Optional, for the full setup test: a complete Vodka folder and the official Kerosene zip. Both are only read.
    static readonly string? RealVodka = Environment.GetEnvironmentVariable("OPENVIBE_TEST_VODKA"), KeroZip = Environment.GetEnvironmentVariable("OPENVIBE_TEST_KEROSENE");
    static string Real => Path.Combine(RealVodka!, "mods");
    static int _ok, _bad;
    static string _root = "";
    static void Is(bool c, string n) { if (c) _ok++; else _bad++; Console.WriteLine((c ? "ok   " : "FAIL ") + n); }

    [STAThread]
    static int Main(string[] a)
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        _root = Path.Combine(a[1], "ov-" + a[0] + "-" + Guid.NewGuid().ToString("N")[..6]); Directory.CreateDirectory(_root);
        try
        {
            switch (a[0]) { case "install": Install().Wait(); break; case "core": Core().Wait(); break; case "api": Api().Wait(); break; case "mcp": Mcp(a[2]).Wait(); break; case "ui": Ui(a[2]); break; }
        }
        catch (Exception e) { Is(false, "exception: " + e); }
        Console.WriteLine($"{a[0]}: {_ok} ok, {_bad} failed");
        Directory.Delete(_root, true);
        return _bad;
    }

    static Vodka Fake(bool installed, string log = "")
    {
        var d = Path.Combine(_root, "vodka " + Guid.NewGuid().ToString("N")[..4]); Directory.CreateDirectory(d);
        File.WriteAllText(Path.Combine(d, "vodka.exe"), ""); File.WriteAllText(Path.Combine(d, "vodka-launcher.exe"), "");
        var v = Vodka.Find(d)!;
        if (installed)
        {
            Directory.CreateDirectory(v.Scripts); Directory.CreateDirectory(Path.Combine(v.Mods, "Kerosene"));
            foreach (var f in new[] { "ViceHook.dll", "ViceLua.asi", "Kerosene.asi" }) if (RealVodka is null) File.WriteAllText(Path.Combine(v.Mods, f), ""); else File.Copy(Path.Combine(Real, f), Path.Combine(v.Mods, f));
        }
        if (log != "") File.WriteAllText(v.LogFile, log);
        return v;
    }

    sealed class LocalSource(bool breakKerosene = false) : IPackageSource
    {
        public int Calls;
        public Task<Package> Get(string repo, Regex asset, IProgress<string> log, CancellationToken ct)
        {
            Calls++; var f = Path.Combine(_root, Guid.NewGuid() + ".zip");
            if (repo.EndsWith("Kerosene")) { if (breakKerosene) { using var z = ZipFile.Open(f, ZipArchiveMode.Create); z.CreateEntry("empty"); } else File.Copy(KeroZip!, f); return Task.FromResult(new Package(f, "0.14.5-alpha")); }
            using (var z = ZipFile.Open(f, ZipArchiveMode.Create)) foreach (var n in new[] { "ViceHook.dll", "ViceLua.asi", "ViceLuau.asi", "ViceJS.asi", "ViceModSdk.asi" }) z.CreateEntryFromFile(Path.Combine(Real, n), "bin/" + n, CompressionLevel.NoCompression);
            return Task.FromResult(new Package(f, "0.32.0"));
        }
    }

    static string Cfg(bool off, Vodka v)
    {
        var d = Path.Combine(_root, "cfg" + Guid.NewGuid().ToString("N")[..4]); Directory.CreateDirectory(d);
        File.WriteAllText(Path.Combine(d, "launcher-config.json"), new JsonObject { ["paths"] = new JsonObject { ["larpExe"] = v.Exe }, ["launch"] = new JsonObject { ["disableNativeMods"] = off, ["vsync"] = true } }.ToJsonString());
        return d;
    }
    static State St(Setup s, string id) => s.Inspect().First(c => c.Id == id).State;
    static bool Same(string a, string b) => File.ReadAllBytes(a).AsSpan().SequenceEqual(File.ReadAllBytes(b));

    static async Task Install()
    {
        if (RealVodka is null || KeroZip is null) { Console.WriteLine("install: skipped, set OPENVIBE_TEST_VODKA and OPENVIBE_TEST_KEROSENE to run it"); return; }
        var log = new Progress<string>();
        var v = Fake(false); var cfg = Cfg(true, v); var src = new LocalSource(); var s = new Setup(v, src, cfg);
        Is(s.Inspect().Count(c => c.Blocks) == 6, "empty Vodka: 6 things missing");
        await s.Install(log, default);
        Is(!s.Inspect().Any(c => c.State != State.Ok), "everything ok after setup");
        Is(new[] { "ViceHook.dll", "ViceLua.asi", "Kerosene.asi" }.All(f => Same(Path.Combine(v.Mods, f), Path.Combine(Real, f))), "files identical to the reference installation");
        using (var z = ZipFile.OpenRead(KeroZip)) Is(Directory.GetFiles(Path.Combine(v.Mods, "Kerosene"), "*", SearchOption.AllDirectories).Length == z.Entries.Count(e => e.Name != "" && e.FullName.StartsWith("mods/Kerosene/")), "all of Kerosene's data");
        var c = JsonNode.Parse(File.ReadAllText(Path.Combine(cfg, "launcher-config.json")))!; Is(!(bool)c["launch"]!["disableNativeMods"]! && (bool)c["launch"]!["vsync"]!, "launcher: mods turned on, the rest untouched");
        File.WriteAllText(Path.Combine(v.Scripts, "mine.txt"), "x"); string Off() => JsonNode.Parse(File.ReadAllText(Path.Combine(cfg, "launcher-config.json")))!["launch"]!.ToJsonString();
        var kept = s.Reset(); Is(!Directory.Exists(v.Mods) && File.Exists(Path.Combine(kept, "mods", "scripts", "mine.txt")) && Off().Contains("\"disableNativeMods\":true") && Off().Contains("\"vsync\":true") && s.Inspect().Count(x => x.Blocks) == 6, "reset, then as before the setup, copy kept");
        await s.Install(log, default); Is(!s.Inspect().Any(x => x.State != State.Ok), "installs again after a reset");
        src.Calls = 0; File.Move(Path.Combine(v.Mods, "ViceLua.asi"), Path.Combine(v.Mods, "ViceLua.asi.disabled")); File.Move(Path.Combine(v.Mods, "Kerosene.asi"), Path.Combine(v.Mods, "Kerosene.asi.off"));
        Is(St(s, "lua") == State.Off && St(s, "menu") == State.Off, "recognises files that are off");
        await s.Install(log, default); Is(src.Calls == 0 && !s.Inspect().Any(x => x.Blocks), "turns them on without downloading");

        // Kerosene's zip carries an older ViceHook.dll: a handy outdated copy.
        var o = Fake(false); Directory.CreateDirectory(o.Mods); using (var z = ZipFile.OpenRead(KeroZip)) z.Entries.First(e => e.Name == "ViceHook.dll").ExtractToFile(Path.Combine(o.Mods, "ViceHook.dll"));
        await new Setup(o, new LocalSource(), Cfg(false, o)).Install(log, default);
        Is(Same(Path.Combine(o.Mods, "ViceHook.dll"), Path.Combine(Real, "ViceHook.dll")) && Directory.GetFiles(o.BackupRoot, "*ViceHook.dll", SearchOption.AllDirectories).Length == 1, "older ViceHook updated, with a backup copy");

        var b = Fake(false); var threw = false;
        try { await new Setup(b, new LocalSource(true), Cfg(false, b)).Install(log, default); } catch (InvalidOperationException) { threw = true; }
        Is(threw && Directory.GetFiles(b.Mods, "*", SearchOption.AllDirectories).Length == 0, "broken zip: error, and files put back as they were");
        var r = new Setup(new Vodka(RealVodka), src).Inspect();
        foreach (var x in r) Console.WriteLine($"     [real] {x.Icon} {x.Title}: {x.Detail}");
        Is(!r.Any(x => x.Blocks), "the reference installation is complete");
    }

    static Dictionary<string, JsonElement> A(object o) => JsonSerializer.SerializeToElement(o).EnumerateObject().ToDictionary(p => p.Name, p => p.Value);

    static async Task Core()
    {
        Environment.SetEnvironmentVariable("OPENVIBE_DATA", Path.Combine(_root, "data"));
        var head = "[01:00:00.001] ViceHook 0.32.0\n";
        var v = Fake(true, head); var t = new Tools(v);
        async Task<string> Do(string n, object o, bool err = false) { var (x, e) = await t.Run(n, A(o), default); if (e != err) Is(false, $"{n}: expected error={err}: {x}"); return x; }
        Is((await Do("write_mod_file", new { mod = "../x", path = "main.lua", content = "" }, true)).Contains("Invalid"), "mod name outside the folder refused");
        await Do("write_mod_file", new { mod = "sample", path = "main.lua", content = "vh.log('a')" });
        foreach (var p in new[] { "../../ViceHook.dll", "..\\other\\main.lua", "C:\\Windows\\x.lua", "main.lua:x.lua", "bad.exe" }) Is((await t.Run("write_mod_file", A(new { mod = "sample", path = p, content = "x" }), default)).error, "path refused: " + p);
        Is((await Do("write_mod_file", new { mod = "sample", path = "main.lua", content = "local x = = 1" })).Contains("main.lua:1"), "syntax error found, with its line");
        Is((await Do("write_mod_file", new { mod = "sample", path = "main.lua", content = "\nvh.native('PED::DOES_NOT_EXIST', 1)\n-- io.open\nlocal s = 'io.x'\nio.open('x')" })) is var l && l.Contains("main.lua:2: native") && l.Contains("main.lua:5: io") && !l.Contains(":3:"), "invented natives and io found, comments ignored");
        Is(Docs.Read("wiki/lessons.md", 1, 400).Contains("Never hide a failure") && Docs.Search("hair clothes", "guide").Contains("lessons.md"), "lessons can be read and searched");
        foreach (var doc in new[] { "example-bone-dance.lua", "example-talking-npc.lua" })
        {
        var ex = Path.Combine(_root, doc); Directory.CreateDirectory(ex); File.WriteAllText(Path.Combine(ex, "main.lua"), string.Join("\n", Enumerable.Range(0, doc.Contains("bone") ? 2 : 1).SelectMany(i => Docs.Read(doc, 1 + i * 400, 400).Split('\n').Skip(1)))); File.WriteAllText(Path.Combine(ex, "manifest.ini"), "[mod]\nid = \"x\"\n");
        Is(Lint.Check(ex) is { Count: 0 }, doc + " passes the check " + string.Join(";", Lint.Check(ex)));
        }
        Is(Prompt.System.Contains("lessons.md") && Prompt.ForDesktop("a", "b", false).Contains("lessons.md"), "Claude reads the lessons before starting");
 
        await Do("write_mod_file", new { mod = "sample", path = "main.lua", content = "local a = 1\r\nlocal b = 2\r\n" });
        await Do("edit_mod_file", new { mod = "sample", path = "main.lua", old_text = "a = 1\nlocal b", new_text = "a = 9\nlocal b" });
        Is(File.ReadAllText(Path.Combine(v.Scripts, "sample", "main.lua")) == "local a = 9\r\nlocal b = 2\r\n", "targeted edit");
        new ModStore(v).RestorePrevious("sample"); Is(File.ReadAllText(Path.Combine(v.Scripts, "sample", "main.lua")).Contains("a = 1"), "previous version");
        Is((await Do("search_docs", new { query = "nearby ped" })).Contains(".md:") && (await Do("search_docs", new { query = "GET_PED_BONE_COORDS", source = "natives" })).Contains("PED::") && (await Do("search_docs", new { query = "chesttouch", source = "animations" })).Contains("chesttouch"), "search in the docs");

        void Log(string s) => File.AppendAllText(v.LogFile, s);
        Is(t.StatusOf("sample").Run == ModRun.Unknown, "new mod: not seen yet");
        Log("[01:00:01.000] ViceLua:   Loaded  sample\n"); Is(t.StatusOf("sample").Run == ModRun.Running, "loaded");
        await Do("write_mod_file", new { mod = "sample", path = "main.lua", content = "local a = nil" });
        Is(t.StatusSinceChange("sample").Run == ModRun.Unknown, "after an edit it waits for the game");
        Log("[01:00:02.000] ViceLua: Lua mod sample2 turned off: other\n"); Is(t.StatusSinceChange("sample").Run == ModRun.Unknown, "does not mix up two similar names");
        Log("[01:00:03.000] ViceLua: Lua mod sample turned off: sample/main.lua:7: attempt to index nil\nstack traceback:\n\tsample/main.lua:7: in function\n[01:00:04.000] other\n");
        var r = await Do("test_result", new { mod = "sample" }); Is(t.StatusSinceChange("sample").Run == ModRun.Error && r.Contains("main.lua:7: in function") && !r.Contains("sample2"), "error with the full trace");
        File.WriteAllText(v.LogFile, "[09:00:00.001] ViceHook 0.32.0 another run, much longer than before, to get past the mark\n[09:00:01.000] ViceLua:   Loaded  sample\n" + new string('x', 3000) + "\n");
        Is(t.StatusSinceChange("sample").Run == ModRun.Running, "notices that the game was restarted");

        Is((await Do("create_voice", new { mod = "sample", file = "hello.wav", text = "Hello everyone", stereo_pair = true })).Contains("Length") && File.Exists(Path.Combine(v.Scripts, "sample", "hello_l.wav")), "voice created");
        Is(new ModStore(v).List().Any(m => m.Id == "sample" && m.Status.Run == ModRun.Running), "mod listed and running");

        static string Zip(string name, params (string path, string text)[] files) { var f = Path.Combine(_root, name + ".zip"); using var z = ZipFile.Open(f, ZipArchiveMode.Create); foreach (var (p, x) in files) { using var w = new StreamWriter(z.CreateEntry(p).Open()); w.Write(x); } return f; }
        bool Refused(string f) { try { ModZip.Add(v, f); return false; } catch (Exception e) when (e is InvalidOperationException or ToolError) { return true; } }
        var added = ModZip.Add(v, Zip("dl", ("pack/scripts/My mod/main.lua", "vh.log('x')"), ("pack/scripts/My mod/lib/a.lua", "return 1"), ("pack/readme.pdf", "x")));
        Is(added == "My_mod" && File.Exists(Path.Combine(v.Scripts, "My_mod", "lib", "a.lua")) && !Directory.GetDirectories(v.Mods, "OpenVibe-*").Any(), "mod added from a nested zip");
        Is(ModZip.Add(v, Zip("flat", ("main.lua", "return 1"))) == "flat", "mod added from a flat zip");
        Is(Refused(Zip("flat2", ("flat/main.lua", "x"))) && File.ReadAllText(Path.Combine(v.Scripts, "flat", "main.lua")) == "return 1", "an existing mod is not overwritten");
        Is(Refused(Zip("slip", ("evil/main.lua", "x"), ("evil/../../../ViceHook.lua", "x"))) && !File.Exists(Path.Combine(v.Folder, "ViceHook.lua")) && !Directory.Exists(Path.Combine(v.Scripts, "evil")), "zip that writes outside its folder refused, nothing left behind");
        Is(Refused(Zip("native", ("n/main.lua", "x"), ("n/x.dll", "x"))) && Refused(Zip("two", ("a1/main.lua", "x"), ("b1/main.lua", "x"))) && Refused(Zip("none", ("a.txt", "x"))), "programs, two mods and zips without a mod refused");
        File.WriteAllText(Path.Combine(v.Scripts, "My_mod", "main.lua.original"), "x"); var shared = Path.Combine(_root, "My_mod_shared.zip"); var count = ModZip.Pack(Path.Combine(v.Scripts, "My_mod"), shared); Directory.Move(Path.Combine(v.Scripts, "My_mod"), Path.Combine(_root, "old"));
        Is(count == 2 && ModZip.Add(v, shared) == "My_mod" && File.ReadAllText(Path.Combine(v.Scripts, "My_mod", "lib", "a.lua")) == "return 1", "shared zip can be added again");
        var mj = JsonNode.Parse(ClaudeDesktop.McpJson(@"C:\a b\OpenVibe.exe", @"D:\G VI"))!["mcpServers"]!["openvibe"]!; Is((string)mj["command"]! == @"C:\a b\OpenVibe.exe" && (string)mj["args"]![2]! == @"D:\G VI", "MCP setup for other apps");

        var rv = Fake(true); var rs = new Setup(rv, new LocalSource(), Cfg(false, rv)); var mineLua = Path.Combine(Directory.CreateDirectory(Path.Combine(rv.Scripts, "mine")).FullName, "main.lua"); File.WriteAllText(mineLua, "return 1"); File.WriteAllText(rv.LogFile, "log");
        var blocked = false; using (new FileStream(mineLua, FileMode.Open, FileAccess.Read, FileShare.None)) try { rs.Reset(); } catch (InvalidOperationException) { blocked = true; }
        Is(blocked && File.Exists(mineLua) && File.Exists(rv.LogFile) && Directory.GetDirectories(rv.BackupRoot).Length == 0, "reset with a file in use: nothing changed");
        var rb = rs.Reset(); Is(!Directory.Exists(rv.Mods) && File.ReadAllText(Path.Combine(rb, "mods", "scripts", "mine", "main.lua")) == "return 1", "reset keeps a copy of the player's mods");
        var again = false; try { rs.Reset(); } catch (InvalidOperationException) { again = true; } Is(again, "nothing to reset the second time");

        var pipeName = "ov-" + Guid.NewGuid().ToString("N"); var gp = new GamePipe(v, pipeName);
        File.WriteAllText(v.Ini, "[keys]\r\nreload_key=Insert\r\non = 5\r\n"); gp.SetEnabled(true);
        Is(gp.Enabled && File.ReadAllText(v.Ini).Contains("on = 5"), "direct link on, the rest untouched"); gp.SetEnabled(false); Is(!gp.Enabled, "direct link off"); gp.SetEnabled(true);
        var srv = Task.Run(async () => { await using var p = new NamedPipeServerStream(pipeName, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous); await p.WaitForConnectionAsync(); using var rd = new StreamReader(p, leaveOpen: true); var q = await rd.ReadLineAsync(); await p.WriteAsync(Encoding.UTF8.GetBytes("{\"ok\":true,\"lines\":[\"" + q + "\"]}\n")); });
        Is(await gp.Send("reload", default) == "reload", "command sent to a simulated game"); await srv;

        var cd = Path.Combine(_root, "Claude"); Directory.CreateDirectory(cd); var f = Path.Combine(cd, "claude_desktop_config.json"); File.WriteAllText(f, "{\"theme\":1,\"mcpServers\":{\"other\":{\"command\":\"x\"}}}");
        var nl = Path.Combine(_root, "Local"); var nd = Path.Combine(nl, "Claude-Data", "claude_x"); Directory.CreateDirectory(nd); Is(ClaudeDesktop.FindDir(nl) is null, "empty Claude-Data folder ignored"); File.WriteAllText(Path.Combine(nd, "Local State"), "{}"); Is(ClaudeDesktop.FindDir(nl) == nd, "new Claude folder found");
        Is(!ClaudeDesktop.NeedsRestart(DateTime.MinValue), "no restart asked when Claude started after the link");
        var d = new ClaudeDesktop(cd); Is(d.State("a.exe", "V") == LinkState.NotLinked, "Claude Desktop not linked yet"); Is(ClaudeDesktop.CodeLink("a & b", @"F:\G VI") == "claude://code/new?q=a%20%26%20b&folder=F%3A%5CG%20VI", "opens the Code tab"); d.Link("a.exe", "V");
        var j = JsonNode.Parse(File.ReadAllText(f))!; Is(d.State("a.exe", "V") == LinkState.Linked && d.State("b.exe", "V") == LinkState.Outdated && (int)j["theme"]! == 1 && j["mcpServers"]!["other"] is not null, "linked, other settings untouched");
        File.WriteAllText(f, "{broken"); var refused = false; try { d.Link("a", "b"); } catch (InvalidOperationException) { refused = true; } Is(refused && File.ReadAllText(f) == "{broken", "unreadable file: left alone");
        var s = new Settings(); s.SetApiKey("sk-test-123"); s.Save(); Is(Settings.Load().GetApiKey() == "sk-test-123" && !File.ReadAllText(Path.Combine(Settings.DataDir, "settings.json")).Contains("sk-test"), "key encrypted on disk");
        var tiny = await new GitHubSource().Get("ACDevkit/Kerosene", new(@"SHA256SUMS\.txt$"), new Progress<string>(), default); Is(File.ReadAllText(tiny.File).Contains("larp.zip"), "download from GitHub with SHA-256 check (206-byte file)"); File.Delete(tiny.File);
    }

    // ---- simulated API server
    sealed class Mock : IDisposable
    {
        readonly HttpListener _l = new(); public readonly List<(JsonNode body, string beta)> Seen = []; public string Url { get; }
        public Mock(Func<int, (string stop, object[] blocks)> script)
        {
            var port = Random.Shared.Next(20000, 60000); Url = $"http://127.0.0.1:{port}"; _l.Prefixes.Add(Url + "/"); _l.Start();
            _ = Task.Run(async () =>
            {
                while (_l.IsListening)
                {
                    HttpListenerContext c; try { c = await _l.GetContextAsync(); } catch { return; }
                    int n; lock (Seen) { Seen.Add((JsonNode.Parse(new StreamReader(c.Request.InputStream).ReadToEnd())!, c.Request.Headers["anthropic-beta"] ?? "")); n = Seen.Count - 1; }
                    var (stop, blocks) = script(n); c.Response.ContentType = "text/event-stream"; var sb = new StringBuilder();
                    void Ev(string t, object o) => sb.Append($"event: {t}\ndata: {JsonSerializer.Serialize(o)}\n\n");
                    Ev("message_start", new { type = "message_start", message = new { id = "msg_" + n, type = "message", role = "assistant", model = "claude-opus-5-6", content = Array.Empty<object>(), stop_reason = (string?)null, stop_sequence = (string?)null, usage = new { input_tokens = 1000, output_tokens = 1, cache_read_input_tokens = 2000, cache_creation_input_tokens = 0 } } });
                    for (var i = 0; i < blocks.Length; i++)
                    {
                        var b = JsonSerializer.SerializeToNode(blocks[i])!; var type = (string)b["type"]!;
                        object start = type switch { "text" => new { type, text = "" }, "thinking" => new { type, thinking = "", signature = "" }, _ => new { type, id = (string)b["id"]!, name = (string)b["name"]!, input = new { } } };
                        object delta = type switch { "text" => new { type = "text_delta", text = (string)b["text"]! }, "thinking" => new { type = "signature_delta", signature = "SIGNATURE" }, _ => new { type = "input_json_delta", partial_json = b["input"]!.ToJsonString() } };
                        Ev("content_block_start", new { type = "content_block_start", index = i, content_block = start }); Ev("content_block_delta", new { type = "content_block_delta", index = i, delta }); Ev("content_block_stop", new { type = "content_block_stop", index = i });
                    }
                    Ev("message_delta", new { type = "message_delta", delta = new { stop_reason = stop, stop_sequence = (string?)null }, usage = new { output_tokens = 500 } }); Ev("message_stop", new { type = "message_stop" });
                    var by = Encoding.UTF8.GetBytes(sb.ToString()); await c.Response.OutputStream.WriteAsync(by); c.Response.Close();
                }
            });
        }
        public void Dispose() => _l.Close();
    }
    static object Use(string id, string name, object input) => new { type = "tool_use", id, name, input };
    static object Txt(string text) => new { type = "text", text };
    static object Think => new { type = "thinking" };

    static async Task Api()
    {
        Environment.SetEnvironmentVariable("OPENVIBE_DATA", Path.Combine(_root, "data"));
        var v = Fake(true, "[01:00:00.001] ViceHook 0.32.0\n"); var plays = 0;
        using var m = new Mock(n => n switch
        {
            0 => ("tool_use", [Think, Txt("Starting."), Use("t1", "write_mod_file", new { mod = "greet", path = "main.lua", content = "vh.native('PED::INVENTED')" }), Use("t2", "list_mods", new { })]),
            1 => ("tool_use", [Use("t3", "write_mod_file", new { mod = "greet", path = "main.lua", content = "vh.hotkey('PAGEUP', function() vh.notify(nil .. 'x') end)" })]),
            2 => ("tool_use", [Use("t4", "test_in_game", new { mod = "greet", instructions = "1. Press PAGE UP" })]),
            3 => ("tool_use", [Use("t5", "edit_mod_file", new { mod = "greet", path = "main.lua", old_text = "nil .. 'x'", new_text = "'hello'" }), Use("t6", "write_mod_file", new { mod = "another", path = "main.lua", content = "" })]),
            4 => ("tool_use", [Use("t7", "test_in_game", new { mod = "greet", instructions = "1. Try again" })]),
            5 => ("end_turn", [Txt("The mod works.")]),
            6 => ("max_tokens", [Use("t8", "write_mod_file", new { mod = "greet" })]),
            7 => ("end_turn", [Txt("Ok, in pieces.")]),
            8 => ("tool_use", [Use("t9", "test_in_game", new { mod = "greet", instructions = "x" }), Use("t10", "list_mods", new { })]),
            9 => ("refusal", []),
            _ => ("end_turn", [Txt("done")])
        });
        var cts = new CancellationTokenSource();
        var t = new Tools(v)
        {
            OnlyMod = "greet",
            AskToPlay = async (mod, steps, ct) =>
            {
                plays++;
                if (plays == 1) { File.AppendAllText(v.LogFile, "[01:00:05.000] ViceLua: Lua mod greet turned off: greet/main.lua:1: attempt to concatenate a nil value\n"); return new("Does not work", "nothing happens"); }
                if (plays == 2) { File.AppendAllText(v.LogFile, "[01:00:09.000] ViceLua: Lua mod greet reloaded after its files changed\n"); return new("It works", ""); }
                cts.CancelAfter(200); await Task.Delay(Timeout.Infinite, ct); return null!;
            }
        };
        var said = new List<(AgentEvent k, string t)>(); var ag = new ApiAgent("key", ModelInfo.All[0], t, 3, m.Url); ag.Said += (k, x) => said.Add((k, x));
        await ag.Send("Make a mod that says hello", default);
        JsonArray Msgs(int i) => m.Seen[i].body["messages"]!.AsArray(); string Last(int i) => string.Join("|", Msgs(i)[^1]!["content"]!.AsArray().Select(x => x!.ToJsonString(new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })));
        var b0 = m.Seen[0].body; Is((string)b0["model"]! == "claude-opus-5-6" && (string)b0["fallbacks"]! == "default" && m.Seen[0].beta.Contains("server-side-fallback-2026-07-01") && (string)b0["output_config"]!["effort"]! == "high" && b0["tools"]!.AsArray().Count == 14, "request: model, fallback, effort, 14 tools");
        Is(Msgs(1)[1]!["content"]![0]!["signature"]!.GetValue<string>() == "SIGNATURE" && Msgs(1)[2]!["content"]!.AsArray().Count == 2 && Last(1).Contains("INVENTED"), "thinking sent back unchanged, 2 results, error reported to Claude");
        Is(Last(3).Contains("concatenate a nil") && Last(3).Contains("nothing happens"), "after the test Claude gets the log and the user's words");
        Is(Last(4).Contains("only change the mod") && !Directory.Exists(Path.Combine(v.Scripts, "another")), "cannot touch other mods");
        Is(Last(5).Contains("It works") && Last(5).Contains("Running") && !Last(5).Contains("concatenate"), "second test clean, without old errors");
        Is(File.ReadAllText(Path.Combine(v.Scripts, "greet", "main.lua")).Contains("'hello'") && said[^1].t == "The mod works.", "mod fixed and conversation finished");
        Is(Math.Abs(ag.Cost - 6 * (1000 * 4 + 2000 * .2 + 500 * 20) / 1e6) < 1e-9, $"estimated cost ${ag.Cost:0.0000}");
        await ag.Send("more", default); Is(Msgs(7).ToJsonString().Contains("discarded") && !Msgs(7).ToJsonString().Contains("t8"), "truncated answer discarded and retried");
        var stopped = false; try { await ag.Send("again", cts.Token); } catch (OperationCanceledException) { stopped = true; }
        await ag.Send("resume", default); Is(stopped && Msgs(9).ToJsonString().Contains("\"t9\"") && Msgs(9)[^2]!["content"]!.AsArray().Count == 2 && said[^1].k == AgentEvent.Error, "Stop: conversation still valid; refusal shown");
        var poor = new ApiAgent("x", ModelInfo.All[0], t, 0.05, m.Url); using var loop = new Mock(_ => ("tool_use", [Use("a", "list_mods", new { })])); poor = new("x", ModelInfo.All[0], t, 0.05, loop.Url); string? info = null; poor.Said += (k, x) => { if (k == AgentEvent.Info) info = x; };
        await poor.Send("x", default); Is(info?.Contains("limit") == true && loop.Seen.Count == 4, $"spending limit respected ({loop.Seen.Count} requests)");
    }

    static async Task Mcp(string exe)
    {
        var v = Fake(true, "[01:00:00.001] ViceHook 0.32.0\n");
        var psi = new ProcessStartInfo(exe) { RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8, StandardInputEncoding = new UTF8Encoding(false) };
        foreach (var x in new[] { "--mcp", "--vodka", v.Folder }) psi.ArgumentList.Add(x); psi.Environment["OPENVIBE_DATA"] = Path.Combine(_root, "data");
        using var p = Process.Start(psi)!; var id = 0;
        async Task<JsonNode> Rpc(string method, object? prm) { await p.StandardInput.WriteLineAsync(JsonSerializer.Serialize(new { jsonrpc = "2.0", id = ++id, method, @params = prm ?? new { } })); await p.StandardInput.FlushAsync(); return JsonNode.Parse((await p.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(20)))!)!; }
        async Task<string> Call(string n, object o) => (await Rpc("tools/call", new { name = n, arguments = o }))["result"]!["content"]![0]!["text"]!.GetValue<string>();
        var i = await Rpc("initialize", new { protocolVersion = "2025-06-18", capabilities = new { }, clientInfo = new { name = "t", version = "1" } }); Is((string)i["result"]!["serverInfo"]!["name"]! == "openvibe", "initialize");
        await p.StandardInput.WriteLineAsync("{\"jsonrpc\":\"2.0\",\"method\":\"notifications/initialized\"}");
        var l = await Rpc("tools/list", null); Is(l["result"]!["tools"]!.AsArray().Count == 15 && l["result"]!["tools"]!.AsArray().All(t => (string)t!["inputSchema"]!["type"]! == "object"), "tools/list: 15 tools");
        Is((await Call("write_mod_file", new { mod = "hello", path = "main.lua", content = "vh.log('è')" })).Contains("no errors"), "writes a mod");
        Is((await Call("test_in_game", new { mod = "hello", instructions = "1. Try" })).Contains("test_result"), "the test does not block the chat");
        File.AppendAllText(v.LogFile, "[01:00:07.000] ViceLua: Lua mod hello turned off: hello/main.lua:1: broken\n"); Is((await Call("test_result", new { mod = "hello" })).Contains("hello/main.lua:1: broken"), "reads the error after the test");
        Is((bool)(await Rpc("tools/call", new { name = "read_mod_file", arguments = new { mod = "hello", path = "../../ViceHook.dll" } }))["result"]!["isError"]!, "path outside the folder refused");
        Is((await Rpc("nope", null))["error"] is not null, "unknown method"); p.StandardInput.Close(); Is(p.WaitForExit(8000) && p.ExitCode == 0, "closes with Claude Desktop");
    }

    static void Ui(string outDir)
    {
        Environment.SetEnvironmentVariable("OPENVIBE_DATA", Path.Combine(_root, "data"));
        var v = Fake(true, "[01:00:00.001] ViceHook 0.32.0\n[01:00:01.000] ViceLua:   Loaded  wave_hello\n[01:00:01.000] ViceLua: Lua mod money_rain turned off: money_rain/main.lua:12: attempt to index a nil value\n");
        foreach (var n in new[] { "wave_hello", "money_rain" }) { var d = Directory.CreateDirectory(Path.Combine(v.Scripts, n)).FullName; File.WriteAllText(Path.Combine(d, "main.lua"), "vh.log('x')"); }
        File.WriteAllText(Path.Combine(v.Scripts, @"wave_hello\manifest.ini"), "[mod]\nname = \"Wave hello\"\ndescription = \"Press M three times: people nearby wave and greet you\"\n");
        new Settings { VodkaFolder = v.Folder }.Save(); File.Move(Path.Combine(v.Mods, "ViceLua.asi"), Path.Combine(v.Mods, "ViceLua.asi.disabled"));
        using var m = new Mock(n => n switch
        {
            0 => ("tool_use", [Txt("I'll look up how to make passers-by greet you, then write the mod."), Use("a", "search_docs", new { query = "nearby ped" }), Use("b", "write_mod_file", new { mod = "greet", path = "main.lua", content = "vh.hotkey('PAGEUP', function() vh.notify('hello') end)" })]),
            1 => ("tool_use", [Use("c", "test_in_game", new { mod = "greet", instructions = "1. Walk up to some people.\n2. Close the menu with F4.\n3. Press PAGE UP: they should greet you." })]),
            2 => ("tool_use", [Txt("There was an error on line 1, I'll fix it."), Use("d", "write_mod_file", new { mod = "greet", path = "main.lua", content = "vh.log('ok')" }), Use("e", "test_in_game", new { mod = "greet", instructions = "Try PAGE UP again." })]),
            _ => ("end_turn", [Txt("Done: press PAGE UP near people.")])
        });
        var app = new Application { ThemeMode = ThemeMode.Dark, ShutdownMode = ShutdownMode.OnExplicitShutdown };
        var w = new MainWindow { WindowStartupLocation = WindowStartupLocation.Manual, Left = -9000, Top = 0, ShowActivated = false, ShowInTaskbar = false, ApiBaseUrl = m.Url };
        E F<E>(string n) => (E)w.FindName(n);
        void Shot(string n) { w.UpdateLayout(); var c = (FrameworkElement)w.Content; var bmp = new RenderTargetBitmap((int)c.ActualWidth, (int)c.ActualHeight, 96, 96, PixelFormats.Pbgra32); var dv = new DrawingVisual(); using (var g = dv.RenderOpen()) { g.DrawRectangle(new SolidColorBrush(Color.FromRgb(32, 32, 32)), null, new(0, 0, c.ActualWidth, c.ActualHeight)); g.DrawRectangle(new VisualBrush(c) { ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new(0, 0, c.ActualWidth, c.ActualHeight) }, null, new(0, 0, c.ActualWidth, c.ActualHeight)); } bmp.Render(dv); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(bmp)); using var f = File.Create(Path.Combine(n == "1-setup" ? _root : outDir, n + ".png")) /* shows real paths, so it stays out of the repo */; e.Save(f); }
        async Task Until(Func<bool> c) { for (var i = 0; i < 60 && !c(); i++) await Task.Delay(100); }
        void Click(object b) => ((System.Windows.Controls.Button)b).RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        app.Startup += async (_, _) =>
        {
            try
            {
                w.Show(); await Task.Delay(500); var nav = F<System.Windows.Controls.ListBox>("Nav"); Is(nav.SelectedIndex == 0, "something is missing: opens Setup"); Shot("1-setup");
                File.Move(Path.Combine(v.Mods, "ViceLua.asi.disabled"), Path.Combine(v.Mods, "ViceLua.asi"));
                nav.SelectedIndex = 1; await Task.Delay(300); Shot("2-mods"); nav.SelectedIndex = 3; await Task.Delay(300); Shot("5-settings"); nav.SelectedIndex = 2; await Task.Delay(300);
                F<System.Windows.Controls.ComboBox>("ModName").Text = "greet"; F<System.Windows.Controls.TextBox>("Wish").Text = "When I press PAGE UP, people nearby greet me"; await Task.Delay(200); Shot("3-create");
                Click(F<object>("StartButton")); var card = F<FrameworkElement>("PlayCard"); await Until(() => card.IsVisible); Is(card.IsVisible, "Your turn appears"); await Task.Delay(300); Shot("4-test");
                File.AppendAllText(v.LogFile, "[01:00:05.000] ViceLua: Lua mod greet turned off: greet/main.lua:1: boom\n");
                await Until(() => m.Seen.Count >= 3); Is(m.Seen.Count >= 3 && m.Seen[2].body["messages"]!.ToJsonString().Contains("boom"), "error in the log: Claude goes on by itself"); await Until(() => card.IsVisible);
                Click(((System.Windows.Controls.WrapPanel)((System.Windows.Controls.StackPanel)((System.Windows.Controls.Border)card).Child).Children[^1]).Children[0]);
                var send = F<System.Windows.Controls.Button>("SendButton"); await Until(() => (string)send.Content == "Send"); Is((string)send.Content == "Send" && m.Seen[^1].body["messages"]!.ToJsonString().Contains("Result according to the user: It works") | m.Seen.Count == 4, "It works answered, finished"); await Task.Delay(200); Shot("6-done");
            }
            catch (Exception e) { Is(false, e.ToString()); }
            app.Shutdown();
        };
        app.Run();
    }
}
