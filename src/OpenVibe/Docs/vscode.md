# ViceHook in VS Code

ViceHook has an extension for Visual Studio Code. It completes the names of the game's functions (natives), shows the game's log beside your code, and runs Lua in the game while it's running. This page covers installing it, each command, and what to do when it doesn't connect.

<!-- picture: vscode-native-names | VS Code with a Lua mod's main.lua open, `vh.native("PLAYER::` typed and the list of natives showing with one native's result and arguments, and the ViceHook panel with the log at the bottom -->

## Install it

You need VS Code 1.80 or newer. ViceHook 0.21.0 and later have the extension.

1. Download `vicehook-<version>.vsix` from [ViceHook's releases](https://github.com/0x000NULL/vicehook/releases).
2. In VS Code, press Ctrl+Shift+P and pick **Extensions: Install from VSIX...**
3. Pick the file you downloaded.

VS Code doesn't update it by itself. Install the new `.vsix` when you update ViceHook, so the native names match.

## Connect it to the game

The native names work without the game. Everything else goes through ViceHook's [control pipe](control-pipe.md), which is off until you turn it on.

1. Open `ViceHook.ini`, beside `ViceHook.dll`. If it isn't there, [make it](vicehook-ini.md#make-the-file).
2. Add these lines, or change `on` if the section is already there:

```ini
[pipe]
on = 1
```

3. Start the game again and load into story mode.
4. In VS Code, press Ctrl+Shift+P, pick **ViceHook: Console line** and type `where`.

The ViceHook panel opens and shows the mods folder and the log's path. If it does, the rest works too.

VS Code has to run on the same PC as the game, under the same Windows user.

## The commands

Press Ctrl+Shift+P and type `ViceHook` to see them.

| Command | What it does |
|---|---|
| **ViceHook: Show the game's log** | Prints each new line of `ViceHook.log` in the ViceHook panel. It starts from now, so older lines aren't there |
| **ViceHook: Run this Lua in the game** | Runs the selected text, or the whole file when nothing is selected |
| **ViceHook: Console line** | Runs one line in [the console](console.md), such as `money` or `GET_ENTITY_COORDS me false`, and shows the answer |
| **ViceHook: Reload the plugins** | Loads every plugin again, the same as Insert in the game |
| **ViceHook: New Lua mod** | Makes a Lua mod in the mods folder and opens it |
| **ViceHook: New JavaScript script** | Makes a `.js` script in the mods folder and opens it |

The extension sets no keys. To give a command one, open **Preferences: Open Keyboard Shortcuts** and search for `ViceHook`.

### Run this Lua in the game

It asks for a mod's id first.

- Leave it empty to run the code by itself, in a new sandbox. Nothing is left over afterwards.
- Type the id of a mod that is loaded to run it inside that mod. Your code sees the mod's global variables, so you can print one or change it.

The panel shows what the code printed and returned. To try it, put this in a file and run it:

```lua
local me = vh.native("PLAYER::PLAYER_PED_ID")
local at = vh.native("ENTITY::GET_ENTITY_COORDS", me, true)
print(at.x, at.y, at.z)
```

One run can be about 3,000 characters of plain text. A longer file gets `a line is at most 4096 bytes`. Select the part you want instead, or save the file as a mod.

### New Lua mod and New JavaScript script

They ask for a name. If the game is running, they use its mods folder. If not, they ask you for the folder with `ViceHook.dll` in it.

A Lua mod named "My mod" becomes `scripts\my-mod\main.lua` and `scripts\my-mod\manifest.ini`. If the game is running, the plugins reload and the mod starts at once. A script becomes `js\my-mod.js`, and it needs `ViceJS.asi` ([JavaScript and TypeScript](../javascript.md)). Neither one writes over a file that is already there.

These have no tests with them. If you want the whole template with tests and packaging, use [`vh new`](../vh.md).

## Native names

Type `vh.native("` in a `.lua`, `.js` or `.ts` file. A list opens, and it gets shorter as you type. You can type the start of the full name (`ENTITY::GET_ENT`), the start of the name without the part before `::` (`GET_ENT`), or three or more letters from anywhere in it.

Each native shows what it returns, the arguments it takes, its id, and how sure its name is. [Native names](../NATIVE-NAMES.md) says what those words mean.

## The `vh` functions too

The extension only knows natives. For the rest of the `vh` functions in Lua, add the Lua extension by sumneko (Lua Language Server) and give it ViceHook's list:

1. Open your mod's folder in VS Code. A mod made with `vh new` or from the [template](https://github.com/0x000NULL/vicehook-lua-template) has `tools\vh.d.lua` in it.
2. Make a file named `.vscode\settings.json` in that folder with this in it:

```json
{
  "Lua.runtime.version": "Lua 5.4",
  "Lua.workspace.library": ["tools"]
}
```

Then `vh.` completes, and a wrong argument is underlined.

For TypeScript, `SDK\js\vh.d.ts` in the release zip does the same. [JavaScript and TypeScript](../javascript.md) says how to use it.

## Save to load a change

You don't need a command for this. A Lua mod and a `.js` script load again when you save them, and the log says when. Keep **Show the game's log** open and you see any error right after you save.

A plugin in C++ or Rust has to be built first. Copy the new one into the mods folder, then run **Reload the plugins**. The game can stay open. [Hot reload](hot-reload.md) has the details.

## When it doesn't work

| It says | What to do |
|---|---|
| `the game isn't running with ViceHook, or ViceHook.ini has no [pipe] on = 1` | Start the game, or turn on the pipe and start it again |
| `not run: no script ran it within 10 s (the pause menu holds them)` | Close the pause menu, or wait for the loading screen to end |
| `no answer from the game in 15 s` | The game is stuck or still loading. Try again when it moves |
| `lua: no Lua host answered within 5 s (ViceLua.asi, or ViceMenu.asi with Lua mods on)` | Install ViceMenu and turn on Lua mods, or add `ViceLua.asi` |
| `no Lua mod my-mod is running` | Check the mod's id in **Mods** in ViceMenu. A mod that stopped on an error isn't running |
| `scripts\my-mod\main.lua is already there` | Pick another name |

Only one program can use the pipe at a time. The extension tries for 3 seconds when it's busy.
