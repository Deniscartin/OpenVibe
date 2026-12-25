# Control pipe: drive the console from another program

The control pipe lets a program on your PC send console lines to the running game and read the answers. Use it for a script, an editor, a macro pad or a test tool. It's off until you turn it on.

Since 0.12.0. Natives work through it since 0.15.0.

## Turn it on

1. Close the game.
2. Open `ViceHook.ini`, next to `ViceHook.dll`, and add:

   ```ini
   [pipe]
   on = 1
   ```

3. Start the game. `ViceHook.log` says:

   ```text
   pipe: listening on \\.\pipe\ViceHook ([pipe] on = 1 in ViceHook.ini)
   ```

If that line isn't there, check that you edited the file next to the `ViceHook.dll` the game loads.

### Two games on one PC

Since 0.31.0. Each game needs its own pipe name. Add a `name` line to one game's `ViceHook.ini`:

```ini
[pipe]
on = 1
name = ViceHook-2
```

That game then listens on `\\.\pipe\ViceHook-2`, and your program connects to that name. A name is 1 to 64 letters, digits, `-`, `_` or `.`. With any other name the pipe stays `ViceHook`, and `ViceHook.log` says so. When both games have the same name, only the first one listens.

For ViceHook's own tools, set the environment variable `VICEHOOK_PIPE` to the name, or give `tools\live.py` `--pipe NAME`. The VS Code extension only uses the game named `ViceHook`.

## Send a line

Put this in PowerShell with the game in story mode:

```powershell
$p = New-Object IO.Pipes.NamedPipeClientStream '.', 'ViceHook', 'InOut'
$p.Connect(2000)
$w = New-Object IO.StreamWriter $p
$r = New-Object IO.StreamReader $p
$w.WriteLine('find PLAYER_PED_ID'); $w.Flush(); $r.ReadLine()
$p.Dispose()
```

It prints:

```json
{"ok":true,"lines":["PLAYER_PED_ID() -> entity  [verified-medium]","1 found"]}
```

With the ViceHook repo and Python 3 on your PC, this does the same:

```bat
python tools\live.py pipe find PLAYER_PED_ID
```

## The format

Send one console line and a line break. You get one line of JSON back:

| Field | What it has |
|---|---|
| `ok` | `false` when a line the command printed was an error |
| `lines` | The lines the command printed, in order |

The text is UTF-8. Send the next line on the same connection, or close it.

Every command on [the console page](console.md#all-commands) works, and so do native calls. The console can be open or closed. A result you get as `$1` is there for your next line too.

## Limits

- One program at a time. The next one waits until the first closes its connection, so close yours when you're done.
- A line is at most 4,096 bytes. A longer one gives `a line is at most 4096 bytes`.
- The pause menu stops the game's scripts, and the pipe's lines run in one. After 10 seconds you get `not run: no script ran it within 10 s (the pause menu holds them)`. The line was not run.
- `pad`, `key`, `view`, `cursor`, `settingstab` and `pauserow` still work in the pause menu. They're answered at once.
- `wait MS` doesn't work here. Wait in your own program.

## Who can connect

Only programs of your own Windows user on this PC. Other users and other computers are refused.

Any program you run can use it while it's on, and a console line can change your game and your save. Turn it off when you don't need it.

## Commands made for programs

Most commands print text for people. These are easier to read from a program:

| Line | What you get |
|---|---|
| `where` | The mods folder, and the path of `ViceHook.log` |
| `log [N] [TEXT]` | The last N log lines, 20 when you leave N out and 500 at most. With TEXT, only the lines that have it |
| `menu` | The menu as JSON, one line per page |
| `lua CODE` | What the Lua code printed and returned |
| `lua @MOD CODE` | The same, inside a running mod |
| `reload` | Loads the plugins again after a build |

[Plugins, logs and updates](console.md#plugins-logs-and-updates) has each one's answer.

### Send Lua code with more than one line

A pipe line is one line, so send longer code as base64:

```powershell
$code = "local sum = 0`nfor i = 1, 4 do sum = sum + i end`nreturn sum"
$b64 = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($code))
$w.WriteLine("lua b64:$b64"); $w.Flush(); $r.ReadLine()
```

For a running mod it's `lua @MOD b64:...`. The code can't be longer than what fits in one 4,096 byte line, about 3,000 characters. It waits up to 5 seconds for the code to end.

### Read the menu

Each page a plugin made is one line. ViceMenu's own pages come last, when it answers within a second:

```json
{"page":1,"title":"My page","items":[{"label":"God mode","kind":"toggle","value":0}]}
```

`kind` is `action`, `toggle`, `choice`, `slider`, `link` or `info`.

## Programs that use it

- [VS Code extension](vscode.md)
- [MCP server](mcp.md)
- [The test runner](test-in-the-game.md)
