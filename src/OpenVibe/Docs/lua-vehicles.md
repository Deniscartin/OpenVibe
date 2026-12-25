# Change a car from a Lua mod: paint, parts, plate and wheels

This page is about cars you have or spawned: paint them, put parts on and take them off, set the license plate, read the wheels and press the pedals.

This whole mod paints the car you sit in with the closest colour the game has:

```lua
local page = vh.page("Paint shop")

local function paint(rgb)
  local car = vh.native("PED::GET_VEHICLE_PED_IS_USING", vh.native("PLAYER::PLAYER_PED_ID"), false)
  if not car then return vh.notify("Sit in a car first") end
  local part, colour, distance = vh.vehicle_paint_nearest(car, 1, rgb)
  if not part then return vh.notify("No paint: " .. tostring(colour)) end
  vh.notify(("Painted #%06X, %.0f away from what you asked"):format(colour, distance))
end

page:action("Red", function() paint("#b01030") end)
page:action("Blue", function() paint(0x102080) end)
```

<!-- picture: lua-vehicles | the Paint shop page open beside a car that was just painted red, with the notification -->

## Paint

The game has no free choice of colour. It has named paints, and these functions find the nearest one.

| Function | What it does |
|---|---|
| `vh.vehicle_paint_nearest(vehicle, slot, rgb) -> part, colour, distance` | Since 0.27.0. Puts the nearest paint on the car. nil and the reason when the game won't. |
| `vh.paint_nearest(slot, rgb) -> part, colour, distance` | Since 0.27.0. Only looks it up. No car is touched. |

- `slot` is 1 to 5, for Paint 1 to Paint 5. Slot 1 is the body. What the others colour isn't named.
- `rgb` is `0xRRGGBB` or `"#rrggbb"`.
- `part` is the paint's part id, and `colour` is the colour it stands for, as `0xRRGGBB`.
- `distance` is how far off that is (CIE76 delta E). 0 is the same colour, about 2 is the least an eye tells apart and 100 is black against white.
- Slots 1 to 3 have 250 colours each, slot 4 has 59 and slot 5 has 21.

For a colour of your own, see [Paint](../PAINT.md).

## Parts

Every look on a car is a part: paint, window tint, neon, rims, liveries, body parts and the performance parts too. A part is a 32-bit id, and each sits in a slot.

| Function | What it does |
|---|---|
| `vh.vehicle_parts(vehicle) -> ids, full` | Since 0.9.0. The parts on the car now: the ones it came with, the ones from the game's shops and the ones added since. `full` is false when ViceHook can't read them on this game build. Then the list only has parts set through ViceMenu. |
| `vh.add_part(vehicle, id) -> ok` | Since 0.9.0. Puts a part on, in place of the one in its slot. False when the game has no such part. |
| `vh.remove_part(vehicle, id) -> ok` | Since 0.9.0. Takes a part off. False only for an id of 0 or no vehicle. |

This whole mod copies the car you sit in, parts and all:

```lua
local function copyParts(from, to)
  local want, full = vh.vehicle_parts(from)
  if not full then return vh.notify("The parts can't be read on this game build") end
  local keep = {}
  for _, id in ipairs(want) do keep[id] = true end
  for _, id in ipairs((vh.vehicle_parts(to))) do
    if not keep[id] then vh.remove_part(to, id) end
  end
  for _, id in ipairs(want) do vh.add_part(to, id) end
end

vh.page("Twin"):action("Copy my car", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local car = vh.native("PED::GET_VEHICLE_PED_IS_USING", me, false)
  if not car then return vh.notify("Sit in a car first") end
  local at = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", car, {x = 4, y = 0, z = 0})
  local twin = vh.spawn_vehicle(vh.model_key(car), at, vh.native("ENTITY::GET_ENTITY_HEADING", car))
  if not twin then return vh.notify("The game refused the model") end
  copyParts(car, twin)
  vh.notify("Here is its twin")
end)
```

- **Take off first, then add.** A new car has its model's own parts, and its paint may be random.
- **Presets:** the paints, window tints and neon on ViceMenu's [Looks page](menu-vehicle.md#looks) stand for several parts each. When you add one, the list shows the parts it stands for, not the preset's id.
- **Timing:** a new part shows a frame later. The list has it at once.
- The [Garage example](../../examples/garage) saves cars this way. [How parts work](../research/vehicle-parts.md) has the research.

## The license plate

Since 0.21.0. You can set the text of a plate only right after you spawn the car. The game draws it about a second later, and from then on it stays.

```lua
vh.page("Plates"):action("A banshee with my plate", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 0, y = 5, z = 0})
  local car = vh.spawn_vehicle(vh.find_model("banshee"), at, 0.0)
  if not car then return vh.notify("The game refused the model") end
  if not vh.vehicle_plate_set(car, "VICE 1") then vh.notify("The plate didn't take") end
  vh.after(2000, function() vh.notify("The plate reads " .. tostring(vh.vehicle_plate(car))) end)
end)
```

| Function | What it does |
|---|---|
| `vh.vehicle_plate_set(vehicle, text) -> bool` | Since 0.21.0. 1 to 8 letters A to Z, digits and spaces. Lower case is raised, and short text gets spaces on the right. False for any other text, or when the plate is drawn already. |
| `vh.vehicle_plate(vehicle) -> text or nil, why` | Since 0.21.0. The 8 characters on it, like `"AH3  76Y"`. The two blanks in the middle sit under the logo. nil and `"no plate yet"` for a car made a moment ago. |

The style of the plate can't be set.

## Wheels and pedals

Since 0.29.2. This whole mod shows how fast the wheels turn, and brakes for you while you hold B:

```lua
local function car()
  return vh.native("PED::GET_VEHICLE_PED_IS_USING", vh.native("PLAYER::PLAYER_PED_ID"), false)
end

vh.on_frame(function()
  local c = car()
  if not c then return end
  if vh.key_down("B") then vh.vehicle_pedal(c, "brake", 1) end
  local wheels = vh.vehicle_wheels(c)
  if not wheels then return end
  for i, w in ipairs(wheels) do
    local kmh = math.abs(w.rotation_speed * w.radius) * 3.6
    local line = ("Wheel %d: %.0f km/h%s"):format(i, kmh, w.driven and ", driven" or "")
    vh.draw.text(line, 0.02, 0.4 + i * 0.03, 0.03, 0xFFFFFFFF)
  end
end)
```

| Function | What it does |
|---|---|
| `vh.vehicle_wheels(vehicle) -> wheels or nil, why` | Since 0.29.2. One table for each wheel, the front ones first on a car. nil and the reason when it isn't a vehicle or the game build isn't known. |
| `vh.vehicle_pedal(vehicle, pedal, value, ms) -> bool` | Since 0.29.2. Presses `"gas"` or `"brake"` from 0 to 1, in place of what the driver does. False for a vehicle that has no controls. |

| In a wheel | |
|---|---|
| `radius` | In metres. |
| `rotation_speed` | In radians a second. Times `radius` it is the speed over the ground, in metres a second. |
| `load` | The weight on it, in newtons. |
| `drive_share` | Its share of the engine's drive. |
| `driven` | True when the engine drives it. |

A pedal press lasts `ms` milliseconds, 1 to 200, or 55 when you leave it out. Call it every frame to hold the pedal down.

Since 0.31.0, a mod can add [its own radio station](lua-animation-and-sound.md#your-own-radio-station). Handling and sirens have no Lua functions. See [Change vehicles in C++](cpp-vehicles.md).

## Next

- [Spawn cars, people and objects](lua-spawning.md)
- [ViceMenu's Vehicle page](menu-vehicle.md), for the same without a mod.
