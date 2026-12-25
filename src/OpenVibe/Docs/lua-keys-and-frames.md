# Keys, the pad and the mouse in a Lua mod

How a Lua mod reads keys, pad buttons and the mouse, runs something every frame, and keeps input away from the game.

This whole mod slows time down while you hold K, and Page Up turns it on for good:

```lua
local SLOW = 0.3
local always = false

vh.hotkey("PAGEUP", function()
  always = not always
  if not always then vh.native("MISC::SET_TIME_SCALE", 1.0) end
  vh.notify(always and "Slow motion stays on" or "Normal speed")
end)

local wasSlow = false
vh.on_frame(function()
  local slow = always or vh.key_down("K")
  if slow then
    vh.native("MISC::SET_TIME_SCALE", SLOW)  -- each frame, so it holds if something else sets it
    vh.draw.text("Slow motion", 0.5, 0.03, 0.03, 0xFFD24AFF, 1)
  elseif wasSlow then
    vh.native("MISC::SET_TIME_SCALE", 1.0)
  end
  wasSlow = slow
end)
```

## Functions

| Function | What it does |
|---|---|
| `vh.hotkey(key, fn)` | Since 0.9.0. Runs `fn()` when `key` goes down while the menu is closed. nil in place of `fn` takes the key off again. |
| `vh.on_frame(fn)` | Since 0.9.0. Runs `fn()` every frame, also while the menu is open. |
| `vh.key_down(key) -> bool` | Since 0.12.0. The key is held now. It sees every key, also while the menu is open. Since 0.32.0, it's false once ViceHook's console opens, and a key still held when the console closes stays false until it's pressed again. In older versions a key let go in the console stays true until its next press. |
| `vh.key_pressed(key) -> bool` | Since 0.12.0. The key went down since the frame before. True in one frame for each press. |
| `vh.on_key(fn)` | Since 0.12.0. Runs `fn(key, down)` for each key that goes down or up, with the key's name. Shift, Ctrl, Alt and the mouse buttons come by their numbers, such as `0x10` for Shift. Keys the menu is using are left out: while it is open, or while the player types. Pad buttons come too, as `0xC3` and so on. Past 256 changes in one frame, the rest are dropped. |
| `vh.pad() -> table or nil` | Since 0.12.0. The pad's buttons and sticks now. nil without a pad. |
| `vh.mouse() -> table or nil` | Since 0.12.0. The cursor and its buttons now. nil while the game's window isn't in front. |
| `vh.block_input(what)` | Since 0.12.0. Keeps input from the game for this frame. |
| `vh.block_pad(name, ...) -> true, or nil and why` | Since 0.32.0. Keeps single parts of the pad from the game for this frame. The rest still reaches it. |
| `vh.input_claim(keys, label) -> id or nil, conflicts` | Since 0.20.0. Says that the mod uses these keys, and tells you what else does. |
| `vh.input_release(id) -> bool` | Since 0.20.0. Takes back one of the mod's own claims. |
| `vh.input_claims() -> text` | Since 0.20.0. Every key that is claimed or known to be in use, one a line. |
| `vh.input_owner(name [, block]) -> owner or nil, why` | Since 0.21.0. Your window or menu gets the input, over what is open under it. |
| `vh.input_owner_close(owner) -> bool` | Since 0.21.0. Your window has closed. Only the mod's own. |
| `vh.input_is_top(owner) -> bool` | Since 0.21.0. Yours is on top now. |

## Hotkeys

`vh.hotkey("PAGEUP", fn)` is all it takes. A second `vh.hotkey` for the same key in the same mod replaces the first. The function runs once for each press, not again while the key is held.

Two mods can have the same key, and then both run. The menu's own keys and the hotkeys a player set on menu items come first.

### Names of keys

The names are the ones in `ViceMenu.ini`. Capitals don't matter. An unknown name is an error.

| Keys | Names |
|---|---|
| Letters and digits | `A` to `Z`, `0` to `9` |
| Function keys | `F1` to `F24` |
| Number pad | `NUMPAD0` to `NUMPAD9`, `MULTIPLY`, `ADD`, `SUBTRACT`, `DIVIDE`, `DECIMAL` |
| Arrows | `UP`, `DOWN`, `LEFT`, `RIGHT` |
| Others | `ENTER` or `RETURN`, `ESCAPE`, `SPACE`, `TAB`, `BACK` (Backspace), `INSERT`, `DELETE`, `HOME`, `END`, `PAGEUP` or `PRIOR`, `PAGEDOWN` or `NEXT` |
| Shift, Ctrl, Alt | `SHIFT`, `CTRL`, `ALT`. Since 0.32.0 |
| Mouse buttons | `LBUTTON`, `RBUTTON`, `MBUTTON`. Since 0.32.0 |
| Any other | its Windows virtual-key code: `0x10` is Shift, `0x11` Ctrl, `0x12` Alt |

### Keys that are free

`PAGEUP`, `PAGEDOWN`, and `F13` to `F24` on a keyboard that has them. These are taken:

| Key | By |
|---|---|
| F1 to F3, F7 to F9 | VIctory |
| F5 to F10 | larp and VODKA |
| F4 | ViceMenu |
| F11 | the Garage mod |
| F12 | the mod templates |
| Insert | ViceHook, to reload plugins |
| the key left of 1 | ViceHook's console. It's [another key on some keyboards](vicehook-ini.md#the-console-key-on-other-keyboards) |

Main > Keys > Keys in use in ViceMenu lists what is in use in your game.

A letter also does what it does in the game, like W for walking. For something you use while driving, a function key or a key from the number pad is safer.

## Every frame

A function you give to `vh.on_frame` runs after the menu's own input and before the frame is shown. Drawing has to happen there, since what you draw stays for one frame. Several functions run in the order you added them.

Keep it short. All your mod does in a frame takes time from the game. For work that isn't needed each frame, use [`vh.every`](lua-timers-and-events.md) in place of `vh.on_frame`.

`vh.key_pressed` belongs in here too. Called less often than every frame, it misses presses.

## The pad

`vh.pad()` gives a table:

| Field | What it is |
|---|---|
| `a`, `b`, `x`, `y`, `lb`, `rb`, `ls`, `rs`, `start`, `back` | A button, true while held. `ls` and `rs` are the sticks pressed in. |
| `up`, `down`, `left`, `right` | The d-pad. |
| `lx`, `ly`, `rx`, `ry` | The sticks, -1 to 1. Up and right are positive. |
| `lt`, `rt` | The triggers, 0 to 1. |
| `buttons` | All buttons as bits in one number. |
| `kind` | `"xbox"`, `"playstation"` or `"other"`: the pad used last, for button prompts. Since 0.16.0. |

Xbox pads work everywhere. PlayStation pads work under larp.

## The mouse

`vh.mouse()` gives `x` and `y` from 0 to 1 of the game's window, the same as [drawing](lua-drawing.md) uses. Outside the window they go past that. `inside` is true over the window, and `left`, `right` and `middle` are true while held.

This mod leaves a dot at each click while you hold J:

```lua
local dots, wasDown = {}, false

vh.on_frame(function()
  for _, d in ipairs(dots) do
    vh.draw.rect(d.x - 0.003, d.y - 0.005, 0.006, 0.01, 0xFF8000FF)
  end
  local m = vh.mouse()
  if not m or not m.inside or not vh.key_down("J") then return end
  vh.block_input("mouse")
  if m.left and not wasDown then
    dots[#dots + 1] = {x = m.x, y = m.y}
    if #dots > 20 then table.remove(dots, 1) end
  end
  wasDown = m.left
  vh.draw.rect(m.x - 0.002, m.y - 0.003, 0.004, 0.006, 0xFFFFFFFF)
end)
```

For buttons, sliders and lists to click on, use a [window](lua-widgets.md).

## Keep input from the game

The game gets a key your mod reads too, unless you block it. `vh.block_input` takes one of these:

| `what` | What the game doesn't get |
|---|---|
| `"keyboard"` | Every key. |
| `"pad"` | The d-pad, A and B. |
| `"mouse"` | Clicks and the wheel over the game's window. |
| a key's name | That key. |

It lasts for one frame, so call it every frame you need it. Your mod still sees what is blocked.

```lua part
vh.on_frame(function()
  if vh.key_down("0x12") then vh.block_input("K") end  -- Alt+K is ours
end)
```

### Keep one button or stick from the game

`vh.block_input("pad")` takes the d-pad, A and B together. Since 0.32.0, `vh.block_pad` takes only the parts you name. This keeps the right stick and LB while you hold LB, for a wheel of your own:

```lua part
vh.on_frame(function()
  local pad = vh.pad()
  if pad and pad.lb and vh.block_pad then vh.block_pad("rs", "lb", "rstick") end
end)
```

The names are the button and trigger names in `vh.pad()`, plus `"lstick"` and `"rstick"` for the sticks. An unknown name is an error. So is `"start"`, so the pause menu always opens.

- Call it every frame you need it. When you stop, a stick reaches the game again at once. A button or trigger that is still down reaches it with its next press.
- `vh.pad()` still sees what you keep from the game.
- While a call in any Lua mod waits for the game, as `vh.spawn_vehicle` does for a few frames, no mod's `vh.on_frame` runs. The game then gets what the mods kept from it until the call is done.
- `pad HOLDS` in [the console](console.md) lists which mod keeps what. `pad FREE` gives the game the whole pad. After that `vh.block_pad` still gives true but keeps nothing. `pad_holds=0` under `[input]` in [ViceHook.ini](vicehook-ini.md) does the same.
- A pad the game reads itself, not through xinput1_4.dll or SDL, isn't held.

## Say which keys you use

`vh.input_claim` puts your keys on the list in Keys in use and tells you who else has them. It takes 1 to 3 virtual-key codes that are held together, as numbers: `{0x12, 0x50}` is Alt+P, and `{0x76}` is F7. A fourth key is left out, and nothing tells you.

```lua part
local id, conflicts = vh.input_claim({0x12, 0x50}, "open the map")
if id and conflicts ~= "" then vh.log("Alt+P is also used by " .. conflicts) end
```

It takes no key from anyone. `conflicts` names another mod, a plugin, ViceMenu, ViceHook or VIctory, larp or VODKA, and is `""` when nobody has them. The claims go when the mod reloads or closes.

## Two windows open at once

When your mod has a menu or a window of its own, another mod's can be open at the same time, and one key press would work in both. `vh.input_owner` stops that. All mods share one stack: open yours when your window opens and close it when it closes. Only the one on top gets input.

```lua
local mine
local function close()
  if mine then vh.input_owner_close(mine) end
  mine = nil
end

vh.hotkey("PAGEDOWN", function()
  if mine then return close() end
  mine = vh.input_owner("Route list", "keyboard,mouse")
end)

vh.on_frame(function()
  if not mine then return end
  vh.draw.rect(0.35, 0.4, 0.3, 0.12, 0x101418E0)
  vh.draw.text("Press E to close", 0.5, 0.45, 0.03, 0xFFFFFFFF, 1)
  if vh.key_pressed("E") then close() end
end)
```

While all of a mod's owners are under another one, `vh.key_down`, `vh.key_pressed`, `vh.pad` and `vh.mouse` say nothing is pressed. `vh.on_key` only gets keys going up. A mod that has no owner notices nothing.

`block` is what the game loses while yours is on top: `"keyboard"`, `"pad"` and `"mouse"`, with commas between. The name can be up to 100 bytes. There can be 64 owners at once in all mods. They go when the mod closes or reloads.

A [`vh.ui` window](lua-widgets.md) keeps the clicks over it from the game by itself.

Next: [draw on the screen](lua-drawing.md).
