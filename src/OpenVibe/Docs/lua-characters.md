# Characters and trips in a Lua mod

This page is about people who do what your mod says: spawn one, give it orders, and send a ped or a car somewhere and know when it gets there.

Since 0.31.0. Two libraries do this, and both come with ViceHook. `require("npc")` spawns characters that take orders. `require("nav")` sends any ped on foot, or a driver with a car, to a place.

This whole mod gives you a bodyguard. Stand somewhere, pick **Guard this spot**, and they fight any enemy of your mod who comes near it:

```lua
local npc = require("npc")
local guard

local page = vh.page("Bodyguard")

page:action("Call one", function()
  if guard then guard:remove() end
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 2, y = 2, z = 0})
  local why
  guard, why = npc.spawn("s_m_x_aa_privatesecurityhighend_00", at, {
    side = "friend",
    weapon = 0x29EB8AE0,
    on_death = function() vh.notify("Your bodyguard is gone") end,
  })
  if not guard then return vh.notify("No bodyguard: " .. why) end
  guard:follow("player")
end)

page:action("Follow me", function()
  if guard then guard:follow("player") end
end)

page:action("Guard this spot", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  if guard then guard:guard(vh.native("ENTITY::GET_ENTITY_COORDS", me, true), 20) end
end)

page:action("Send away", function()
  if guard then guard:leave() end
end)
```

## Spawn a character

`npc.spawn(model, pos, opts)` gives the character, or nil and why. `model` is a name or the key [`vh.find_model`](lua-spawning.md#find-a-models-name) gives. It waits a few frames, as `vh.spawn_ped` does.

`opts` can have these:

| Option | Default | What it does |
|---|---|---|
| `name` | `"npc"` | A name for your own use. |
| `heading` | 0 | Which way it looks, in radians. |
| `side` | `"neutral"` | `"friend"`, `"neutral"` or `"enemy"`. |
| `weapon` | none | A weapon it gets, as a name or a hash. |
| `near` | 5 | How near the player counts for `on_near`, in metres. |
| `on_arrive(who)` | none | `go` got there. |
| `on_give_up(who, reason)` | none | `go` didn't get there. The reason is one of [a trip's](#how-a-trip-ends). |
| `on_near(who)` | none | It is within `near` of the player. It comes again after they were 1.5 times as far apart. |
| `on_death(who, reason)` | none | `"dead"`, or `"gone"` when the game took the ped. |

You can set the callbacks, `near` and `name` later too: `who.on_near = function(who) end`.

It gives nil with `"no such model"`, `"the model is no ped"`, `"the game refused the model"` or `"the mod is closing"`.

| Function | What it does |
|---|---|
| `who.ped` | The ped, for `vh.native`. |
| `who:alive()` | Whether it lives. |
| `who:pos()` | Where it is. nil when the ped is gone. |
| `who:side(side)` | Changes the side. With nothing in it, it only gives the side. |
| `who:order()` | The order it is on: `stay`, `go`, `follow`, `guard`, `fight`, `leave` or `none`. |
| `who:remove()` | Deletes the ped. `on_death` doesn't come. False when that was done before. |

## Give it orders

A character has one order at a time. A new one ends the old one.

| Order | What it does |
|---|---|
| `who:stay()` | Stands where it is. |
| `who:go(pos, opts)` | Walks to `pos`, then stays. `opts` are those of [`nav.walk`](#options-for-a-trip), without `on_end` and `on_stuck`. |
| `who:follow(target)` | Keeps near the target, and stays when the target is gone. It finishes a fight first. |
| `who:guard(pos, radius)` | Runs to `pos` and fights the other side within `radius` metres of it on the ground, 15 without one. It lets go at 1.5 times that, or when a side changes, and goes back. |
| `who:fight(target)` | Fights until the target is dead, then stays. |
| `who:leave()` | Wanders off. It's deleted when it is 60 m from the player, and `on_death` doesn't come any more. We haven't tried the delete at 60 m in the game yet. |

A target is another character, an entity or `"player"`. An order gives true, or nil and why: `"no such ped"`, `"the ped is dead"`, `"no such target"`, `"the mod is closing"` or a reason of `nav.walk`.

- **Sides only matter to `guard`.** An enemy doesn't attack by itself. Give it `guard` or `fight`.
- **Who a guard knows:** the characters of your mod and the player. It doesn't know the game's own peds or another mod's.
- A friend also gets the player's relationship group.
- **A guard's post:** the guard is there within 3 m of it on the ground and 10 m up or down. The walk there has no time limit. When the guard can't get there, it rests 10 seconds and tries again for as long as the order lasts. No callback tells you, so look at `who:pos()` if your mod needs the guard there. It still fights whoever comes within `radius` of the post.
- **Height:** someone more than 10 m above or below the post is never within `radius`. A guard who is already in a fight with them lets go at 15 m.
- The peds ignore noise and fights that aren't their order.
- The library looks twice a second of game time. Nothing happens while the game is paused.

### Order a group

`npc.group{a, b, c}` makes a group. A spawn that gave nil is skipped. Put each character in a local first, as here. A failed spawn at the end of the braces also puts its reason in the list, and that is an error.

```lua part
local left_guard = npc.spawn(model, left, {side = "enemy"})
local right_guard = npc.spawn(model, right, {side = "enemy"})
local crew = npc.group{left_guard, right_guard}
vh.notify(crew:guard(post, 25) .. " on guard")
```

| Function | What it does |
|---|---|
| `group:stay()`, `:go()`, `:follow()`, `:guard()`, `:fight()`, `:leave()` | The same orders for all of them. Each gives the number of characters that took it. `go` and `guard` spread them round the place. |
| `group:alive()` | How many live. |
| `group:members()` | A list of the characters. |
| `group:side(side)` | Changes the side of them all. |
| `group:clear()` | Removes them all. |

### When they go away

The library deletes every character when your mod reloads or closes. A dead one stays until then, or until you remove it. If an error turns your mod off, the peds stay in the world.

## Send a ped or a car somewhere

`nav` works with any ped, also one you didn't spawn. This whole mod sends a car with a driver to the waypoint on your map:

```lua
local nav = require("nav")
local car, driver, trip
local starting = false

local function clear()
  if driver then vh.delete_entity(driver) end
  if car then vh.delete_entity(car) end
  car, driver, trip = nil, nil, nil
end

vh.page("Courier"):action("Send a car to my waypoint", function()
  if trip or starting then return vh.notify("One is on its way") end
  local to = nav.waypoint()
  if not to then return vh.notify("Set a waypoint on the map first") end
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local road = nav.road(vh.native("ENTITY::GET_ENTITY_COORDS", me, true))
  if not road then return vh.notify("Go near a road first") end
  clear()
  starting = true  -- a spawn takes a few frames
  car = vh.spawn_vehicle(vh.find_model("banshee"), road.pos, road.heading)
  driver = car and vh.spawn_ped(vh.find_model("a_m_y_aa_tourist_casual_mixed_mid_00"), road.pos, road.heading)
  starting = false
  if not driver then return vh.notify("The car or its driver didn't spawn") end
  vh.native("PED::SET_PED_INTO_VEHICLE", driver, car, -1)
  local why
  trip, why = nav.drive(driver, car, to, {
    marker = true,
    timeout_ms = 300000,
    on_end = function(_, state, reason)
      trip = nil
      vh.notify(state == "arrived" and "The car is there!" or "It didn't get there: " .. (reason or state))
    end,
  })
  if not trip then vh.notify("It can't start: " .. why) end
end)

vh.on_unload(clear)
```

| Function | What it does |
|---|---|
| `nav.walk(ped, pos, opts) -> trip, or nil and why` | Sends a ped on foot to `pos`. |
| `nav.drive(ped, vehicle, pos, opts) -> trip, or nil and why` | Sends a ped in the driver's seat to the road nearest `pos`. With `offroad = true` it goes to `pos` itself. |
| `nav.road(pos, max) -> {pos, heading}, or nil` | The road nearest `pos`, at most `max` metres away on the ground, 100 without one. `heading` is in radians, as `vh.spawn_vehicle` takes it. |
| `nav.pavement(pos, max) -> pos, or nil` | A place near `pos` where a ped can stand, at most `max` metres away on the ground, 50 without one. |
| `nav.waypoint() -> pos, or nil` | The player's waypoint on the map. Its `z` is not the height of the ground. `nav.drive` finds the road from it. |
| `trip:state() -> state, reason` | How it is going, see [below](#how-a-trip-ends). |
| `trip:arrived()` | Whether it got there. |
| `trip:left()` | Metres to go in a straight line. nil when the ped is gone. |
| `trip:stop()` | Ends the trip and clears the ped's task. False when it isn't going. |

### Options for a trip

| Option | Default | What it does |
|---|---|---|
| `radius` | 2 on foot, 8 by car | How near counts as there, in metres on the ground. |
| `height` | 10 | How far above or below still counts. |
| `stuck_ms` | 6000 on foot, 15000 by car | How long it may stay in one spot. |
| `retries` | 2 | How often it gets the task again when it is stuck. |
| `timeout_ms` | none | The longest the whole trip may take. |
| `run` | false | `nav.walk` only: run. |
| `speed` | 15 | `nav.drive` only: metres a second. |
| `style` | `0x104087` | `nav.drive` only: a [driving style](../DRIVING.md). This one drives like the game's traffic. |
| `offroad` | false | `nav.drive` only: go to `pos` itself and not to a road. |
| `marker` | none | True for a marker on the map while it goes, or a style of [`vh.marker_add`](lua-game.md#map-markers). |
| `on_stuck(trip, try)` | none | Called when it is stuck, before each new try. The first new try is 2. |
| `on_end(trip, state, reason)` | none | Called once when the trip ends, but not when the mod reloads or closes. |

**Give a car a `timeout_ms`.** Without one a trip may never end, for example when the car drives in circles.

### How a trip ends

| State | Reason | When |
|---|---|---|
| `going` | | On its way. |
| `arrived` | | Within `radius` of the place. |
| `gave_up` | `stuck`, `timeout` | It didn't move for `stuck_ms` and the tries are used up, or `timeout_ms` passed. |
| `lost` | `gone`, `dead`, `left the vehicle` | The ped was deleted or died, or it isn't driving the vehicle now. |
| `stopped` | none, `replaced` | `trip:stop()`, a reload, or a new trip for the same ped. |

A trip that can't start gives nil and a reason: `"no such ped"`, `"the ped is dead"`, `"no such vehicle"`, `"not driving that vehicle"`, `"no road near there"`, `"another trip is starting"` or `"the mod is closing"`. With `"no such vehicle"`, `"not driving that vehicle"` or `"no road near there"`, a trip the ped was already on goes on. The exception is an `on_end` of the old trip that takes the ped out of the car: that trip has ended by then. `"another trip is starting"` means an `on_end` started a trip for a ped that was getting a new one already.

- **Far places:** the game loads roads near the player only. So a far place can give `"no road near there"`.
- **Paused game:** all times are game time, so they stop with it.
- **Noise and fights:** the ped ignores them from its first trip on, and still does after the trip. Turn that off with `PED::SET_BLOCKING_OF_NON_TEMPORARY_EVENTS`.
- A ped that gave up or was stopped has its task cleared. One that arrived keeps it.
- **`nav` never deletes a ped or a car.** Your mod removes what it made, as the sample does.
- The trips stop when the mod reloads or closes. If an error turns the mod off, the ped keeps its last task.

## Good to know

- A wrong argument, or an option with a name or type the library doesn't know, is an error.
- If you catch an error about an option from `who:go`, the character's order is `none`. After any other error the old order goes on.
- An `npc.lua` or `nav.lua` of your own, in the mod's folder or in `scripts\lib`, is used instead of ours.

## Next

- [The errand example](../../examples/errand) sends a car to your waypoint and shows how far it still has to go.
- [The lookout example](../../examples/lookout) has two enemies on guard and a friend who fights them.
- [Missions](lua-modules.md#missions): a list of steps for the player.
- [Spawn cars, people and objects](lua-spawning.md)
