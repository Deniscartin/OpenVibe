# Modules, other mods and editing while the game runs

This page is about bigger mods: edit one while the game runs, keep its values, clean up when it closes, split it into files, make a mission from a list of steps, and call the functions of another mod.

This whole mod counts laps and keeps the count when you edit it:

```lua
local laps = vh.kept("laps") or 0

vh.page("Laps"):action("Add a lap", function()
  laps = laps + 1
  vh.keep("laps", laps)
  vh.notify("Laps: " .. laps)
end)

vh.on_unload(function(why) vh.log("closing: " .. why) end)
```

Pick **Add a lap** a few times. Then change `"Laps: "` to `"Laps so far: "` in `main.lua`, save the file and pick it again. The words are new and the count goes on.

## Editing a mod while the game runs

Since 0.12.0. ViceHook looks at each mod's `.lua` files twice a second. When you save one, that mod alone starts again from its files. The others keep running.

- It looks in the mod's folder and up to 4 folders deep in it.
- **When your edit has a mistake,** the version that ran keeps running. A notification and `ViceHook.log` say what is wrong. Fix it and save again. If the mistake only shows when the file runs, the old version's `vh.on_unload` functions have already run by then.
- An edit in `scripts\lib` doesn't start any mod again. Save the mod's own file too, or pick **Reload Lua mods**.
- A brand new mod folder isn't picked up this way. Pick **Reload Lua mods** in ViceMenu for that. See [Lua mods in the menu](menu-mods.md#lua-mods).

## Keep values over a reload

A reload starts your mod from nothing, so every local is new. These two keep a value over it.

| Function | What it does |
|---|---|
| `vh.keep(name, value)` | Since 0.12.0. Keeps a copy of the value. `nil` removes it. |
| `vh.kept(name) -> value or nil` | Since 0.12.0. Gives it back. |

- It can be anything [`vh.json`](lua-settings-and-files.md) can write: numbers, texts, true and false, and tables of them. No functions and no entities.
- It lasts through an edit and through **Reload Lua mods**, but not when the game restarts. For that, use [`vh.store`](lua-settings-and-files.md).

## Clean up when the mod closes

| Function | What it does |
|---|---|
| `vh.on_unload(fn)` | Since 0.16.0. Calls `fn("reload")` before your mod starts again, and also when you switch it off on the Mods page. `fn("shutdown")` comes when ViceLua hands the mods over to ViceMenu. With more than one, the newest runs first. Since 0.31.0, Insert on ViceHook's plugins calls `fn("reload")` too. A call that has to wait for the game, like a spawn, is refused then, and the log says so. |

It doesn't run when an error turns the mod off, or when the game closes.

ViceHook takes back what your mod made itself: its pages, hotkeys, timers, map markers, sounds, bone changes, HUD prompts. Use `vh.on_unload` for what it can't know about, like a value you changed with a native. Things you [spawned](lua-spawning.md) stay in the world.

It doesn't run when the game exits, or when an edit leaves a syntax mistake in `main.lua`, because then the old version keeps running.

An error while the new `main.lua` runs is different. By then the old version's `vh.on_unload` has run already, and the old version goes on after it. So what you undo there stays undone until the next reload that works.

Since 0.31.0, an edit takes down what the old version set by name before the new `main.lua` runs. So what the new version sets stays. These are texts of the game, item and award keys, prices, items in a shop, weapon values, items on the weapon wheel, phone apps, time cycle values, the camera view and bones. When the new version doesn't load, the old one gets all of it back, and its radio stations too. Only what its `vh.on_unload` took down stays down.

When two mods set the same name, the last one has it. Since 0.31.0, an edit of the other mod, or turning it off, leaves it alone.

## Split a mod into files

Since 0.12.0. `require("name")` runs another file once and gives you what it returned. Say the mod's folder has this file:

```lua part
-- speed.lua
local M = {}

function M.of(entity)
  return vh.native("ENTITY::GET_ENTITY_SPEED", entity) * 3.6
end

return M
```

Then `main.lua` can use it:

```lua
local speed = require("speed")

vh.hotkey("PAGEUP", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  vh.notify(("You move at %.0f km/h"):format(speed.of(me)))
end)
```

- It looks in the mod's own folder first, then in `scripts\lib`, which all mods can use.
- Since 0.31.0, a name that's in neither folder can be a library that comes with ViceHook. There are five: [`mission`](#missions), [`debugdraw`](lua-drawing.md#draw-in-the-world), [`hudkit`](lua-hudkit.md), [`npc`](lua-characters.md#spawn-a-character) and [`nav`](lua-characters.md#send-a-ped-or-a-car-somewhere).
- Dots are folders: `require("ui.list")` loads `ui\list.lua`.
- A name has only letters, digits, `_` and `-` between the dots, so a file outside those two folders can't be loaded.
- A file that returns nothing gives true. The file gets its own name as `...`.

## Missions

Since 0.31.0. `require("mission")` gives you a mission as a list of steps. It shows the text of the step you're on. It can also put a marker on the map and stop the mission when time is up. This whole mod is a short delivery:

```lua
local mission = require("mission")

local function ahead(metres)
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  return vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 0, y = metres, z = 0})
end

vh.page("Delivery"):action("Start", function()
  mission.start{
    title = "Delivery",
    mission.reach("Pick up the parcel", ahead(15), 3),
    mission.wait("Wait while it's loaded", 3000),
    mission.reach("Take it to the drop", ahead(40), 3, {limit = 60000}),
    on_done = function() vh.notify("Delivered!") end,
    on_fail = function(why) vh.notify("Delivery failed: " .. why) end,
  }
end)
```

One mission runs at a time in a mod. The text is on the left of the screen, with the title above it and the seconds left when the step has a limit.

| Function | What it does |
|---|---|
| `mission.start(spec) -> m` | Starts the steps in `spec`, in order. `title`, `on_done()` and `on_fail(why)` are optional. A mission that's already running stops. |
| `mission.reach(text, pos, radius, opts)` | A step that's done when the player is within `radius` metres of `pos` on the map, 3 without one. They can be up to `opts.height` metres above or below it, 10 without one. A marker is on the map while the step runs. |
| `mission.wait(text, ms, opts)` | A step that's done after `ms` milliseconds of game time. |
| `mission.step(text, done, opts)` | A step of your own. `done(step)` runs every frame, and true goes on to the next step. |
| `m:stop()` | Ends it, without `on_done` or `on_fail`. False when it isn't running. |
| `m:fail(why)` | Ends it and calls `on_fail(why)`. False when it isn't running. |
| `m:running()`, `mission.current()` | If it runs, and the mission that runs or nil. |

If something in `spec` isn't a step, `mission.start` gives an error with its number. `opts` can have these for every kind of step: `limit` in milliseconds of game time, `start()` and `stop()`.

- A mission fails with `"out of time"` when a step takes longer than its limit, and with `"you died"` when the player dies.
- **Put back what a step changed in its `stop()`.** It runs once when the step is done, fails or is stopped, and when the mod reloads or closes. It doesn't run when an error turns the mod off.
- `done()` and `stop()` can stop the mission or start another one. If `mission.start` stops a mission and that step's `stop()` starts another, `mission.start` gives an error and the other one goes on.
- Don't start a mission in your own `vh.on_unload`. The library mostly stops it again right after. A mission that a step's `stop()` starts while the mod reloads waits for the next frame. It only runs if the new `main.lua` fails to load, because the old one then goes on.
- A `mission.lua` of your own, in the mod's folder or in `scripts\lib`, is used instead of this one.

The [delivery example](../../examples/delivery) does the same with a hotkey, and has a test you can run without the game.

## Offer functions to other mods

Since 0.12.0. A mod puts functions in `vh.exports`. Another mod gets them with `vh.import` and the folder name. This is the mod in `scripts\bank`:

```lua
local balance = vh.store.get("balance", 0)

vh.exports.deposit = function(amount)
  if math.type(amount) ~= "integer" or amount <= 0 then error("deposit a whole amount over 0") end
  balance = balance + amount
  vh.store.set("balance", balance)
  return balance
end
```

And this is a mod that uses it:

```lua
vh.page("Shop"):action("Sell a car for 500", function()
  local bank = vh.import("bank")
  if not bank then return vh.notify("The Bank mod is not installed") end
  local ok, now = pcall(bank.deposit, 500)
  vh.notify(ok and ("Sold. The bank has " .. now) or ("The bank said no: " .. now))
end)
```

| Function | What it does |
|---|---|
| `vh.exports.name = fn` | Since 0.12.0. Offers a function. `vh.exports.name = nil` takes it back. |
| `vh.import(folder) -> functions or nil` | Since 0.12.0. The functions of the mod in that folder. nil when there is no such mod, or when it hasn't loaded yet. |
| `vh.imports() -> table` | Since 0.16.0. Every running mod that offers something, by folder, with the names: `vh.imports().bank` is `{"deposit"}`. |

- Mods load in the order of their folder names. A `vh.import` at the top of your file only finds mods that come before yours. So call it inside a function, as above.
- The function runs in the other mod's own Lua. Tables go over as copies, and a function can't be passed. That is an error.
- An error in the other mod's function comes to you as an error, with its message. Use `pcall`, as above. The other mod stays on.
- Calling a mod that is turned off, or a name it doesn't offer, is an error too.
- The name of an export is a string, and a number counts as its text. Anything else is an error since 0.31.0.
- Since 0.31.0, nil goes over as well. So a function can `return nil, "why"`, and you can pass nil before another argument. In older versions that is an error.
- Since 0.31.0, a call uses up what is left of the caller's [50 million instructions](lua-basics.md#limits).
- Since 0.31.0, at most 32 calls can be inside each other, over all mods. One more is an error.

The [exports example](../../examples/exports) has both mods. To tell all mods that something happened, without knowing who listens, use [events](lua-timers-and-events.md#events).

## Next

- [Characters and trips](lua-characters.md) and [HUD pieces](lua-hudkit.md): the other libraries that come with ViceHook.
- [Test a mod](test-a-mod.md) without the game.
- [Timers and events](lua-timers-and-events.md)
