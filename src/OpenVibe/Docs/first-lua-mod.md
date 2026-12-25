# Your first Lua mod

This page takes you from an empty folder to a mod with a menu page, a button, a hotkey and text on the screen. You don't need to have written a mod before, and you don't need to install anything but ViceHook and ViceMenu.

You write the mod in a text file. Notepad works. You can do every step while the game runs, because ViceMenu loads the file again each time you save it.

## Before you start

1. Install ViceHook and ViceMenu, if you haven't: [Install ViceHook](install.md).
2. Start the game and load your story save.
3. Press F4. ViceMenu opens. The up and down arrows move, Enter picks, Backspace goes back and F4 closes it.
4. Find the folder on your PC that has `ViceMenu.asi` in it. This page calls it the mods folder. [Launchers](launchers.md) says where it is for yours.

## 1. Make the folder

Every Lua mod is a folder with a file named `main.lua` in it.

1. In the mods folder, open the folder `scripts`. If there is none, make it.
2. In `scripts`, make a folder named `my-first-mod`.
3. In `my-first-mod`, make a text file named `main.lua`.

Windows hides the end of file names, so Notepad can leave you with `main.lua.txt`. In File Explorer, turn on View > Show > File name extensions and check that the name is `main.lua`.

You now have this:

```text
mods folder\
  ViceHook.dll
  ViceMenu.asi
  scripts\
    my-first-mod\
      main.lua
```

## 2. A page with a button

Put this in `main.lua` and save it:

```lua
local page = vh.page("My first mod")

page:action("Say hello", function()
  vh.notify("Hello from my mod!")
end)
```

The game has not seen this folder yet, so tell it to look. In ViceMenu, go to Main > Lua mods and pick **Reload Lua mods**.

You should see a message like "Lua mods: 2 of 2 running", which also counts the Time mod that comes with ViceMenu, and a new row `my-first-mod` on the Lua mods page. Open it. Your page has one item, **Say hello**. Pick it and the message "Hello from my mod!" shows.

<!-- picture: first-lua-mod-page | ViceMenu open on the page "My first mod" with the item "Say hello", and the message "Hello from my mod!" on the screen. Setup: step 2 of this page -->

What the lines do:

- `vh.page("My first mod")` makes a menu page. `vh` is the table with everything ViceHook gives a Lua mod.
- `page:action("Say hello", function() ... end)` adds an item. The code between `function()` and `end` runs each time you pick it.
- `vh.notify(...)` shows a message.

## 3. Change it while the game runs

Change `Hello from my mod!` to something else and save the file. Within a second ViceMenu loads your mod again. Go back into your page and pick **Say hello**: it shows the new text.

You only need **Reload Lua mods** when you add a new folder. After that, saving is enough.

Now make a mistake on purpose. Take out the last `end)` and save. A message says that the edit did not load and that the last good version keeps running. It also gives the line. Put `end)` back and save.

## 4. A button that does something in the game

The game has thousands of functions of its own, called natives. `vh.native` calls one by its name. This version adds a button that repairs the car you're in:

```lua
local page = vh.page("My first mod")

page:action("Say hello", function()
  vh.notify("Hello from my mod!")
end)

local function repair()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local car = vh.native("PED::GET_VEHICLE_PED_IS_USING", me, false)
  if not car then
    vh.notify("Get in a car first")
    return
  end
  vh.native("VEHICLE::SET_VEHICLE_FIXED", car)
  vh.native("VEHICLE::SET_VEHICLE_DIRT_LEVEL", car, 0.0)
  vh.notify("Repaired")
end

page:action("Repair my car", repair)
```

Save it, get in a car, drive it into a wall and pick **Repair my car**. The dents and the dirt go. On foot you get "Get in a car first".

- `PLAYER_PED_ID` gives the person you play.
- `GET_VEHICLE_PED_IS_USING` gives the vehicle they're in, or `nil` when they're on foot. `nil` is Lua's word for nothing, so the code checks for it before it uses `car`.

## 5. A hotkey

Add this line at the end of the file and save:

```lua part
vh.hotkey("PAGEUP", repair)
```

Close the menu and press Page Up in a car. It repairs the car without the menu. A hotkey only runs while the menu is closed.

Pick a key that nothing else uses. Page Up, Page Down and F13 to F24 are mostly free. Main > Keys > Keys in use shows what other mods took. [Keys and frames](lua-keys-and-frames.md) has all the key names.

## 6. Something on the screen

To draw, you give `vh.on_frame` a function. It runs once for every picture the game shows, and what it draws stays for that one picture. Here is the whole mod, with a speedometer and an ON/OFF item for it:

```lua
local page = vh.page("My first mod")
local showSpeed = true

page:action("Say hello", function()
  vh.notify("Hello from my mod!")
end)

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
  vh.native("VEHICLE::SET_VEHICLE_DIRT_LEVEL", car, 0.0)
  vh.notify("Repaired")
end

page:action("Repair my car", repair)
page:toggle("Show the speed", showSpeed, function(on)
  showSpeed = on
end)

vh.hotkey("PAGEUP", repair)

vh.on_frame(function()
  if not showSpeed then return end
  local text = "On foot"
  local car = myCar()
  if car then
    local speed = vh.native("ENTITY::GET_ENTITY_SPEED", car)  -- metres per second
    text = string.format("%d km/h", math.floor(speed * 3.6 + 0.5))
  end
  vh.draw.rect(0.42, 0.90, 0.16, 0.06, 0x000000A0)
  vh.draw.text(text, 0.50, 0.915, 0.03, 0xFFFFFFFF, 1)
end)
```

You should see a dark box at the bottom of the screen that says "On foot". Get in a car and it shows the speed.

<!-- picture: first-lua-mod-speed | The game with the box from step 6 at the bottom middle showing a speed, the player driving. Setup: step 6 of this page, menu closed -->

- Places on the screen go from 0 to 1. `0.50` is the middle, `0.90` is near the bottom.
- `0x000000A0` is a colour: two digits each for red, green, blue and how solid it is. This one is black you can see through. `0xFFFFFFFF` is solid white.
- The last `1` puts the middle of the text at `0.50`.

## 7. Give it a name

Make a second text file next to `main.lua`, named `manifest.ini`:

```ini
name = My first mod
version = 1.0.0
author = Your name
min_vicehook = 0.12.0
```

ViceMenu reads it when the mod loads. Only a saved `.lua` file makes it load by itself, so pick **Reload Lua mods** this time. The row on the Lua mods page now says `My first mod 1.0.0`.

`min_vicehook` is the oldest ViceHook your mod works on. An older one doesn't run the mod and says why. Drawing needs 0.12.0.

## When it doesn't show

| What you see | What to do |
|---|---|
| F4 opens nothing | ViceMenu isn't running. Go through [Install ViceHook](install.md) again. |
| Your mod isn't on the Lua mods page | The folder is in the wrong place, or the file isn't named `main.lua`. The path must be `scripts\my-first-mod\main.lua`, with `scripts` next to `ViceMenu.asi`. Then pick **Reload Lua mods**. |
| The row says `off` | The code has an error. The row and the message give the reason. Fix it and save. |
| "the edit did not load" | The same, but an older version still runs. Read the line number in the message. |
| The row says `running, no page` | The file loaded but made no page. Check that you saved it. |
| The button is there but nothing happens | Open `ViceHook.log` in the mods folder and look at the last lines. An error names your file and the line, like `my-first-mod/main.lua:12`. |
| Page Up does nothing | Close the menu first. Then look at Main > Keys > Keys in use. |
| No box on the screen | Check that **Show the speed** is on. Then look for an error in `ViceHook.log`. |

An error only turns off the mod that had it. The game and your other mods go on.

To see values while you work, put `vh.log("speed", speed)` in the code. It writes a line to `ViceHook.log`.

## Next

- [Lua mods: folder, manifest and limits](lua-basics.md) has the rules every mod lives by.
- [Menu pages](lua-menu.md) has choices, links, settings pages and typed text.
- [Drawing](lua-drawing.md) has pictures, shapes and fonts.
- [Test a mod without the game](test-a-mod.md) runs your mod on your PC in a second.
- [The cookbook](../cookbook.md) has short mods to copy from.
- [Package and share](package-and-share.md) makes the zip that other people install.
