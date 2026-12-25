# HUD messages, phone apps and the pause menu in Lua

Show the game's own messages with your words, put an app on the phone, and add rows to the pause menu and the Settings screen. The texts are the game's own look, so you don't draw anything yourself except the phone screen.

This whole mod offers to repair the car you are in. Sit in a car and the button prompt shows. Press E, or A on the pad:

```lua
local prompt

vh.every(250, function()
  local car = vh.native("PED::GET_VEHICLE_PED_IS_USING", vh.native("PLAYER::PLAYER_PED_ID"), false)
  if car and not prompt then
    prompt = vh.hud.prompt("Repair the car")
  elseif prompt and not car then
    vh.hud.clear(prompt, "prompt")
    prompt = nil
  end
end)

vh.on_frame(function()
  if not prompt or not vh.hud.pressed(prompt) then return end
  local car = vh.native("PED::GET_VEHICLE_PED_IS_USING", vh.native("PLAYER::PLAYER_PED_ID"), false)
  if not car then return end
  vh.native("VEHICLE::SET_VEHICLE_FIXED", car)
  vh.hud.toast("The car is repaired")
end)
```

<!-- picture: lua-hud-prompt | the "Repair the car" button prompt in the game while the player sits in a damaged car -->

## Messages on the HUD

Since 0.14.0.

| Function | What it does |
|---|---|
| `vh.hud.objective(text [, seconds]) -> bool` | The objective line at the bottom. 0 seconds, the default, keeps it up. false while the game shows an objective of its own, which is never replaced. |
| `vh.hud.objective_clear()` | Takes your objective away. |
| `vh.hud.objective_text() -> text` | What the objective line holds now. |
| `vh.hud.hint(body [, title [, seconds]]) -> id or nil` | The hint box. 8 seconds when left out. |
| `vh.hud.subtitle(text [, seconds]) -> id or nil` | A subtitle, up to 511 bytes. 4 seconds when left out. |
| `vh.hud.tip(text [, seconds]) -> id or nil` | A tip. 7.5 seconds when left out. |
| `vh.hud.toast(text [, seconds]) -> id or nil` | A toast. 5 seconds when left out. |
| `vh.hud.prompt(text) -> id or nil` | A button prompt with your label: A on the pad, E on the keyboard. |
| `vh.hud.pressed(id) -> bool` | Whether that prompt was pressed this frame. Ask in a `vh.on_frame` function. |
| `vh.hud.choices(choices [, title]) -> id or nil` | Since 0.16.0. Up to 4 prompts at once: A (E on the keyboard), then B, X and Y. `title` shows above them as a hint, for a minute at most. |
| `vh.hud.chosen(id) -> number or nil` | Since 0.16.0. The place in the list of the one pressed this frame. |
| `vh.hud.clear(id, kind)` | Takes one down. `kind` is `"hint"`, `"subtitle"`, `"tip"`, `"toast"`, `"prompt"` or `"choices"`. |

- A text is UTF-8, 1 to 255 bytes, with no line breaks or other control characters. Seconds are above 0 and at most 60. Anything else is an error.
- Prompts and choices stay until you clear them. They go when the mod reloads, is turned off or fails. The other messages end by themselves.
- An objective with 0 seconds stays, even after your mod reloads or stops. So call `vh.hud.objective_clear()` in [`vh.on_unload`](lua-modules.md#clean-up-when-the-mod-closes).
- For a message in ViceHook's own look, use [`vh.notify`](lua-basics.md).

### Ask the player to pick one

```lua
local ask

vh.page("A choice"):action("Ask me", function()
  ask = ask or vh.hud.choices({"Go to the bank", "Go home"}, "What now?")
end)

vh.on_frame(function()
  local pick = ask and vh.hud.chosen(ask)
  if not pick then return end
  vh.hud.clear(ask, "choices")
  ask = nil
  vh.hud.subtitle(pick == 1 and "To the bank, then." or "Home it is.")
end)
```

## Change a text of the game

Every text of the game has a label. You can change what a label says, while it is on the screen too.

| Function | What it does |
|---|---|
| `vh.text_label(label, text) -> bool` | Since 0.16.0. Changes the text of a label, up to 511 bytes. `label` is its name or its hash. false when it wasn't set. All mods and plugins together have room for 896 labels since 0.32.0, and about 256 before. Since 0.32.0, `[text] labels=0` in [ViceHook.ini](vicehook-ini.md) turns them all off. |
| `vh.text_label_clear(label)` | Since 0.16.0. Gives the game's text back. Since 0.31.0, only for a text your mod set. |
| `vh.text_label_get(label) -> text or nil` | Since 0.16.0. What the game would show now, yours or its own. nil when there is no such label. |

The game's texts come back when your mod closes or reloads.

## Add an app to the phone

Your mod can put a tile on the phone's home screen, since 0.12.0. The game gives the tile focus like any other, but it has no name and no screen for it, so your mod draws both. That part works since 0.26.0.

This whole mod is an app with a name and a screen. Open the phone and move to the new grey tile. Its name shows under it. Choose it and its screen opens:

```lua
local APP = vh.joaat("mymod_notes")   -- your app's id: any name no other app has
local ICON = 0x7F76BAFA77B67264       -- the game's grey placeholder icon
local TITLE = "Notes"

if not vh.phone_app_add(APP, ICON) then return vh.log("no room for another app on the phone") end
vh.phone.selected_app()               -- the first call starts the looking

local function record(draw)
  local layer = vh.layer_begin()
  draw()
  vh.layer_end()
  return layer
end

local name = record(function()        -- under the tile while it has focus
  local w = 0.12 + 0.027 * #TITLE
  vh.draw.rect(0.5 - w / 2, 0.85, w, 0.055, 0x2A5CAADC)
  vh.draw.text(TITLE, 0.5, 0.864, 0.025, 0xFFFFFFFF, 1)
end)

local screen = record(function()      -- the app itself
  vh.draw.rect(0, 0, 1, 1, 0x16202CFF)
  vh.draw.rect(0, 0, 1, 0.14, 0x2A5CAAFF)
  vh.draw.text(TITLE, 0.08, 0.045, 0.05, 0xFFFFFFFF)
  vh.draw.text("Buy a boat", 0.08, 0.22, 0.03, 0xE0E6F0FF)
  vh.draw.text("Move the stick to go back.", 0.08, 0.88, 0.028, 0x9FB0C8FF)
end)

local chosen, up = false, nil
vh.on("phone_select", function(_, e)
  if e.focused == APP and e.item == 0xE15DE0A1 then chosen = true end  -- a tile of the home screen was chosen
end)

vh.on_frame(function()
  local mine = vh.phone.is_open() and vh.phone.selected_app() == APP
  if not mine then chosen = false end
  local want = mine and (chosen and screen or name) or nil
  if want == up then return end
  if want then vh.phone.show(want) else vh.phone.hide() end
  up = want
end)
```

<!-- picture: lua-phone-app | the phone in the game twice, side by side: the home screen with the grey Notes tile focused and its name under it, and the Notes screen open -->

| Function | What it does |
|---|---|
| `vh.phone_app_add(id, icon) -> bool` | Since 0.12.0. Adds a tile. `id` is a number no app of the game has. `icon` is the 64-bit key of a picture of the game's UI. |
| `vh.phone_app_remove(id) -> bool` | Since 0.12.0. Takes your tile away. Since 0.31.0, false for one that isn't your mod's. |
| `vh.phone_app_shown(id) -> number or nil` | Since 0.12.0. How often the home screen has shown the tile. |
| `vh.phone.show(layer) -> true, or nil and a reason` | Since 0.24.0. Puts one of your [layers](lua-drawing.md#keep-a-panel-in-a-layer) on the phone's screen. |
| `vh.phone.hide() -> bool` | Since 0.24.0. Gives the game's own screen back. false when your layer isn't on it. |
| `vh.phone.is_open() -> bool` | Since 0.24.0. Whether the phone is open. The first call starts the looking, so it says false until the phone has been seen. |
| `vh.phone.screen() -> {w, h}` | Since 0.24.0. The size of the phone's screen in pixels, 512 by 1024. |

### The tile

- There is room for 14 tiles from all mods together, since 0.29.2. It was 6 before. One more gives false. Since 0.32.0, every one does with `[phone] tiles=0` in [ViceHook.ini](vicehook-ini.md).
- Tiles go when the mod reloads or is turned off.
- To give the tile your own icon, add a picture to the game's UI with vicerpf, or [swap a stock one](#swap-the-phones-icons-and-wallpaper).

### The screen

- `x` and `y` run from 0 to 1 across and down the phone's screen. A text size of 0.03 is 30 pixels.
- Your layer is drawn over the game's own screen. A colour that isn't opaque lets that show through.
- To change the screen, record the same layer again with `vh.layer_begin(layer)`. The phone shows it a few milliseconds later.
- One mod at a time has the screen: the last one to call `vh.phone.show`. The other mod's `vh.phone.hide()` then gives false.
- The game doesn't tell your app about the Back button. Take the screen away when the focus moves or the phone closes, as the sample does.

## Swap the phone's icons and wallpaper

These show a picture from a texture dictionary of the game in place of one of the game's UI pictures. For your own picture, first [add the dictionary to the game](lua-game.md#your-own-map-icon-from-a-picture).

| Function | What it does |
|---|---|
| `vh.phone.wallpaper_set(dictionary, texture) -> true, or nil and a reason` | Since 0.27.0. Shows a picture as the phone's wallpaper. false when the picture can't be found. |
| `vh.phone.wallpaper_restore() -> bool` | Since 0.27.0. Gives the phone's own wallpaper back. false when your mod doesn't hold it. |
| `vh.ui_picture_swap(key, dictionary, texture) -> bool` | Since 0.21.0. Shows your picture in place of a UI picture, such as a phone icon or a radio tile. `key` is its name (`"app_icon_default"`) or its 16-digit key as a number. |
| `vh.ui_picture_restore([key]) -> bool` | Since 0.21.0. Gives one of them back, or all of yours with no key. |

- The home screen asks for its pictures as the phone opens, so set yours before that. Close and open the phone to see a change.
- One mod at a time has a picture. It goes back when the mod closes, reloads or is turned off.
- It isn't measured how the game sizes a wallpaper. A small test picture showed in the middle of a plain grey screen.

These are the 14 pictures of the home screen on game build 1.0.2.1, and the app ids that `vh.phone.home_apps()` gives:

| Key | What it is | App id |
|---|---|---|
| `C58E8A5D46542B25` | The wallpaper | |
| `6F2F359F5D2F6DF1` | The icon on the Reminders card | |
| `5C0DC10E0AB7FD04` | The weather icon in the corner, most likely | |
| `F152F2FBAE7E30CE` | The round background of every tile | |
| `CD6D915AFE40B53A` | Text messages | `DE4C1007` |
| `904F71E17BE02FFC` | Contacts | `DAAF4950` |
| `C25D6A6B7CA1E49F` | Camera | `25584DB6` |
| `69DAF42E4BEC0869` | Fitness | `00945AD8` |
| `FBC21C2FEC307055` | Gallery | `1A7E17BC` |
| `2F76EE0DE2C140A5` | Social media | `590C3B27` |
| `7B83E24910C3369E` | News | `6EAF6B7D` |
| `45259314ED0862B0` | Weather | `5E18DE2B` |
| `F697BDD61881D527` | An app whose name isn't known | `C55F9698` |
| `6FC7906F07CE87BA` | Settings | `A4FEB6F7` |

Write a key as `0xC58E8A5D46542B25` in Lua.

## Read the phone

This shows the player's newest text message as a notification:

```lua
vh.page("Phone"):action("Newest message", function()
  local threads = vh.phone.threads()
  local newest = threads and threads[1]
  if not newest or newest.newest == 0 then return vh.notify("No messages") end
  vh.notify(vh.text_label_get(newest.newest) or "That message has no text")
  if newest.unread then vh.log("unread in that thread:", newest.unread) end
end)
```

The home screen:

| Function | What it does |
|---|---|
| `vh.phone.home_apps() -> {id, ...}` | Since 0.26.0. The game's own tiles, without the ones mods added. An id is the joaat of a name such as `"camera"`. |
| `vh.phone.home_status() -> {{id, badge}, ...}` | Since 0.27.0. The same tiles. `badge` is true for one with the red dot. |
| `vh.phone.selected_app() -> id or nil` | Since 0.26.0. The tile that last had focus. It stays that tile while the phone is in one of its apps. |
| `vh.phone.state() -> state` | Since 0.28.1. All of it in one table, see below. |
| `vh.phone.reminders() -> {reminder, ...}` | Since 0.30.0. What the Reminders card showed the last time the phone was open. |

- The first call of any of these starts the looking. Make it when your mod loads. Until the phone has been opened they give `{}` or nil.
- `vh.phone.state()` has `open`, `focused_app`, `focused_slot` (its place in `home_apps`), `focused_kind` (`"stock_app"`, `"mod_app"` or `"none"`) and `generation`, a number that changes when the home screen is built again or a red dot comes or goes.
- A reminder has `source`, `title`, `action`, `kind` (`"text"`, `"social"` or `"news"`), `title_key` and `action_key`. `source` is the id of the message thread, the social media account or the news item. A message thread's reminder has no `action` or `action_key`. `title`, `action` and `kind` are also nil when ViceHook can't tell them, so check before you use one.
- After the looking starts, [the event `phone_select`](lua-timers-and-events.md#events) comes each time the player chooses something on the phone.

Messages and contacts:

| Function | What it does |
|---|---|
| `vh.phone.threads() -> {{thread, messages, newest, unread}, ...}` | Since 0.29.2. The message threads of both leads' phones, newest first. `newest` is a message's key, 0 for an empty thread. |
| `vh.phone.messages(thread) -> {key, ...}` | Since 0.29.2. A thread's message keys, oldest first. A key is a text label, so `vh.text_label_get(key)` gives the text. |
| `vh.phone.message_state(key) -> {read, reply, choice, flags}` | Since 0.29.2. `reply` is `"waiting"`, `"replied"` or `"none"`. `choice` is the answer that was picked, 1 to 3. |
| `vh.phone.contacts() -> {{contact, sims, sim_count}, ...}` | Since 0.29.2. The contacts. `contact` is the joaat of a name, like `vh.joaat("brian")`. `sims` has the first 4 SIMs they are on. |
| `vh.phone.sims() -> {{sim, lead, newest}, ...}` | Since 0.29.2. The SIMs, one for each character's phone. `lead` is the joaat of `"player_jason"` or `"player_lucia"`, or nil. |
| `vh.phone.sim_threads(sim) -> {thread, ...}` | Since 0.29.2. The threads on that SIM's phone, newest first. |

- They only read. No function writes a message or adds a contact.
- They work on game build 1.0.2.1 only, and once the story is loaded. Before that, or on another build, the lists are empty.
- The first call looks through the game's memory, so don't call them every frame.
- An unknown thread, message or SIM gives nil and a reason.
- An older ViceHook gives nil and `"needs a newer ViceHook"` for every function of `vh.phone` it doesn't have.

## Open one of the phone's apps

No function opens an app. The game opens the tile that has focus when the player chooses it, so a mod moves the focus with the pad's controls and chooses. The phone has to be open at its home screen:

```lua
local function press(control)
  for _ = 1, 3 do
    for pad = 0, 2 do vh.native("PAD::SET_CONTROL_VALUE_NEXT_FRAME", pad, vh.joaat(control), 1.0) end
    vh.wait(0)
  end
  vh.wait(400)
end

-- Moves the focus right until the tile has it, then chooses it. false when it never gets focus.
local function open_app(id)
  for _ = 1, 16 do
    if vh.phone.selected_app() == id then
      press("INPUT_GAME_MENU_ACCEPT")
      return true
    end
    press("INPUT_GAME_MENU_RIGHT")
  end
  return false
end

vh.phone.selected_app()  -- starts the looking
vh.hotkey("F13", function()
  if not vh.phone.is_open() then return vh.notify("Open the phone first") end
  vh.after(0, function()
    if not open_app(vh.joaat("camera")) then vh.notify("The camera isn't there") end
  end)
end)
```

## Add a row to the pause menu

Your mod can have a row of its own in the game's pause menu, below Settings, since 0.28.1. When the player picks it, the game's own page opens with your text and a Back button.

```lua
local visits = 0

local id, why = vh.pause.row_add("My mod", "This text is from my mod. Go back to play on.", function()
  visits = visits + 1
  vh.notify("The row was picked " .. visits .. " times")
end)
if not id then vh.log("no pause menu row:", why) end
```

Load the mod before you open the pause menu for the first time in that run of the game. Pause, and the row is under Settings.

<!-- picture: lua-pause-row | the pause menu with the My mod row below Settings, and the page it opens -->

| Function | What it does |
|---|---|
| `vh.pause.row_add(label, text, fn) -> id, or nil and a reason` | Since 0.28.1. Adds a row. `label` is 1 to 127 bytes. `text` is the page's text, up to 511 bytes, or nil. `fn(id)` runs after a pick, and can be nil. |
| `vh.pause.row_remove(id) -> bool` | Since 0.28.1. Takes a row out. |
| `vh.pause.row_state(id) -> state` | Since 0.28.1. `ready`, `in_list`, `focused`, `opened` (how often it was picked) and `page_open`. |
| `vh.pause.row_pass(id, on) -> bool` | Since 0.29.2. With true, a pick opens the game's Settings instead of your page, from the next pick on. `fn` still runs. |

- The game reads the pause menu's layout when it first opens in a run. Add your row when the mod loads.
- `fn` runs after the pause menu closes, not while it is open.
- A mod has at most 2 rows, and there is room for 4 from all mods and plugins.
- Rows go when the mod reloads or is turned off.

## Add a tab to the Settings screen

The game's Settings screen can have a tab with your rows, since 0.29.2. This is not [`vh.settings`](lua-settings-and-files.md), which makes a page in ViceMenu and keeps the values for you.

```lua
local tab, why = vh.settings_tab_add("My mod")
if not tab then return vh.log("no Settings tab:", why) end

vh.settings_row_add(tab, "Say hello", function() vh.notify("Hello") end)
vh.settings_row_add(tab, "Say goodbye", function() vh.notify("Goodbye") end)
```

| Function | What it does |
|---|---|
| `vh.settings_tab_add(label) -> id, or nil and a reason` | Since 0.29.2. A tab after the game's own. `label` is 1 to 63 bytes. |
| `vh.settings_tab_remove(id) -> bool` | Since 0.29.2. Takes the tab and its rows out. |
| `vh.settings_row_add(tab, label, fn) -> id, or nil and a reason` | Since 0.29.2. A row on your tab. `label` is 1 to 63 bytes. `fn(id)` runs after the player picks it, and can be nil. |
| `vh.settings_row_remove(id) -> bool` | Since 0.29.2. Takes one row out. |

- A row is something to pick. It has no switch or slider, and nothing else happens in the game.
- A tab shows the next time the Settings screen opens. A row shows the next time its tab does.
- A mod has at most 2 tabs and 8 rows. There is room for 4 tabs and 16 rows from all mods and plugins.
- They go when the mod reloads or is turned off.

## Open the game's alert page

A full page with a heading, a text and up to 4 buttons, over the game or the pause menu. Since 0.29.2.

```lua
local alert

vh.page("Alert"):action("Ask me", function()
  local why
  alert, why = vh.alert.open("Sell the car?", "You get 500 for it.", {"Sell", "Keep it"})
  if not alert then vh.notify("No page: " .. why) end
end)

vh.on_frame(function()
  local slot = alert and vh.alert.poll(alert)
  if not slot or slot == 0 then return end
  vh.alert.close(alert)
  alert = nil
  vh.notify(slot == 1 and "Sold" or "Kept")
end)
```

| Function | What it does |
|---|---|
| `vh.alert.open(heading, body [, buttons]) -> id, or nil and a reason` | Since 0.29.2. Opens a page. `heading` is 1 to 127 bytes and `body` 1 to 4095, where line breaks are fine. `buttons` has 1 to 4 texts of 1 to 63 bytes. Left out, there is one Back button. |
| `vh.alert.poll(id) -> slot` | Since 0.29.2. The button that was pressed, 1 to 4 in your order (A, B, X and Y on the pad). 0 for none. Reading it clears it. |
| `vh.alert.update(id, heading, body [, buttons]) -> true, or nil and a reason` | Since 0.29.2. Changes the page. A nil `heading` or `buttons` stays as it is. A page that a press closed shows again. |
| `vh.alert.state(id) -> {open, pressed}` | Since 0.29.2. Whether the page shows, and whether a press waits for `vh.alert.poll`. |
| `vh.alert.close(id) -> bool` | Since 0.29.2. Takes the page away and gives its id back. |

- A press closes the page. No function of yours runs then, so ask with `vh.alert.poll` every frame.
- A mod can have 4 pages open or unread, and there are 8 from all mods and plugins.
- Close a page you are done with. When all 8 are in use, the game takes the oldest one that was pressed and read, and its id then gives nil and `"no such page"`.
- Pages go when the mod reloads or is turned off.

## Next

- [HUD pieces](lua-hudkit.md): bars, timers, checklists and questions that are ready to use
- [Draw on the screen](lua-drawing.md) without the game's own look
- [Markers and icons on the map](lua-game.md)
- [The same in C++](cpp-phone-and-hud.md)
