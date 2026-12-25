# Lua mods: folder, manifest and limits

How a Lua mod is put together: the folder it lives in, its `manifest.ini`, what the Lua in it can and can't do, and what happens when it goes wrong. If you haven't written one yet, start with [Your first Lua mod](first-lua-mod.md).

This whole mod shows what it knows about itself:

```lua
local page = vh.page(vh.mod.name)

page:info("Folder: scripts\\" .. vh.mod.folder)
page:info("ViceHook " .. vh.version() .. ", Lua API " .. vh.api)

page:action("How much memory do I use?", function()
  local s = vh.stats()
  vh.notify(string.format("%.1f of %.0f MB", s.memory / 2^20, s.memory_cap / 2^20))
end)

page:action("Write a line to the log", function()
  vh.log("the time is", os.date("%H:%M"), "and the ticks are", vh.ticks())
end)
```

## The folder

A mod is a folder in `scripts\`, and `scripts\` is in the mods folder, next to `ViceMenu.asi`. [Launchers](launchers.md) says where the mods folder is for yours.

```text
mods folder\
  ViceHook.dll
  ViceMenu.asi
  scripts\
    lib\              modules that every mod can load (optional)
    garage\
      main.lua        the mod
      manifest.ini    its name and version (optional)
      store.json      what the mod saved with vh.store
```

- `main.lua` has to be there. A folder without one is skipped, and so is a folder whose name starts with a dot.
- Mods load in the order of their folder names.
- Save the files as UTF-8 without a BOM (Notepad calls it "UTF-8"). A `main.lua` that starts with a BOM doesn't load.
- Installing a newer version of a mod replaces the files that come with it and keeps the ones it saved.

`main.lua` runs once, when the mod loads. It sets up pages, hotkeys and functions for each frame, and those run later. Each mod has its own Lua, so one mod's variables never get in another's way. [Modules](lua-modules.md) has how to split a mod into files and call other mods.

ViceMenu has one mod built in, `time`, which makes Main > Time. A folder of your own named `scripts\time` runs instead of it.

## manifest.ini

```ini
# The folder it installs to. The packaging tool reads it, ViceMenu doesn't. Letters, digits, - and _
id = garage
# What the menu shows. Without it, the folder name
name = Garage
version = 1.0.0
author = Your name
# An older ViceHook does not run the mod, and says why. Write all three numbers: 0.12 is not checked at all
min_vicehook = 0.12.0
# The oldest Lua API level that will do
min_api = 2
# The mod's GitHub repo. Main > Mods > Check for newer versions looks at its latest release
repo = you/my-mod
```

- Every line can be left out.
- A comment is a whole line that starts with `#` or `;`. Text after a value is part of the value, so give a note its own line.
- A changed manifest counts from the next **Reload Lua mods**. Only a saved `.lua` file loads a mod by itself.

## Values

| Lua | What it is |
|---|---|
| entity | A ped, vehicle or object, as the game gives it. Compare two with `==`. `tostring` shows one. There is no "none" entity: you get `nil`, and you pass `nil` for none. |
| vector | A table `{x = 1.0, y = 2.0, z = 3.0}`, in metres. All three have to be there. |
| model key | A whole number of 64 bits, as `vh.model_key` and `vh.find_model` give it. Some are negative in Lua. Write one as text with `string.format("0x%X", key)` and read it back with `math.tointeger(tonumber(text))`. |
| angle | The heading and rotation of an entity are in radians, not degrees. `math.rad(90)` turns degrees into radians. The camera's rotation from `CAM::GET_GAMEPLAY_CAM_ROT` is in radians too. Its field of view, from `CAM::GET_GAMEPLAY_CAM_FOV`, is in degrees. |
| time | Milliseconds, as whole numbers. |
| colour | `0xRRGGBBAA` for drawing. |

## About the mod and the machine

| Function or value | What it is |
|---|---|
| `vh.mod` | The mod's own `folder`, `name`, `version` and `author`. |
| `vh.api` | The level of the Lua API: 1 for ViceMenu 0.9.0 to 0.11.x, 2 since 0.12.0. It only grows. |
| `vh.has(name) -> bool` | Since 0.12.0. Whether a function or value is there: `vh.has("draw.rect")`. For a mod that also runs on older versions. |
| `vh.version() -> text` | Since 0.9.0. ViceHook's version, like `"0.29.2"`. |
| `vh.platform() -> text` | Since 0.16.0. `"windows"`, or `"linux"` under Wine or Proton. |
| `vh.session() -> n` | Since 0.9.0. A number for this run of the game. It stays the same through a reload and changes when the game starts again. Use it to do something once per run. |
| `vh.stats() -> table` | Since 0.16.0. `mods` and `running` (how many mods there are, and how many run), and this mod's own `frame_fns`, `timers`, `handlers` (`vh.on`), `memory` and `memory_cap` in bytes. Since 0.31.0 `frame_fns` is one higher, because ViceMenu has one of its own in each mod for `vh.ui`. |
| `vh.perf(what) -> avg, most` | Since 0.12.0. The mod's time per frame in milliseconds: the average over about a second, and the most in one frame in the last 2 seconds. Since 0.16.0 `vh.perf("reset")` starts both again. |

A mod that wants a newer function but can live without it checks first:

```lua part
if vh.has("platform") and vh.platform() == "linux" then
  vh.log("running under Wine or Proton")
end
```

## Messages and the log

| Function | What it does |
|---|---|
| `vh.notify(text)` | Since 0.9.0. Shows a message in the corner of the screen and writes it to `ViceHook.log`. |
| `vh.log(...)` | Since 0.9.0. Writes a line to `ViceHook.log` with the mod's folder in front. It takes any number of values. `print` does the same. |

`ViceHook.log` is in the mods folder. [Files and logs](files-and-logs.md) says what else is there. For the game's own text boxes, see [The HUD and the phone](lua-hud-and-phone.md).

## What a mod can use

The Lua is 5.4.7 and is built in, so there's nothing to install. A mod has:

- the basic functions, `string`, `table`, `math`, `utf8` and `coroutine`;
- `os.time`, `os.clock`, `os.date` and `os.difftime`;
- `require`, for modules in the mod's folder and in `scripts\lib`;
- `vh`, with everything these pages describe.

It doesn't have `io`, the rest of `os`, `package`, `debug`, `dofile` or `loadfile`. `load` takes text, not Lua bytecode. A mod reads and writes files only through `vh.read_file` and `vh.write_file`, and only in its own folder.

That keeps a mod away from your files. It doesn't make every mod safe for the game: a mod can call any native, and some natives crash the game when they are used wrong.

## When a mod goes wrong

An error turns off the mod that had it. Its pages leave the menu, its hotkeys, timers and frame functions stop, and what it put in the game's HUD and phone goes. The game and the other mods go on.

- A message shows the first line of the error.
- `ViceHook.log` has the file, the line and the calls that led there: `garage/main.lua:12: ...`.
- Main > Lua mods shows the mod as `off`, with the reason.

Save a fixed file, or pick **Reload Lua mods**, and it runs again. **Reload Lua mods** closes every mod and loads them all. It's an ordinary menu item, so you can put a hotkey on it. [Editing a mod while the game runs](lua-modules.md#editing-a-mod-while-the-game-runs) has the rest.

A player can also switch a mod off, on Main > Mods. It stays off until they switch it on. See [Mods in the menu](menu-mods.md).

## Limits

| What | Limit |
|---|---|
| One call into the mod (loading, a frame, a button, a stretch between two waits) | 50 million Lua instructions. Past that it's stopped as an endless loop, and the mod is turned off. |
| Memory | 64 MB for each mod. `memory_mb = 128` under `[lua]` in `ViceMenu.ini` changes it for every mod, from 8 to 1024, at the next start of the game. Up to 0.30.0 ViceMenu drops that line the next time it saves its settings, so you have to add it again. Since 0.31.0 it keeps the line. |
| Pages and items | 100 pages in a mod, 2,000 items on a page. |
| Timers | 1,000 in a mod. |
| Files | 4 MB each. |
| Copies of values, in exports, `vh.emit`, `vh.store`, `vh.keep` and `vh.json.encode` | As JSON, at most as long as the mod's memory limit. A table you use many times counts each time. Past it is an error that `pcall` can catch. Since 0.31.0. `vh.emit` stays at 32 KiB and `vh.store` at 4 MB. |

A mod's code holds up the frame until it returns. When a mod takes more than 5 ms a frame on average, ViceMenu names it once in the log and in a message. Main > Lua mods > Time per frame shows every mod's time.

## Without ViceMenu

Since 0.16.0 the zip also has `ViceLua.asi`. It runs the same mods from the same `scripts\` folder when ViceMenu isn't loaded, for people who use another menu or none. When ViceMenu is loaded, ViceLua stands aside, so a mod never runs twice. `ViceHook.log` says which one runs them:

```text
ViceLua: Lua mods: 3 of 3 running
ViceLua: ViceMenu is loaded and runs the Lua mods; ViceLua stands aside
```

Without ViceMenu some things have nowhere to go:

- Pages aren't shown. A settings page keeps the values saved last, or the defaults.
- `vh.ask_text` never gets an answer. Since 0.31.0 it gives false and the reason, and `vh.asking` is always false.
- `vh.change_model` and `vh.back_to_own` return false.
- There is no **Reload Lua mods**. A mod still loads again when you save one of its `.lua` files.

Mods that were switched off on ViceMenu's Mods page stay off, and `memory_mb` in `ViceMenu.ini` still counts. Give a mod that should work for everybody a hotkey as well as a menu item.

## Tools for writing

- `vh new lua "My Mod"` makes a new mod with a manifest and tests. [Test a mod without the game](test-a-mod.md) starts there.
- An editor with the Lua language server knows every `vh` function and native from `tools/vh.d.lua` in the [template](https://github.com/0x000NULL/vicehook-lua-template). [VS Code](vscode.md) says how to set that up.
- [The cookbook](../cookbook.md) has short mods to copy from, and [examples/garage](../../examples/garage) is a large one.
