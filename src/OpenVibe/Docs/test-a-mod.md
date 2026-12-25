# Test a Lua mod without the game

How to run a Lua mod on your PC in a second, without GTA VI, with a stand-in for the game that knows every `vh` function. You use a menu item or press a key from a test, then look at what the mod did.

You need ViceHook's zip, unpacked. Since 0.31.0 it has everything, with `lua.exe` beside `vh.bat`. For 0.30.0 and older you also need Lua 5.4. [lua.org](https://www.lua.org/download.html) lists where to get it for Windows.

## Make a mod with tests

ViceHook's zip has a command-line tool, `vh.bat`. Open a terminal in the folder you unpacked the zip to:

1. Make a mod from the template. The folder gets the name in small letters, `my-mod`.

   ```bat
   vh new lua "My Mod"
   ```

2. Run its tests:

   ```bat
   vh test my-mod
   ```

   With 0.30.0 or older this works when `lua5.4` or `lua` is on your PATH. If it isn't, name your Lua 5.4:

   ```bat
   vh test my-mod -Lua C:\lua\lua54.exe
   ```

You should see one line for each test, and then `PASS: ... passed, 0 failed` and `tests passed (lua)`. In PowerShell, type `.\vh.bat` instead of `vh`, because Windows blocks what `.\vh` starts there.

Keep the mod on a drive with a letter, like `C:\my mods`. `vh test` doesn't work from a `\\server` path. When something is wrong, `vh` says what to do next and ends with exit code 1.

Two more commands help when you're stuck:

| Command | What it does |
|---|---|
| `vh help` | Lists every `vh` command and its options. |
| `vh doctor` | Checks each mods folder on your PC and says what's wrong, the same as [`install.bat -Doctor`](install.md#check-your-install). It changes nothing. `-Mods <folder>` adds a folder. It only works on Windows. On Linux, read `ViceHook.log` in the mods folder. |

What's in the folder:

| Path | What it is |
|---|---|
| `mod\` | The mod as it installs: `main.lua` and `manifest.ini`. |
| `tests\` | The tests. Every `.lua` file here runs. `test_api.lua` tests the stand-in game itself. You can delete it. |
| `tools\fake-game.lua` | The stand-in game. The comment at its top lists all it can do. |
| `tools\natives.lua`, `tools\vh.lua` | What the stand-in game reads: the list of natives, and the widgets and settings pages. |
| `tools\test.lua` | Runs the tests: `lua tools/test.lua`, or with a file's name for one file. |
| `tools\vh.d.lua` | The `vh` API and every native, for an editor with the Lua language server. |
| `tools\package.ps1` | Tests the mod and makes the zip. |

The template is also on GitHub as [vicehook-lua-template](https://github.com/0x000NULL/vicehook-lua-template), with "Use this template" for a repo of your own.

## Write a test

Say this is `mod\main.lua`:

```lua
local page = vh.page("My mod")

local function myCar()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  return vh.native("PED::GET_VEHICLE_PED_IS_USING", me, false)
end

local function repair()
  local car = myCar()
  if not car then
    vh.notify("Get in a car first")
    return
  end
  vh.native("VEHICLE::SET_VEHICLE_FIXED", car)
  vh.notify("Repaired")
end

page:action("Repair my car", repair)
vh.hotkey("PAGEUP", repair)

vh.on_frame(function()
  local car = myCar()
  if not car then return end
  local speed = vh.native("ENTITY::GET_ENTITY_SPEED", car)
  vh.draw.text(string.format("%d km/h", math.floor(speed * 3.6 + 0.5)), 0.5, 0.9, 0.03, 0xFFFFFFFF, 1)
end)
```

These tests, in `tests\test_repair.lua`, check it on foot, in a car and on the screen:

```lua part
local BANSHEE = 0x4892BE1F9E76DE37  -- a car's model key

test("on foot it only says so", function()
  fake.load("mod")
  fake.select("My mod", "Repair my car")
  eq(fake.last_note(), "Get in a car first")
end)

test("in a car it calls the native", function()
  fake.load("mod")
  fake.enter(fake.vehicle(BANSHEE))
  fake.press("PAGEUP")
  eq(#fake.called("VEHICLE::SET_VEHICLE_FIXED"), 1, "calls")
  eq(fake.last_note(), "Repaired")
end)

test("the speed shows after a frame", function()
  fake.natives["ENTITY::GET_ENTITY_SPEED"] = function() return 10 end
  fake.load("mod")
  fake.enter(fake.vehicle(BANSHEE))
  fake.frame()
  eq(fake.draws[1].text, "36 km/h")
end)
```

Each test starts with a fresh game. A test file has these:

| Function | What it does |
|---|---|
| `test(what, fn)` | One test. |
| `eq(got, want, what)` | Fails when the two aren't equal. |
| `ok(condition, what)` | Fails when it's false or nil. |
| `fails(fn, text)` | Fails unless `fn` stops with an error that has `text` in it. |

## The stand-in game

| To do this | Write |
|---|---|
| Load the mod | `fake.load("mod")` |
| Use a menu item | `fake.select("Page title", "Item")`. A choice goes to its next option, a link opens its page. |
| Press a hotkey | `fake.press("PAGEUP")` |
| Hold a key down, or let it go | `fake.key("W", true)`, `fake.key("W", false)` |
| Let frames pass | `fake.frame(60)`. Timers and waits run as the time comes. |
| Answer `vh.ask_text` | `fake.answer("text")` |
| Send an event | `fake.event("player_died", "{}")`. The mod gets it in the next frame. |
| Put the player somewhere | `fake.player.pos = {x = 1, y = 2, z = 3}` |
| Put the player in a car | `fake.enter(fake.vehicle(key))` |
| Give a native an answer | `fake.natives["NAMESPACE::NAME"] = function(...) return 5 end` |
| Give the mod a file | `fake.files["save.txt"] = "2"` |
| Reload the mod, or start the game again | `fake.reload()`, `fake.restart()` |

| To see this | Look at |
|---|---|
| Messages and the log | `fake.notes`, `fake.last_note()`, `fake.logs` |
| Which natives ran, and with what | `fake.called("NAMESPACE::NAME")` |
| What was drawn in the last frame | `fake.draws` |
| The items of a page | `fake.labels("Page title")` |
| The mod's files | `fake.files` |

The comment at the top of `tools\fake-game.lua` has the rest: the pad, the mouse, sounds, the HUD, the phone, map markers and animations.

It checks a mod the way ViceHook does. A native's name, and the number and kind of its arguments, must be right. File names, pages, the sandbox and the limits on texts are checked too.

## What a test can't tell you

- Most natives do nothing in the stand-in game and answer 0, false or nil. A test shows that you called `SET_VEHICLE_FIXED` once. It can't show that the dents went.
- It doesn't count Lua instructions or memory, so an endless loop hangs the test.
- It draws nothing on a screen.

So test in the game as well before you give a mod to somebody.

## Put it in the game

`vh deploy` packs the mod and copies it into one mods folder, the one with `ViceHook.dll`:

```bat
vh deploy my-mod
```

Since 0.31.0 it finds that folder itself, on Windows. That can take a minute. If it finds more than one, it lists them and copies nothing. Then pick one with `-Mods`, which also skips the search. With 0.30.0 and older you always need it:

```bat
vh deploy my-mod -Mods "C:\path\to\mods"
```

Then pick **Reload Lua mods** on Main > Lua mods. While you work on a mod it's easier to edit the copy in `scripts\my-mod\`, because a saved file loads by itself. Copy it back to your project when it works.

`vh package my-mod` makes `dist\my-mod-0.1.0.zip`, the file you give to other people. [Package and share](package-and-share.md) goes on from there, and [the vh tool](../vh.md) has every command and how to run the tests on GitHub.

To run Lua lines in the running game, or to test there without playing by hand, see [Test in the game](test-in-the-game.md).
