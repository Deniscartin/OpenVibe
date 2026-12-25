# Contributing

Thank you for helping. The most wanted contributions are a **macOS port** ([details](README.md#help-wanted-macos)) and **other AI models, above all self-hosted ones** ([details](README.md#help-wanted-more-ai-models)).

Everything in the repository is in English: code, comments, interface and documentation.

## Layout

| Path | What it is |
|---|---|
| `src/OpenVibe/MainWindow.xaml(.cs)` | The interface |
| `src/OpenVibe/Core/Setup.cs` | Checks and installs ViceHook and Kerosene |
| `src/OpenVibe/Core/Tools.cs` | The tools Claude can use, shared by the API and Claude Desktop |
| `src/OpenVibe/Core/ApiAgent.cs` | The conversation through the Claude API |
| `src/OpenVibe/Core/McpServer.cs` | The MCP server that Claude Desktop starts with `OpenVibe.exe --mcp --vodka <folder>` |
| `src/OpenVibe/Core/ModZip.cs` | Adds a mod from a zip and packs one to share |
| `src/OpenVibe/Core/Prompt.cs` | Claude's instructions |
| `src/OpenVibe/Docs/lessons.md` | Mistakes made in real mods, and how to avoid them |
| `src/OpenVibe/Docs/` | Guides, game functions and animation names Claude can search |

## Tests

```powershell
dotnet build tests
$tests = "tests/bin/Debug/net10.0-windows/win-x64/Tests.exe"
& $tests core $env:TEMP
& $tests api $env:TEMP
& $tests mcp $env:TEMP src/OpenVibe/bin/Debug/net10.0-windows/win-x64/OpenVibe.exe
& $tests ui $env:TEMP docs/screenshots
```

They use a pretend Vodka folder and a simulated API, so they cost nothing and never touch your game. `core` downloads one small file from GitHub. `ui` opens the window off screen and writes the screenshots used in the README.

`install` needs real files, which it only reads:

```powershell
$env:OPENVIBE_TEST_VODKA = "C:\path\to\vodka"            # a complete installation
$env:OPENVIBE_TEST_KEROSENE = "C:\path\to\Kerosene-larp.zip"
& $tests install $env:TEMP
```

## Adding a lesson

When a mod fails in the game and you find out why, add one line to `lessons.md`: what went wrong and what works instead. Only add what was tried in the game.

## Rules

- Story mode only. Nothing for online play, and nothing that gets around ownership checks or copy protection.
- Do not commit game files, API keys or personal paths.
- Never let the app install a download it has not checked.
