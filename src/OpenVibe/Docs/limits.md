# Limits and known problems

What ViceHook can't do, so you don't lose time looking for a setting that isn't there.

## Story mode only

ViceHook only works offline, in story mode. If it finds BattlEye or EasyAntiCheat in the game, it does nothing and `ViceHook.log` says so. If one starts later, ViceHook stops. There's no setting to change that, and there won't be one.

## One version of the game

ViceHook is made for the Xbox Series build 1.0.2.1 of the game, run on a PC with [one of these launchers](launchers.md).

It may start on another version. The log then says `UNKNOWN build`. The menu and plain game functions can still work. Everything tied to that one version stays off, like spawning, giving weapons, apps on the phone and the story tools. The log names each one. We tested that by making ViceHook believe it had another version, not with a real other version, because there isn't one yet.

If the game gets an update, wait for a ViceHook release that names it.

## Your save

- The game saves by itself, also with mods on. Money, weapons you gave yourself and missions you skipped can end up in your save. [Copy your save first](first-ten-minutes.md#1-copy-your-save).
- Since 0.31.0, ViceHook keeps [copies of your saves](files-and-logs.md#copies-of-your-saves), one from each of the last 10 starts that had something new.
- A mission you pass from the **Story** page can't be undone.
- Cars and people you spawned are gone when you close the game. A switch you left on in ViceMenu, like god mode, is on again the next time you start.
- ViceMenu can warn you when a save starts with mods on. It doesn't see a save you make from the pause menu.
- Since 0.32.0, the pause menu's **Save** is refused while you're another model. We tested that offline only, so change back before you save.

## One of each

- Only one ViceHook runs in a game. A second `ViceHook.dll` stays off, and the log names it.
- Use one menu at a time if you can. Two menus can want the same keys.
- Two mods that change the same thing work against each other. The last one wins, and ViceHook can't tell which one you wanted.

## Mods that change game files

- Close the game first. They can't go in while it runs.
- The installer wants 40 GB of free space for the ones that change the game's archives, because it may have to build a big game file again.
- They need `vicerpf_mods.dll` in the mods folder for as long as they're installed.
- Up to 0.30.0, the installer can't put in many of the packages with a `vicerpf-mod.json`. It stops when one makes a game file bigger or smaller, adds a new one, or changes the same file as another mod, for example. From 0.31.0 it carries on. Use the `install.bat` from the new zip, because `install.bat -Update` doesn't replace the installer itself.

## What a mod can do to your PC

- Lua, Luau and JavaScript mods run in a closed space. They can't start programs or open files outside their own folders.
- An `.asi` file or a C# mod can do anything a program can. ViceHook doesn't check if it's safe. Only use ones from people you trust.

## Controllers

- Under darner, a PlayStation pad in the **DualSense (Native)** mode, or with the **Gamepad** mode's Sony fallback, isn't tested with the menu. The game can get the same button presses while the menu is open. The keyboard works.
- The menu's controller buttons can't be changed.

## The picture

- A recording of only the game doesn't show the menu, unless you set [`in_frame=1`](vicehook-ini.md#overlay).
- On a Mac the menu often can't be drawn yet. See [Linux and Mac](linux-mac.md#mac).

## Mods that come with ViceHook

- **Garage** keeps a car with its parts and paint. It can't keep damage, dirt or fuel.
- **VISE scripts:** each one gets 16 MB of memory, and not every VISE function is there. [This page](../luau.md) has the list.

## Known problems

- Up to 0.31.0, after a teleport to your waypoint you can stand about 4 m above the ground at some spots. In our tests it was one street, on one PC. A car you spawn in the first seconds after a teleport can sink into the ground or disappear. Wait until the street has loaded.
- In one of 10 test starts the screen stayed black for about 34 seconds. It's usually 3 to 7. Give it a minute before you close the game.
- The game can lose the graphics device and close. We saw it with the map or another pause menu page open, during the menu's self-test and while playing. It has also happened in the game without ViceHook. We don't know the cause yet. The [release notes](https://github.com/0x000NULL/vicehook/releases) say more.
- With `install.bat -Menu Kerosene`, two menus can stay on if copying Kerosene fails part way. Run `install.bat -Menu Kerosene` again.

We don't know the cause of the first two yet. If you see one of those, [tell us](report-a-bug.md) where you were and what you did.

The [release notes](https://github.com/0x000NULL/vicehook/releases) have the known problems of each version.
