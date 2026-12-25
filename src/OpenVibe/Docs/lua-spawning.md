# Spawn cars, people and objects from a Lua mod

This page is about putting things in the world: a car, a person or an object, finding the model's name, tagging what is yours, and changing the player's own model.

This whole mod puts a car 5 m in front of you and sits you in it:

```lua
local function spawn(name)
  local key = vh.find_model(name)
  if not key then return vh.notify("No model called " .. name) end
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 0, y = 5, z = 0})
  local car = vh.spawn_vehicle(key, at, vh.native("ENTITY::GET_ENTITY_HEADING", me))
  if not car then return vh.notify("The game refused " .. name) end
  vh.native("PED::SET_PED_INTO_VEHICLE", me, car, -1)
end

local page = vh.page("Cars")
page:action("Spawn a banshee", function() spawn("banshee") end)
page:action("Spawn an ambulance", function() spawn("ambulance") end)
```

<!-- picture: lua-spawning | the Cars page open with the banshee just spawned and the player sitting in it -->

## Spawn a car, a person or an object

| Function | What it does |
|---|---|
| `vh.spawn_vehicle(model, at, heading) -> entity or nil` | Since 0.9.0. Makes a vehicle at `at`, a vector, facing `heading` in radians. It waits a few frames until the game has it. |
| `vh.spawn_ped(model, at, heading) -> entity or nil` | Since 0.9.0. The same for a person or an animal. |
| `vh.spawn_object(model, at, heading) -> entity or nil` | Since 0.9.0. The same for an object, but it ignores `heading`. Turn it after it's made. |

`model` is the 64-bit key [`vh.find_model`](#find-a-models-name) gives, not a name. You get nil for a place or a heading that is nan or infinite, and when the game refused the model, and `ViceHook.log` says why.

What you spawn stays in the world when your mod closes or reloads. To take it away again, [delete it](#delete-what-you-spawned).

This whole mod spawns a walking tourist and a cone, each with a tag that says it is yours. Up to 0.30.0 the count goes back to 0 after about a second, because of [a bug with tags](#say-which-entities-are-yours):

```lua
local function put(name, spawn)
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 2, y = 3, z = 0})
  local key = vh.find_model(name)
  local e = key and spawn(key, at, 0.0)
  if not e then return vh.notify("The game refused " .. name) end
  vh.entity_owner(e, "Street props")
  return e
end

local page = vh.page("Street props")
page:action("A tourist", function()
  local ped = put("a_m_y_aa_tourist_casual_mixed_mid_00", vh.spawn_ped)
  if ped then vh.native("TASK::TASK_WANDER_STANDARD", ped, 10.0, 10) end
end)
page:action("A cone", function() put("prop_am_light_cone_01a", vh.spawn_object) end)
page:action("How many are there", function() vh.notify(#vh.entities_owned("Street props") .. " in the world") end)
```

To give a person orders or send a driver to a place, see [Characters and trips](lua-characters.md). For the natives behind driving and flying, see [Driving styles and pilot tasks](../DRIVING.md). For a car's paint and parts, see [Vehicles in Lua](lua-vehicles.md).

## Delete what you spawned

| Function | What it does |
|---|---|
| `vh.delete_entity(entity) -> bool` | Since 0.31.0. Deletes a vehicle, a ped or an object. True when it was there and the game was told to delete it. False for nil and for one that's gone already. It leaves the player's own ped and the car they're using alone, and gives false for those too. |

It deletes what the game and other mods made too. So keep your own in a list, or check `vh.entity_owner` first. This whole mod only deletes its own cones, also when it closes:

```lua
local cones = {}
local page = vh.page("Cones")

page:action("Place a cone", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 0, y = 3, z = 0})
  local key = vh.find_model("prop_am_light_cone_01a")
  local cone = key and vh.spawn_object(key, at)
  if cone then cones[#cones + 1] = cone end
end)

local function clear()
  for _, cone in ipairs(cones) do vh.delete_entity(cone) end
  cones = {}
end

page:action("Delete my cones", clear)
vh.on_unload(clear)
```

In 0.30.0 and older, Lua has no function for this. `ENTITY::DELETE_ENTITY` wants a pointer to the entity, and a mod that passes it an entity stops with an error.

## Find what is near you

Since 0.32.0. `vh.nearby` lists the people, vehicles or objects around a place, nearest first. This tells you the nearest car:

```lua
vh.hotkey("F13", function()
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", vh.native("PLAYER::PLAYER_PED_ID"), true)
  local cars, why = vh.nearby("vehicle", at, 30)
  if not cars then return vh.notify("Can't tell: " .. why) end
  if #cars == 0 then return vh.notify("No car within 30 m") end
  vh.notify("The nearest is a " .. (vh.model_name(vh.model_key(cars[1])) or "car no list has"))
end)
```

| Function | What it does |
|---|---|
| `vh.nearby(kind, pos, radius) -> list, or nil and why` | Since 0.32.0. The entities of a kind, `"ped"`, `"vehicle"` or `"object"`, within `radius` metres of `pos`. The list is empty when there are none. Another kind, or a radius that isn't above 0, is an error. |
| `vh.world(kind) -> list, or nil and why` | Since 0.32.0. All of that kind, in no order. |

- The distance is in 3D. The player's own ped is in the `"ped"` list too.
- **They only list what the game has given a script handle.** What a mod spawns has one. Some traffic and nearly all of the world's own objects don't, so "cars near me" can miss some.
- Objects have the most to go through, up to 27,500. Call it once a frame at most and keep the list.

## Find what is between two points

Since 0.32.0. `vh.raycast` sends a ray through the world and gives what it hits first. `vh.world_to_screen` says where a place is on the screen. This puts a dot on what is up to 50 m in front of the player:

```lua
vh.on_frame(function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local from = vh.native("ENTITY::GET_ENTITY_COORDS", me, true)
  local to = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 0, y = 50, z = 0})
  if not from or not to then return end
  local hit = vh.raycast(from, to)
  if not hit then return end
  local x, y = vh.world_to_screen(hit.pos)
  if x then vh.draw.rect(x - 0.003, y - 0.005, 0.006, 0.01, hit.entity and 0xFF4040FF or 0xFFFFFFFF) end
end)
```

| Function | What it does |
|---|---|
| `vh.raycast(from, to, opts) -> hit, or nil and why` | Since 0.32.0. `hit.pos` is the point it hit, `hit.normal` the direction the surface faces, and `hit.entity` the vehicle, ped or object. That one is nil for the ground or a building. nil alone when nothing is in the way, and nil and a reason when the ray couldn't run. |
| `vh.world_to_screen(pos) -> x, y` | Since 0.32.0. Where a point of the world is on the screen, 0 to 1 from the top left, as `vh.draw` takes it. nil when it's off the screen or behind the camera. |

You can leave `opts` out, or any part of it:

| Option | Default | |
|---|---|---|
| `ignore` | the player's ped | An entity the ray goes through. `false` for none. |
| `options` | 4 | 4: glass stops the ray. 7: it goes through glass. |
| `flags` | -1 | -1 is everything. We haven't measured what each single bit picks in this game yet. |

- A far ray can miss a building you see. The game has the world's collision only near the player.
- A point behind a wall still has a place on the screen. Send a ray from the camera to it to know if it can be seen.

## Find a model's name

The names are the ones in ViceMenu's [spawn lists](menu-spawn.md).

| Function | What it does |
|---|---|
| `vh.find_model(name) -> key, kind` | Since 0.9.0. The key of a name like `"banshee"`, and `"vehicle"`, `"ped"` or `"object"`. nil when no list has it. |
| `vh.model_name(key) -> name, kind` | Since 0.9.0. The other way round. nil when the key is in no list. |
| `vh.model_key(entity) -> key` | Since 0.9.0. The model of something that is in the world already. Use this one, not `GET_ENTITY_MODEL`, which gives only half of the key. |

This tells you what you are driving:

```lua
vh.hotkey("F7", function()
  local car = vh.native("PED::GET_VEHICLE_PED_IS_USING", vh.native("PLAYER::PLAYER_PED_ID"), false)
  if not car then return vh.notify("You are not in a car") end
  vh.notify("This is a " .. (vh.model_name(vh.model_key(car)) or "car no list has"))
end)
```

## Say which entities are yours

Since 0.21.0. A tag is a name on an entity. Other mods and cleanup tools can read it and leave the entity alone.

| Function | What it does |
|---|---|
| `vh.entity_owner(entity, owner) -> bool, or owner or nil` | Since 0.21.0. With an owner, a name up to 64 bytes, it tags the entity. `""` takes the tag off. False for an entity that is gone. Without an owner it reads the tag, or nil for none. To read, leave the owner out: a nil there is an error. |
| `vh.entities_owned(owner) -> entities` | Since 0.21.0. The entities with that owner. Without one, every tagged entity. |

Since 0.31.0, a tag stays as long as the entity does. In game, two tags were still there after 7 seconds, and a deleted entity's tag was gone. By the code a tag also stays after your mod closes, but we haven't tested that. Up to 0.30.0, ViceHook lost every tag about a second after you set it, so keep your own list there. A tag doesn't stop anyone from deleting the entity.

## Change the player's model

| Function | What it does |
|---|---|
| `vh.change_model(key) -> ok` | Since 0.9.1. The player becomes a new ped of that model. It has to be a ped from the spawn lists, and the player has to be on foot. |
| `vh.back_to_own() -> ok` | Since 0.9.1. The player is their own character again. False when they already are. |

```lua
local page = vh.page("Be a tourist")

page:action("Change", function()
  local key = vh.find_model("a_m_y_aa_tourist_casual_mixed_mid_00")
  if key and vh.change_model(key) then vh.notify("Pick Back before you start a mission") end
end)

page:action("Back", function()
  if not vh.back_to_own() then vh.notify("You are yourself already") end
end)
```

Both need ViceMenu. Without it you get false and no message. With it, a notification says why a change isn't possible, but not when the key isn't a ped from the spawn lists.

- **Save your game first.** Missions expect the player's own character.
- **Don't save from the pause menu until the player is back.** Since 0.32.0, ViceMenu refuses that Save while a model is on. Older versions don't, and then it can load with the other lead as the player. Tell your players too.
- Their own character waits, hidden, where they changed.
- The game's autosave waits while a model is on. ViceMenu goes back to the player's own character, lets the game save, then puts the model back on.
- That only covers `vh.change_model`. If you call the native `_UNNAMED::VI_CHANGE_PLAYER_PED` yourself, nothing guards the save, and it may load as the other lead.

## Next

- [Characters and trips](lua-characters.md): bodyguards, guards and drivers.
- [Vehicles in Lua](lua-vehicles.md): paint, parts, plates and wheels.
- [Animations, bones and sound](lua-animation-and-sound.md)
- [ViceMenu's Spawn page](menu-spawn.md), for the same without a mod.
