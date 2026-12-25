# Reload plugins while the game runs

Change a plugin, build it, press Insert, and the new one runs. You don't restart the game. This page says how, and what a reload keeps and takes away.

Lua mods don't need this. A [Lua mod](first-lua-mod.md) loads again by itself when you save it.

## Reload

1. Build your plugin and copy the `.asi` over the old one in the mods folder. ViceHook runs a copy, so the file isn't locked.
2. Press Insert in the game, or type `reload` in the [console](console.md).

Every plugin is unloaded and loaded again, not only yours. A message says `Plugins reloaded: N unloaded, M loaded`. New files in the folder load too, and ones you took out are gone.

You can move the key off Insert with `reload_key` in [`ViceHook.ini`](vicehook-ini.md).

## Build straight into the mods folder

To skip the copy, let CMake put the file there. Add this at the end of `CMakeLists.txt`, with your own path:

```text
set_target_properties(MyPlugin PROPERTIES RUNTIME_OUTPUT_DIRECTORY_RELEASE "C:/path/to/mods")
```

Then it's one command and one key:

```bat
cmake --build build --config Release
```

## Clean up what you spawned

A reload doesn't undo what your plugin did in the game. A car it spawned stays, and a setting it changed stays changed. Give `unloadHandlerRegister` a function that puts things back. This plugin freezes the player's car on K and always lets it go before a reload:

```cpp
#include <atomic>

#include "natives.h"

static std::atomic<bool> g_toggle{false};
static Vehicle g_frozen;

static void onKey(DWORD key, WORD, BYTE, BOOL, BOOL, BOOL wasDown, BOOL isUp) {
    if (key == 'K' && !wasDown && !isUp) g_toggle = true;
}

static void letGo() {
    if (g_frozen.valid() && ENTITY::DOES_ENTITY_EXIST(g_frozen)) ENTITY::FREEZE_ENTITY_POSITION(g_frozen, FALSE);
    g_frozen = Vehicle{};
}

static void scriptMain() {
    showNotification("Freeze plugin loaded: K in a car");
    for (;;) {
        if (g_toggle.exchange(false)) {
            if (g_frozen.valid()) {
                letGo();
            } else {
                g_frozen = PED::GET_VEHICLE_PED_IS_USING(PLAYER::PLAYER_PED_ID(), FALSE);
                if (g_frozen.valid()) ENTITY::FREEZE_ENTITY_POSITION(g_frozen, TRUE);
            }
        }
        WAIT(0);
    }
}

BOOL APIENTRY DllMain(HMODULE module, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) {
        unloadHandlerRegister(module, letGo);  // runs just before a reload
        keyboardHandlerRegister(onKey);
        scriptRegister(module, scriptMain);
    } else if (reason == DLL_PROCESS_DETACH) {
        keyboardHandlerUnregister(onKey);
        scriptUnregister(module);
    }
    return TRUE;
}
```

The handler runs on the script thread, so natives work in it. It can't wait: `WAIT` returns at once there, and functions that wait, such as `spawnVehicle` and `giveWeapon`, are refused. It has to finish within a few milliseconds. It doesn't run when the game closes, and it doesn't run for a plugin that something else loaded. Since 0.10.0.

## What happens in a reload

1. The unload handlers run.
2. Every script ends where it stands, at its last `WAIT`. Destructors of local variables in `scriptMain` don't run.
3. ViceHook takes back what the plugins gave it. The list is below.
4. Each plugin's `DllMain` gets `DLL_PROCESS_DETACH` and the DLL is unloaded.
5. The files in the mods folder are loaded again, as [at the start](asi-mods.md#what-happens-to-each-file).

## What ViceHook takes back for you

- key handlers, claimed keys and pad buttons
- event handlers and native watchers
- menu pages, pause menu rows and settings
- hooks made with `hookInstall`
- drawing callbacks, textures and replaced game textures
- changed texts, phone tiles, map markers, sounds, shop and weapon wheel items
- changed prices, awards, item info, pictures, weapon stats and handling
- bone poses, a held camera, timecycle values and changed wanted level (heat) values

## What it doesn't

| Left behind | What to do |
|---|---|
| Cars, people and props you spawned | Delete them in an unload handler |
| Anything you changed with a native | Put it back in an unload handler |
| Memory you wrote yourself | Write the old value back in an unload handler |
| Threads you started | Stop them in `DLL_PROCESS_DETACH`. A thread that still runs when the DLL is gone crashes the game |
| Your plugin's own variables | They start from zero. Save what you need with [`configSet`](cpp-events-and-storage.md#settings) |

## A thread in your hook

A reload can come while a game thread is still in one of your hooks. Since 0.32.0, your plugin's old copy then stays in memory until the game closes. The new copy loads and its hooks run.

The old copy gets no `DLL_PROCESS_DETACH`, because the thread may still need what that would free. `ViceHook.log` names it. So stop your own threads in a handler you give to `unloadHandlerRegister()` too.

- **A hook on a game function that calls `PLAYER_PED_ID`** can have ViceHook's tick inside it, and the reload runs in that tick. Then every reload keeps one more old copy of your plugin.
- **A VISE plugin** has one of 16 places, and a kept copy keeps its place. With a hook like that one, the plugin stops loading at the 16th reload and needs a game restart. The log says there's no room.
- **A plugin loaded from the mods folder itself**, because ViceHook could not make its copies in `%TEMP%`, isn't loaded again. A message says it needs a game restart, and `getPluginInfo` gives `VH_PLUGIN_NEEDS` for it.
- **The look at the threads stops the game for a moment.** On larp it was up to 2.8 ms with 180 threads.

ViceHook can't see these, so a reload can still crash the game:

- a hook you set with a library of your own
- a thread the game has parked in a detour, on a stack that no thread is running on
- a detour called from a thread that has no code of the game further up its stack
- a caller that got there without a plain call instruction
- a detour more than 2 MB down a stack
- a copy that stayed in memory, whose hook then calls into another plugin that is gone

## Reload from code

A mod manager can ask for a reload after it switched a plugin on or off.

| Export | |
|---|---|
| `pluginsReload()` | Reloads every plugin at the end of this frame, as Insert does. Any thread. Your own plugin is reloaded too. Call it when the user asks, never from `DllMain` or each time your script starts, or it goes round and round. Asked for while a reload is loading plugins, it's dropped. |
| `requestPluginReload()` | The same, under its other name. Any thread. |
| `unloadHandlerRegister(module, handler)` | Runs `handler` once, just before a reload unloads your plugin. Several run in the order you gave them. Call it from `DllMain` or any thread. |

## When a reload goes wrong

- **The old code still runs.** The new file isn't in the folder. Check its date.
- **The plugin is gone after the reload.** It didn't load. `ViceHook.log` says [why](asi-mods.md#when-it-doesnt-load).
- **The game crashes on the reload.** A thread of your plugin still ran, or something in the game still points into your DLL. Hooks made with `hookInstall` are taken out for you. Ones from your own hooking library are not.
- **Nothing happens on Insert.** Another program may take the key, or it was moved in `ViceHook.ini`. Type `reload` in the console. The log's line `ready: console key ..., plugin reload key ...` names the key.
