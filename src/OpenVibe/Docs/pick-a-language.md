# Which language to write a mod in

ViceHook runs mods in Lua, C++, Rust, C, Zig, C#, JavaScript, TypeScript and Luau. This page says which one to use for what you want to make.

If you don't know yet, use Lua. You need no compiler, a saved file runs again by itself, and it does most of what a mod needs. Start with [your first Lua mod](first-lua-mod.md).

## Pick one

| You want to | Use |
|---|---|
| Make your first mod | Lua |
| Add a page to ViceMenu, a HUD, a hotkey, a spawner, a trainer option | Lua |
| Hook a function of the game, read its memory, or run your own threads | C++ or Rust |
| Bring over a Script Hook V plugin | C++ |
| Write a script in the language you know from GTA V's .NET scripts | C# |
| Write a small script and get an editor that knows every native | TypeScript or JavaScript |
| Run a `.luau` script you already have | Luau |

## What each one needs

| Language | Runs through | You put | Where | Build step | First release |
|---|---|---|---|---|---|
| Lua | `ViceMenu.asi`, or `ViceLua.asi` without ViceMenu | a folder with `main.lua` | `mods\scripts\<id>\` | none | 0.9.0 |
| C++ | ViceHook itself | an `.asi` file | `mods\` | Visual Studio 2022 | 0.1.0 |
| Rust | ViceHook itself | an `.asi` file | `mods\` | Rust | 0.20.0 |
| C and Zig | ViceHook itself | an `.asi` file | `mods\` | a C11 compiler, or Zig 0.17.1 | 0.20.0 |
| C# | `ViceHook.NET.asi`, in a zip of its own | a `.cs` file | `mods\dotnet\scripts\` | none, but the player needs the .NET 8 runtime (x64) | 0.19.0 |
| JavaScript | `ViceJS.asi` | a `.js` file | `mods\js\` | none | 0.19.0 |
| TypeScript | `ViceJS.asi` | the `.js` file `tsc` makes | `mods\js\` | `tsc` | 0.19.0 |
| Luau | `ViceLuau.asi` | a `.luau` file | `mods\scripts\` | none | 0.17.0 |

`mods\` is the folder that has `ViceHook.dll` in it. [Launchers](launchers.md) says where that is for yours.

## What each one can do

| | Lua | C++, Rust, C, Zig | C# | JavaScript | Luau |
|---|---|---|---|---|---|
| Call natives | yes | yes | yes | yes | yes |
| Draw on the screen | yes | yes | not in its API | no | yes |
| Pages in ViceMenu | yes | yes | not in its API | no | no |
| Phone, HUD, sound and map functions | yes | yes | through natives only | through natives only | some |
| Hooks and writing memory | no | yes | not in its API | no | no |
| Files and settings of its own | its own folder only | anything Windows allows | anything .NET allows | no | its own storage only |
| Runs again when you save it | yes | when you press Insert | yes | yes | yes |
| Test it without the game | yes | yes, with vhsim | no | a syntax check | no |

A C++ plugin or a C# script can do whatever a program on the PC can do. Lua, JavaScript and Luau scripts can't start programs. That's one more reason to give people a Lua mod when it's enough: they trust it sooner.

## Lua

Lua mods get the `vh` table: menus, keys, drawing, settings, timers, phone tiles, spawning, sound and every native by name. The template has a stand-in game, so you can test a mod on a PC that doesn't have GTA VI.

Start with [your first Lua mod](first-lua-mod.md), or take working code from the [cookbook](../cookbook.md).

What Lua can't do: hook a function, write memory, or load a DLL.

## C++

A C++ plugin is a DLL with the ending `.asi`. It calls the functions in `main.h` and the natives in `natives.h`. It can do everything ViceHook can.

A bad pointer in a C++ plugin can crash the game. ViceHook catches a fault on the script thread and stops that plugin, but not one on a thread you made yourself.

Start with [your first C++ plugin](first-plugin.md).

## Rust, C and Zig

These make the same kind of `.asi` as C++. The Rust crate has every native with its types, and `vicehook::sys` has every function in `main.h`. A panic is caught and logged, and only that script stops. C and Zig use `main.h` directly and call natives by number, because `natives.h` is C++.

Read [Rust, C and Zig plugins](../rust.md).

## C#

You drop a `.cs` file in a folder and it's compiled when the game starts, and again when you save it. A class that derives from `Script` gets a `Tick` every frame.

There is no `Wait` in a `Tick`. A `Tick` that takes over 5 seconds stops all the C# scripts until you reload the plugins.

The people who use your script need `ViceHook-dotnet-<version>-x64.zip` and the .NET 8 runtime as well as ViceHook. Read [C# scripts](../csharp.md).

## JavaScript and TypeScript

You drop a `.js` file in `mods\js\`. `vh.d.ts` gives your editor every native with its argument types, so `tsc` finds a wrong argument before the game runs.

The script API is small: natives, ticks, keys, spawning a vehicle, a log line and a message. There is no `import` between files. Read [JavaScript and TypeScript scripts](../javascript.md).

## Luau

`ViceLuau.asi` is there to run `.luau` scripts that were written for VISE. For a new script, use Lua. It has more functions here and it can add pages to ViceMenu.

Read [VISE's Luau scripts on ViceHook](../luau.md) for what works and what doesn't.

## Use two together

A package can hold a plugin and a Lua mod. The plugin does the part that needs C++, and the Lua mod has the menu and the settings. They can talk through [events](cpp-events-and-storage.md): one side sends a line of text, the other gets it. The [phone app example](../../examples/phone-app) is a package with both parts. [Package and share](package-and-share.md) says how to put them in one zip.
