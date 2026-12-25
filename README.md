<img src="docs/logo.png" alt="OpenVibe logo" width="160">

# OpenVibe

**Make GTA VI story mode mods by describing them.** Tell Claude what you want, play for a minute to try it, and OpenVibe reads the game log so Claude can fix what went wrong, until it works.

OpenVibe is a free, open-source Windows app for the [Vodka](https://git.vodka.build/skuza/vodka) launcher, [ViceHook](https://github.com/0x000NULL/vicehook) and the [Kerosene](https://github.com/ACDevkit/Kerosene) menu.

![Creating a mod](docs/screenshots/4-test.png)

> [!IMPORTANT]
> **OpenVibe runs on Windows only. We need the community to bring it to the Mac.**
> Nobody has solved this yet, and we would love your help: see [Help wanted: macOS](#help-wanted-macos).

## What it does

- **Setup:** choose your Vodka folder. OpenVibe checks what is there, then downloads and turns on only what is missing. Downloads come from the official GitHub releases and are checked against their SHA-256 digests. Files it replaces are backed up.
- **Remove everything:** one button takes Vodka back to how it was without mods. Nothing is deleted: your mods and settings move to a backup folder.
- **My mods:** see every mod, its state and its last error. Turn mods on or off, or go back to the previous version.
- **Create with Claude:** describe a mod in your own words and language. Claude looks up the real game functions, writes the mod, asks you to try it, reads the log and what you saw, and fixes it.
- **Add and share:** add a Lua mod you downloaded from its zip, without having to find the right folder, or save one of yours as a zip for other people.
- **Other AI apps:** any app that can start a local MCP server can use the same tools. See [Other AI apps and local models](#other-ai-apps-and-local-models).

## Install

You need Windows 10 or 11 (64-bit), a working copy of Vodka, and either Claude Desktop or a Claude API key.

1. Download `OpenVibe.exe` from the **Releases** page of this repository.
2. Open it. The app is not signed, so Windows may show a warning.
3. Choose the folder that contains `vodka.exe` and press **Install and set up everything**.
4. Go to **Create with Claude**. A good first mod: *"When I press PAGE UP, show a greeting on the screen."*

## Run it locally or build it

You need Windows 10 or 11 (64-bit) and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). To check that it is installed, `dotnet --version` should show a number that starts with `10`.

**1. Get the code.** On this repository's page press **Code**, then **Download ZIP**, and unzip it. With Git, use `git clone` and the address shown there. Then open PowerShell in the folder that contains `OpenVibe.slnx`.

**2. Run it:**

```powershell
dotnet run --project src/OpenVibe
```

The first time takes longer, because it downloads the libraries. You can also open `OpenVibe.slnx` in a Visual Studio version that supports .NET 10, set **OpenVibe** as the startup project and press **F5**.

**3. Build one `.exe` you can use or share:**

```powershell
dotnet publish src/OpenVibe -c Release -o out
```

The program is `out\OpenVibe.exe`. It needs nothing else installed, not even .NET.

**If something goes wrong**

| Problem | What to do |
|---|---|
| `dotnet` is not recognized | Install the .NET 10 SDK, not only the Runtime, and open PowerShell again |
| An error says the current SDK does not support targeting .NET 10.0 | Your SDK is older: install version 10 |
| The build says `OpenVibe.exe` is being used by another process | Close OpenVibe. If Claude Desktop is linked to that copy, quit Claude too |
| Claude Desktop no longer finds the tools after you moved the program | Press **Link Claude Desktop** again, then quit and reopen Claude |

The tests and the layout of the code are in [CONTRIBUTING.md](CONTRIBUTING.md).

## Other AI apps and local models

OpenVibe's tools work through [MCP](https://modelcontextprotocol.io), so Claude Desktop is not the only app that can use them. For example, LM Studio can run a model on your own PC and use MCP tools.

1. In OpenVibe open **Settings** and press **Copy MCP setup**.
2. Paste it into the other app's MCP settings. In LM Studio that is `mcp.json`. If the file already has servers, add only the `openvibe` part.
3. Restart that app if it does not show the tools, then ask: *"Use the openvibe tools to make a mod that..."*

This is new and we have only tested it with Claude. The model must be good at using tools, and small local models may struggle. Tell us how yours does.

## Good to know


- when a brand new mod loads you need to restart the game.
- Claude cannot see your screen. The more you say about what happened, the better it can fix it.
- The API key is encrypted for your Windows user. Settings and earlier versions of your mods are in `%APPDATA%\OpenVibe`.
- Read what a mod does before sharing it. AI-written code can be wrong.

## Help wanted: more AI models

**We also need the community to add other models, above all self-hosted ones** that run on your own PC or server. Today, creating mods inside OpenVibe works only with the Claude API.

Good places to start:

- **Local servers that speak Claude's API.** [Ollama](https://docs.ollama.com/api/anthropic-compatibility) and [LM Studio](https://lmstudio.ai/docs/developer/anthropic-compat) both offer it. `ApiAgent` in `src/OpenVibe/Core/ApiAgent.cs` already accepts another server address, but only the tests use it. It still needs a setting for the address and model, and must leave out the options that only Claude has. Never send the user's Claude key to another server.
- **Servers that speak the OpenAI format**, such as llama.cpp and vLLM, or other cloud providers. These need a second version of the conversation in `ApiAgent.cs`. The tools in `Tools.cs` can stay as they are.
- **Test results.** Which model did you use, how much memory does it need, and did it finish a working mod?

Open an issue with the *AI model* template, or send a pull request.

## Help wanted: macOS

There is no Mac version, and we do not have a tested way to make one. **If you have a Mac and know the scene, please help find it.** Even notes about what works and what does not are useful: open an issue with the *macOS port* template.

What we know so far:

- Vodka does not run natively on a Mac. [ViceHook's guide](https://github.com/0x000NULL/vicehook/blob/main/docs/wiki/linux-mac.md) describes two launchers for Apple Silicon, WinMac and Florida Driving Sim. Its authors have not tested them on a Mac, and the in-game menu often cannot be drawn there yet.
