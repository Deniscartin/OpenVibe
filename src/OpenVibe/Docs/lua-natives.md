# Call the game from Lua (natives)

Natives are the game's own functions: move a person, fix a car, change the weather. `vh.native` calls any of them from a Lua mod by name. This page has the types, buffers for natives that write their answer into memory, and hashes.

This whole mod says where you stand, how high the ground is under you, and heals you:

```lua
local page = vh.page("Native calls")

page:action("Where am I?", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", me, true)
  vh.notify(string.format("%.1f, %.1f, %.1f", at.x, at.y, at.z))
end)

page:action("How high is the ground?", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", me, true)
  local z, normal = vh.buffer(8), vh.buffer(32)
  local id = vh.native_id("MISC::GET_GROUND_Z_AND_NORMAL_FOR_3D_COORD")
  if vh.native(id, at, z, normal) then
    vh.notify(string.format("The ground is at %.1f", z:f32(0)))
  else
    vh.notify("No ground found here")
  end
end)

page:action("Heal me", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local max = vh.native("ENTITY::GET_ENTITY_MAX_HEALTH", me, false)
  vh.native("ENTITY::SET_ENTITY_HEALTH", me, max, nil, false, false)
end)
```

## Functions

| Function | What it does |
|---|---|
| `vh.native(name, ...) -> result` | Since 0.9.0. Calls the native NAME, written `NAMESPACE::NAME`. The types are below. With a number in place of the name (since 0.12.0) it calls the native with that 64-bit id. |
| `vh.native_id(name) -> id or nil` | Since 0.16.0. A native's id by its name. nil when ViceHook knows no such name. |
| `vh.joaat(text, exact) -> hash` | Since 0.12.0. The game's hash of a text, as natives take it: `vh.joaat("banshee")` is `0xC1E908D2`. Capitals don't matter. With `exact` true (since 0.16.0) they do, for the few names the game hashes as written. |
| `vh.model_hash(name) -> hash` | Since 0.12.0. The same hash, for a model's name. |
| `vh.mem_read(address, size) -> bytes or nil` | Since 0.12.0. 1 to 4,096 bytes of the game's memory as a string. `string.unpack` takes it apart. nil when the address can't be read. |
| `vh.mem_string(address) -> text or nil` | Since 0.16.0. Text in the game's memory up to its first 0 byte, at most 4,096 bytes. nil when it can't be read. |
| `vh.game_base() -> address` | Since 0.12.0. Where the game's program starts in memory. |

## Find a native

[Natives](natives.md) says where to look them up, and how sure each name is. In a mod made from the template, `tools\vh.d.lua` has every native with its types, and an editor completes the names. A comment above each native in the SDK's `natives.h` says how it was checked: `verified` means in the game.

Names and arguments aren't always the ones from GTA V. These differ:

| Native | How to call it here |
|---|---|
| `ENTITY::SET_ENTITY_HEALTH` | Five arguments: `(entity, health, nil, false, false)`. |
| `ENTITY::SET_ENTITY_VELOCITY` | Two: the entity and a vector. |
| `ENTITY::SET_ENTITY_COORDS` | The place is one vector: `(entity, place, false, false, false, false, -1.0)`. |
| `PED::IS_PED_IN_ANY_VEHICLE` | Four: the ped and three booleans. |
| `ENTITY::GET_ENTITY_HEADING` | The heading is in radians, so half a turn is `math.pi`. |

## Types

| In natives.h | From Lua | Back in Lua |
|---|---|---|
| `Entity` | an entity, or nil for none | an entity, or nil for none |
| `Vector3` | a table `{x=, y=, z=}` | the same |
| `float` | a number | a number |
| `int` | an integer | an integer |
| `Hash` | an integer | an integer from 0 to 0xFFFFFFFF |
| `BOOL` | a boolean, or an integer where 0 is false | a boolean |
| `Any` | an integer, a boolean or a buffer | an integer: the raw 64 bits |
| `void` | | nothing |

You have to give every argument, also the ones you don't need. `int` takes `5` or `5.0`, but not `5.5`.

These are errors, and an error turns the mod off unless you catch it with `pcall`:

- a name ViceHook doesn't know: `no native X in natives.h (names are NAMESPACE::NAME)`
- a wrong number of arguments: `X takes 5 arguments, not 2`
- a wrong type
- a native this version of the game doesn't have

```lua part
local ok, stars = pcall(vh.native, "PLAYER::GET_MAX_WANTED_LEVEL")
if not ok then vh.log("no answer: " .. stars) end
```

A native can crash the game from Lua just as it can from C++. ViceHook checks the types. It can't check what the values mean.

## Call a native by id

Since 0.12.0 the first argument can be the 64-bit id. `vh.native(0x6471F11FF69D8A77)` is `PLAYER::PLAYER_PED_ID`. An id that is in `natives.h` gets its types from there.

An id that isn't in `natives.h` works too. Each argument goes in as what it is:

- an integer as it is
- a number with a point as a 32-bit float, so write `1.0` when the native wants a float
- a boolean as 0 or 1, and nil as 0
- an entity, a vector, or a buffer's address

The result is the raw first 64 bits, as an integer.

This reads a lead's body from the game's ranks, with a native that has no name in `natives.h`:

```lua
local GET_RANK = 0x5BEA2E0B99571F5A
local RANKS = {{"Health", 0}, {"Stamina", 1}, {"Weight", 14}, {"Muscle", 29}}

local page = vh.page("Body ranks")
for _, lead in ipairs({"Jason", "Lucia"}) do
  page:action(lead, function()
    local out = {}
    for _, r in ipairs(RANKS) do
      out[#out + 1] = r[1] .. " " .. vh.native(GET_RANK, vh.joaat(lead), r[2])
    end
    vh.notify(lead .. ": " .. table.concat(out, ", "))
  end)
end
```

Weight is 40, 60, 80 or 100 and muscle is 40 to 100. Attribute 30 is the most health and 31 the most stamina. For the lead you are playing, `ATTRIBUTE::GET_ATTRIBUTE_RANK(ped, attribute)` gives the same numbers. These calls only read. No native changes the training levels or the body type: they are in the story's own data.

The rank native also takes a character's id. `0x0CDE8ACB5D22736D` turns a character's record hash into that id: `0x072B3FF4` is Jason and `0xD058819F` is Lucia.

## Buffers

Some natives write their answer into memory you give them. In `natives.h` that argument is an `Any`. Make a buffer, give it to the native, then read it.

| Function | What it does |
|---|---|
| `vh.buffer(size) -> buffer` | Since 0.12.0. Memory of `size` bytes, 1 to 65,536, all 0, for a native that writes its answer through a pointer. |

A buffer has these methods:

| Method | What it does |
|---|---|
| `buf:i32(offset)`, `buf:u32(offset)`, `buf:i64(offset)`, `buf:f32(offset)`, `buf:u8(offset)` | Reads a number at that byte. |
| `buf:set_i32(offset, v)`, `buf:set_u32(offset, v)`, `buf:set_i64(offset, v)`, `buf:set_f32(offset, v)`, `buf:set_u8(offset, v)` | Writes one. |
| `buf:entity(offset)` | Reads an entity, 16 bytes. |
| `buf:set_entity(offset, entity)` | Since 0.31.0. Writes an entity, for a native that takes a pointer to one, like `ENTITY::SET_ENTITY_AS_NO_LONGER_NEEDED`. nil writes the empty handle. |
| `buf:vector(offset)` | Reads a vector, three floats. |
| `buf:string(offset)` | The text from there up to a 0 byte. |
| `buf:size()` | Its size in bytes. |

Offsets start at 0. One past the end is an error.

Since 0.31.0, a buffer starts on a 16-byte boundary. Some natives that write a vector need that. In older versions they fail, so "How high is the ground?" above always says "No ground found here". Put a vector at an offset that divides by 16: some natives crash the game when it sits anywhere else.

This asks what the weather is. The native writes two weather hashes and how far the change between them is. A weather that isn't in the list shows as a number:

```lua
local NAMES = {}
for _, name in ipairs({"am_sunny", "am_clear", "am_fog", "am_heavyrain", "am_thunder_storm", "am_hurricane"}) do
  NAMES[vh.joaat(name)] = name
end

vh.page("Weather now"):action("What is the weather?", function()
  local from, to, mix = vh.buffer(8), vh.buffer(8), vh.buffer(8)
  vh.native(0xCBD0EB0DF539864D, from, to, mix)  -- MISC::GET_CURR_WEATHER_STATE
  local a, b = from:u32(0), to:u32(0)
  vh.notify(string.format("%s, %d%% on the way to %s", NAMES[a] or a, math.floor(mix:f32(0) * 100), NAMES[b] or b))
end)
```

For a ray or a point on the screen you need no buffer. Since 0.32.0, use [`vh.raycast` and `vh.world_to_screen`](lua-spawning.md#find-what-is-between-two-points).

Make the buffer as big as the native needs, and bigger when you aren't sure. A native that writes past its end overwrites other memory and can crash the game.

The [stand-in game](test-a-mod.md) for tests takes a buffer only in a call by id, so the first mod on this page uses `vh.native_id`. In the game a call by name takes one too.

## Hashes

The game knows most things by a 32-bit hash of their name: weapons, weathers, models. `vh.joaat` makes it. It's one way, so you can't get the name back from the number.

Model keys in GTA VI are 64-bit numbers and not these hashes. `vh.spawn_vehicle` and the other spawn functions take those. See [Spawning](lua-spawning.md).

## Read the game's memory

`vh.mem_read`, `vh.mem_string` and `vh.game_base` only read. There is no function to write memory from Lua. An address that is right in one version of the game is wrong in the next, so check what you read before you use it.

```lua part
-- the first two letters of every Windows program are MZ
local bytes = vh.mem_read(vh.game_base(), 2)
vh.log("the game starts with " .. tostring(bytes))
```

For the values ViceHook finds by itself in every version it knows, see [game fields](lua-game.md#game-fields).

Next: [the menu page](lua-menu.md), or [keys and frames](lua-keys-and-frames.md).
