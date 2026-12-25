# Windows with buttons and sliders in a Lua mod

`vh.ui` draws a window with buttons, sliders and lists that works with the mouse, the keyboard and the pad. Use it when a page in the menu isn't enough.

This whole mod opens a window with F13, or from its menu page:

```lua
local WEATHER = {"Sunny", "Clouds", "Rain", "Thunder"}
local s = {hud = true, speed = 1.0, name = "Player", weather = 1}
local open = false

local function toggle()
  open = not open
  vh.ui.focus(open and "My window" or nil)
end
vh.hotkey("F13", toggle)
vh.page("My window"):action("Open or close", toggle)

vh.on_frame(function()
  if not open then return end
  open = vh.ui.window("My window", 0.05, 0.15, 0.30, function()
    s.hud = vh.ui.checkbox("Show the HUD", s.hud)
    s.speed = vh.ui.slider("Speed", s.speed, 0.5, 2.0, 0.1)
    s.name = vh.ui.text_input("Name", s.name)
    s.weather = vh.ui.list("Weather", WEATHER, s.weather)
    if vh.ui.button("Reset") then
      s.hud, s.speed, s.name, s.weather = true, 1.0, "Player", 1
      vh.notify("Reset")
    end
  end)
end)
```

<!-- picture: lua-widgets | the window of the first mod on this page in the game, opened from its menu page, with Speed highlighted -->

## How it works

- Call `vh.ui.window` in a `vh.on_frame` function, every frame the window is open. Its widgets go in the function you give it, from top to bottom.
- A widget doesn't keep its value. You give it the value and it gives back the new one, so write `s.hud = vh.ui.checkbox("Show the HUD", s.hud)`.
- Keep the values in a table outside the frame function. To keep them after the game closes, use [`vh.store`](lua-settings-and-files.md#store).

## Functions

`vh.ui` is there since 0.12.0.

| Function | What it does |
|---|---|
| `vh.ui.window(title, x, y, width, fn) -> open` | Since 0.12.0. A window with its top left at `x, y`, 0 to 1 of the screen. `fn` draws its widgets. `x` and `y` count only the first time a title is shown. After that the window stays where the player drags it, and your mod can't move it. false in the frame the player backs out of it. |
| `vh.ui.focus(title)` | Since 0.12.0. Gives the keys and the pad to the window with that title. nil gives them back to the game, but the next window that is drawn takes them again. So stop drawing yours too. |
| `vh.ui.label(text [, color])` | Since 0.12.0. A line of text. It can't be picked. |
| `vh.ui.button(text) -> used` | Since 0.12.0. True in the frame the player uses it. |
| `vh.ui.checkbox(text, on) -> on` | Since 0.12.0. On or off. |
| `vh.ui.slider(text, value, min, max [, step]) -> value` | Since 0.12.0. A number from `min` to `max`. A step is a twentieth of the range when left out. |
| `vh.ui.text_input(text, value) -> value` | Since 0.12.0. A text the player types on ViceMenu's name page. The new value comes a frame after they save it. Since 0.31.0, no mod's window reads the keys, the pad or the mouse while that page is open. When the page can't open, a notification says why. |
| `vh.ui.list(text, options, index) -> index` | Since 0.12.0. Shows `options` as rows under `text`. Gives the number of the one picked. |
| `vh.ui.separator()` | Since 0.16.0. A line across the window. |
| `vh.ui.same_line()` | Since 0.16.0. Puts the next widget in the right half of the row before it. Works best after a short label or a button. Since 0.31.0, a row holds two widgets and a third one starts a new row. Before, the third was drawn over the second, and a click on the right one also pressed the left one. |
| `vh.ui.push_color(name, color)` | Since 0.16.0. Changes one of the window's colours for what is drawn after it. |
| `vh.ui.pop_color([count])` | Since 0.16.0. Puts back the last `count` changes, 1 when left out. |

A widget outside `vh.ui.window`'s function is an error.

## Keys, pad and mouse

| Do this | Keyboard | Pad | Mouse |
|---|---|---|---|
| Move the highlight | Up, Down | d-pad | point at it |
| Use it | Enter | A | click |
| Move a slider | Left, Right | d-pad | drag the bar |
| Back out | Escape, Backspace | B | |
| Move the window | | | drag its title |

- The first window that opens gets the keys when no other window of your mod has them. A click on a window gives them to it.
- While a window has the keys, the game doesn't get the arrow keys, Enter, Escape, Backspace, the d-pad, A or B. It never gets a click on a window.
- Since 0.31.0, a mouse button, Enter or A that's already down when a window opens doesn't click on it. Let go and press again.
- Since 0.31.0, one press works in one window only. Where two windows of your mod overlap, the one on top gets the click. Windows of two mods don't know of each other.
- When your mod closes a window itself, call `vh.ui.focus(nil)`. Otherwise the title keeps the focus and the next window doesn't get the keys. When the player backs out, that's done for you.
- Another mod can have a window open at the same time. [`vh.input_owner`](lua-keys-and-frames.md#two-windows-open-at-once) makes sure only the one on top gets the keys.

## Colours

The names are `bg` (the window), `bar` (the title bar), `hot` (the highlighted row), `accent` (the title bar with the keys, and marks), `text`, `dim` (labels and values) and `box` (empty boxes and lines). A colour is `0xRRGGBBAA`.

```lua
vh.on_frame(function()
  vh.ui.push_color("accent", 0xFF4FA3FF)
  vh.ui.push_color("bg", 0x2A1030F0)
  vh.ui.window("Pink", 0.70, 0.15, 0.20, function()
    vh.ui.label("Two buttons in a row")
    vh.ui.separator()
    if vh.ui.button("Left") then vh.notify("Left") end
    vh.ui.same_line()
    if vh.ui.button("Right") then vh.notify("Right") end
  end)
  vh.ui.pop_color(2)
end)
```

Push a colour before `vh.ui.window` to change the whole window.

## Limits

- The widgets are drawn in one font and size. For anything else, [draw it yourself](lua-drawing.md) and read the mouse with `vh.mouse`.
- `vh.ui.text_input` needs ViceMenu. Without it the value never changes.
- There is no scrolling, so a long list can go off the screen.

[examples/settings-window](../../examples/settings-window) is a whole window that saves its values, with tests for the mouse, the keys and the pad.
