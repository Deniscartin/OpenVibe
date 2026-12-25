using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Helpers;
using Anthropic.Models.Beta.Messages;

namespace OpenVibe.Core;

public sealed record ModelInfo(string Id, string Name, double In, double Out, double CacheRead)
{
    public static readonly ModelInfo[] All =
    [
        new("claude-opus-5-6", "Opus 5.6 (recommended)", 4, 20, 0.20),
        new("claude-sonnet-5-6", "Sonnet 5.6 (half the price)", 2, 10, 0.10),
        new("claude-haiku-5-5", "Haiku 5.5 (cheap, less accurate)", 0.10, 0.50, 0.01),
    ];
    public override string ToString() => Name;
}

public enum AgentEvent { Text, Action, ActionResult, Info, Error }

/// <summary>A conversation through the API: Claude uses the tools until the mod is ready.</summary>
public sealed class ApiAgent
{
    const int MaxSteps = 60;
    readonly AnthropicClient _client;
    readonly ModelInfo _model;
    readonly Tools _tools;
    readonly double _limit;
    readonly List<BetaMessageParam> _history = [];
    double _allowed;

    public event Action<AgentEvent, string>? Said;
    public double Cost { get; private set; }

    public ApiAgent(string? apiKey, ModelInfo model, Tools tools, double spendLimit, string? baseUrl = null)
    {
        // Without a saved key the SDK uses ANTHROPIC_API_KEY or the sign-in made with "ant auth login".
        _client = apiKey is null ? new() : new() { ApiKey = apiKey };
        if (baseUrl is not null) _client = new() { ApiKey = apiKey ?? "test", BaseUrl = baseUrl };
        (_model, _tools, _limit) = (model, tools, spendLimit);
        _allowed = spendLimit;
    }

    public static async Task TestKey(string? apiKey, string model)
    {
        AnthropicClient c = apiKey is null ? new() : new() { ApiKey = apiKey };
        await c.Models.Retrieve(model);
    }

    MessageCreateParams Request() => new()
    {
        Model = _model.Id,
        MaxTokens = 64000,
        System = Prompt.System,
        CacheControl = new BetaCacheControlEphemeral(),
        OutputConfig = new BetaOutputConfig { Effort = Effort.High },
        Tools = _tools.Definitions().Select(d => (BetaToolUnion)new BetaTool
        {
            Name = d.Name, Description = d.Description,
            InputSchema = new() { Properties = d.Properties, Required = d.Required.ToList() }
        }).ToList(),
        Messages = _history.ToList(),
    };

    // If a safety check refuses by mistake, another model can answer. Not available for Haiku.
    MessageCreateParams WithFallback(MessageCreateParams p) => _model.Id.Contains("haiku") ? p
        : p with { Fallbacks = new Default(), Betas = ["server-side-fallback-2026-07-01"] };

    /// <summary>Sends a message and works until Claude has finished its turn.</summary>
    public async Task Send(string text, CancellationToken ct)
    {
        _history.Add(new BetaUserMessageParam { Content = text });
        _allowed = Math.Max(_allowed, Cost + _limit); // each new user message allows more spending
        for (var step = 0; step < MaxSteps; step++)
        {
            if (Cost >= _allowed) { Said?.Invoke(AgentEvent.Info, $"Stopped: the spending limit of ${_limit:0.00} was reached. Write \"continue\" to go on."); return; }
            var agg = new BetaMessageContentAggregator();
            await foreach (var _ in _client.Beta.Messages.CreateStreaming(WithFallback(Request()), ct).CollectAsync(agg).WithCancellation(ct)) { }
            var m = agg.Message();
            Count(m);
            var stop = m.StopReason?.Raw();

            if (stop == "refusal") { Said?.Invoke(AgentEvent.Error, "Claude cannot help with this request. Try describing it in another way."); return; }
            if (stop == "max_tokens")
            {
                // Truncated answer: it may contain half a tool call, so it is not kept.
                _history.Add(new BetaUserMessageParam { Content = "[app] Your answer was too long and was discarded. Split the work into smaller files or edits." });
                continue;
            }
            _history.Add(new BetaAssistantMessageParam { Content = m.Content.Select(b => new BetaContentBlockParam(b.Json)).ToList() });
            foreach (var b in m.Content)
                if (b.TryPickText(out var t) && t.Text.Trim() != "") Said?.Invoke(AgentEvent.Text, t.Text.Trim());
            if (stop != "tool_use") return;

            var results = new List<BetaContentBlockParam>();
            var cancelled = false;
            foreach (var b in m.Content)
            {
                if (!b.TryPickToolUse(out var u)) continue;
                string res; bool err;
                if (cancelled || ct.IsCancellationRequested) (res, err, cancelled) = ("Interrupted by the user.", true, true);
                else
                {
                    Said?.Invoke(AgentEvent.Action, Describe(u.Name, u.Input));
                    try { (res, err) = await _tools.Run(u.Name, u.Input, ct); }
                    catch (OperationCanceledException) { (res, err, cancelled) = ("Interrupted by the user.", true, true); }
                    if (!cancelled) Said?.Invoke(AgentEvent.ActionResult, (err ? "✖ " : "") + res);
                }
                results.Add(new BetaToolResultBlockParam { ToolUseID = u.ID, Content = res == "" ? "(empty)" : res, IsError = err });
            }
            // Every call needs its result, even after a stop: otherwise the conversation breaks.
            _history.Add(new BetaUserMessageParam { Content = results });
            if (cancelled) throw new OperationCanceledException(ct);
        }
        Said?.Invoke(AgentEvent.Info, "Stopped after many steps. Write \"continue\" to go on.");
    }

    void Count(BetaMessage m)
    {
        var u = m.Usage;
        double read = u.CacheReadInputTokens ?? 0, write = u.CacheCreationInputTokens ?? 0;
        var big = _model.Id.Contains("haiku") && u.InputTokens + read + write > 100_000 ? 5 : 1;
        Cost += big * (u.InputTokens * _model.In + write * _model.In * 1.25 + read * _model.CacheRead + u.OutputTokens * _model.Out) / 1e6;
    }

    static string Describe(string tool, IReadOnlyDictionary<string, JsonElement> a)
    {
        string S(string k) => a.TryGetValue(k, out var x) ? x.ToString() : "";
        return tool switch
        {
            "search_docs" => $"Searches the guides: {S("query")}", "read_doc" => $"Reads the guide {S("name")}",
            "write_mod_file" => $"Writes {S("path")}", "edit_mod_file" => $"Edits {S("path")}", "read_mod_file" => $"Reads {(S("path") == "" ? "the mod's files" : S("path"))}",
            "check_mod" => "Checks the code", "create_voice" => $"Creates the voice line \"{S("text")}\"", "list_voices" => "Looks at the Windows voices",
            "game_status" => "Looks at the state of the game", "read_log" => "Reads the game log", "list_mods" => "Looks at the installed mods",
            "test_in_game" => "Asks you to try the mod", "reload_game_mods" => "Reloads the mods in the game", "run_lua_in_game" => "Runs a check in the game", _ => tool
        };
    }

    public static string Explain(Exception e) => e switch
    {
        AnthropicUnauthorizedException => "The API key is not valid or the sign-in has expired. Check it in Settings.",
        AnthropicForbiddenException => "This key is not allowed to use the chosen model.",
        AnthropicNotFoundException => "The chosen model is not available for this key.",
        AnthropicRateLimitException => "Too many requests: wait a minute and write \"continue\".",
        AnthropicApiException a when a.Message.Contains("credit balance", StringComparison.OrdinalIgnoreCase) => "The API credit has run out. Add more on platform.claude.com, under Billing.",
        AnthropicApiException a => "API error: " + a.Message,
        AnthropicIOException => "Cannot reach the API. Check your internet connection.",
        AnthropicException a => "Error: " + a.Message,
        _ => "Error: " + e.Message
    };
}
