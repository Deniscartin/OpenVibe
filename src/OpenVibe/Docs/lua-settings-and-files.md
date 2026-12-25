# Save settings and files in a Lua mod

Make a settings page the menu shows for your mod, keep values between game sessions, and read and write files.

This whole mod has a settings page and shows a text the way the player set it:

```lua
local cfg = vh.settings({
  {key = "show", label = "Show the text", default = true},
  {key = "size", label = "Size", default = 0.05, min = 0.03, max = 0.09, step = 0.01},
  {key = "colour", label = "Colour", default = "Orange", options = {"Orange", "White", "Teal"}},
  {key = "text", label = "Text", default = "Vice City"},
}, function(key, value) vh.log(key .. " is now " .. tostring(value)) end)

local COLOURS = {Orange = 0xFF8000FF, White = 0xFFFFFFFF, Teal = 0x2EE6D6FF}
vh.on_frame(function()
  if cfg.show then vh.draw.text(cfg.text, 0.5, 0.05, cfg.size, COLOURS[cfg.colour], 1) end
end)
```

Open Main > Lua mods and pick the mod to change them. The values are still there after a restart of the game.

## Settings

| Function | What it does |
|---|---|
| `vh.settings(list [, on_change]) -> values` | Since 0.12.0. Makes the settings page from a list and gives a table with the values. |

Each entry in the list has a `key` (its name in the table), a `label` (what the page shows) and a `default`. The default decides what the player gets:

| Default | Also needed | On the page |
|---|---|---|
| true or false | | ON or OFF |
| a number | `min` and `max`, and `step` if you like. A step is a tenth of the range when left out. Since 0.31.0, a step of 0 or less is an error. | a choice of every step. Since 0.31.0, with more than 10000 steps, it shows every second one, every third one and so on. |
| a text | | an item that asks for a new text |
| any of these | `options`, a list the player picks from | a choice of the options |

- The table always has the current values. Read `cfg.size` when you need it, and don't copy it to a local at the start.
- `on_change(key, value)` runs after each change, if you gave one.
- A saved value that doesn't fit any more, like one out of range or a removed option, goes back to the default.
- A bad entry is an error, and then there is no page.
- When the mod has other pages too, the menu shows this one as `<mod>: settings`.

The values are in `vh.store` under the key `settings`. So call `vh.settings` once in a mod.

To make the page yourself, use [`vh.page`](lua-menu.md) with `"settings"`. For a tab in the game's own Settings screen, see [the HUD and the phone](lua-hud-and-phone.md).

## Store

`vh.store` keeps anything else: a best time, saved places, a list of cars. It writes `store.json` in the mod's folder.

```lua
local places = vh.store.get("places", {})
local page = vh.page("Places")

local function build()
  page:clear()
  page:action("Save where I am", function()
    local me = vh.native("PLAYER::PLAYER_PED_ID")
    local at = vh.native("ENTITY::GET_ENTITY_COORDS", me, true)
    places[#places + 1] = {x = at.x, y = at.y, z = at.z}
    vh.store.set("places", places)
    build()
  end)
  for i, p in ipairs(places) do
    page:action(("Place %d: %.0f, %.0f"):format(i, p.x, p.y), function()
      table.remove(places, i)
      vh.store.set("places", places)
      build()
    end)
  end
end
build()
```

| Function | What it does |
|---|---|
| `vh.store.get(key [, default]) -> value` | Since 0.12.0. The value kept under `key`, or `default` when there is none. |
| `vh.store.set(key, value)` | Since 0.12.0. Keeps a value and writes the file. The value is anything JSON can hold. |
| `vh.store.delete(key)` | Since 0.12.0. Removes a key and writes the file. |
| `vh.store.keys() -> list` | Since 0.16.0. All keys, sorted. |
| `vh.store.clear()` | Since 0.16.0. Removes all keys and writes the file. That includes the values of `vh.settings`. |

- `set` keeps a copy. If you change the table later, call `set` again.
- Since 0.31.0, `get` gives a copy too. If you change the table, call `set`, or the change is lost. Up to 0.30.0 it's the store's own table, so what you change in it is written by the next `set`, whatever key that is for. Calling `set` after a change works in every version.
- Every `set`, `delete` and `clear` writes the file, so don't call them every frame.
- A key is 1 to 256 bytes long. The whole store can be 4 MB.
- A new version of your mod that is installed over the old one leaves `store.json` alone. Since 0.30.0 that's true even when the mod's zip has a `store.json` in it. In older versions that one replaced the player's.
- A `store.json` that isn't JSON any more is renamed to `store.json.bad`, and the mod starts with an empty store. `ViceHook.log` says why.
- Since 0.31.0, a `store.json` that another program has open is left as it is. Each `vh.store` call is an error until the file can be read, and the next call tries again. A mod that fails to load for this reason loads by itself when the file can be read within 5 seconds. After that, use **Reload Lua mods**.

To keep values only until the game closes, use [`vh.keep`](lua-modules.md#keep-values-over-a-reload). It writes no file.

## A settings file the player can edit

Since 0.32.0. `vh.config` reads and changes `config.ini` in your mod's folder. It's a text file, so the player can edit it. Use it for what a player sets, and `vh.store` for what the mod itself keeps.

```ini
; config.ini
[car]
speed = 60   ; km/h
siren = on
```

This reads both, and F13 changes the speed in the file:

```lua
local speed = vh.config.get("car", "speed", 50)
local siren = vh.config.get("car", "siren", false)

vh.hotkey("F13", function()
  speed = speed + 10
  local ok, why = vh.config.set("car", "speed", speed)
  if not ok then vh.log("not saved: " .. why) end
  vh.log_file("speed is now", speed, "siren", siren)
end)
```

| Function | What it does |
|---|---|
| `vh.config.get(section, key, default) -> value` | Since 0.32.0. The key's value. The type of `default` says how it's read: a number, a boolean (`1` or `0`, `true` or `false`, `on` or `off`) or text. You get `default` when the file or the key isn't there, or the text doesn't fit. With no default you get the text, or nil. |
| `vh.config.set(section, key, value) -> true, or nil and why` | Since 0.32.0. Changes only that key. Comments, order and the other lines stay. `value` is a string, a number or a boolean, which is written as `1` or `0`. nil takes the key out. |

- The file is UTF-8 text, up to 4 MB. The section `""` is the part before the first `[section]`.
- Capitals don't matter in section and key names. When a key is there twice, the last one counts.
- A `;` after a space starts a comment. A `#` does that only at the start of a line.
- `set` counts at once and is written to the disk within about half a second. A key set just before the game closes can be lost.
- An edit the player makes while the game runs is read about a second later. If your mod sets a key at that moment, it goes into the edited text. An edit saved in the very instant ViceHook replaces the file is lost.
- `vh.write_file("config.ini", ...)` counts as such an edit too.
- `set` gives nil and the reason for a name or a value an .ini can't hold, such as a line break.
- **A newer version of your mod keeps the player's `config.ini`**, also when its zip has one. So a key you add later isn't in the file they already have. Give it a default in your code.

## Files

| Function | What it does |
|---|---|
| `vh.read_file(name) -> text or nil` | Since 0.9.0. The whole file as text. nil when it isn't there or is over 4 MB. |
| `vh.write_file(name, text)` | Since 0.9.0. Writes the file. What was in it before is gone. An error when it can't be written. |
| `vh.log_file(...) -> true, or nil and why` | Since 0.32.0. Writes a line with the date and time to `mod.log` in the mod's folder. It doesn't wait for the disk. The values are joined as `vh.log` joins them. |

```lua
local text = vh.read_file("notes.txt") or ""
local page = vh.page("Notes")
page:action("Add a note", function()
  vh.ask_text("Note", "", function(note)
    text = text .. os.date("%Y-%m-%d %H:%M ") .. note .. "\n"
    vh.write_file("notes.txt", text)
    vh.notify("Written to notes.txt")
  end)
end)
```

A mod reads and writes only in its own folder. The name is a plain file name:

- 1 to 64 letters, digits, `-`, `_` and `.`, with no folders in it;
- no dot at the start or the end, and no `..`;
- not a name Windows keeps for itself, like `CON` or `NUL`.

Any other name is an error. So is a file over 4 MB when you write it.

The text goes to a temporary file first, which then takes the old one's place. If the game crashes in between, you still have the old file. An update of your mod replaces the files that are in its zip and keeps the rest. It also keeps `store.json`, and since 0.32.0 a `config.ini` at the top of the mod's folder.

When `mod.log` gets over 1 MB, it becomes `mod.old.log` and a new one starts. The support zip leaves both out, so ask the player to send yours separately.

## JSON

| Function | What it does |
|---|---|
| `vh.json.encode(value) -> text` | Since 0.12.0. A Lua value as JSON. |
| `vh.json.decode(text) -> value, or nil and why` | Since 0.12.0. JSON as a Lua value. Bad JSON gives nil and the reason, not an error. |

```lua part
local route = {name = "Beach run", points = {{x = 1.5, y = 2.0}, {x = 8.0, y = 4.5}}}
vh.write_file("route.json", vh.json.encode(route))

local back, why = vh.json.decode(vh.read_file("route.json") or "")
if back then vh.log(back.name, #back.points) else vh.log("route.json: " .. why) end
```

- A table with the keys 1 to n is a list, one with only text keys is an object, and an empty table is `[]`.
- Whole numbers stay whole, and other numbers keep their decimal point.
- `null` becomes nil, so a list with a `null` in it has a hole.
- A function, a table with holes or mixed keys, `nan`, infinity and tables more than 64 deep are errors when you encode them.

Next: [timers and events](lua-timers-and-events.md).
