# Timers, waiting and events in a Lua mod

Run something later or again and again, write a job that waits between its steps, and react when something happens in the game.

This whole mod counts down from its menu page, and says when your wanted level goes up:

```lua
vh.page("Show"):action("Count down", function()
  vh.after(0, function()
    for i = 3, 1, -1 do
      vh.notify(tostring(i))
      vh.wait(1000)
    end
    vh.notify("Go!")
  end)
end)

vh.on("wanted_changed", function(_, v)
  if v.level > v.was then vh.notify("Wanted level " .. v.level) end
end)
```

## Timers

| Function | What it does |
|---|---|
| `vh.after(ms, fn) -> id` | Since 0.12.0. Runs `fn()` once, `ms` milliseconds from now. 0 is the next frame. Up to 0.30.0, 0 could run in the same frame when you called it from a menu item, a hotkey or an event. Since 0.31.0, one you make while the mod loads runs after the first `vh.on_frame`, not before it. |
| `vh.every(ms, fn) -> id` | Since 0.12.0. Runs `fn()` every `ms` milliseconds until you cancel it. |
| `vh.cancel(id) -> bool` | Since 0.12.0. Stops a timer. false when there is none, or it ran already. |
| `vh.cancel_all() -> count` | Since 0.16.0. Stops all of the mod's timers. A function that is in a `vh.wait` goes on. |
| `vh.wait([ms])` | Since 0.12.0. Pauses this function and goes on `ms` later, or in the next frame when left out. |
| `vh.ticks() -> ms` | Since 0.9.0. Milliseconds since Windows started. Use it to measure time. |
| `vh.game_time() -> ms` | Since 0.12.0. The game's own clock in milliseconds. It stops while the game is paused. |

- 1,000 milliseconds are a second. A mod can have 1,000 timers.
- Timers are looked at once a frame and go by real time. Nothing in a mod runs while the pause menu is open, so a timer that came due there runs once after the menu closes.
- `vh.every` doesn't make up for the times it missed. After a long stop it runs once, at most once more in the next frame, and then goes on as before.

### Waiting

`vh.wait` works only inside a function that `vh.after` or `vh.every` runs. Anywhere else it's an error. To wait in a button's function, start a `vh.after(0, ...)` in it, as the first mod does. The rest of your mod and the game go on while it waits.

What you know can be old after a wait. The player may have left the car or died, so ask again.

A long job stops the game until it returns. Put a `vh.wait(0)` in it every few hundred steps:

```lua part
vh.after(0, function()
  for i = 1, 100000 do
    -- one step of the work
    if i % 500 == 0 then vh.wait(0) end
  end
  vh.notify("Done")
end)
```

The game closes itself 30 seconds after its last frame, and ViceHook can't stop that. `ViceHook.log` has a line at 2, 15 and 25 seconds that names `ViceMenu.asi` or `ViceLua.asi`, whichever runs the Lua mods.

## Send events between mods (the event bus)

ViceHook has one event bus for everything that runs on it. What your Lua mod sends, other Lua mods, C++ plugins and Luau scripts hear, and you hear what they send. No mod needs to know which others are there.

| Function | What it does |
|---|---|
| `vh.on(name, fn) -> id` | Since 0.12.0. Runs `fn(name, value)` for each event with that name. `"*"` is every event. A mod can have 256 of these. |
| `vh.off(id) -> bool` | Since 0.12.0. Stops that one. false when there is none. |
| `vh.emit(name [, value]) -> bool` | Since 0.12.0. Sends an event to every mod and plugin, your own mod too. |

This whole mod sends an event and hears it itself. Put the `vh.on` part in another mod and it works the same:

```lua
vh.on("mymod:score", function(_, v) vh.notify("Score: " .. v.points) end)

local points = 0
vh.page("Score"):action("Add a point", function()
  points = points + 1
  vh.emit("mymod:score", {points = points})
end)
```

- Events come at the start of the next frame. Up to 1,024 fit in one frame. The rest are dropped, and nothing tells you.
- A name is 1 to 128 letters, digits and `_ : . -`. Put your mod's name in front, so two mods don't pick the same one.
- The value goes as [JSON](lua-settings-and-files.md#json) and can be 32 KB. A plugin can send any text, and what isn't JSON comes as that text.
- Names that start with `vicehook.` are ViceHook's own. Don't send those.
- A plugin uses `eventSubscribe` and `eventEmit`: see [events and storage in C++](cpp-events-and-storage.md). A Luau script uses `vise.events`: see [Luau](../luau.md).
- To call another mod and get an answer back, use [exports](lua-modules.md#offer-functions-to-other-mods).

## Events

These come from the game, ViceHook and ViceMenu:

| Event | When | Value |
|---|---|---|
| `player_spawned` | The player has a new character, or is alive again | `{}` |
| `player_died` | The player dies | `{}` |
| `entered_vehicle`, `left_vehicle` | The player gets in or out of a vehicle | `{}` |
| `wanted_changed` | The wanted level changes | `{level = 2, was = 0}` |
| `mission_started`, `mission_ended` | A story mission starts or ends. Only in game build 1.0.2.1 | `{}` |
| `save_started`, `save_done` | The game writes its autosave. A save from the pause menu isn't seen | `{}` |
| `menu_opened`, `menu_closed` | ViceMenu opens or closes | `{}` |
| `mod_loaded` | A Lua mod has loaded | `{mod = "<folder>"}` |
| `mods_reloading` | Reload Lua mods starts. Only mods that load after it and plugins get it | `{}` |
| `phone_select` | Since 0.26.0: the player picks something on the phone | `{focused = id, item = n, home = true}` |
| `wheel_item_chosen` | Since 0.29.2: the player takes an item in hand that a mod added with `vh.wheel_item_add` | `{key = n}` |
| `ped_dressed` | Since 0.23.0: the game dressed people itself in the last frame | `{count = n}` |

- `phone_select` comes only after a mod has called `vh.phone.selected_app()` or one of the calls that read the phone's home screen. Call it once when your mod loads.
- `ped_dressed` comes only when a plugin has asked for it with `pedsDressed`.
- `wheel_item_chosen` also comes when the player gets the item in another way than the wheel, but not when `vh.wheel_item_add` puts it there.
- The mission events make ViceHook look for missions, which takes some time from the game. It only looks while a mod listens to one of them or to `"*"`.
- There is no event for a new person or a new vehicle in the world.

## Is the player free?

Since 0.32.0. `vh.game_state()` says whether the player can move and play now. Ask it before you open a window or start something:

```lua
vh.page("Race"):action("Start", function()
  local state, why = vh.game_state()
  if not state then return vh.notify("Can't tell: " .. why) end
  if not state.free then return vh.notify("Not now: " .. tostring(state.reason)) end
  vh.notify("Go!")
end)
```

| Function | What it does |
|---|---|
| `vh.game_state() -> state, or nil and why` | Since 0.32.0. `state.free` is true when none of the states below is on. `state.reason` is the name of the first one that is. Each state is a field too, true or false. |

The states are `loading`, `faded_out`, `fading`, `map`, `pause_menu`, `paused`, `switching`, `cutscene`, `dead`, `shop_menu`, `phone`, `menu` and `not_ready`. `menu` is a mod's menu that holds the input, such as ViceMenu.

- A state that can't be told has no field. `phone` has none until the phone has been opened once after the first `vh.phone.is_open()`.
- `switching`, `cutscene` and `shop_menu` come from reading the game's code. We haven't checked them in a test run yet.
- No Lua runs while the pause menu is up.
- It can't tell that a mission took the controls away, or that the player stands in a shop with no menu open.

## Know when the game saves

`save_started` comes when the game starts to write its autosave and `save_done` when it's written. Both are there since 0.12.0.

| Function | What it does |
|---|---|
| `vh.autosave_running() -> bool or nil` | Since 0.12.0. Whether the game's autosave is waiting or being written now. nil when ViceHook can't tell. |
| `vh.hold_saves(ms) -> bits or nil` | Since 0.12.0. Holds the game's own saves `ms` longer, 0 to 600,000. Another number is an error. Call it every frame while they must wait. The save is made once the hold ends. The bits say which saves wait. nil when ViceHook can't hold them. |

This says when a save starts and ends, and answers from the menu too:

```lua
vh.on("save_started", function() vh.notify("The game is saving") end)
vh.on("save_done", function() vh.notify("Saved") end)

vh.page("Saves"):action("Is it saving now?", function()
  local now = vh.autosave_running()
  if now == nil then vh.notify("Can't tell") else vh.notify(now and "Yes" or "No") end
end)
```

A save you make from the pause menu sends no event, and `vh.autosave_running` doesn't see it. `vh.hold_saves` doesn't stop it. ViceMenu holds the saves itself while its Change model is in use. Since 0.32.0, it refuses the pause menu's Save for that time too. Older versions don't, so [don't save there](lua-spawning.md#change-the-players-model) until the player is their own character again.

To clean up when your own mod closes, use [`vh.on_unload`](lua-modules.md#clean-up-when-the-mod-closes), not an event.

[examples/event-log](../../examples/event-log) shows every event on the screen as it comes. [examples/stopwatch](../../examples/stopwatch) measures laps with `vh.ticks`.
