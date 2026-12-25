using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace OpenVibe.Core;

/// <summary>The MCP server (stdio) that Claude Desktop starts to use this app's tools.</summary>
public sealed class McpServer(Tools tools)
{
    static readonly JsonSerializerOptions Json = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public async Task Run(Stream input, Stream output, CancellationToken ct = default)
    {
        using var r = new StreamReader(input, new UTF8Encoding(false));
        await using var w = new StreamWriter(output, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
        while (await r.ReadLineAsync(ct) is { } line)
        {
            if (line.Trim() == "") continue;
            JsonNode? id = null; JsonNode answer;
            try
            {
                var msg = JsonNode.Parse(line) as JsonObject ?? throw new JsonException();
                id = msg["id"]?.DeepClone();
                var method = msg["method"]?.GetValue<string>();
                if (id is null || method is null) continue; // notifications and responses
                var res = await Handle(method, msg["params"] as JsonObject, ct);
                answer = res is null ? Error(id, -32601, "Unknown method: " + method) : new JsonObject { ["jsonrpc"] = "2.0", ["id"] = id, ["result"] = res };
            }
            catch (JsonException) { answer = Error(id, -32700, "Invalid JSON"); }
            catch (Exception e) when (e is InvalidOperationException or FormatException) { answer = Error(id, -32602, "Invalid parameters"); }
            await w.WriteLineAsync(answer.ToJsonString(Json));
        }
    }

    static JsonObject Error(JsonNode? id, int code, string m) => new() { ["jsonrpc"] = "2.0", ["id"] = id, ["error"] = new JsonObject { ["code"] = code, ["message"] = m } };

    async Task<JsonObject?> Handle(string method, JsonObject? p, CancellationToken ct)
    {
        switch (method)
        {
            case "initialize":
                return new()
                {
                    ["protocolVersion"] = p?["protocolVersion"]?.GetValue<string>() ?? "2025-06-18",
                    ["capabilities"] = new JsonObject { ["tools"] = new JsonObject() },
                    ["serverInfo"] = new JsonObject { ["name"] = "openvibe", ["version"] = "1.0.0" },
                    ["instructions"] = Prompt.System
                };
            case "ping": return new();
            case "tools/list":
                return new()
                {
                    ["tools"] = new JsonArray(tools.Definitions().Select(d => (JsonNode)new JsonObject
                    {
                        ["name"] = d.Name, ["description"] = d.Description,
                        ["inputSchema"] = new JsonObject { ["type"] = "object", ["properties"] = JsonSerializer.SerializeToNode(d.Properties), ["required"] = JsonSerializer.SerializeToNode(d.Required) }
                    }).ToArray())
                };
            case "tools/call":
                var args = p?["arguments"] is JsonObject o ? o.Deserialize<Dictionary<string, JsonElement>>()! : [];
                var (text, err) = await tools.Run(p?["name"]?.GetValue<string>() ?? "", args, ct);
                return new() { ["content"] = new JsonArray(new JsonObject { ["type"] = "text", ["text"] = text }), ["isError"] = err };
            default: return null;
        }
    }
}
