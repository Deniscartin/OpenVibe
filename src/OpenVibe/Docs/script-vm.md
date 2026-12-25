# How GTA VI scripts differ from GTA V

What changes when you bring GTA V habits, or a GTA V script, to GTA VI. Entities, headings, model names and drawing all work differently. It's written with C++ types, and the same facts hold in Lua and the other languages.

## The short list

| In GTA V | In GTA VI |
|---|---|
| A native has a name hash | A native has a 64-bit id of its own. The game holds no names at all. |
| An entity is an `int` handle, 0 for none | An entity is a 16-byte value, `Entity`. Ask it `.valid()`. |
| A `Vector3` is three cells, each with padding | A `Vector3` is two cells: x and y in one, z in the next. |
| Headings are in degrees | Headings are in radians. Half a turn is 3.14159. |
| A model is a 32-bit hash | A model's key for a spawn is 64-bit. |
| Scripts share one big global array | There is none. Each script keeps its own statics. |
| Scripts draw text and boxes | No native draws. You draw on ViceHook's overlay. |
| `SET_PLAYER_MODEL` changes the player | It does nothing. See [Change the player's model](#change-the-players-model). |

## Entities

`Ped`, `Vehicle` and `Object` are all the same type, `Entity`. It's two 64-bit numbers you never look into. Keep it, compare it with `==`, pass it back. All zero means none.

```cpp part
Ped me = PLAYER::PLAYER_PED_ID();
Vehicle car = PED::GET_VEHICLE_PED_IS_USING(me, FALSE);
if (car.valid()) VEHICLE::SET_VEHICLE_FORWARD_SPEED(car, 20.0f, FALSE);
Vehicle none = Vehicle{};  // not 0 or -1
if (car == none) showNotification("On foot");
WAIT(0);
```

`if (car)` doesn't compile, and neither does `car = 0`. That's on purpose.

## Cells

Every argument and result is made of 8-byte cells. A number, a boolean or a pointer takes one. An entity and a vector take two each. The wrappers in `natives.h` do this for you. It only matters when you call a native by its id, or read a script's statics.

## Buffers must be aligned

Some natives write their answer through a pointer you pass. The game can use 16-byte writes for that. So give every such buffer 16-byte alignment:

```cpp part
alignas(16) float z[4] = {};
alignas(16) float normal[4] = {};
Vector3 at = ENTITY::GET_ENTITY_COORDS(PLAYER::PLAYER_PED_ID(), FALSE);
if (MISC::GET_GROUND_Z_AND_NORMAL_FOR_3D_COORD(at, reinterpret_cast<Any>(z), reinterpret_cast<Any>(normal)))
    logLine("found the ground");
WAIT(0);
```

Without it the game crashes with 0xC0000005 on some builds of your plugin and not on others. It depends on where the compiler happened to put the buffer.

`GET_SHAPE_TEST_RESULT` writes its end point and normal the same way. [`raycast`](cpp-world.md#what-is-between-two-points) calls it for you, and your `VhRayHit` can be anywhere.

## Headings

`ENTITY::GET_ENTITY_HEADING` gives radians and `SET_ENTITY_HEADING` takes them. To use degrees, multiply by 3.14159 / 180 on the way in and by 180 / 3.14159 on the way out.

## Models

The spawn functions take a 64-bit key. It's the low 64 bits of MurmurHash3 x64_128, seed 0, of the model's name in small letters. You don't have to work it out: `menu/spawnlist.h` in the repo has the keys, and Lua's `vh.spawn_vehicle` takes the name. [Peds, weapons and money](cpp-world.md#spawn-things) has more.

Weapons, weathers and most other names are still 32-bit hashes (joaat).

## Change the player's model

`PLAYER::SET_PLAYER_MODEL` is there, and it does nothing in 1.0.2.1. It puts a request in a queue that no code reads. No script of the game calls it.

When the game switches between Jason and Lucia it calls `VI_CHANGE_PLAYER_PED`. So spawn a ped of the model you want, and switch the player into it:

```cpp part
Ped me = PLAYER::PLAYER_PED_ID();
Ped other;
if (spawnPed(0x6B13B6B43F959856ull, ENTITY::GET_ENTITY_COORDS(me, FALSE), 0.0f, &other))  // player_story000_00
    _UNNAMED::VI_CHANGE_PLAYER_PED(PLAYER::GET_PLAYER_INDEX(), other, FALSE, TRUE, FALSE);
WAIT(0);
```

The old ped stays in the world, so hide it and keep it to go back to. Keep the game from saving meanwhile, with [`holdGameSaves`](cpp-scripts-and-natives.md#saves). It doesn't hold a save from the pause menu, and that save can load with the other lead as the player. So refuse it with [`holdPauseSave`](cpp-scripts-and-natives.md#refuse-a-save-from-the-pause-menu) (since 0.32.0). On an older ViceHook, tell your players not to save there until they're back to their own character. [Changing the player model](../research/player-model.md) has the whole story.

## Driving styles

The bits of a driving style aren't the ones from GTA V. [Driving styles and pilot tasks](../DRIVING.md) lists them, with the ones checked in the game. For a car that drives around like the traffic, use `0x104087`.

## Next

- [Natives](natives.md): find one, and how sure its name is.
- [Draw on the screen](cpp-drawing.md): the overlay that stands in for the drawing natives.
- [Porting a ScriptHook VI plugin](../porting/from-scripthook-vi.md), or [one of the others](porting.md).
