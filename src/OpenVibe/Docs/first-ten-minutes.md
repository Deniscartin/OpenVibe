# Your first ten minutes

From a fresh install to a car, a mod and a save you can go back to. You need ViceHook with ViceMenu, so do [Install ViceHook](install.md) first and type `v` when it asks for the menu.

## 1. Copy your save

Mods can change your story, and the game saves by itself. So make a copy first.

1. Close the game.
2. Find your launcher's save folder. VIctory and its forks keep saves in `%LOCALAPPDATA%\victory\data`. Paste that in File Explorer's address bar and press Enter. For the others, look in the launcher's own help.
3. Copy the whole folder somewhere else, like your Documents folder.

To go back, close the game, rename the save folder (`data-old`, for example) and put your copy in its place, with the old name.

Since 0.31.0, ViceHook also [copies your saves](files-and-logs.md#copies-of-your-saves) each time it starts, and keeps the last 10. Still make this first copy yourself, before ViceHook runs.

## 2. Start the game and open the menu

1. Start the game with your launcher, like you always do.
2. Load your story and wait until you can walk around.
3. Press **F4**. On a pad, hold **RB** and press **d-pad right**.

The first time, it asks **Check for new versions at start?** Yes means it asks GitHub once per start if there's a newer ViceHook. It works fine with No too.

![ViceMenu's main page](../../assets/menu.png)

If F4 does nothing, look at [the log](#6-know-where-the-log-is) first.

## 3. Move around in it

| To do this | Keyboard | Pad |
|---|---|---|
| Open or close the menu | F4 | RB + d-pad right |
| Move up and down | Up and Down, or Num 8 and Num 2 | d-pad up and down |
| Change a value | Left and Right, or Num 4 and Num 6 | d-pad left and right |
| Pick | Enter or Num 5 | A |
| Go back | Backspace or Num 0 | B |

The mouse works too. Click an item to pick it, use the wheel to scroll, and right-click to go back.

If you use the number pad, keep NumLock on. With it off, Num 0 is Insert, and that's ViceHook's key to reload plugins.

## 4. Try three things

1. **Don't die.** Open **Player** and pick **God mode**. Pick it again to turn it off.
2. **Get a car.** Go back, open **Spawn**, then **Vehicles**. Pick a group and then a car. You're put in the driver's seat.
3. **Change the day.** Go back to the main page and open **Time** or **Weather**.

If you find something you'll use a lot, press **Num \*** on it (or **End**, or **Y** on a pad). It goes on the **Favourites** page. Press **Num /** or **Home** to give it its own key.

[ViceMenu](vicemenu.md) has the rest of the pages.

## 5. Add your first mod

Garage is a mod that keeps your cars with every part on them.

1. Go to <https://github.com/0x000NULL/vicehook/releases/latest>. Under **Assets**, download the zip that starts with `garage`. Leave it in your Downloads folder, and don't extract it.
2. In the game, press F4 and open **Mods**, then **Install from a zip**.
3. Pick the line with your file's name, like **Install garage-1.2.0.zip**. You don't have to restart the game.
4. Get in a car. Open **Lua mods**, then **Garage**, and pick **Save this vehicle**. Type a name and press Enter.
5. Get out and walk away. Open **Garage** again, pick your car, then **Spawn**. There it is!

[Add mods](add-mods.md) has the other kinds of mods and how to take one off.

## 6. Know where the log is

ViceHook writes down what it does in `ViceHook.log`. It's in your launcher's mods folder, next to `ViceHook.dll`. For VIctory that's `%LOCALAPPDATA%\victory\mods\ViceHook.log`. [Launchers](launchers.md) has the folder for the others.

Open it with Notepad. A good start has a line that begins with:

```text
ready: console key
```

- **There's no log file.** The launcher didn't load ViceHook. Check the mods folder and how to turn mods on in [Launchers](launchers.md).
- **The log says `stays off`.** The words before that say why.
- **The log says `ready` but there's no menu.** Check that `ViceMenu.asi` is in the same folder. If you pressed Enter in the installer, you have Kerosene, and its key can be different. See [which menu](install.md#which-menu-to-pick).

[Troubleshooting](../TROUBLESHOOTING.md) goes through each problem, and [Files and logs](files-and-logs.md) says what's in every file.

## Next

- [Add mods](add-mods.md)
- [ViceMenu, page by page](vicemenu.md)
- [Make your first Lua mod](first-lua-mod.md)
- [What ViceHook can't do](limits.md)
