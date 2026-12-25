using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using OpenVibe.Core;
using Microsoft.Win32;

namespace OpenVibe;

public sealed record ModRow(ModInfo Mod, bool CanRestore)
{
    static readonly Brush Good = Frozen("#56D364"), Bad = Frozen("#FF7B72"), Dim = Frozen("#9DA5AE");
    static Brush Frozen(string c) { var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(c)); b.Freeze(); return b; }
    public string ToggleText => Mod.Enabled ? "Turn off" : "Turn on";
    public Visibility EditVisible => Mod.Kind == ModKind.Lua && Mod.Enabled ? Visibility.Visible : Visibility.Collapsed;
    public Visibility RestoreVisible => CanRestore ? Visibility.Visible : Visibility.Collapsed;
    public string StatusText => Mod.Status.Run switch
    {
        ModRun.Error => "Error: " + Mod.Status.Detail.Split('\n')[0],
        ModRun.OldVersion => "The last change has an error, the version before it is running: " + Mod.Status.Detail.Split('\n')[0],
        ModRun.Running => "Was running in the last recorded game session",
        _ => Mod.Status.Detail
    };
    public Brush StatusColor => Mod.Status.Run switch { ModRun.Running => Good, ModRun.Error or ModRun.OldVersion => Bad, _ => Dim };
}

public partial class MainWindow : Window
{
    readonly Settings _s = Settings.Load();
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2) };
    readonly UIElement[] _pages;
    Vodka? _v;
    ApiAgent? _agent; Tools? _tools; string _mod = "";
    CancellationTokenSource? _run;
    TaskCompletionSource<PlayOutcome>? _play;
    bool _ready;

    /// <summary>Used by the automated tests in place of the real API server.</summary>
    public string? ApiBaseUrl { get; set; }

    static string ExePath => Environment.ProcessPath!;

    public MainWindow()
    {
        InitializeComponent();
        _pages = [PageSetup, PageMods, PageCreate, PageSettings];
        ModelBox.ItemsSource = ModelInfo.All;
        ModelBox.SelectedItem = Model;
        LimitBox.Text = _s.SpendLimit.ToString("0.00");
        (_s.Engine == "desktop" ? UseDesktop : UseApi).IsChecked = true;
        _ready = true;
        ShowKeyState();
        SetFolder(Vodka.Find(_s.VodkaFolder));
        // Everything is installed: start from the mods.
        Nav.SelectedIndex = _v is not null && !Inspect().Any(c => c.Blocks) ? 1 : 0;
        _timer.Tick += (_, _) => Tick();
        _timer.Start(); Tick();
        Closing += (_, e) =>
        {
            if (_run is not null && MessageBox.Show(this, "Claude is working. Close anyway?", Title, MessageBoxButton.YesNo) == MessageBoxResult.No) e.Cancel = true;
            else _run?.Cancel();
        };
    }

    ModelInfo Model => ModelInfo.All.FirstOrDefault(m => m.Id == _s.Model) ?? ModelInfo.All[0];
    void Warn(string t) => MessageBox.Show(this, t, Title, MessageBoxButton.OK, MessageBoxImage.Information);
    bool Try(Action a) { try { a(); return true; } catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or ToolError or System.ComponentModel.Win32Exception) { Warn(e.Message); return false; } }

    void Tick()
    {
        var on = _v?.GameRunning == true;
        GameState.Text = _v is null ? "No folder chosen" : on ? "● Game open" : "○ Game closed";
        PlayButton.IsEnabled = _v is not null && !on && File.Exists(_v.Launcher);
        if (_play is null || _tools is null) return;
        var st = _tools.StatusSinceChange(_mod);
        PlayStatus.Text = (on ? "Game open. " : "Game closed: press Start Vodka. ") + st.Run switch
        {
            ModRun.Running => "The mod was loaded without errors.",
            ModRun.Unknown => _tools.StatusOf(_mod).Run == ModRun.Unknown ? "The game does not know the mod yet: press INS in the game, or restart it." : "Waiting for the game to reload the mod (unpause it).",
            _ => "Found an error."
        };
        // The error is already in the log: Claude fixes it at once, without waiting for the user.
        if (st.Run is ModRun.Error or ModRun.OldVersion) EndPlay(new("Error found in the log before the user answered", PlayNote.Text.Trim()));
    }

    // ---- navigation
    void NavChanged(object s, SelectionChangedEventArgs e)
    {
        if (!_ready || Nav.SelectedIndex < 0) return;
        for (var i = 0; i < _pages.Length; i++) _pages[i].Visibility = i == Nav.SelectedIndex ? Visibility.Visible : Visibility.Collapsed;
        if (Nav.SelectedIndex == 0) Inspect();
        if (Nav.SelectedIndex == 1) LoadMods();
        if (Nav.SelectedIndex == 2) PrepareCreate();
    }

    void LaunchVodka(object s, RoutedEventArgs e) => Try(() => Process.Start(new ProcessStartInfo(_v!.Launcher) { WorkingDirectory = _v.Folder, UseShellExecute = true }));

    // ---- setup
    void SetFolder(Vodka? v) { _v = v; FolderBox.Text = v?.Folder ?? "No folder chosen"; if (v is not null && _s.VodkaFolder != v.Folder) { _s.VodkaFolder = v.Folder; _s.Save(); } }

    void PickFolder(object s, RoutedEventArgs e)
    {
        if (_run is not null) { Warn("Stop Claude first."); return; }
        var d = new OpenFolderDialog { Title = "Choose the folder with vodka.exe" };
        if (d.ShowDialog(this) != true) return;
        if (Vodka.Find(d.FolderName) is not { } v) { Warn("There is no vodka.exe in this folder. Choose the one that contains the program."); return; }
        SetFolder(v); Inspect(); Tick();
    }

    void Recheck(object s, RoutedEventArgs e) => Inspect();

    List<Check> Inspect()
    {
        PipeCard.Visibility = _v is null ? Visibility.Collapsed : Visibility.Visible;
        if (_v is null) { Checks.ItemsSource = null; InstallButton.IsEnabled = RemoveButton.IsEnabled = false; SetupSummary.Text = "Choose the folder to begin."; return []; }
        var list = new Setup(_v, new GitHubSource()).Inspect();
        Checks.ItemsSource = list;
        var n = list.Count(c => c.Blocks);
        InstallButton.IsEnabled = n > 0;
        RemoveButton.IsEnabled = Directory.Exists(_v.Mods);
        SetupSummary.Text = n == 0 ? "Everything is installed. You can use and create mods." : n == 1 ? "There is one thing to fix." : $"There are {n} things to fix.";
        PipeBox.IsChecked = new GamePipe(_v).Enabled;
        return list;
    }

    async void Install(object s, RoutedEventArgs e)
    {
        InstallButton.IsEnabled = RemoveButton.IsEnabled = false; SetupLog.Clear(); SetupLog.Visibility = Visibility.Visible;
        var log = new Progress<string>(t => { SetupLog.AppendText(t + "\n"); SetupLog.ScrollToEnd(); });
        try { var v = _v!; await Task.Run(() => new Setup(v, new GitHubSource()).Install(log, default)); }
        catch (Exception x) when (x is InvalidOperationException or IOException or UnauthorizedAccessException or System.Net.Http.HttpRequestException or TaskCanceledException or InvalidDataException or System.Text.Json.JsonException)
        { Warn(x is System.Net.Http.HttpRequestException ? "Cannot download from GitHub: " + x.Message : x.Message); }
        Inspect();
    }

    void RemoveAll(object s, RoutedEventArgs e)
    {
        if (_run is not null) { Warn("Stop Claude first."); return; }
        var n = new ModStore(_v!).List().Count(m => m.Kind == ModKind.Lua);
        var text = "This takes Vodka back to how it was without mods. It removes ViceHook, Kerosene with its settings, "
            + (n == 0 ? "" : n == 1 ? "your Lua mod " : $"your {n} Lua mods ") + "and anything else in the mods folder.\n\nNothing is deleted: everything moves to\n" + _v!.BackupRoot + "\n\nContinue?";
        if (MessageBox.Show(this, text, Title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        Try(() => Warn("Done. Vodka has no mods now. To get them back, close the game and copy the \"mods\" folder from here into the Vodka folder:\n" + new Setup(_v, new GitHubSource()).Reset()));
        Inspect();
    }

    void PipeClicked(object s, RoutedEventArgs e) { if (!Try(() => new GamePipe(_v!).SetEnabled(PipeBox.IsChecked == true))) PipeBox.IsChecked = new GamePipe(_v!).Enabled; }

    // ---- mods
    void LoadMods()
    {
        if (_v is null) { ModsList.ItemsSource = null; ModsSummary.Text = "First choose the Vodka folder in Setup."; return; }
        var st = new ModStore(_v); var l = st.List();
        ModsList.ItemsSource = l.Select(m => new ModRow(m, m.Kind == ModKind.Lua && st.HasPrevious(m.Id))).ToList();
        ModsSummary.Text = $"{l.Count(m => m.Kind == ModKind.Lua)} Lua mods, {l.Count(m => m.Kind == ModKind.Native)} native files";
    }
    static ModInfo Row(object s) => ((ModRow)((FrameworkElement)s).DataContext).Mod;
    void RefreshMods(object s, RoutedEventArgs e) => LoadMods();
    void ToggleMod(object s, RoutedEventArgs e) { Try(() => new ModStore(_v!).Toggle(Row(s))); LoadMods(); }
    void OpenMod(object s, RoutedEventArgs e) { var m = Row(s); Try(() => Process.Start("explorer.exe", m.Kind == ModKind.Lua ? $"\"{m.Path}\"" : $"/select,\"{m.Path}\"")); }
    void RestoreMod(object s, RoutedEventArgs e)
    {
        var m = Row(s);
        if (MessageBox.Show(this, $"Put the files of \"{m.Name}\" back as they were before Claude's last change?", Title, MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        Try(() => new ModStore(_v!).RestorePrevious(m.Id)); LoadMods();
    }
    void AddZip(object s, RoutedEventArgs e)
    {
        if (_v is null) { Warn("First choose the Vodka folder in Setup."); return; }
        var d = new OpenFileDialog { Title = "Choose a Lua mod", Filter = "Zip files|*.zip" };
        if (d.ShowDialog(this) != true) return;
        if (MessageBox.Show(this, "A mod is code that runs in your game. Add it only if you trust where it comes from. Continue?", Title, MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        Try(() =>
        {
            var id = ModZip.Add(_v, d.FileName);
            var p = Lint.Check(new ModStore(_v).Dir(id));
            Warn($"Added \"{id}\". Press INS in the game, or restart it, to load the mod." + (p.Count == 0 ? "" : "\n\nThe check found problems. Edit with Claude can fix them:\n" + string.Join("\n", p.Take(8))));
        });
        LoadMods();
    }
    void ShareMod(object s, RoutedEventArgs e)
    {
        var m = Row(s);
        var d = new SaveFileDialog { Title = "Save the mod as a zip", Filter = "Zip files|*.zip", FileName = m.Id + ".zip" };
        if (d.ShowDialog(this) != true) return;
        Try(() => { var n = ModZip.Pack(m.Path, d.FileName); Warn($"Saved {n} files in {d.FileName}. Look inside before sharing: a mod may contain your name or things you did not make."); });
    }
    void NewMod(object s, RoutedEventArgs e) { if (_agent is null) ModName.Text = ""; Nav.SelectedIndex = 2; }
    void EditMod(object s, RoutedEventArgs e)
    {
        if (_run is not null) { Warn("Claude is already working on another mod."); return; }
        ResetSession(s, e); Nav.SelectedIndex = 2; ModName.Text = Row(s).Id; Wish.Focus();
    }

    // ---- create
    void PrepareCreate()
    {
        var t = ModName.Text;
        ModName.ItemsSource = _v is null ? null : new ModStore(_v).List().Where(m => m.Kind == ModKind.Lua).Select(m => m.Id).ToList();
        ModName.Text = t;
        EngineChanged(this, new());
    }

    void EngineChanged(object s, RoutedEventArgs e)
    {
        if (!_ready) return;
        var desk = UseDesktop.IsChecked == true;
        var engine = desk ? "desktop" : "api";
        if (_s.Engine != engine) { _s.Engine = engine; _s.Save(); }
        LinkButton.Visibility = Visibility.Collapsed;
        StartButton.Content = desk ? "Open in Claude Code" : "Start";
        StartButton.IsEnabled = _v is not null;
        if (_v is null) { EngineHint.Text = "First choose the Vodka folder in Setup."; return; }
        if (!desk) { EngineHint.Text = $"Model: {Model.Name}. Limit: ${_s.SpendLimit:0.00} per message. " + (_s.GetApiKey() is null ? "No key is saved: add it in Settings." : "Key saved."); return; }
        var st = new ClaudeDesktop().State(ExePath, _v.Folder);
        EngineHint.Text = st switch
        {
            LinkState.NotInstalled => "Claude Desktop is not installed on this PC.",
            LinkState.Linked when ClaudeDesktop.NeedsRestart(_s.LinkedAt) => "Linked, but Claude has been open since before: quit it completely (icon near the clock, right-click, Quit) and open it again.",
            LinkState.Linked => "Linked and ready.",
            LinkState.Outdated => "The link points to another location of this app or of Vodka: press Link to update it.",
            _ => "Link it once: OpenVibe adds its tools to Claude Desktop's settings and keeps a backup copy."
        };
        LinkButton.Visibility = st is LinkState.NotLinked or LinkState.Outdated ? Visibility.Visible : Visibility.Collapsed;
        StartButton.IsEnabled = st == LinkState.Linked;
    }

    void LinkDesktop(object s, RoutedEventArgs e)
    {
        if (Try(() => new ClaudeDesktop().Link(ExePath, _v!.Folder))) { _s.LinkedAt = DateTime.Now; _s.Save(); Warn("Linked. Now quit Claude Desktop completely, also from the icon near the clock, and open it again."); }
        EngineChanged(s, e);
    }

    async void StartSession(object s, RoutedEventArgs e)
    {
        if (Inspect().Any(c => c.Blocks)) { Warn("Complete the setup first."); Nav.SelectedIndex = 0; return; }
        var mod = ModName.Text.Trim().Replace(' ', '_'); var wish = Wish.Text.Trim();
        if (wish == "") { Warn("Write what the mod should do."); return; }
        var exists = false;
        if (!Try(() => exists = Directory.Exists(new ModStore(_v!).Dir(mod, true)))) return;

        if (UseDesktop.IsChecked == true)
        {
            if (ClaudeDesktop.NeedsRestart(_s.LinkedAt)) { Warn("Claude has been open since before it was linked, so it cannot see the tools yet. Quit it completely (icon near the clock, right-click, Quit), open it again and press this button once more."); EngineChanged(s, e); return; }
            var p = Prompt.ForDesktop(mod, wish, exists);
            Try(() => { var dir = Path.Combine(_v!.Folder, "mods", "scripts"); Directory.CreateDirectory(dir); Clipboard.SetText(p); ClaudeDesktop.OpenCode(p, dir); EngineHint.Text = "Claude Desktop's Code tab is open. Check the message and press Enter. If the message is not there, paste it with Ctrl+V: it is already on the clipboard. Then continue there."; });
            return;
        }
        _mod = mod;
        _tools = new Tools(_v!) { OnlyMod = mod, AskToPlay = AskToPlay };
        try { _agent = new ApiAgent(_s.GetApiKey(), Model, _tools, _s.SpendLimit, ApiBaseUrl); }
        catch (Exception x) { Warn(ApiAgent.Explain(x)); return; }
        _agent.Said += (k, t) => Dispatcher.BeginInvoke(() => Say(k, t));
        CreateTitle.Text = mod; CreateForm.Visibility = Visibility.Collapsed;
        ResetButton.Visibility = ChatScroll.Visibility = ChatInput.Visibility = Visibility.Visible;
        await Talk(wish, Prompt.Request(mod, wish, exists));
    }

    async Task Talk(string shown, string sent)
    {
        Bubble(shown, "#334C8DFF", HorizontalAlignment.Right);
        _run = new(); SendButton.Content = "Stop"; ChatBox.IsEnabled = false; CostText.Text = "Claude is working…";
        var agent = _agent!; var ct = _run.Token;
        try { await Task.Run(() => agent.Send(sent, ct)); }
        catch (OperationCanceledException) { Say(AgentEvent.Info, "Stopped. Write something to continue."); }
        catch (Exception x) { Say(AgentEvent.Error, ApiAgent.Explain(x)); }
        _run.Dispose(); _run = null; EndPlay(null);
        SendButton.Content = "Send"; ChatBox.IsEnabled = true; CostText.Text = $"Estimated cost: ${agent.Cost:0.000}"; ChatBox.Focus();
    }

    void SendOrStop(object s, RoutedEventArgs e)
    {
        if (_run is not null) { _run.Cancel(); return; }
        var t = ChatBox.Text.Trim(); if (t == "" || _agent is null) return;
        ChatBox.Clear(); _ = Talk(t, t);
    }
    void ChatKey(object s, KeyEventArgs e) { if (e.Key == Key.Enter && _run is null) SendOrStop(s, e); }

    void ResetSession(object s, RoutedEventArgs e)
    {
        if (_run is not null) { Warn("Press Stop first."); return; }
        _agent = null; _tools = null; Chat.Children.Clear(); Wish.Clear(); CreateTitle.Text = "Create with Claude"; CreateForm.Visibility = Visibility.Visible;
        ResetButton.Visibility = ChatScroll.Visibility = ChatInput.Visibility = Visibility.Collapsed;
        PrepareCreate();
    }

    Task<PlayOutcome> AskToPlay(string mod, string steps, CancellationToken ct)
    {
        var tcs = new TaskCompletionSource<PlayOutcome>(TaskCreationOptions.RunContinuationsAsynchronously);
        Dispatcher.Invoke(() =>
        {
            _play = tcs; PlaySteps.Text = steps; PlayNote.Clear(); PlayStatus.Text = ""; PlayCard.Visibility = Visibility.Visible;
            CostText.Text = "Claude is waiting for your test."; Nav.SelectedIndex = 2; Tick();
        });
        return tcs.Task.WaitAsync(ct);
    }
    void PlayAnswer(object s, RoutedEventArgs e)
    {
        var o = new PlayOutcome((string)((Button)s).Tag, PlayNote.Text.Trim());
        Bubble(o.Verdict + (o.Note == "" ? "" : ": " + o.Note), "#334C8DFF", HorizontalAlignment.Right);
        EndPlay(o);
    }
    void EndPlay(PlayOutcome? o)
    {
        var p = _play; _play = null; PlayCard.Visibility = Visibility.Collapsed;
        if (o is null) return;
        CostText.Text = "Claude is working…"; p?.TrySetResult(o);
    }

    void Say(AgentEvent k, string t)
    {
        if (_agent is null) return;
        switch (k)
        {
            case AgentEvent.Text: Bubble(t, "#14FFFFFF", HorizontalAlignment.Left); break;
            case AgentEvent.Error: Bubble(t, "#33FF7B72", HorizontalAlignment.Left); break;
            case AgentEvent.Info: Bubble(t, "#22E3B341", HorizontalAlignment.Left); break;
            case AgentEvent.Action: Chat.Children.Add(new TextBlock { Text = "• " + t, Opacity = 0.7, FontSize = 12.5, Margin = new(6, 1, 0, 1), TextTrimming = TextTrimming.CharacterEllipsis }); break;
            case AgentEvent.ActionResult when Chat.Children.Count > 0 && Chat.Children[^1] is TextBlock a: a.ToolTip = t.Length > 1500 ? t[..1500] + "…" : t; if (t.StartsWith('✖')) a.Text += "  (to fix)"; break;
        }
        if (_run is not null) CostText.Text = $"{(_play is null ? "Claude is working…" : "Claude is waiting for your test.")} Estimated cost: ${_agent.Cost:0.000}";
        ChatScroll.ScrollToEnd();
    }

    void Bubble(string t, string color, HorizontalAlignment side)
    {
        var box = new TextBox { Text = t, IsReadOnly = true, TextWrapping = TextWrapping.Wrap, BorderThickness = new(0), Background = Brushes.Transparent };
        Chat.Children.Add(new Border { Child = box, Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)), CornerRadius = new(8), Padding = new(6, 3, 6, 3), Margin = new(0, 5, 0, 5), MaxWidth = 640, HorizontalAlignment = side });
        ChatScroll.ScrollToEnd();
    }

    // ---- settings
    void ShowKeyState() => KeyState.Text = _s.GetApiKey() is null
        ? "No key saved. If you have signed in with \"ant auth login\" you do not need one. Otherwise create a key on platform.claude.com, under API keys."
        : "Key saved, encrypted for your Windows user.";
    void SaveKey(object s, RoutedEventArgs e) { if (KeyBox.Password.Trim() == "") { Warn("Paste the key first."); return; } _s.SetApiKey(KeyBox.Password); KeyBox.Clear(); if (Try(_s.Save)) ShowKeyState(); }
    void ClearKey(object s, RoutedEventArgs e) { _s.SetApiKey(null); KeyBox.Clear(); if (Try(_s.Save)) ShowKeyState(); }
    async void TryKey(object s, RoutedEventArgs e)
    {
        KeyState.Text = "Testing…";
        try { await ApiAgent.TestKey(_s.GetApiKey(), Model.Id); KeyState.Text = "It works: connected."; }
        catch (Exception x) { KeyState.Text = ApiAgent.Explain(x); }
    }
    void CopyMcp(object s, RoutedEventArgs e)
    {
        if (_v is null) { Warn("First choose the Vodka folder in Setup."); return; }
        try { Clipboard.SetText(ClaudeDesktop.McpJson(ExePath, _v.Folder)); Warn("Copied. Paste it into the other app's MCP settings, then ask it to use the \"openvibe\" tools to make your mod."); }
        catch (System.Runtime.InteropServices.ExternalException x) { Warn("Cannot use the clipboard: " + x.Message); }
    }
    void ModelChanged(object s, SelectionChangedEventArgs e) { if (_ready && ModelBox.SelectedItem is ModelInfo m) { _s.Model = m.Id; Try(_s.Save); } }
    void LimitChanged(object s, RoutedEventArgs e)
    {
        if (double.TryParse(LimitBox.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) && d is >= 0.05 and <= 100) { _s.SpendLimit = d; Try(_s.Save); }
        LimitBox.Text = _s.SpendLimit.ToString("0.00");
    }
}
