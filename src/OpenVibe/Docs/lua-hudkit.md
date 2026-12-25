# HUD pieces: bars, timers, checklists and questions

This page is about the pieces most mods want on the screen: a line of text, a bar, a timer, a checklist, a short message and a yes/no question.

Since 0.31.0. `require("hudkit")` comes with ViceHook. You make a piece once and change it when something changes. The library draws it every frame.

This whole mod shows your speed as a bar, and F7 starts a clock:

```lua
local hudkit = require("hudkit")
local speed = hudkit.bar("Speed", 0, {at = "bottom right"})
local clock

vh.every(100, function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  speed:set(vh.native("ENTITY::GET_ENTITY_SPEED", me) / 60)
end)

vh.hotkey("F7", function()
  if clock then clock:remove() end
  clock = hudkit.timer("Get away", 60, function() hudkit.toast("You made it!") end, {at = "top"})
end)
```

The bar is full at 60 metres a second. After 60 seconds the clock goes away and the message shows.

## The pieces

| Function | What it makes |
|---|---|
| `hudkit.label(text, opts)` | A line of text. A long one wraps. |
| `hudkit.counter(text, value, opts)` | Text with a value on its right. |
| `hudkit.bar(text, value, opts)` | Text over a bar. `value` is how full it is, 0 to 1. Anything outside that is drawn as empty or full. |
| `hudkit.timer(text, seconds, fn, opts)` | A clock that counts down, goes away at 0 and calls `fn`. The last 10 seconds are red. With nil for `seconds` it counts up, and has no `fn`. |
| `hudkit.checklist(text, items, opts)` | A list of things to do, each with a box to tick. `items` is a list of texts. |
| `hudkit.toast(text, seconds, opts)` | A message that fades and goes away, after 4 seconds without a number. One place shows 5 at most, and the oldest goes first. |
| `hudkit.ask(text, fn, opts)` | A yes/no question, see [below](#ask-yes-or-no). |
| `hudkit.clear()` | Removes every piece this mod made. No `fn` is called. |

Every function but `clear` gives you the piece. All pieces have these:

| Method | What it does |
|---|---|
| `piece:show()`, `piece:hide()` | Shows it or hides it. A hidden timer still runs. |
| `piece:shown()` | Whether it is up. |
| `piece:remove()` | Takes it away for good. |
| `piece:text(text)` | Changes the text. |
| `piece:color(color)` | Changes the colour, `0xRRGGBBAA`. |
| `piece:move(at)` | Moves it to another place. |

Some have more:

| Method | What it does |
|---|---|
| `counter:set(value)`, `bar:set(value)` | Changes the value. |
| `timer:seconds()` | The seconds left, or the seconds counted when it counts up. |
| `timer:add(seconds)` | Adds seconds. A negative number takes them away. |
| `timer:stop()`, `timer:start()` | Holds the clock, and lets it run again. |
| `checklist:check(i, on)` | Ticks item `i`, or clears it when `on` is false. |
| `checklist:ticked(i)` | Whether item `i` is ticked. |
| `checklist:add(text) -> i` | Adds an item and gives its number. |
| `checklist:done()` | Whether every item is ticked. |

This whole mod is a shopping list. Each press of F8 ticks the next item:

```lua
local hudkit = require("hudkit")
local list = hudkit.checklist("Before the job", {"Get a car", "Get a mask", "Fill the tank"})
local at = 0

vh.hotkey("F8", function()
  if list:done() then return end
  at = at + 1
  list:check(at, true)
  if list:done() then hudkit.toast("Ready to go!") end
end)
```

## Where a piece goes

`opts` can have `at`, `color` and `width`. `at` is one of nine places:

| | | |
|---|---|---|
| `"top left"` | `"top"` | `"top right"` |
| `"left"` | `"middle"` | `"right"` |
| `"bottom left"` | `"bottom"` | `"bottom right"` |

Without one, toasts go to the top, questions to the bottom and the rest to the right. Pieces at one place stack in the order you made them. At the bottom, the first one is the lowest.

Each mod has its own pieces. So two mods that use the same place draw over each other.

## Ask yes or no

```lua part
hudkit.ask("Start the race?", function(yes)
  if yes then start_race() end
end, {yes = "Go", no = "Not now"})
```

`fn(true)` or `fn(false)` is called once with the answer. `yes` and `no` in `opts` are the words for the two answers.

- **Yes** is Enter, or A on a pad. **No** is Backspace, Esc or B.
- The game doesn't get those keys while the question is up, or the pad's d-pad, A and B. A key you already hold doesn't count until you let go.
- Two questions are asked one after the other.
- With ViceMenu open over it, the question waits. A [window](lua-widgets.md) of yours doesn't make it wait, so close the window before you ask.

## Colours and sizes

`hudkit.theme` has what all your pieces use. You can change it at any time, and it's your mod's own: `hudkit.theme.accent = 0xFF4FA3FF`.

| Name | At first | What it is |
|---|---|---|
| `text` | `0xF2F2F7FF` | The text. |
| `dim` | `0x9AA0AAFF` | Finished items and a question's keys. |
| `accent` | `0x3E9AFFFF` | A bar. |
| `good` | `0x5CE07AFF` | A ticked box. |
| `bad` | `0xFF5A5AFF` | A timer's last 10 seconds. |
| `box` | `0x101418C0` | Behind a piece. |
| `track` | `0x303840FF` | The empty part of a bar, and a box that isn't ticked. |
| `size`, `bar` | 0.022, 0.012 | How tall the text and a bar are. |
| `width` | 0.3 | How wide a counter, bar, timer or checklist is at least. |
| `wrap` | 0.7 | Where text wraps. |
| `margin`, `gap`, `pad` | 0.03, 0.008, 0.01 | The room to the window's edge, between pieces, and inside a piece. |
| `fade` | 0.4 | How long a toast fades, in seconds. |

Sizes are parts of the window's height. So a piece has the same shape in a 4:3, 16:9 or 21:9 window.

## Good to know

- Timers and toasts use the game's clock, so they stop while the game is paused.
- **Keep values short.** The value of a counter or a timer stays on one line. A long one leaves less room for the text, and can make the piece wider than `wrap`.
- A wrong argument, option or theme name is an error. `ViceHook.log` shows the line in your script.
- Everything goes away when the mod reloads or closes.
- A `hudkit.lua` of your own, in the mod's folder or in `scripts\lib`, is used instead of ours.

## Next

- [The getaway example](../../examples/getaway) uses most of this page.
- [Windows](lua-widgets.md) have buttons, sliders and lists for the mouse.
- [Draw on the screen](lua-drawing.md) yourself, frame by frame.
- [The phone and the game's own HUD](lua-hud-and-phone.md)
