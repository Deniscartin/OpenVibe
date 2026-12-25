# What runs on ViceHook, and what ViceHook runs on

This page says which mods ViceHook loads, which game build and launchers it works with, and how it gets along with other script hooks. The [compatibility list](../COMPAT.md) has every test behind it, with dates and logs.

## The game

ViceHook supports one game build, Xbox Series 1.0.2.1, story mode only. On another build natives may still work. What depends on that build's layout stays off, and `ViceHook.log` says so.

It starts with an Xbox compatibility layer that loads mods, such as VIctory, larp or VODKA. [ViceHook with your launcher](launchers.md) says which ones we've tested and where the files go. For Linux and Mac see [ViceHook on Linux and Mac](linux-mac.md).

## Mods it loads

| Kind of mod | Where it goes | What runs it |
|---|---|---|
| ViceHook plugin, `.asi` | `mods\` | ViceHook |
| Lua mod, a folder with `main.lua` | `mods\scripts\<id>\` | `ViceMenu.asi`, or `ViceLua.asi` without ViceMenu |
| C# script, `.cs` | `mods\dotnet\scripts\` | `ViceHook.NET.asi`, a separate download |
| JavaScript, `.js` | `mods\js\` | `ViceJS.asi` |
| ScriptHook VI plugin, `.asi` | `mods\` | ViceHook |
| VISE plugin, `.asi` | `mods\` | ViceHook |
| VISE Luau script, `.luau` | `mods\scripts\` | `ViceLuau.asi` |
| VISE package, a folder with `vise.mod.json` | `mods\packages\<id>\` | ViceHook, and `ViceLuau.asi` for its Luau part |
| gta6-mod-sdk mod, `.dll` | `mods\gta6-mod-sdk\` | `ViceModSdk.asi` |

`mods\` is the folder that has `ViceHook.dll` in it.

A mod made for another hook gets what that hook's own interface gives it, and a few things don't work there. [Move a mod to ViceHook](porting.md#what-a-mod-that-runs-as-it-is-doesnt-get) lists them. For Luau, see [what isn't there yet](../luau.md#what-isnt-here-yet).

### Limits for these mods

| Kind | Interface it answers | Most at once |
|---|---|---|
| ScriptHook VI | ABI 1.14 | 16 plugins, 64 scripts |
| VISE plugins | ABI 1.8 | 16 plugins, 64 scripts |

A mod's own launcher, installer or helper program isn't part of what ViceHook runs. If the mod needs one, it's up to that program.

## Mods it doesn't load

- Menyoo DX12 plugins and `.ms` macros, gta6master scripts and VIper mods. They need [a port](porting.md#pick-the-guide).
- A plugin named `.dll`. ViceHook loads `.asi` files.
- Mods for GTA V or older games.
- Anything for online play.

A replaced game file or an `.rpf` isn't a script mod. [Add mods](add-mods.md) says how those go in.

## Next to another script hook or menu

ViceMenu was tested next to VISE, a ScriptHook VI build, Menyoo DX12 and GrandTheftMenu, one at a time. It opened and worked with each. GrandTheftMenu turns itself off when ViceHook is there.

You don't need the other hook to run its plugins here. If you run both, two menus can answer the same key. Change one of them.

ViceHook's installer can replace one file you may have from another project: its own build of `ViceHook.dll`. It copies the old one to `ViceHook-backup` first. It leaves VISE's own `ViceHook.dll` and the one Leonida Undead needs as they are. [Install ViceHook](../INSTALL.md#when-theres-already-a-vicehookdll) has the details.

## Check a mod yourself

1. Put it in alone, next to ViceHook.
2. Start the game on a copy of your save and wait until you're in the world.
3. Read `ViceHook.log`. It names each plugin as it loads, or says why one didn't. A plugin that faults is named too.
4. Type `perf` in [the console](console.md#perf) to see what it costs each frame.

If it doesn't work, [report it](report-a-bug.md) with the log.
