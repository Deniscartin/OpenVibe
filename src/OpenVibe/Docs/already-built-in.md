# You don't need to write this yourself

Many plugins carry their own code for things ViceHook already does. On the left is what people write by hand. On the right is the call that does it.

| By hand | Our call | In Lua |
|---|---|---|
| Ask Windows about an address, or put `__try` around a read | [`memRead`](#read-memory-safely) | `vh.mem_read` |
| Compare the game's window with `GetForegroundWindow` | [`gameInView`](#is-the-game-in-front) | not there |
| Load XInput and read each pad | [`getPadState`](#read-the-pad) | `vh.pad` |
| Request a model, wait for it, then create the thing | [`spawnVehicle`, `spawnPed`, `spawnObject`](#spawn-a-car-a-ped-or-an-object) | `vh.spawn_vehicle`, `vh.spawn_ped`, `vh.spawn_object` |
| Find the wallet or the bank in memory | [`moneyGet`, `moneyAdd`](#read-and-pay-money) | not there |
| Walk the game's lists of peds, vehicles and objects | [`worldGetAll`](#list-what-is-in-the-world) | not there |
| Scan the game for bytes, and add MinHook to your project | [`patternFind`, `hookInstall`](#find-and-hook-a-function) | not there |
| Open a sound device and decode a file | [`audioPlay`, `audioPlayAt`](#play-a-sound-file) | `vh.audio.play`, `vh.audio.play_at` |
| Hook a native to get code that runs every frame | [`scriptRegister` and `WAIT`](#run-code-every-frame) | `vh.on_frame` |
| Reach the parts of a vehicle in memory | [`getVehicleParts`, `addVehiclePart`, `removeVehiclePart`](cpp-vehicles.md) | `vh.vehicle_parts`, `vh.add_part`, `vh.remove_part` |
| Keep an offset for snow, gears or the relationship | [`gameFieldGet`, `gameFieldSet`](cpp-engine.md#read-and-change-a-game-field-by-name) | see [game fields](lua-game.md#game-fields) |
| Build a phone app out of the game's own code | [`phoneAppAdd`](cpp-phone-and-hud.md) | `vh.phone_app_add` |
| Keep track of a mission's steps, its marker and its time | not there | [`require("mission")`](lua-modules.md#missions), since 0.31.0 |
| Work out where a place in the world is on the screen, to draw a box or a label there | the native `GRAPHICS::GET_SCREEN_COORD_FROM_WORLD_COORD` | [`require("debugdraw")`](lua-drawing.md#draw-in-the-world), since 0.31.0 |
| Send a ped or a car somewhere and find out if it got there or is stuck | not there | [`require("nav")`](lua-characters.md#send-a-ped-or-a-car-somewhere), since 0.31.0 |
| Keep a bodyguard or an enemy on its order | not there | [`require("npc")`](lua-characters.md#give-it-orders), since 0.31.0 |
| Draw a bar, a timer, a checklist or a yes/no question | not there | [`require("hudkit")`](lua-hudkit.md), since 0.31.0 |

The short C++ samples below go inside your `scriptMain`. One that draws goes in its loop, because a text stays for one frame. One that spawns, pays or shows a notification goes behind a key press, or it runs again at every load. [The world in C++](cpp-world.md) starts with a whole plugin that has a key. Each section links to the page with every detail.

## Read memory safely

```cpp part
uint32_t value = 0;
const void* address = getGameBase();  // the address you want to read
if (memRead(address, &value, sizeof(value))) logLine("it can be read");
```

You get FALSE when any part of it can't be read, and the game doesn't crash. It works from any thread, for up to 64 MB at once.

- It guards the read only. When you call a function of the game with a bad pointer, that can still crash.
- `memWrite` is the same for writing. It never writes to code.
- Since 0.31.0, a small read costs under a microsecond when that memory is already in RAM. Other reads ask Windows first. In a big block of memory that can take 0.2 ms, and we've seen 0.7 ms with larp. So don't do thousands in a frame.

In Lua, `vh.mem_read` gives you the bytes as a string, up to 4,096 at once. Lua can't write memory. More: [memory in C++](cpp-engine.md#read-and-write-memory-without-a-crash), [memory in Lua](lua-natives.md).

## Is the game in front

```cpp part
if (gameInView()) drawText("The game is in view", 0.05f, 0.60f, 0.03f, 0xFFFFFFFF, 0);
```

**This isn't quite "has focus".** It is also TRUE while another program is in front, as long as nothing covers the game's picture. That's what you want for drawing, sounds and the pad.

For keys you don't need a check at all. A handler from `keyboardHandlerRegister` only gets keys while the game is in front. To know if a key is held, call [`keyIsDown`](cpp-input.md#is-a-key-held) (since 0.32.0). On an older ViceHook, keep what the handler tells you:

```cpp
#include <atomic>

#include "natives.h"

static std::atomic<bool> g_held{false};

static void onKey(DWORD key, WORD, BYTE, BOOL, BOOL, BOOL, BOOL isUp) {
    if (key == 'K') g_held = !isUp;
}

static void scriptMain() {
    for (;;) {
        if (g_held) drawText("K is held", 0.05f, 0.60f, 0.03f, 0xFFFFFFFF, 0);
        WAIT(0);
    }
}

BOOL APIENTRY DllMain(HMODULE module, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) {
        scriptRegister(module, scriptMain);
        keyboardHandlerRegister(onKey);
    } else if (reason == DLL_PROCESS_DETACH) {
        keyboardHandlerUnregister(onKey);
        scriptUnregister(module);
    }
    return TRUE;
}
```

Your handler doesn't hear a key that comes up while ViceHook's console is open.

To ask for one key in C++, call [`keyIsDown`](cpp-input.md#is-a-key-held) (since 0.32.0). In Lua it's `vh.key_down("K")`. More: [keys in C++](cpp-input.md#keyboard), [keys in Lua](lua-keys-and-frames.md).

## Read the pad

```cpp part
VhPad pad = {};
if (getPadState(&pad) && pad.rightTrigger > 128) drawText("Right trigger", 0.05f, 0.60f, 0.03f, 0xFFFFFFFF, 0);
```

All pads come as one, with the button bits of XInput. It reads a DualSense, a DualSense Edge and a DualShock 4 too. Call it from a script or a key handler.

**It only reads.** It can't keep the pad from the game. `blockGameInput(VH_BLOCK_PAD_NAV)` keeps the d-pad, A and B away for one frame, so call it every frame you need it. For the sticks, the triggers and the other buttons except START, use [`holdGamePad`](cpp-input.md#keep-input-from-the-game), since 0.31.0. Call it every frame too. It doesn't work on every pad, and that page says which.

```lua
vh.on_frame(function()
  local pad = vh.pad()
  if pad and pad.a then vh.draw.text("A is held", 0.05, 0.60, 0.03, 0xFFFFFFFF) end
end)
```

More: [the pad in C++](cpp-input.md#pad), [keys and pad in Lua](lua-keys-and-frames.md).

## Spawn a car, a ped or an object

```cpp part
const Ped me = PLAYER::PLAYER_PED_ID();
const Vector3 at = ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(me, Vector3{0.0f, 5.0f, 0.0f});
Vehicle car{};
if (!spawnVehicle(0x4892BE1F9E76DE37 /* banshee */, at, ENTITY::GET_ENTITY_HEADING(me), &car))
    showNotification("No car. ViceHook.log says why");
```

The call loads the model, waits a few frames and gives you the handle. FALSE means you got no handle, and the reason is in `ViceHook.log`. If the game took too long (300 frames), it may still make the thing later.

- Only your own script can call it, not a key handler.
- It works on game build 1.0.2.1.
- A model key is a 64-bit number, not a joaat hash. [`menu/spawnlist.h`](../../menu/spawnlist.h) has the ones ViceMenu uses, with their names. In Lua, `vh.find_model` looks one up.
- The game allows 120 peds and 98 vehicles for all plugins together.
- It only looks after models. To hold some other file in memory, you still do that yourself.

```lua
vh.page("Cars"):action("Spawn a Banshee", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 0, y = 5, z = 0})
  vh.spawn_vehicle(vh.find_model("banshee"), at, 0)
end)
```

More: [spawn in C++](cpp-world.md#spawn-things), [spawn in Lua](lua-spawning.md).

## Read and pay money

```cpp part
const long long wallet = moneyGet(VH_MONEY_WALLET);
char text[64] = "The wallet can't be read";
if (wallet >= 0) snprintf(text, sizeof(text), "Wallet: $%lld", wallet);
showNotification(text);
if (!moneyAdd(VH_MONEY_WALLET, 500)) logLine("the game didn't take the money");
```

`moneyGet` reads the wallet, the stash, checking and savings, and gives -1 when it can't. `moneyAdd` pays in the way the game does.

- Call both from your script.
- One call moves up to $999,999,999, or up to $16,777,216 into checking.
- The wallet can go down with a negative amount.
- The wallet holds $20,000 at most. A pay-in over that stops there and still returns TRUE.
- Nothing pays into savings, and nothing takes money out of the stash or checking.
- Checking needs the account, which the story opens in chapter 1.
- It works on game build 1.0.2.1.
- **There is no money call in Lua.**

More: [money](cpp-world.md#money).

## List what is in the world

`worldGetAll` gives you the peds, vehicles or objects that have a script handle right now, or the pickups the game's scripts made. It has no radius. For the ones near a point, [`worldGetNear`](cpp-world.md#find-what-is-in-the-world) gives them nearest first (since 0.32.0). On an older ViceHook, measure the distance yourself:

```cpp part
static Entity cars[1024];
int count = worldGetAll(VH_WORLD_VEHICLES, cars, 1024);
if (count < 0) logLine("this game build isn't known");
if (count > 1024) count = 1024;
const Vector3 me = ENTITY::GET_ENTITY_COORDS(PLAYER::PLAYER_PED_ID(), TRUE);
int near50 = 0;
for (int i = 0; i < count; i++) {
    const Vector3 at = ENTITY::GET_ENTITY_COORDS(cars[i], TRUE);
    const float x = at.x - me.x, y = at.y - me.y, z = at.z - me.z;
    if (x * x + y * y + z * z < 50.0f * 50.0f) near50++;
}
char line[64];
snprintf(line, sizeof(line), "Found %d vehicles within 50 metres", near50);
if (count >= 0) showNotification(line);
```

- **It doesn't find everything.** What a mod spawns is in the list. Traffic and map objects often have no handle, so those lists have gaps.
- It returns -1 on a game build it doesn't know.
- The return value can be more than your array holds. That's why the sample cuts it to 1,024.
- Call it from a script, and not more often than you need. It goes through the whole list each time.
- It isn't in Lua.

More: [find what is in the world](cpp-world.md#find-what-is-in-the-world).

## Find and hook a function

```cpp part
static uint64_t (*original)(uint64_t, uint64_t, uint64_t, uint64_t);
const auto detour = +[](uint64_t a, uint64_t b, uint64_t c, uint64_t d) -> uint64_t { return original(a, b, c, d); };
const uint8_t starts[] = {0x41, 0x57, 0x41, 0x56, 0x41, 0x54};  // the function's first bytes
int matches = 0;
void* target = patternFind("41 57 41 56 41 54 56 57 53 48 83 EC 38 48 89 D7 8B 05 ? ? ? ?", &matches);
if (target && matches == 1)
    hookInstall(g_module, target, reinterpret_cast<void*>(detour), reinterpret_cast<void**>(&original), starts, sizeof(starts));
```

You don't need MinHook or a pattern scanner in your project. ViceHook checks the function against the first bytes you give it, and takes the hook out before your plugin is unloaded.

- The pattern and what the function takes are yours to find out.
- One function can have one hook. If another plugin got there first through ViceHook, you get 0.
- Always give the first bytes. Without them there's no check, and after a game update you could hook the wrong place.
- The game can call your detour from any of its threads. Don't call natives in it.
- A detour with the wrong parameters still crashes the game.

[Hook a game function](cpp-engine.md#hook-a-game-function) has a whole plugin that you can run.

## Play a sound file

```cpp part
if (!audioPlay(L"C:\\Windows\\Media\\Alarm01.wav", 0.8f, FALSE)) {
    char why[200];
    audioError(why, sizeof(why));
    logLine(why);
}
```

It plays WAV, MP3, AAC, FLAC and WMA files, up to about 12 minutes long. `audioPlayAt` plays one at a place in the world, and it gets quieter as you walk away.

A file that Windows can't play still gives you an id. Then `audioPlaying` gives 0, and the reason is in `ViceHook.log`.

**Windows plays it, not the game.** So the game's volume settings don't change it.

```lua part
local id, why = vh.audio.play("horn.wav", {volume = 0.8})  -- a file in your mod's folder
if not id then vh.log(why) end
```

More: [sound in C++](cpp-events-and-storage.md), [sound in Lua](lua-animation-and-sound.md).

## Run code every frame

```cpp
#include "natives.h"

static void scriptMain() {
    for (;;) {
        drawText("Hello from my plugin", 0.05f, 0.60f, 0.03f, 0xFFFFFFFF, 0);
        WAIT(0);  // go on in the next frame
    }
}

BOOL APIENTRY DllMain(HMODULE module, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) scriptRegister(module, scriptMain);
    else if (reason == DLL_PROCESS_DETACH) scriptUnregister(module);
    return TRUE;
}
```

Don't hook a native such as `PLAYER_PED_ID` to get a tick. In a script you can call natives, and you can wait as long as you like. More: [scripts and natives](cpp-scripts-and-natives.md).

## Settings and a log file of your own

`configGetInt` and its sisters read `MyPlugin.ini` beside your `.asi`, `configSet` saves a value there, and `modLog` writes a line to `MyPlugin.log`. All since 0.32.0. More: [settings](cpp-events-and-storage.md#settings). Lua has [settings and a store](lua-settings-and-files.md).

## What you still write yourself

- **A check of the game build**, when your plugin has addresses of its own. `getGameVersion` gives you the build, and `getHookFeature` says if one of our calls works in it. See [compatibility](cpp-compatibility.md).

## Next

- **All exports** and **All Lua functions** in the side menu have every call by name.
- [Limits](limits.md)
