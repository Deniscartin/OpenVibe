# Find a native and know if its name is right

Natives are the game's own functions: move a car, make rain, give a ped a job. This page says where to look one up, how sure each name is, and how to call one that has no name.

## Look one up

- **[The natives page](https://vicehook.com/natives.html)** has all 6,829. Search by part of a name (`set_entity_health`, `ENTITY::`) or by hash. A link to one native ends in its name: `natives.html#ENTITY::GET_ENTITY_COORDS`.
- **The console** in the game: `find WEATHER` lists names, `info SET_CLOCK_TIME` shows one. You can also [call it right there](console.md#call-a-native), which is the fastest way to see what it does.
- **`natives.h`** has a C++ function for each, in its namespace. It's in `SDK\inc\` in the release zip and in the plugin template. Your editor completes them.
- **Lua mods** made from the template have `tools\vh.d.lua` for the same thing.
- **[The ViceHook extension for VS Code](vscode.md)** shows a native's arguments while you type.

## A native's id

The game doesn't have the names. Each native has a 64-bit number that its own code writes out when it's asked. ViceHook reads those numbers from the game's code when it starts, and finds each native by its number. So there are no addresses in ViceHook that go stale with a new build. It finds 6,820 of the 6,829 in build 1.0.2.1. `ViceHook.log` has the count after `natives bound`.

These ids are not the hashes from GTA V. A hash from a GTA V list means nothing here.

## How sure is a name

Every name has a word with it: on the natives page, in the console's `info`, and in a comment over each function in `natives.h`.

| Word | What it means |
|---|---|
| `verified-high`, `verified-medium` | Checked by what it does. |
| `verified-descriptive` | Checked in the game. The real name isn't known, so ViceHook gave it one that starts with `VI_`. |
| `verified-deny` | Checked, and it crashes the game on purpose. There are two: `VI_CRASH_NOW_INT` and `VI_CRASH_NOW_STRING`. |
| `corroborated` | A name from other people's work, and it sits where the game's own order says it should. What it does isn't checked. |
| `inferred-high` | Named from the code or the scripts, and a run in the game agrees. |
| `inferred-medium` | Named from the code or the scripts. Not run in the game. |
| `guide` | A name from other people's work that nobody checked. |
| `guide-order-conflict` | Same, and the game's own order says it's probably wrong. |
| `unnamed` | No name yet. It's listed as `_0x` and its id. |

So test a `guide` native in the console before you build a mod on it. About 7 in 10 natives have no name.

The names come from the GTA VI NativeDB of ScriptHook VI (CC BY 4.0), plus the ones ViceHook added or checked. If you share a program that contains the table, keep [NOTICE.md](../../NOTICE.md) with it. [How native names are checked](../NATIVE-NAMES.md) says what counts as proof and how to add a name.

When a name turns out wrong it changes. The old name and the `_0x` name keep working, so your code still builds.

## Arguments

- `Entity` is a ped, a vehicle or an object.
- `Any` means the type isn't known, or it's a pointer. For a pointer, pass the address of a buffer, and [align it to 16 bytes](script-vm.md#buffers-must-be-aligned).
- Many natives take more or fewer arguments than in GTA V. Look before you copy a call.

## Call one without a name

From C++, `vh::invoke` takes the id and the arguments. The type in the angle brackets is what it returns:

```cpp part
Ped me = PLAYER::PLAYER_PED_ID();
Vector3 at = vh::invoke<Vector3>(0x6C660BB25792A0F9ull, me, FALSE);  // ENTITY::GET_ENTITY_COORDS
if (at.z < 0.0f) logLine("under sea level");
if (!nativeExists(0x0AB768C90340657Cull)) logLine("this build doesn't have it");
WAIT(0);
```

Each argument has to have the right type. `1` and `1.0f` are different cells. In Lua it's [`vh.native_id`](lua-natives.md#call-a-native-by-id).

A call with the wrong number or kind of arguments can crash the game. In the console, [ViceHook refuses](console.md#when-a-call-is-refused) the ones it can tell are wrong.

## See what the game calls

- [The call tracer](call-tracer.md) writes down which natives run, with their arguments.
- [`nativeWatch`](cpp-scripts-and-natives.md#watch-the-games-own-calls) calls your plugin after each call of one native.

## Next

- [Scripts and natives in C++](cpp-scripts-and-natives.md)
- [Call the game from Lua](lua-natives.md)
- [How GTA VI scripts differ from GTA V](script-vm.md)
