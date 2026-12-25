# Animations, bones and sound in a Lua mod

This page is about making a character move and making something heard: play one of the game's animation clips, turn or grow a bone, and play a sound file of your own, also at a place in the world or on the car radio.

This whole mod makes your character dance at a bar and plays a sound file beside them. Put a short `music.mp3` in the mod's folder first:

```lua
local DICT = "ambient@scenarios@lean@bar@front@dance@rock@med@female_a@average@base"
local CLIP = "base"
local music

local function me() return vh.native("PLAYER::PLAYER_PED_ID") end

local page = vh.page("Dance")

local function start()
  local ok, why = vh.anim.play(me(), DICT, CLIP, {loop = true})
  while not ok and why == "loading" do
    vh.wait(0)
    ok, why = vh.anim.play(me(), DICT, CLIP, {loop = true})
  end
  if not ok then return vh.notify("No dance: " .. tostring(why)) end
  if music then vh.audio.stop(music) end
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", me(), true)
  music, why = vh.audio.play_at("music.mp3", at, 25, {loop = true})
  if not music then vh.notify("No music: " .. tostring(why)) end
end

page:action("Start", function() vh.after(0, start) end)  -- vh.wait works in a timer's function

page:action("Stop", function()
  vh.anim.stop(me(), DICT, CLIP)
  if music then vh.audio.stop(music) music = nil end
end)
```

Pick **Start**, then walk away. The dance stops and the music gets quieter, until it is silent 25 m off.

## Play an animation

Since 0.16.0. A clip is a name inside one of the game's animation dictionaries. **Animations > Clips** in ViceMenu shows the dictionaries and their clips by name. The `vh.anim` functions hash the names for you. They also take the hashes.

| Function | What it does |
|---|---|
| `vh.anim.play(ped, dict, clip, opts) -> ok, why` | Since 0.16.0. Clears what the ped is doing, then plays the clip. Until the dictionary is loaded it asks for it and gives false and `"loading"`. Call it again in a later frame. A blend that is nan or infinite gives false and a reason. |
| `vh.anim.stop(ped, dict, clip, blend_out) -> bool` | Since 0.16.0. Stops that clip. `blend_out` is 1 when left out. With no dictionary it stops everything the ped is doing. false for a `blend_out` that is nan or infinite. |
| `vh.anim.playing(ped, dict, clip) -> bool` | Since 0.16.0. The ped is playing that clip. |
| `vh.anim.exists(dict) -> bool` | Since 0.16.0. The game has a dictionary of that name. |
| `vh.anim.request(dict) -> loaded` | Since 0.16.0. Asks the game to load a dictionary. True once it has. |
| `vh.anim.loaded(dict) -> bool` | Since 0.16.0. It is loaded now. |
| `vh.anim.release(dict) -> bool` | Since 0.16.0. Lets the game unload it when you are done. |

The options of `play`:

| Option | Default | |
|---|---|---|
| `loop` | false | Play it again and again. |
| `duration` | -1 | How long in milliseconds. -1 is the whole clip. |
| `blend_in`, `blend_out` | 0.125 | How the clip fades in and out of what the ped did before. |

Check a name with `vh.anim.exists` first when a player types it in. A name the game doesn't have never loads.

## Turn, move or grow a bone

A bone stays changed on top of whatever animation plays, every frame, until you clear it. This whole mod gives you a big head and holds your left forearm bent:

```lua
local function me() return vh.native("PLAYER::PLAYER_PED_ID") end

local page = vh.page("Bones")

page:toggle("Big head", false, function(on)
  if on then
    vh.bone_transform(me(), "SKEL_HEAD", 0, 0, 0, 2, 2, 2)
  else
    vh.bone_transform_clear(me(), "SKEL_HEAD")
  end
end)

page:toggle("Bent arm", false, function(on)
  if on then
    if not vh.bone_rotation(me(), "SKEL_L_FOREARM", 0, 0, 60) then vh.notify("This ped has no such bone") end
  else
    vh.bone_rotation_clear(me(), "SKEL_L_FOREARM")
  end
end)
```

| Function | What it does |
|---|---|
| `vh.bone_rotation(ped, bone, x, y, z) -> bool` | Since 0.20.0. Turns a bone by degrees about its own axes: `x`, then `y`, then `z`. False for a bone the ped doesn't have. |
| `vh.bone_rotation_clear(ped, bone) -> bool` | Since 0.20.0. Takes your turn off. With no bone it takes all of yours off that ped. False when there was none. |
| `vh.bone_transform(ped, bone, tx, ty, tz, sx, sy, sz) -> bool` | Since 0.28.1. Moves a bone by up to 1 m each way and scales it 0.1 to 4 times. False for a bone the ped doesn't have or a number outside that. |
| `vh.bone_transform_clear(ped, bone) -> bool` | Since 0.28.1. Takes your move and scale off, the same way. |
| `vh.bones(ped, list) -> done, refused, or nil and why` | Since 0.32.0. Changes many bones of one ped in one call, all in the same frame. |

- `bone` is the bone's name, like `"SKEL_L_FOREARM"`, or its tag, a number from 0 to 0xFFFF.
- The bones under it follow. A turned forearm carries the hand.
- 512 bones can be changed at a time since 0.32.0, and 64 before, for all mods and plugins together. One more gives false.
- A turn and a move are separate. Clearing one leaves the other.
- **To lift a whole ped**, give the same offset to `SKEL_PELVIS` (the legs) and `SKEL_SPINE_ROOT` (the upper body). `SKEL_ROOT` is refused. The ped's own coordinates stay where they were.
- Your changes are taken off when the mod closes or reloads.

Since 0.32.0, `vh.bones` takes a list, with one table for each bone. This nods the head and lifts a forearm at once, and F14 gives both back:

```lua
vh.hotkey("F13", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local done, refused = vh.bones(me, {
    {bone = "SKEL_HEAD", rot = {20, 0, 0}},
    {bone = "SKEL_L_FOREARM", rot = {0, 0, 45}, scale = {1.2, 1.2, 1.2}},
  })
  if not done then return vh.notify("Can't: " .. refused) end
  vh.notify(done .. " bones changed, " .. #refused .. " refused")
end)

vh.hotkey("F14", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  vh.bones(me, {{bone = "SKEL_HEAD", clear = true}, {bone = "SKEL_L_FOREARM", clear = true}})
end)
```

| In each table | What the bone gets |
|---|---|
| `bone` | Which one, by name or tag. A bone is in the list once, and the list has at most 1,024. |
| `rot = {x, y, z}` | A turn, as `vh.bone_rotation` does it. |
| `pos = {x, y, z}`, `scale = {x, y, z}` | A move and a scale, as `vh.bone_transform` does it. With only one of the two, `pos` is 0 and `scale` is 1. |
| `clear = true` | Alone. Gives back what your mod set on that bone. |

`done` is how many were done. `refused` lists the bones that weren't, as you named them: one the ped doesn't have, a number out of range, or no room. The others are still set. Some bones can't be bent yet: in a game test one call did 18 of 20. You get nil and `"not on this game build"` when ViceHook can't bend bones there, and then nothing changed. The room a clear gives back is there from the next call.

## Play a sound at a place

Since 0.14.0. `vh.audio.play_at` plays a file from your mod's folder at a spot in the world. It is loudest at the spot, half as loud at half the range and silent at `range`. What counts is how far the game's camera is from it.

This whole mod puts a horn on your car. Put `horn.wav` in the mod's folder, sit in a car and press F7. The sound follows the car:

```lua
local horn, car

vh.hotkey("F7", function()
  car = vh.native("PED::GET_VEHICLE_PED_IS_USING", vh.native("PLAYER::PLAYER_PED_ID"), false)
  if not car then return vh.notify("Sit in a car first") end
  local why
  horn, why = vh.audio.play_at("horn.wav", vh.native("ENTITY::GET_ENTITY_COORDS", car, true), 60)
  if not horn then vh.notify("No horn: " .. why) end
end)

vh.on_frame(function()
  if not horn then return end
  if vh.audio.playing(horn) and vh.native("ENTITY::DOES_ENTITY_EXIST", car) then
    vh.audio.move(horn, vh.native("ENTITY::GET_ENTITY_COORDS", car, true))
  else
    vh.audio.stop(horn)
    horn = nil
  end
end)
```

| Function | What it does |
|---|---|
| `vh.audio.play_at(name, pos, range, opts) -> id or nil, why` | Since 0.14.0. Plays the file at `pos`. `range` is in metres, 30 when you leave it out. |
| `vh.audio.play(name, opts) -> id or nil, why` | Since 0.14.0. Plays the file the same everywhere, for a menu sound or music. |
| `vh.audio.move(id, pos) -> bool` | Since 0.16.0. Moves a `play_at` sound. False for a sound from `play`. |
| `vh.audio.volume(id, volume) -> bool` | Since 0.14.0. Sets the volume, 0 to 1. For a `play_at` sound it is the volume at the spot itself. |
| `vh.audio.playing(id) -> bool` | Since 0.16.0. It is playing, or still loading. |
| `vh.audio.stop(id) -> bool` | Since 0.14.0. Stops it. False when it isn't one of your sounds. |

`opts` is `{volume = 0.5, loop = true}`. Both can be left out: full volume, once.

- **Files:** WAV, MP3, AAC, FLAC and WMA, up to about 12 minutes. The name follows the same rule as [`vh.read_file`](lua-settings-and-files.md). A long file starts a moment later, because it is read in first.
- **Limit:** 16 sounds at once for each mod. One more is an error. A sound that has ended doesn't count.
- **No sound?** `play` and `play_at` give nil and the reason for a file that isn't there. A file that isn't a sound plays nothing, and `ViceHook.log` says why. An N edition of Windows needs Microsoft's Media Feature Pack.
- **Volume:** the sound goes through Windows, not the game's own mixer, so the volume sliders in the game's settings don't change it.
- Your sounds stop when the mod closes, reloads or fails.

## Your own radio station

Since 0.31.0. Your mod can add a station to the game's radio, with your own music. Put the files in a folder of the mod, here `music`. This whole mod plays it with F6 while you sit in a car, and F6 again gives the car its own station back:

```lua
local station

vh.hotkey("F6", function()
  if station and vh.radio.now() == station then
    vh.radio.tune(0)
    return
  end
  if not station then
    local why
    station, why = vh.radio.add("my_station", "My station", "music")
    if not station then return vh.notify("No station: " .. (why or "try again in a few seconds")) end
  end
  if not vh.radio.tune(station) then vh.notify("Get in a car first") end
end)
```

| Function | What it does |
|---|---|
| `vh.radio.add(id, name [, folder]) -> station, or nil and why` | Since 0.31.0. Adds a station with the music in one folder of your mod, or in the mod's own folder without one. `id` is one word that no other mod uses. `name` is what the game calls the station. |
| `vh.radio.remove(station) -> bool` | Since 0.31.0. Takes your station away, by its number or id. A car that plays it goes back to its own. |
| `vh.radio.icon(station, key) -> bool` | Since 0.31.0. Changes the station's picture. `key` is a picture's name or number, as for `vh.ui_picture_swap`. Without this it has the one of Symphony FM. False when the station isn't yours. |
| `vh.radio.tune(station) -> bool` | Since 0.31.0. Tunes the car you sit in, by number or id: to your station, another mod's or the game's. 0 gives the car its own station back. |
| `vh.radio.now() -> station` | Since 0.31.0. The number of the station the car is on, playing or not. nil when there is none. |

- **Files:** `.wav`, `.mp3`, `.flac`, `.wma`, `.m4a` and `.aac`. Folders inside the folder aren't read. A folder outside your mod is an error.
- **You can't pick the station on the car's radio row yet.** It plays when a mod tunes to it.
- `add` gives nil when the folder isn't there or has no music, when your mod has that id already, or when ViceHook refuses it. `ViceHook.log` says why. The radio may not be ready while the game starts, so try again a few seconds later.
- `tune` gives false when there's no such station, when you aren't in a car, or when the game can't tune it. The station that a mod had tuned before has ended by then.
- The music plays only while the car's radio is on.
- Your stations go, and the car gets its own station back, when the mod closes, reloads or is turned off. After an edit the music stops until the new version tunes again.

## Run one of the game's anim scenes

Since 0.30.0. An anim scene is a set of animations with rules for going from one to the next. A gym machine is one. You make the scene, start it, and have a ped walk in once it plays. Its variables, which you set by name or hash, decide what happens next.

```lua
local scene

local function squat()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", me, true)
  if scene then vh.anim_scene.release(scene) end
  local why
  scene, why = vh.anim_scene.make("scripted@activities@gym@squat", {x = at.x, y = at.y, z = at.z, heading = 0})
  if not scene then return vh.notify("No scene: " .. why) end
  for _ = 1, 300 do
    local now = vh.anim_scene.state(scene)
    if not now or now.loaded then break end
    vh.wait(0)
  end
  vh.log("started: ", vh.anim_scene.start(scene))
  for _ = 1, 300 do
    local now = vh.anim_scene.state(scene)
    if not now or now.playing then break end
    vh.wait(0)
  end
  vh.log("walks in: ", vh.anim_scene.enter(scene, me, "ped"))
end

vh.page("Gym"):action("Squat here", function() vh.after(0, squat) end)
```

| Function | What it does |
|---|---|
| `vh.anim_scene.make(scene, origin) -> id or nil, why` | Since 0.30.0. Makes a scene from its name or hash. `origin` is `{x, y, z, heading}` by name. Without it the scene sits at the place in its own file. |
| `vh.anim_scene.bind(id, entry, entity) -> bool` | Since 0.30.0. Puts an entity in the scene before it starts. `entry` is the part it plays. We haven't seen a ped play a scene this way, so use `enter` for a ped. |
| `vh.anim_scene.start(id) -> bool` | Since 0.30.0. Starts it. |
| `vh.anim_scene.enter(id, ped, entry) -> bool` | Since 0.30.0. Has a ped walk into a scene that is playing. `entry` is the part it plays, mostly `"ped"`. Wait until `state` says `playing` first. |
| `vh.anim_scene.state(id) -> table or nil, why` | Since 0.30.0. `loaded`, `started` and `playing` (true or false) and `state`, the hash of the state it is in. nil and `"no such scene"` for an id you don't have. |
| `vh.anim_scene.set_bool(id, var, value) -> bool` | Since 0.30.0. Sets a true or false variable. |
| `vh.anim_scene.set_int(id, var, value) -> bool` | Since 0.30.0. Sets a whole number. 1.5 is an error. |
| `vh.anim_scene.set_float(id, var, value) -> bool` | Since 0.30.0. Sets a number. |
| `vh.anim_scene.set_hash(id, var, value) -> bool` | Since 0.30.0. Sets a hash. A string is hashed for you. |
| `vh.anim_scene.get_bool(id, var) -> bool` | Since 0.30.0. Reads one. false when it was never set. |
| `vh.anim_scene.get_int(id, var) -> n` | Since 0.30.0. The same for a whole number. 0 when it was never set. |
| `vh.anim_scene.get_float(id, var) -> n` | Since 0.30.0. The same for a number. |
| `vh.anim_scene.get_hash(id, var) -> hash` | Since 0.30.0. The same for a hash. |
| `vh.anim_scene.list() -> ids` | Since 0.30.0. The scenes your mod holds. |
| `vh.anim_scene.has(id) -> bool` | Since 0.30.0. Your mod holds this one. |
| `vh.anim_scene.release(id) -> bool` | Since 0.30.0. Lets it go. True once. |

A mod holds up to 4 scenes, and all mods and plugins together up to 16. A mod reaches only its own. They are released when the mod closes.

## Next

- [Make cars, people and objects](lua-spawning.md), so you have someone to animate.
- [Timers and events](lua-timers-and-events.md) for `vh.wait` and doing things later.
