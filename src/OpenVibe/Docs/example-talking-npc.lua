-- EXAMPLE: people nearby stand up, turn, make a gesture and speak. Tested in the game.
-- ViceHook 0.32.0 or newer.
-- Press M 3 times in 3 seconds: everyone within 5 metres stands up, turns to you,
-- holds a hand on their heart and says one line, once.
-- The mouth follows the voice, and the voice comes from where the person stands.
-- The voice files (m1_l.wav, m1_r.wav, ...) are not included: make them with create_voice and stereo_pair,
-- and put the loudness it returns in MOUTH.

local KEY = "M"
local PRESSES = 3
local WINDOW_MS = 3000
local RADIUS = 5.0         -- how far away people can be, in metres
local MAX_PEDS = 8         -- how many people at most
local GAP_MS = 400         -- pause between one person and the next
local HOLD_MS = 5000       -- how long they hold the hand on the heart
local HEAR_RANGE = 30.0    -- how far the voice carries, in metres
local VOLUME = 1.0         -- 0 to 1
local JAW_DEGREES = 22     -- how far the mouth opens

local DICT = "gameplay@gestures@amb@female@street@standing"
local CLIP = "fst_pos_chesttouch_frontmid_r_001"
local HEART = 0.36         -- point of the animation with the hand on the heart
local MALE = {"m1", "m2", "m3"}
local FEMALE = {"f1", "f2", "f3"}
local HEAD_BONE = 0x5226   -- SKEL_HEAD
-- Loudness of the voice every 40 ms, 0 to 9: moves the mouth
local MOUTH = {
  m1 = "24368963775413568653344200",
  m2 = "3446898447754214678654334420",
  m3 = "34469837865146865434410",
  f1 = "2327994596662266654333210",
  f2 = "1247963666614555433320",
  f3 = "232679746866631566664334310",
}

local presses, round = 0, 0
local busy, gestures = 0, 0
local talking = {}  -- voices playing now

local function now() return vh.native("MISC::GET_GAME_TIMER") end

local function usable(ped)
  return vh.native("ENTITY::DOES_ENTITY_EXIST", ped)
     and not vh.native("ENTITY::IS_ENTITY_DEAD", ped)
end

-- During a mission its characters must not be moved.
-- Outside missions the game marks many ordinary passers-by the same way.
local function in_mission()
  local flow = vh.flow_state()
  return flow ~= nil and flow.ticking == false
end

-- People who drive, fight, flee or belong to a running mission only speak
local function can_move(ped)
  return vh.native("PED::IS_PED_ON_FOOT", ped)
     and not vh.native("PED::IS_PED_FLEEING", ped)
     and not vh.native("PED::IS_PED_RAGDOLL", ped)
     and not vh.native("PED::IS_PED_IN_COMBAT", ped, vh.native("PLAYER::PLAYER_PED_ID"))
     and not (vh.native("ENTITY::IS_ENTITY_A_MISSION_ENTITY", ped) and in_mission())
end

local function in_scenario(ped)
  return vh.native("TASK::IS_PED_ACTIVE_IN_SCENARIO", ped, false)
      or vh.native("TASK::IS_PED_EXITING_SCENARIO", ped, false)
end

-- Left and right volume for a point in the world, as seen by the camera
local function stereo(pos)
  local cam = vh.native("CAM::GET_FINAL_RENDERED_CAM_COORD")
  local rot = vh.native("CAM::GET_FINAL_RENDERED_CAM_ROT", 2)  -- in radians
  if not cam or not rot then return VOLUME * 0.7, VOLUME * 0.7 end
  local dx, dy, dz = pos.x - cam.x, pos.y - cam.y, pos.z - cam.z
  local dist = math.sqrt(dx * dx + dy * dy + dz * dz)
  if dist >= HEAR_RANGE then return 0, 0 end
  local gain = VOLUME * math.min(1, 8 / math.max(dist, 0.1)) * math.min(1, (HEAR_RANGE - dist) / 10)
  local flat = math.max(math.sqrt(dx * dx + dy * dy), 0.1)
  local c, s = math.cos(rot.z), math.sin(rot.z)
  local side = (dx * c + dy * s) / flat     -- -1 left, 1 right
  local front = (dy * c - dx * s) / flat    -- -1 behind, 1 in front
  if front < 0 then gain = gain * (1 + 0.3 * front) end
  side = math.max(-1, math.min(1, side)) * 0.95
  local angle = (side + 1) * math.pi / 4
  return gain * math.cos(angle), gain * math.sin(angle)
end

local function mouth_pos(ped)
  return vh.native("PED::GET_PED_BONE_COORDS", ped, HEAD_BONE, {x = 0, y = 0, z = 0})
      or vh.native("ENTITY::GET_ENTITY_COORDS", ped, true)
end

local function say(ped)
  while #talking >= 7 do vh.wait(100) end  -- ViceHook allows 16 sounds at once
  if not usable(ped) then return end
  local pos = mouth_pos(ped)
  if not pos then return end
  local names = vh.native("PED::IS_PED_MALE", ped) and MALE or FEMALE
  local name = names[math.random(#names)]
  local l, r = stereo(pos)
  local left, why = vh.audio.play(name .. "_l.wav", {volume = l})
  local right = left and vh.audio.play(name .. "_r.wav", {volume = r})
  if not left then return vh.log("voice not played: " .. tostring(why)) end
  talking[#talking + 1] = {left = left, right = right, ped = ped, mouth = MOUTH[name], t0 = now()}
end

-- Plays the gesture from FROM (0-1) at SPEED
local function clip(ped, from, speed)
  local b = vh.buffer(0x100)
  b:set_u32(0x08, vh.joaat(DICT))
  b:set_u32(0x0C, vh.joaat(CLIP))
  b:set_f32(0x10, from)
  b:set_f32(0x14, speed)
  b:set_f32(0x18, 1)
  b:set_f32(0x20, 0.125)
  b:set_f32(0x24, 0.125)
  b:set_i32(0x28, -1)
  b:set_i64(0x40, 1)
  b:set_i64(0x48, 0x8000)
  b:set_f32(0x50, -1)
  vh.native("TASK::PLAY_ENTITY_SCRIPTED_ANIM", ped, b)
end

local function phase(ped)
  if not vh.anim.playing(ped, DICT, CLIP) then return nil end
  return vh.native("ENTITY::GET_ENTITY_ANIM_CURRENT_TIME", ped, vh.joaat(DICT), vh.joaat(CLIP))
end

local function gesture(ped)
  -- Someone sitting or leaning gets up with their own animation
  if in_scenario(ped) then
    vh.native("TASK::CLEAR_PED_TASKS", ped, true, false)
    for _ = 1, 50 do
      vh.wait(100)
      if not usable(ped) then return end
      if not in_scenario(ped) then break end
    end
  end

  -- Turns to the player
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", vh.native("PLAYER::PLAYER_PED_ID"), true)
  if at then
    vh.native("TASK::TASK_TURN_PED_TO_FACE_COORD", ped, at, 1200)
    vh.wait(1200)
  end
  for _ = 1, 60 do
    if vh.anim.request(DICT) then break end
    vh.wait(50)
  end
  if not usable(ped) then return end

  -- Raises the hand
  vh.native("TASK::CLEAR_PED_TASKS", ped, true, false)
  clip(ped, 0.12, 1)
  local reached = false
  for _ = 1, 160 do
    vh.wait(50)
    if not usable(ped) then return end
    local p = phase(ped)
    if p and p >= HEART - 0.02 then reached = true break end
  end
  if not reached then
    vh.log("gesture did not start")
    return say(ped)
  end

  -- Holds it on the heart and speaks, then lowers it
  clip(ped, HEART, 0.005)
  gestures = gestures + 1
  vh.wait(300)
  say(ped)
  vh.wait(math.max(0, HOLD_MS - 300))
  if not usable(ped) then return end
  if phase(ped) then
    clip(ped, HEART, 1)
    vh.wait(1300)
    if usable(ped) then vh.anim.stop(ped, DICT, CLIP) end
  end
end

local function perform(ped)
  if not usable(ped) then return end
  if not can_move(ped) then return say(ped) end
  -- Not distracted while the scene lasts, then back to how it was
  local before = vh.native("PED::_GET_BLOCKING_OF_NON_TEMPORARY_EVENTS", ped)
  vh.native("PED::SET_BLOCKING_OF_NON_TEMPORARY_EVENTS", ped, true)
  gesture(ped)
  if vh.native("ENTITY::DOES_ENTITY_EXIST", ped) then
    vh.native("PED::SET_BLOCKING_OF_NON_TEMPORARY_EVENTS", ped, before and true or false)
  end
end

local function start()
  if busy > 0 then return end
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", me, true)
  local crowd = {}
  for _, ped in ipairs(at and vh.nearby("ped", at, RADIUS) or {}) do
    if ped ~= me and vh.native("PED::IS_PED_HUMAN", ped) and usable(ped) then
      crowd[#crowd + 1] = ped
      if #crowd >= MAX_PEDS then break end
    end
  end
  if #crowd == 0 then return vh.notify("Nobody within " .. RADIUS // 1 .. " metres") end
  busy, gestures = #crowd, 0
  vh.anim.request(DICT)
  for i, ped in ipairs(crowd) do
    vh.after((i - 1) * GAP_MS, function()
      perform(ped)
      busy = busy - 1
      if busy == 0 then
        vh.log("example: people " .. #crowd .. ", gestures done "  .. gestures)
        vh.anim.release(DICT)
      end
    end)
  end
end

vh.hotkey(KEY, function()
  if presses == 0 then
    round = round + 1
    local mine = round
    vh.after(WINDOW_MS, function() if round == mine then presses = 0 end end)
  end
  presses = presses + 1
  if presses >= PRESSES then
    presses = 0
    start()
  end
end)

-- Every frame: the voice stays on the person and the mouth follows the audio
vh.on_frame(function()
  for i = #talking, 1, -1 do
    local t = talking[i]
    local exists = vh.native("ENTITY::DOES_ENTITY_EXIST", t.ped)
    if not exists or not vh.audio.playing(t.left) then
      if exists then vh.bone_rotation_clear(t.ped, "FB_JAW") end
      vh.audio.stop(t.left)
      if t.right then vh.audio.stop(t.right) end
      table.remove(talking, i)
    else
      local pos = mouth_pos(t.ped)
      if pos then
        local l, r = stereo(pos)
        vh.audio.volume(t.left, l)
        if t.right then vh.audio.volume(t.right, r) end
      end
      local at = (now() - t.t0) / 40
      local k = math.floor(at)
      local a = (t.mouth:byte(k + 1) or 48) - 48
      local b = (t.mouth:byte(k + 2) or 48) - 48
      local open = (a + (b - a) * (at - k)) / 9
      vh.bone_rotation(t.ped, "FB_JAW", open * JAW_DEGREES, 0, 0)
    end
  end
end)
