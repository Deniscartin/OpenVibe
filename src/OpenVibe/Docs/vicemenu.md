# ViceMenu: open it, keys, controller, mouse and look

ViceMenu is the GTA VI story mode menu that comes with ViceHook. This page shows how to open it, move around, search, set hotkeys and favourites, and change how it looks.

<!-- picture: vicemenu-main | the main page of ViceMenu open in the game, Left layout, Pink accent, highlight on Player, with the key hints visible -->

![ViceMenu open in the game](../../assets/menu.png)

## Open the menu

Press **F4**. On a controller, hold **RB** and press **d-pad right**. The same keys close it.

If nothing shows up, go through [Troubleshooting](../TROUBLESHOOTING.md).

The first time you open it, it asks "Check for new versions at start?". Pick Yes or No. It asks once per game start until you answer. [What the check does](menu-mods.md#update-check).

## Keys

| What it does | Key | Second key | Controller |
|---|---|---|---|
| Open or close | F4 | none | RB + d-pad right |
| Up | Num 8 | Up arrow | D-pad up |
| Down | Num 2 | Down arrow | D-pad down |
| Change a value, left | Num 4 | Left arrow | D-pad left |
| Change a value, right | Num 6 | Right arrow | D-pad right |
| Select | Num 5 | Enter | A (✕ on a PlayStation pad) |
| Back | Num 0 | Backspace | B (○) |
| Add or remove a favourite | Num * | End | Y (△) |
| Set a hotkey on the row | Num / | Home | none |

Hold an arrow key and it repeats.

While the menu is open, its keys don't reach the game, so Enter won't make you do something in the street. Every other key still does. A menu key you're still holding when you close the menu is kept from the game until you let go. When the menu is closed, only the open key and your hotkeys do anything.

On a controller, the d-pad, A and B are kept from the game while the menu is open. The sticks and Y still reach it. This works for Xbox controllers, and for any controller larp reads through SDL. It doesn't work for a PlayStation controller that the runner reads straight from USB or Bluetooth.

If NumLock is off, the Num keys act as arrows and Num 0 acts as Insert. Insert reloads your plugins, so that isn't what you want. The menu shows a line about it. Turn NumLock on, or use the arrows, Enter and Backspace.

## Change the menu keys

Open **Keys** from the main page. These are its rows:

| Row | What it does |
|---|---|
| Open / close: key | Press select, then the key you want. |
| Open / close, second key: key | A second key for the same thing. It starts empty. |
| Up: key, and Up, second key: key | The same, for moving up. |
| Down: key, and Down, second key: key | Moving down. |
| Left (change): key, and Left (change), second key: key | Changing a value to the left. |
| Right (change): key, and Right (change), second key: key | Changing a value to the right. |
| Select: key, and Select, second key: key | Selecting a row. |
| Back: key, and Back, second key: key | Going back a page. |
| Favourite: key, and Favourite, second key: key | Adding or removing a favourite. |
| Set a hotkey: key, and Set a hotkey, second key: key | Putting a hotkey on the highlighted row. |
| Put the menu keys back to the defaults | Back to the table above. A hotkey that sits on one of those keys is removed. |
| Hotkeys | Your hotkeys. Select one to remove it. |
| Keys in use | Which keys are taken, and by what. |

While it waits for a key, **Esc** cancels. On a controller, B alone cancels. **Delete** clears a second key. The first key can't be cleared, only changed.

These can't be used: mouse buttons, a single controller button, Ctrl, Shift, Alt or Windows alone, Caps Lock, NumLock, Scroll Lock, Pause, Print Screen, the Menu key, Esc, and the two keys ViceHook uses for its [console](console.md) and for reload.

The controller buttons for the menu are fixed.

You can also move ViceHook's own two keys, in [ViceHook.ini](vicehook-ini.md). If you put one on a menu key, that menu key does nothing until you move it off again. RB + d-pad right still opens the menu.

### Keys in use

This page lists the keys that are taken right now. Clashes come first. Then come ViceHook's keys and this runner's, then the keys other runners and VISE mods use. It updates every second while you look at it.

## Mouse

You can use the mouse any time the game gives the menu a pointer.

- The row under the pointer is highlighted. Click to use it.
- On a value, a click goes to the next one. Drag left or right to step through them.
- The wheel scrolls long pages, 3 rows at a time.
- Right click over the menu goes back.

Clicks and the wheel over the menu don't reach the game. With some runners (larp is one) the game hides its pointer. There ViceMenu draws its own, and the camera holds still while the menu is open.

## Search

**Spawn > Search** finds everything, not only vehicles. You need a keyboard to type. Type part of a name and it lists matching menu options first, with their page in brackets, and then vehicles, peds and props.

- Every word you type has to match. Capitals don't matter.
- It looks at the menu's words in your language and in English.
- You can type up to 40 characters: letters, digits, spaces and underscores.
- It shows 200 results at most. If there are more, it says how many. Type more of the name.

An option works right there in the results. You don't have to go to its page.

## Favourites

Press **Num \***, **End** or controller **Y** on an option or a model on the Spawn pages. It goes on the **Favourites** page, the first row of the main page. Press it again to remove it.

Options are listed first and work in place. A row that only opens a page can't be a favourite. You can keep 50 options and 100 models.

## Hotkeys

A hotkey runs a menu row without opening the menu. You start on the keyboard, but the hotkey itself can be a key or controller buttons.

1. Highlight the row.
2. Press **Num /** or **Home**.
3. Press the key you want. You can hold Ctrl, Shift or Alt with it.

For a controller hotkey, do the first two steps on the keyboard. Then hold two or more controller buttons together, for example LB + A. RB + d-pad right is taken, it opens the menu.

| The row is | The hotkey does |
|---|---|
| An on/off option | Flips it, and shows ON or OFF. |
| A list of values | Goes to the next value. |
| A number you step | Takes one step. |
| A page | Opens the menu on that page. |
| Anything else | Runs it. |

The row then shows its keys, like `[Page Up]` or `[Ctrl+R]`. To take a hotkey off, start again on the same row and press **Delete**. **Esc** cancels.

While the menu is closed, the game gets the key too, so pick one that nothing else uses. Page Up, Page Down and F13 to F24 are good ones. [Keys in use](#keys-in-use) shows the ones that are taken. Ctrl+Up is fine, even though Up is a menu key.

**Keys > Hotkeys** lists what you've set. Each hotkey has a **Works** row under it: anywhere, on foot, or in a vehicle. One key can hold two hotkeys if one works on foot and the other in a vehicle.

Hotkeys wait while the menu is open. Holding Shift for another reason doesn't stop a plain key's hotkey.

Models on the Spawn pages can have one too, so one key can spawn your favourite car. These rows can't have a hotkey or be a favourite:

- models on the Change model pages, and saved looks
- scenarios and clips on the Animations page
- saved vehicles and loadouts
- places and interiors on the Teleport page (landmarks can)
- the lists under Every weather type and Time-cycle presets
- missions you can pass on the Story page
- the Keys pages, prop sets, and your mods and zips on the Mods page
- saving or deleting a profile. The "Use" row can.

A [saved position](menu-teleport.md#saved-positions) can have one, so save a place you go to a lot.

If a key is refused, the menu says why: it's already a menu key, or already another row's hotkey.

You can also write hotkeys by hand in [ViceMenu.ini](menu-settings.md#hotkeys).

## What the menu shows

The top has the page title and where you are, like "3 / 12". Under the list is a line or two about the highlighted row, then the keys you can press.

Some rows have a badge:

- **NEW**: added lately.
- **EXPERIMENTAL**: it works in our tests, but it changes something deep, or we don't know all it does. Save first.

Many rows only do something in a vehicle, or only on foot. Most of them tell you when that's why nothing happened.

### Lines you may see

Some rows are only there to tell you something. Selecting them does nothing.

| Line | Where | What it means |
|---|---|---|
| Press a key for: ... | Under the list | The menu waits for a key. "Esc cancels" or "Delete removes it, Esc cancels" is next to it. |
| NumLock is off: the Num keys act as arrows / Turn it on, or use arrows, Enter, Backspace | Under the list | Your number pad keys don't work as menu keys right now. |
| Letters, digits and - (for _); Backspace deletes | Search pages | What you can type. |
| Letters, digits, space, - and _ (Shift: capitals) / Backspace deletes a letter | When you type a name | What you can type. |
| Nothing found | Search pages | No row or model has that in its name. |
| "... more: type more of the name" | Search pages | There are too many hits to show. |
| Select one, then press the new key | Keys | How to change a key. |
| Hold Ctrl, Shift or Alt with the key, or two pad buttons | Keys | What a hotkey can be. |
| On any option, ... sets its hotkey | Keys | The key that starts a hotkey. |
| The pad's buttons are fixed | Keys | You can't change the controller buttons. |
| No hotkeys yet: on any option, ... sets one | Keys > Hotkeys | You have no hotkeys. |
| No plugin or Lua mod has claimed a key | Keys > Keys in use | Your mods use no keys, or don't say which. |
| "... of them share keys with something else" | Keys > Keys in use | That many mods use a key that's already taken. |
| ViceHook and this runner, Other runners and VISE mods | Keys > Keys in use | Headings. Their keys are under them. |
| No saved positions, The garage is empty, No saved loadouts, No saved looks, No sets yet: save one from the prop editor | Those pages | You haven't saved one yet. |
| This page is gone (the mod was reloaded or turned off), or (the plugin was reloaded) | A mod's page | Go back and open it again. |
| The Time mod isn't running: ViceMenu > Lua mods says why | Time | Time is switched off, or it stopped. |
| The story tools know game build 1.0.2.1 only | Story | Your game version isn't one the Story page knows. |
| Open it from the Story page | A mission's page | Pick the mission on Story again. |
| This ViceHook has no ..., or This ViceHook is older than the list of keys in use | Plugins, Updates, Keys in use | Your ViceHook is older than your ViceMenu. [Update both](install.md). |

## Main page

| Row | What's there |
|---|---|
| Favourites | The options and models you marked. |
| Player | [Health, wanted level, running, models, animations, money](menu-player.md). |
| Weapons | [Weapons, ammo, gun modes, loadouts](menu-weapons.md). |
| Vehicle | [Looks, garage, engine power, fly, auto drive](menu-vehicle.md). |
| Spawn | [Vehicles, peds, bodyguards, props, prop editor](menu-spawn.md). |
| Story | [Pass missions, arm missions](menu-garage-story.md#story). |
| Teleport | [Waypoint, saved positions, places, interiors, no-clip](menu-teleport.md). |
| Time | [Hour, clock, game speed](menu-world.md#time). |
| Weather | [Weather, rain, wind, waves, screen looks](menu-world.md#weather). |
| World | [Traffic, pedestrians, police, gravity](menu-world.md#world). |
| Misc | [Speedometer, language, layout, profiles, updates](menu-world.md#misc). |
| Mods | [Install, turn off and remove mods](menu-mods.md). |
| Lua mods | [The pages your Lua mods add](menu-mods.md#lua-mods). |
| Plugins | [The pages your .asi plugins add](menu-mods.md#plugins). |
| Keys | [Menu keys and hotkeys](#change-the-menu-keys). |
| About | Versions, and text for a bug report. |

## About

**About** shows ViceHook's version, the game's build, the runner in use, how many natives and patterns ViceHook found, and where the log is.

| Row | What it does |
|---|---|
| Copy the Discord invite | Puts the invite link on the clipboard. |
| Copy the troubleshooting link | Since 0.31.0. Puts the address of [Troubleshooting](../TROUBLESHOOTING.md) on the clipboard. |
| Copy for bug report | Puts those lines on the clipboard, ready to paste in a [bug report](report-a-bug.md). |

Two more lines are only there to read: "Like ViceMenu? Star ViceHook on GitHub" and "Help and chat:" with the Discord address.

Patterns are how ViceHook finds parts of the game's code that have no native. If one isn't found, the features that need it are off, and `ViceHook.log` says which one. The rest keeps working.

## The look

Three rows on **Misc** change the look:

- **Accent**: Pink, Orange, Teal, Green, Purple or Red. It starts on Pink.
- **Layout**: Left, Right, Centre, Compact or Sidebar. It starts on Left. Left, Right and Centre show 14 rows at a time, Compact 20 and Sidebar 24.
- **Language**: see [languages](menu-settings.md#language).

<!-- picture: vicemenu-layouts | the same main page five times, one per Layout value: Left, Right, Centre, Compact, Sidebar -->

### Your own colours: ViceMenu.theme

Make a text file named `ViceMenu.theme` beside `ViceMenu.asi`. The menu reads it again about a second after you save it, so you can try colours with the game running.

```ini
accent = FF8A00
header = 201008F5
panel = 101010E8
font = 2
banner = mybanner.png
layout = Sidebar
```

Every line is optional.

| Line | What it sets | Default |
|---|---|---|
| `accent` | The highlight colour | `FF3E9AFF` |
| `on_accent` | Text on the highlight | `0E1118FF` |
| `header` | The top bar | `1A1030F5` |
| `panel` | The background | `0E1118E8` |
| `text` | Normal text | `F2F2F7FF` |
| `dim` | Grey text | `9AA0B4FF` |
| `on` | The mark of an option that's on | `2EE6D6FF` |
| `font` | A number: 0 Segoe UI SemiBold, 1 Impact, 2 to 4 Bahnschrift (bold, semibold, light), 5 Georgia. | 0 |
| `banner` | A picture for the top. The file has to sit beside `ViceMenu.asi`, so give the name only. | none |
| `layout` | Left, Right, Centre, Compact or Sidebar, or 1 to 5 | what Misc says |

A colour is `RRGGBB`, or `RRGGBBAA` where the last two digits are how solid it is. A `#` or `0x` in front is fine.

- While the file is there, its colours win over **Misc > Accent**, also for lines you left out.
- **Misc > Layout** still works, unless the file has a `layout` line.
- A line it can't read is skipped, and `ViceHook.log` says how many were.
- Delete the file to go back.

## Next

- [Player options](menu-player.md)
- [Vehicle options](menu-vehicle.md)
- [Spawn vehicles, peds and props](menu-spawn.md)
- [Every setting in ViceMenu.ini](menu-settings.md)
