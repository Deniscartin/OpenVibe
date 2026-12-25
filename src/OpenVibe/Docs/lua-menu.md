# Menu pages in Lua

How a Lua mod gets a page in ViceMenu, with buttons, ON/OFF items, choices, links to more pages and a place to type a name.

This whole mod has two pages. The first has a button, an ON/OFF item and a choice, the second is a list that the player fills:

```lua
local page = vh.page("Taxi")
local list = vh.page("Taxi: places")
local fares, onDuty = {"Cheap", "Normal", "Robbery"}, false

page:toggle("On duty", onDuty, function(on)
  onDuty = on
  vh.notify(on and "You drive a taxi now" or "Off duty")
end)
page:choice("Fare", fares, 2, function(i)
  vh.notify("Fare: " .. fares[i])
end)
page:action("Honk", function() vh.notify("Beep") end)
page:link("Places", list)

local places = {"Airport", "Beach"}
local function fill()
  list:clear()
  list:info(#places .. " places")
  for i, name in ipairs(places) do
    list:action(name, function()
      table.remove(places, i)
      fill()
    end)
  end
  list:action("Add a place...", function()
    vh.ask_text("Name of the place", "", function(text)
      places[#places + 1] = text
      fill()
      list:open()
    end)
  end)
end
fill()
```

<!-- picture: lua-menu-taxi | ViceMenu open on the page "Taxi" with On duty ON, Fare: Normal, Honk and Places. Setup: the first mod on this page as scripts\taxi\main.lua -->

## Where the page shows

Main > Lua mods has a row for each mod, with its name and version. The row opens the mod's **first** page, the one from its first `vh.page`. The player gets to the other pages through your links.

A mod that makes no page shows as `running, no page`.

## Pages

| Function | What it does |
|---|---|
| `vh.page(title, kind) -> page` | Since 0.9.0. Makes a page. With `kind` `"settings"` (since 0.12.0) the page also gets its own row under the mod's, `<mod>: settings`, unless it's the mod's first page. [`vh.settings`](lua-settings-and-files.md#settings) makes such a page for you. |
| `vh.back()` | Since 0.9.0. Goes back one page, as Backspace does. |

A page has these methods. Call them with a colon:

| Method | What it adds or does |
|---|---|
| `page:action(label, fn)` | A button. Enter runs `fn()`. |
| `page:toggle(label, on, fn)` | An ON/OFF item that starts at `on`. Each change calls `fn(on)` with the new state. `fn` can be left out. |
| `page:choice(label, options, index, fn)` | An item with a list of options, like `{"Low", "High"}`. It starts at `index`, counted from 1 (the first when left out). Left and Right change it and call `fn(index)`. `fn` can be left out. |
| `page:link(label, other)` | Opens another page of this mod. |
| `page:info(text)` | A line to read. Enter does nothing. |
| `page:clear()` | Removes every item, so you can build the page again. |
| `page:title(text)` | Changes the page's title. |
| `page:open()` | Shows this page. It opens the menu if it is closed. |

- The menu shows a change in the next frame.
- Labels show as you wrote them.
- A mod can have 100 pages, and a page can have 2,000 items.
- An error in one of your functions turns the mod off.

There is no method that changes one item. Clear the page and build it again, as `fill()` does above. The value of a toggle or choice is only in the menu and your own variable, so pass your variable when you build it again.

## Hotkeys on items

The player can put a hotkey on any button or ON/OFF item: they select it and press the hotkey key (Home, or `/` on the number pad). ViceMenu keeps that hotkey under `<mod name>: <label>`. When you change the label or the name in the manifest, the player's hotkey stops working.

A choice, a link and a line to read can't have one. For a key that your mod sets itself, use [`vh.hotkey`](lua-keys-and-frames.md#hotkeys).

## Ask for a text

| Function | What it does |
|---|---|
| `vh.ask_text(title, start, fn)` | Since 0.9.0. Shows a page to type a name on, with `start` already typed. When the player picks Save, `fn(text)` gets what they typed. Since 0.31.0 it gives true when the page is on its way, or false and a reason. Since 0.31.0 the page also gets the keys while a window of yours holds them with `vh.input_owner`. |
| `vh.asking() -> true or false` | Since 0.31.0. True while the name page of any mod is open, and in the frame it closes. The keys and the pad are for that page then. So a mod that reads them itself skips the frame: `if vh.asking() then return end`. |

- The page takes letters, digits, space, `-` and `_`, up to 40 characters. Shift gives capitals.
- When the player backs out, `fn` isn't called.
- Only one question shows at a time. Up to 0.30.0 a new one takes the place of the one before, also when that one is another mod's.
- Since 0.31.0, a new question only takes the place of your own. While another mod's page is open you get false and `"another mod's name page is open"`. A page that the player closed the menu over gives way to the new one.
- Since 0.31.0, the menu closes again with the page when it was closed before you asked.

```lua part
vh.ask_text("Name of the car", "My car", function(text)
  vh.notify("It's called " .. text)
end)
```

## Open a page from a key

`page:open()` brings the player straight to your page, so a mod can have its own key for its menu:

```lua
local page = vh.page("Quick notes")
page:info("Page Down opens this page from the game")
page:action("Close", vh.back)

vh.hotkey("PAGEDOWN", function() page:open() end)
```

## Other ways to show things

- [Settings](lua-settings-and-files.md#settings): a page of settings from one table, saved for you.
- [Windows](lua-widgets.md): your own window with sliders, buttons and check boxes that the mouse can use.
- [The phone and the pause menu](lua-hud-and-phone.md): apps on the game's phone, rows in the pause menu and tabs in the game's Settings.

Without ViceMenu, pages aren't shown and `vh.ask_text` gets no answer. Since 0.31.0 it gives false and `"there is no menu to ask with"`. [Lua mods without ViceMenu](lua-basics.md#without-vicemenu) has the details.
