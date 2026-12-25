# MCP server: work with the running game from an MCP client

ViceHook's MCP server lets a program that speaks MCP (the Model Context Protocol) work with your running game. The program can call natives, run Lua, read the log, take pictures and reload plugins. MCP clients are mostly coding tools and editors.

Since 0.16.0. A tool that came later says so below. Story mode only, like the rest of ViceHook.

## Set it up

You need Python 3 and a clone of the [ViceHook repo](https://github.com/0x000NULL/vicehook). The server uses nothing else, and it needs the whole clone, not only the one file.

1. Turn on [the control pipe](control-pipe.md#turn-it-on) in `ViceHook.ini` and start the game. Since 0.31.0: if you gave the pipe [another name](control-pipe.md#two-games-on-one-pc), set the environment variable `VICEHOOK_PIPE` to it for the server.
2. Check the server on its own. This doesn't need the game:

   ```bat
   python C:\path\to\vicehook\tools\mcp.py selftest
   ```

3. Add the server to your MCP client. Most clients take a config like this one:

   ```json
   {
     "mcpServers": {
       "vicehook": {
         "command": "python",
         "args": ["C:\\path\\to\\vicehook\\tools\\mcp.py"]
       }
     }
   }
   ```

4. Ask the client for its tools. You should see the ones below.

The server talks to the client over stdin and stdout, and to the game over the pipe. It opens no network connection. Your MCP client can send what it reads to its own service, so check the client's settings.

## Tools

| Tool | What it does |
|---|---|
| `console` | Runs one [console line](console.md#all-commands) |
| `native` | Calls one native by name, with its arguments as one text |
| `lua` | Runs Lua code, in a fresh sandbox or inside a running mod with `mod` |
| `log` | The last lines of `ViceHook.log`, 40 when you leave `lines` out and 500 at most. `contains` filters them |
| `log_stream` | Only the log's new lines since the last call. Since 0.21.0 |
| `menu` | The menu as JSON. Since 0.17.0 |
| `picture` | A PNG of the overlay, the game's frame or the game's window |
| `reload` | Copies new `.asi` files to the mods folder, then reloads the plugins |
| `run_part` | Runs one part of a test plugin and gives its PASS and FAIL lines. Since 0.31.0, its SETUP lines too |
| `fixture` | Puts the game in a [ready state](test-in-the-game.md#ready-states). Since 0.20.0 |
| `player` | Where the player is. With `teleport`, moves them. Since 0.21.0 |
| `world` | The clock and the weather, read or set. Since 0.21.0 |
| `stats` | Frame time, pools, the game's memory and each plugin's time, a line for each. Since 0.21.0 |
| `pad` | Presses pad buttons in order, with waits. Since 0.21.0 |
| `wait_until` | Waits for a log line or for a native's answer. Since 0.21.0 |

### Details you need

- **`native`** takes `PLAYER_PED_ID` or `PLAYER::PLAYER_PED_ID`. `args` is one text, written [as in the console](console.md#arguments), such as `me false`.
- **`lua`** code can be about 3,000 characters. It goes to the game as one pipe line, and a line is at most 4,096 bytes.
- **`picture`** has a `kind`: `overlay` (when you leave it out), `frame` or `window`. ViceHook's menus are in a `frame` picture only with `[overlay] in_frame` on in `ViceHook.ini`. `window` finds the game only when its process is named `larp.exe` or `victory.exe`.
- **`reload`** takes full paths in `asi`. A new `ViceHook.dll` still needs a restart of the game.
- **`run_part`** needs a test plugin that waits on `hold`. It knows `ViceHookTest` and `ViceMenu`, and waits 5 minutes unless you give `minutes`. For your own plugin, use [the test runner](test-in-the-game.md).
- **`world`** takes `time` as `HH:MM` and `weather` as a type, such as `SUNNY` or `CLOUDS`.
- **`log_stream`** ends its answer with `next: N`. Give that N as `since` next time. Without `since` you only get the current end. `wait` holds the call for up to 60 seconds until a line comes.
- **`pad`** takes steps such as `BACK, wait 2, LEFT, RIGHT 300`. A number after a button is how long it's held, in milliseconds, 150 when left out. One wait is at most 60 seconds. The buttons are A, B, X, Y, START, BACK, LB, RB, UP, DOWN, LEFT and RIGHT. For the triggers and sticks, send a [`pad` line](console.md#pictures-and-test-input) with `console`. It checks every step before it presses the first.
- **`wait_until`** takes a `log` text, or a `native` with `equals`, the text its answer must have in it. It waits 30 seconds, or `timeout`, up to 600. It looks 4 times a second.

`stats` answers like this. The game memory line needs the process named `larp.exe` or `victory.exe` too:

```text
frame: 33.3 ms (30 fps)
pools: peds 58/600, vehicles 222/700, objects 2947/27500
game memory: 19472 MB working set, 21018 MB private
plugins: ViceHookTest.asi 0.00 ms
```

## When it doesn't answer

```text
no answer from the game's control pipe (...). Is the game running with ViceHook.ini [pipe] on = 1?
```

The game isn't running, the pipe is off, or another program has the pipe open. The pipe takes one program at a time.

If a tool says no script ran the line, the pause menu is open. Close it and try again.

## What it can change

The tools can do anything the console can. A native can change money, missions and your save. `reload` puts files in your mods folder.

- Use a copy of your save.
- Let the client ask you before each call, if it can.
- Turn the pipe off when you're done.

## Add the game's files

[vicerpf](https://github.com/0x000NULL/vicerpf), the archive tool, has its own MCP server. With both, one client can read a file from an archive, pack a mod and check it in the running game:

```json
{
  "mcpServers": {
    "vicehook": {
      "command": "python",
      "args": ["C:\\path\\to\\vicehook\\tools\\mcp.py"]
    },
    "vicerpf": {
      "command": "C:\\path\\to\\vicerpf.exe",
      "args": ["mcp", "C:\\path\\to\\game", "--out", "C:\\path\\to\\work"]
    }
  }
}
```

vicerpf's `pack` and `patch` write only below the `--out` folder, never into the game folder.
