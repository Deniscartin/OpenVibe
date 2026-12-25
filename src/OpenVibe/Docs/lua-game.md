# Map markers, weapons, clothes and story in a Lua mod

This page has the `vh` functions that change the game itself: markers on the map, weapons and ammo, what a ped wears, shops, the story, the camera and the game's own numbers.

This whole mod marks a place on the map and hands you a pistol:

```lua
local PISTOL = "WEAPONSPEC_PISTOL_SERVICE_DEFAULT"
local mark

local function me() return vh.native("PLAYER::PLAYER_PED_ID") end

local page = vh.page("Stash")

page:action("Mark this place", function()
  if mark then vh.marker_remove(mark) end
  mark = vh.marker_add(vh.native("ENTITY::GET_ENTITY_COORDS", me(), true), "objective")
  if not mark then return vh.notify("The game made no marker") end
end)

page:action("Take the pistol", function()
  if vh.give_weapon(me(), PISTOL) then vh.notify("You have the pistol") else vh.notify("The game said no") end
end)
```

Open the page, pick **Mark this place**, then look at the minimap. The marker goes when the mod closes or reloads.

<!-- picture: lua-game | the minimap with the marker of the first mod on this page, and its menu page open beside it -->

Natives do the rest: health, the clock, the weather. See [Natives](lua-natives.md).

## Map markers

| Function | What it does |
|---|---|
| `vh.marker_add(pos, style) -> id or nil` | Since 0.12.0. A marker on the map and minimap. `style` is `"waypoint"` (the default), `"friendly"`, `"objective"`, `"safehouse"` or a style hash. nil for a place that is nan or infinite. |
| `vh.marker_add_for(entity, style) -> id or nil` | Since 0.12.0. One that follows an entity. |
| `vh.marker_move(id, pos) -> bool` | Since 0.12.0. Moves it. false for a place that is nan or infinite, and nothing changes. |
| `vh.marker_remove(id) -> bool` | Since 0.12.0. Takes it off the map. |
| `vh.marker_name(id, label) -> bool` | Since 0.12.0. Names it with one of the game's text labels, by its key (`"CT_CONTACTS"` shows "Contacts") or its hash. |
| `vh.marker_info(id) -> table or nil` | Since 0.18.0. What the game holds for it now: `style`, `sprite`, `category` (the pause map filter row it shows under) and `scale`. nil when it can't be read. |

A function that takes an id gives `false` for one it doesn't know. It knows every marker that was made through ViceHook, also by another mod or a plugin, so keep to the ids you got yourself. The game's own markers are refused. [examples/map-markers](../../examples/map-markers) keeps up to 20 places and follows your car once you get out.

## Map icons: change a marker's sprite, colour and size

| Function | What it does |
|---|---|
| `vh.marker_sprite(id, sprite) -> bool` | Since 0.18.0. Its icon: one of the game's `blip_` names, such as `"blip_location_bank"`, a sprite hash, or a sprite of your own from `vh.map_sprite`. |
| `vh.marker_colour(id, colour) -> bool` | Since 0.18.0. Its colour: `"red"`, `"green"`, `"light_blue"`, `"yellow"`, `"gold"`, `"orange"`, `"purple"`, `"pink"`, `"white"`, `"grey"`, a blip modifier hash, or `nil` for the style's own. |
| `vh.marker_scale(id, scale) -> bool` | Since 0.18.0. Its size as a multiple of the icon's own, above 0 and up to 10. It works since 0.32.0, and stays when the icon changes. In older versions it gives true and changes nothing. false for an id it doesn't know, or a game version ViceHook doesn't know. |

This puts a yellow bank icon where you stand:

```lua
local mark

vh.page("Bank icon"):action("Put it here", function()
  if mark then vh.marker_remove(mark) end
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  mark = vh.marker_add(vh.native("ENTITY::GET_ENTITY_COORDS", me, true))
  if not mark then return vh.notify("The game made no marker") end
  vh.marker_sprite(mark, "blip_location_bank")
  vh.marker_colour(mark, "yellow")
end)
```

## Your own map icon from a picture

| Function | What it does |
|---|---|
| `vh.picture_dictionary(dictionary) -> true, or nil and why` | Since 0.21.0. Loads a texture dictionary your mod streams as a loose file, `loose\<mod>\stream\<dictionary>.ztd` in the mods folder. nil and `"loading"` while the game loads it, nil and `"no such dictionary"` when there is none by that name. |
| `vh.map_sprite(dictionary, texture) -> sprite, or nil and why` | Since 0.21.0. A map sprite from one picture of a loaded dictionary, for `vh.marker_sprite`. |
| `vh.map_sprite_swap(sprite, dictionary, texture) -> bool` | Since 0.21.0. Shows your picture in place of one of the game's map sprites, everywhere the game uses it. `sprite` is its blip name (`"blip_location_bank"`) or its hash. Before, about one sprite in four didn't change. Since 0.32.0, it is meant to cover every sprite with a picture of its own. We checked 3 of them in the game. |
| `vh.map_sprite_restore(sprite) -> bool` | Since 0.21.0. Gives back one you swapped. With no sprite it gives back all of your mod's. `false` for one you didn't swap, or that another mod swapped after you. |

A PNG in your mod's folder doesn't work here. The picture has to be in a dictionary, and the dictionary needs vicerpf's mod loader. [How to package a mod](../PACKAGE.md) says how to make one. Call `vh.picture_dictionary` until it gives `true`, then stop:

```lua
local spot = {x = 100.0, y = 200.0, z = 30.0}

local function place()
  local ready, why = vh.picture_dictionary("mymod_pictures")
  if not ready then
    if why == "loading" then vh.after(100, place) else vh.log("no pictures: " .. tostring(why)) end
    return
  end
  local sprite = vh.map_sprite("mymod_pictures", "star")
  local mark = sprite and vh.marker_add(spot)
  if mark then vh.marker_sprite(mark, sprite) end
end
place()
```

Some of the game's sprites draw the same picture. A swap changes all of those, and the last swap of a picture shows. 44 sprites have no picture of their own, and a swap of one gives false since 0.32.0. For 347 sprites, such as `blip_location_bank`, the pause map draws another sprite in its place. All but 3 of those have the same picture, so one swap covers both. That comes from the game's files and code. No game test has shown it yet.

The map tints a sprite with its marker's colour, so use a white picture. The dictionary stays loaded until the plugins reload. The sprites and swaps are given back when the mod closes or reloads.

## Weapons and ammo

| Function | What it does |
|---|---|
| `vh.give_weapon(ped, weapon) -> bool` | Since 0.12.0. Gives a ped a weapon, by name or hash. `true` when the ped has it afterwards. `vh.weapons()` has the hash of each. Since 0.32.0, `ViceHook.log` says it once for each name that gave nothing and isn't in ViceHook's own list, up to 32 names a mod. |
| `vh.weapons() -> list, or nil and why` | Since 0.32.0. Every weapon of the game. nil and `"pending"` until the list has been read. |
| `vh.find_weapon(name) -> weapon, or nil and why` | Since 0.32.0. One weapon of that list, by its `name`, its `id`, its hash or the name `vh.give_weapon` takes. Capitals don't matter. nil and `"no such weapon"` when the game has none. |
| `vh.ped_ammo(ped) -> list, or nil and why` | Since 0.29.2. The weapons a ped has out on it. Each has `weapon` (its hash), `magazine_size`, `rounds` (in the magazine) and `total` (the magazine and the spare rounds). |
| `vh.ped_ammo_set(ped, weapon, rounds, total) -> bool` | Since 0.29.2. Sets one weapon's rounds and total, `0 <= rounds <= total <= 100000`. Anything else is an error. `false` for a weapon that isn't in the list of `vh.ped_ammo`. |
| `vh.weapon_stat(weapon, stat) -> number, or nil and why` | Since 0.29.2. One of a weapon type's aim numbers. |
| `vh.weapon_stat_set(weapon, stat, value) -> bool` | Since 0.29.2. Changes one, 0 to 100. It works from the next shot. |
| `vh.weapon_stat_clear(weapon, stat) -> bool` | Since 0.29.2. Gives back one of your changes, or with no `stat` all of them for that weapon. |
| `vh.wheel_item_add(item) -> bool, or nil and why` | Since 0.29.2. Puts a weapon your mod's catalogue adds in the player's weapon wheel. ViceHook gives it again whenever the game takes it away, as it does when a session starts. |
| `vh.wheel_item_remove(item) -> bool, or nil and why` | Since 0.29.2. Takes it out. An item the player had before you added it stays. Since 0.31.0, false for one another mod added after you. |
| `vh.wheel_item_has(item) -> bool, or nil and why` | Since 0.29.2. Whether the wheel has it now. |

A weapon's name starts with `WEAPONSPEC_`, and its hash works too. [menu/weaponlist.h](../../menu/weaponlist.h) has the hash of every weapon in ViceMenu's list. This fills the magazine of everything you have out:

```lua
vh.hotkey("F13", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local list, why = vh.ped_ammo(me)
  if not list then return vh.notify("Can't tell: " .. tostring(why)) end
  for _, w in ipairs(list) do
    vh.ped_ammo_set(me, w.weapon, w.magazine_size, math.max(w.total, w.magazine_size))
  end
  vh.notify(#list .. " weapons filled")
end)
```

- Each weapon in `vh.weapons()` has `name` (what the game calls it, in the player's language), `hash` (what `vh.give_weapon` takes), `key` (the same as 8 hex digits, for `vh.thumb`), `id` (its name in the game's files), `label` and `kind`, which is always `"weapon"`. `name` and `id` are `""` when there is none. Ammo isn't in the list.
- vicerpf 0.7.0 or newer reads that list from the player's own game files. The first time takes a few seconds, and until then you get `"pending"`. Every call of `vh.weapons` and `vh.find_weapon` reads the list again, so call it once and keep what you got.
- `vh.ped_ammo` lists only a weapon the game has an object for. One the ped carries but doesn't have out on the body isn't in it.
- The ammo you set stays when the mod closes.
- The stats are `"accuracy_spread"` (how far bullets scatter), `"recoil_accuracy_max"` (how wide the aim circle can open), `"recoil_error_time"` and `"recoil_recovery_rate"`.
- **A stat belongs to the weapon type.** The change is for the player and every ped that holds that weapon, until you clear it or the mod closes.
- [A weapon of your own in the wheel](../research/weapon-wheel.md) says what the catalogue needs. [examples/weapon-kit](../../examples/weapon-kit) gives a set of weapons at once.

## Clothes and body

| Function | What it does |
|---|---|
| `vh.ped_worn(ped) -> list, or nil and why` | Since 0.28.1. What a ped wears. Each piece is `{item = hash, category = hash}`. `item` is what `vh.item_count` takes, and `category` is the slot it is worn in. |
| `vh.ped_worn_remove(ped, item) -> bool, or nil and why` | Since 0.28.1. Takes one piece off. `true` when it's gone within 60 frames. |
| `vh.ped_worn_remove_categories(ped, categories) -> bool, or nil and why` | Since 0.28.1. Takes off every piece of 1 to 64 categories, a list of hashes or names. |
| `vh.ped_worn_keys(ped) -> list, or nil and why` | Since 0.29.2. The pieces of `vh.ped_worn` in the same order, each with `key` too: 12 bytes, as a string, that name the piece for this ped's body. A piece with no version for that body has no `key`. |
| `vh.ped_worn_equip(ped, key) -> bool, or nil and why` | Since 0.29.2. Puts a piece on a ped by its key. It waits for the game to load it, up to 420 frames, and every Lua mod waits with it. `true` when the ped wears it afterwards. A string that isn't 12 bytes long is an error. |
| `vh.ped_body(ped) -> list, or nil and why` | Since 0.28.1. A ped's body controls, the values the game shapes a body with. Each is `{id = hash, value = number}`. |
| `vh.ped_body_set(ped, id, value) -> bool, or nil and why` | Since 0.28.1. Sets one, by its id or its name, from -10 to 10. `false` when the ped has no such control or the game kept another value. |

This takes the last piece off and puts it back on:

```lua
local off
vh.page("Clothes"):action("Last piece off or on", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  if off then
    vh.notify(vh.ped_worn_equip(me, off) and "Back on" or "The game didn't put it on")
    off = nil
    return
  end
  local list = vh.ped_worn_keys(me)
  local last = list and list[#list]
  if not last or not last.key then return vh.notify("Nothing to take off") end
  if vh.ped_worn_remove(me, last.item) then off = last.key vh.notify("Off") end
end)
```

- In a key, the high half of byte 8 (counting from 0) is the gender. A key fits the body it was made for.
- `false` from a removal means the ped doesn't wear the piece or the game kept it.
- The game puts back a body control that its animation drives.
- **These calls hold up every Lua mod until they're done**, not only yours. The game goes on. `vh.ped_worn_equip` takes up to 420 frames, which is 7 seconds at 60 frames a second. The two removals take up to 60 frames. So don't call them in a loop over many peds.

## Items, awards and shops

| Function | What it does |
|---|---|
| `vh.item_count(ped, item) -> count or nil` | Since 0.19.0. How many of an item a ped has, by the item's name or hash. A piece of clothing the player owns counts 1 or more. |
| `vh.wardrobe(ped) -> list, or nil and why` | Since 0.30.0. The keys of the items in the player's wardrobe, in the game's order. Items a mod granted are in it too. Read it once and use the list. nil for a ped that isn't the player's, or before the game has filled it. |
| `vh.item_award(award) -> id or nil` | Since 0.19.0. Gives the player one of the game's awards, by name or hash: its items go to the inventory and its unlocks open. nil when the game refuses, for example because it was given before. **It stays with the save.** |
| `vh.shop_items(shop) -> list or nil` | Since 0.19.0. What a shop offers, each `{item, category}`. `shop` is its name in the game's shop catalogue (`"catalog_shop_sp"`) or its hash. The gun counter is `0x15812A9B`. nil too while the game's item catalogue is still loading. |
| `vh.shop_item_add(shop, item, category) -> bool` | Since 0.19.0. Puts an item in a shop's list. `false` when the shop or the item isn't there. Or while the game's item catalogue is still loading. |
| `vh.shop_item_remove(shop, item, category) -> bool` | Since 0.19.0. Takes one out. With no category, from all of them. |
| `vh.shop_clear() -> bool` | Since 0.19.0. Undoes your mod's shop changes now. |

This says how many items the gun counter offers:

```lua
vh.page("Gun counter"):action("How many items?", function()
  local list = vh.shop_items(0x15812A9B)
  vh.notify(list and #list .. " items" or "The shop isn't there")
end)
```

Your shop changes are undone when the mod closes or reloads. A pair another mod changed after you is left alone. When the game loads its item catalogue again, your changes are gone and you have to make them again.

A session has room for 4096 different lists, over all mods and shops. After that, an add that needs a new one gives false and `ViceHook.log` says why. Taking out still works. But an item of the game's that a mod took out can then stay out until every plugin reloads.

### Make an item

An item of your own is a copy of one the game has. Three things can be made, each a copy:

| Function | What it does |
|---|---|
| `vh.item_info_add(new_key, clone_key) -> bool, or nil and why` | Since 0.29.2. Makes an item: `new_key` is its name or hash, `clone_key` the game's item it copies. All mods together can make 40 changes to items in one run of the game. Since 0.31.0, an edit of your mod uses none for an item that `main.lua` adds again from the same `clone_key` while it loads. false too while the game's item catalogue is still loading: try again a second later. |
| `vh.item_info_remove(key) -> bool, or nil and why` | Since 0.29.2. Takes out one this mod made. Since 0.31.0 it's false while another item of your mod is a copy of it. |
| `vh.item_info_has(key) -> bool, or nil and why` | Since 0.29.2. Whether the game finds the item, its own ones included. |
| `vh.award_add(new_key, item, like) -> bool, or nil and why` | Since 0.29.2. Makes an award that puts `item` in the wardrobe. `like` is a piece of clothing that one of the game's awards gives, of the same kind. When the game's data refuses it, you get false without a reason, and `ViceHook.log` says why. All mods together can make 40 changes to awards in one run. |
| `vh.award_remove(key) -> bool, or nil and why` | Since 0.29.2. Takes out one this mod made. |
| `vh.award_has(key) -> bool, or nil and why` | Since 0.29.2. Whether the game finds the award. |
| `vh.item_price_add(item, like) -> bool, or nil and why` | Since 0.29.2. Gives `item` the price of `like`, an item the store has a price for. All mods together can make 40 changes to prices in one run. |
| `vh.item_price_remove(item) -> bool, or nil and why` | Since 0.29.2. Takes out one this mod made. |
| `vh.item_price_has(item) -> bool, or nil and why` | Since 0.29.2. Whether the game finds a price for the item. |

Each `_add` gives `false` for a key the game already has, a copy source it doesn't have, or a game build ViceHook can't read.

**A made item lasts one session.** The game drops an item it doesn't know when it loads a save. So make it each time the mod starts and grant the award again when the player has none. All three adds give `false` while the game still loads its items, so this waits until the game finds the one to copy. It looks once a second, 60 times at most. Put your own names in place of these:

```lua
local function add_jacket(tries)
  if not vh.item_info_has("some_stock_jacket") then
    if tries > 1 then
      vh.after(1000, function() add_jacket(tries - 1) end)
    else
      vh.log("the game has no item some_stock_jacket")
    end
    return
  end
  local ok = (vh.item_info_has("my_jacket") or vh.item_info_add("my_jacket", "some_stock_jacket"))
    and (vh.award_has("my_jacket_award") or vh.award_add("my_jacket_award", "my_jacket", "some_stock_jacket"))
  if not ok then  -- ViceHook.log says why. A few more tries, in case the game needs a moment.
    if tries > 1 then vh.after(1000, function() add_jacket(math.min(tries - 1, 5)) end) end
    return
  end
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  if (vh.item_count(me, "my_jacket") or 0) == 0 then vh.item_award("my_jacket_award") end
end
vh.after(0, function() add_jacket(60) end)
```

`vh.item_info_add` only makes the item known. It sets no model, no place in the wardrobe and no price. Give it to the player through an award, as above. `vh.give_weapon` doesn't give it. A price doesn't put the item in a shop: `vh.shop_item_add` does. Everything a mod made is taken out when it closes or reloads.

## The story

| Function | What it does |
|---|---|
| `vh.missions() -> list` | Since 0.16.0. The story's missions in order. Each has `node` (its number in the story flow), `title` (empty where it isn't known), `id`, `kind`, `chapter`, `order` and `self_start` (it starts by itself once its node comes on). |
| `vh.flow_state() -> table or nil` | Since 0.12.0. The story flow: `running`, `ticking` (false while a mission holds it), `busy` and `active` (how many nodes). |
| `vh.flow_active() -> list or nil` | Since 0.12.0. The active nodes' ids. |
| `vh.flow(line) -> ok, text` | Since 0.12.0. The console's `flow` command: `""` for the status, `"active 300"`, `"pass 0x1234ABCD"`, `"arm 0x1234ABCD"`. |

This lists the missions of the first chapter:

```lua
local page = vh.page("Missions")
for _, m in ipairs(vh.missions()) do
  if m.chapter == 1 and m.title ~= "" then
    page:action(m.title, function() vh.notify(string.format("%s, node 0x%08X", m.title, m.node)) end)
  end
end
```

The three `flow` functions work on game build 1.0.2.1 only. `pass` and `arm` change where the story stands, and the next save keeps it, so copy your save first. [The flow command](console-flow.md) says what each line does.

To know when the game saves, or to hold a save back, see [Know when the game saves](lua-timers-and-events.md#know-when-the-game-saves).

## Camera and picture

| Function | What it does |
|---|---|
| `vh.camera_view_mode() -> 0 or 2, or nil and why` | Since 0.29.2. The view on foot: 0 third person, 2 first person. At first you get nil and a reason that starts with `not yet`. Ask again a few frames later. |
| `vh.camera_view_mode_set(mode) -> bool` | Since 0.29.2. Asks for a view every frame until you give it back with -1. Anything but 0, 2 and -1 is an error. Since 0.31.0, -1 only ends your own mod's request, and is false when it has none. |
| `vh.timecycle_var(var) -> number or nil` | Since 0.19.0. One of the game's time-cycle values this frame, by name (`"postfx_exposure"`) or hash. nil for a name the game doesn't have. |
| `vh.timecycle_var_set(var, value) -> bool` | Since 0.19.0. Holds it every frame, over the weather and the game's own changes. false for a value that is nan or infinite. |
| `vh.timecycle_var_clear(var) -> bool` | Since 0.19.0. Gives it back. With no name, all of the mod's. |

This holds the picture's exposure while a switch is on:

```lua
vh.page("Picture"):toggle("Bright", false, function(on)
  if on then
    local now = vh.timecycle_var("postfx_exposure")
    if now then vh.timecycle_var_set("postfx_exposure", now + 1.0) end
  else
    vh.timecycle_var_clear("postfx_exposure")
  end
end)
```

The game eases exposure in over 1 to 2 s. The view and the values are given back when the mod closes or reloads. When the view is given back it goes to third person first.

## Game fields

ViceHook knows some numbers inside the game by name, such as a car's engine speed or how much snow lies.

| Function | What it does |
|---|---|
| `vh.game_field(entity, name) -> value, or nil and why` | Since 0.20.0. Reads a field. A field of the world, such as `weather.snow_level`, belongs to no entity: give nil. |
| `vh.game_field_set(entity, name, value) -> bool` | Since 0.20.0. Writes it. false for a value that is nan or infinite. |
| `vh.game_field_info(name) -> known, text` | Since 0.20.0. `true` and what the field is, or `false` and why this game build hasn't got it. |

This shows the engine's speed while you drive. The game keeps it in radians a second, and times 9.549 makes it rpm:

```lua
vh.on_frame(function()
  local car = vh.native("PED::GET_VEHICLE_PED_IS_USING", vh.native("PLAYER::PLAYER_PED_ID"), false)
  if not car then return end
  local speed = vh.game_field(car, "vehicle.engine.speed")
  if speed then vh.draw.text(string.format("%d rpm", math.floor(speed * 9.549)), 0.05, 0.60, 0.03, 0xFFFFFFFF) end
end)
```

- [The game's functions and fields](cpp-engine.md) has every name, its unit and its values.
- ViceHook finds the fields in the game's code, so most keep working after a game update. When it can't find one you get nil and the reason.
- A write is the raw value. The game's own checks don't run, so a bad one can crash the game.

## Loose files

| Function | What it does |
|---|---|
| `vh.stream_files(type, from, count) -> files, total, or nil` | Since 0.19.0. The loose streamed files vicerpf's mod loader registered. Each has `name`, `hash`, `type`, `key`, `index`, `replaced` (it took a game file's place) and `added` (it's new). |

`type` is `"clip_dictionary"` (animations), a number, or nil for all. The list comes a page at a time: `from` starts at 1 and `count` is up to 256. `total` says how many there are. The list is empty before the game has registered them. nil means the loader isn't there: it needs `vicerpf_mods.dll` 0.2.2 or newer.

## Next

- [HUD messages, the phone and the pause menu](lua-hud-and-phone.md)
- [Spawn vehicles, peds and objects](lua-spawning.md)
- [Vehicles: parts, paint, plates and pedals](lua-vehicles.md)
