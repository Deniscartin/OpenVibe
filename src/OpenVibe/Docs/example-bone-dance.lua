-- EXAMPLE: movements worked out bone by bone. Tested in the game: the player confirmed that the dance looks right.
-- Worth reusing: waiting for a still pose, measuring bones, arms and legs with joint/aim, bouncing the whole body,
-- a word typed on the keyboard, clean exit. The reasons are in lessons.md, "Moving bones".

-- Dance (ViceHook 0.32.0 or newer)
-- Type "balla" (Italian for "dance") within 3 seconds: Lucia does the horse move, Gangnam style.
-- The game does not have this animation: the movements are worked out here, bone by bone.
-- To stop: type "balla" again, or press W, S, D or SPACE.

local WORD = "BALLA"
local WINDOW_MS = 3000
local BEAT_MS = 60000 / 132      -- beat of the dance
local FADE_MS = 350              -- smooth start and end
local SEARCH = 30.0              -- when you play as Jason, look for Lucia within this many metres
local PROBE = 0.12               -- test movement used to measure the bones, in metres

-- Still pose the movements are built on
local POSE = "ambient@scenarios@stand@dance@hiphop@low@female_a@average@base"
local CLIP = "base"

-- Bones: name and number (the numbers were checked in the game)
local BONES = {
  l_thigh = {"SKEL_L_THIGH", 65478}, r_thigh = {"SKEL_R_THIGH", 6884},
  l_calf = {"SKEL_L_CALF", 55120}, r_calf = {"SKEL_R_CALF", 43312},
  l_foot = {"SKEL_L_FOOT", 45454}, r_foot = {"SKEL_R_FOOT", 33646},
  l_toe = {"SKEL_L_TOE0"}, r_toe = {"SKEL_R_TOE0"},
  l_arm = {"SKEL_L_UPPERARM", 37873}, r_arm = {"SKEL_R_UPPERARM", 46065},
  l_fore = {"SKEL_L_FOREARM", 53675}, r_fore = {"SKEL_R_FOREARM", 54187},
  l_hand = {"SKEL_L_HAND", 34606}, r_hand = {"SKEL_R_HAND", 22798},
  spine = {"SKEL_SPINE0", 14410}, spine1 = {"SKEL_SPINE1"},
}
-- A bone's orientation is measured by moving its child bone a little
local CHILD = {
  l_thigh = "l_calf", r_thigh = "r_calf", l_calf = "l_foot", r_calf = "r_foot",
  l_foot = "l_toe", r_foot = "r_toe", l_arm = "l_fore", r_arm = "r_fore",
  l_fore = "l_hand", r_fore = "r_hand", spine = "spine1",
}
local NEEDED = {"l_thigh", "r_thigh", "l_calf", "r_calf", "l_arm", "r_arm", "l_fore", "r_fore"}

local euler = {order = "A", sign = 1}
local measured             -- measurements: {ped, s, frame}
local dance                -- dance in progress
local starting = false

local function log(text) vh.log("dance: " .. text) end
local function now() return vh.native("MISC::GET_GAME_TIMER") end

---------------------------------------------------------------- maths
local function V(x, y, z) return {x = x, y = y, z = z} end
local function add(a, b) return V(a.x + b.x, a.y + b.y, a.z + b.z) end
local function sub(a, b) return V(a.x - b.x, a.y - b.y, a.z - b.z) end
local function mulv(a, k) return V(a.x * k, a.y * k, a.z * k) end
local function dot(a, b) return a.x * b.x + a.y * b.y + a.z * b.z end
local function cross(a, b)
  return V(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x)
end
local function len(a) return math.sqrt(dot(a, a)) end
local function norm(a)
  local l = len(a)
  if l < 1e-6 then return V(0, 0, 1) end
  return mulv(a, 1 / l)
end
local function mix(a, b, k) return add(mulv(a, 1 - k), mulv(b, k)) end
local function smooth(k)
  k = math.max(0, math.min(1, k))
  return k * k * (3 - 2 * k)
end
local function show(v) return v and ("%.3f %.3f %.3f"):format(v.x, v.y, v.z) or "nothing" end

local I = {1, 0, 0, 0, 1, 0, 0, 0, 1}   -- 3x3 matrices, row by row
local function mul(a, b)
  local r = {}
  for i = 0, 2 do
    for j = 1, 3 do
      r[i * 3 + j] = a[i * 3 + 1] * b[j] + a[i * 3 + 2] * b[3 + j] + a[i * 3 + 3] * b[6 + j]
    end
  end
  return r
end
local function tr(a) return {a[1], a[4], a[7], a[2], a[5], a[8], a[3], a[6], a[9]} end
local function app(m, v)
  return V(m[1] * v.x + m[2] * v.y + m[3] * v.z,
           m[4] * v.x + m[5] * v.y + m[6] * v.z,
           m[7] * v.x + m[8] * v.y + m[9] * v.z)
end
local function axis_rot(u, angle)
  local c, s = math.cos(angle), math.sin(angle)
  local t = 1 - c
  return {
    t * u.x * u.x + c, t * u.x * u.y - s * u.z, t * u.x * u.z + s * u.y,
    t * u.x * u.y + s * u.z, t * u.y * u.y + c, t * u.y * u.z - s * u.x,
    t * u.x * u.z - s * u.y, t * u.y * u.z + s * u.x, t * u.z * u.z + c}
end
local function rx(d) return axis_rot(V(1, 0, 0), math.rad(d)) end
local function ry(d) return axis_rot(V(0, 1, 0), math.rad(d)) end
local function rz(d) return axis_rot(V(0, 0, 1), math.rad(d)) end

-- Turns three measured axes into a clean matrix; nil when the measurement makes no sense
local function frame_from(a, b, c)
  for _, v in ipairs({a, b, c}) do
    if math.abs(len(v) - 1) > 0.25 then return nil end
  end
  if dot(cross(norm(a), norm(b)), norm(c)) < 0.85 then return nil end
  a = norm(a)
  b = norm(sub(b, mulv(a, dot(a, b))))
  c = cross(a, b)
  return {a.x, b.x, c.x, a.y, b.y, c.y, a.z, b.z, c.z}
end

-- The shortest rotation that takes direction a to direction b
local function swing(a, b)
  a, b = norm(a), norm(b)
  local v = cross(a, b)
  local s, c = len(v), dot(a, b)
  if s < 1e-5 then
    if c > 0 then return I end
    local side = cross(a, V(1, 0, 0))
    if len(side) < 0.1 then side = cross(a, V(0, 1, 0)) end
    return axis_rot(norm(side), math.pi)
  end
  return axis_rot(mulv(v, 1 / s), math.atan(s, c))
end

-- Only part (0-1) of a rotation, for smooth starts and ends
local function part(m, w)
  if w >= 0.999 then return m end
  local v = V(m[8] - m[6], m[3] - m[7], m[4] - m[2])
  local s = len(v)
  if s < 1e-5 then return w > 0.5 and m or I end
  return axis_rot(mulv(v, 1 / s), math.atan(s, m[1] + m[5] + m[9] - 1) * w)
end

local function compose(x, y, z, order, sign)
  x, y, z = x * sign, y * sign, z * sign
  if order == "A" then return mul(rx(x), mul(ry(y), rz(z))) end
  return mul(rz(z), mul(ry(y), rx(x)))
end

local function angles(m)
  local x, y, z
  if euler.order == "A" then
    x = math.atan(-m[6], m[9])
    y = math.asin(math.max(-1, math.min(1, m[3])))
    z = math.atan(-m[2], m[1])
  else
    x = math.atan(m[8], m[9])
    y = -math.asin(math.max(-1, math.min(1, m[7])))
    z = math.atan(m[4], m[1])
  end
  return {math.deg(x) * euler.sign, math.deg(y) * euler.sign, math.deg(z) * euler.sign}
end

-- Elbow or knee: a = root, t = point to reach
local function joint(a, t, l1, l2, pole)
  local d = sub(t, a)
  local dist = math.max(math.abs(l1 - l2) + 0.02, math.min(l1 + l2 - 0.004, len(d)))
  local dir = norm(d)
  local along = (l1 * l1 - l2 * l2 + dist * dist) / (2 * dist)
  local out = math.sqrt(math.max(0, l1 * l1 - along * along))
  local side = norm(sub(pole, mulv(dir, dot(pole, dir))))
  return add(a, add(mulv(dir, along), mulv(side, out))), add(a, mulv(dir, dist))
end

---------------------------------------------------------------- game
local function usable(ped)
  return ped and vh.native("ENTITY::DOES_ENTITY_EXIST", ped)
     and not vh.native("ENTITY::IS_ENTITY_DEAD", ped)
end

local function free(ped)
  return usable(ped) and vh.native("PED::IS_PED_ON_FOOT", ped)
     and not vh.native("PED::IS_PED_RAGDOLL", ped)
end

local function find_lucia()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  if not usable(me) then return nil end
  if not vh.native("PED::IS_PED_MALE", me) then return me end
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", me, true)
  local lucia = vh.joaat("player_lucia")
  for _, ped in ipairs(at and vh.nearby("ped", at, SEARCH) or {}) do
    if ped ~= me and usable(ped) and vh.native("ENTITY::GET_ENTITY_MODEL", ped) == lucia then
      return ped
    end
  end
  return nil
end

-- The animation almost frozen on its first frame
local function hold_pose(ped)
  local b = vh.buffer(0x100)
  b:set_u32(0x08, vh.joaat(POSE))
  b:set_u32(0x0C, vh.joaat(CLIP))
  b:set_f32(0x10, 0.0)
  b:set_f32(0x14, 0.002)
  b:set_f32(0x18, 1)
  b:set_f32(0x20, 0.125)
  b:set_f32(0x24, 0.125)
  b:set_i32(0x28, -1)
  b:set_i64(0x40, 1)
  b:set_i64(0x48, 0x8000)
  b:set_f32(0x50, -1)
  vh.native("TASK::PLAY_ENTITY_SCRIPTED_ANIM", ped, b)
end

local function load_dict(dict)
  for _ = 1, 100 do
    if vh.anim.request(dict) then return true end
    vh.wait(50)
  end
  return false
end

-- Bone positions as seen by the character (x right, y forward, z up)
local function positions(ped)
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", ped, true)
  local h = vh.native("ENTITY::GET_ENTITY_HEADING", ped)   -- in radianti
  if not at or not h then return {} end
  local c, s, out = math.cos(h), math.sin(h), {}
  for key, b in pairs(BONES) do
    local p
    local index = vh.native("ENTITY::GET_ENTITY_BONE_INDEX_BY_NAME", ped, vh.joaat(b[1]))
    if index and index >= 0 then p = vh.native("ENTITY::GET_WORLD_POSITION_OF_ENTITY_BONE", ped, index) end
    if p then
      local d = sub(p, at)
      out[key] = V(d.x * c + d.y * s, d.y * c - d.x * s, d.z)
    end
  end
  return out
end

local function clear_bones(ped)
  if vh.native("ENTITY::DOES_ENTITY_EXIST", ped) then
    vh.bone_rotation_clear(ped)
    vh.bone_transform_clear(ped)
  end
end

-- Waits until the pose is still: logs how much the bones still move
local function settle(ped)
  local before, drift, calm = positions(ped), 1, 0
  for _ = 1, 40 do
    vh.wait(100)
    if not free(ped) then return nil end
    local after = positions(ped)
    drift = 0
    for key, p in pairs(after) do
      if before[key] then drift = math.max(drift, len(sub(p, before[key]))) end
    end
    before = after
    calm = drift < 0.007 and calm + 1 or 0
    if calm >= 3 then break end
  end
  log(("pose settled, leftover movement %.1f mm"):format(drift * 1000))
  return true
end

local function probe(ped)
  if not settle(ped) then return nil, "Lucia is busy" end
  local start = positions(ped)
  -- Each axis forwards, backwards, forwards: leftover movement cancels out
  local function shifted(i, k)
    local x, y, z = i == 1 and k or 0, i == 2 and k or 0, i == 3 and k or 0
    vh.bone_transform(ped, "SKEL_PELVIS", x, y, z, 1, 1, 1)
    for _, child in pairs(CHILD) do
      if start[child] then vh.bone_transform(ped, BONES[child][1], x, y, z, 1, 1, 1) end
    end
    vh.wait(70)
    return free(ped) and positions(ped) or nil
  end
  local moved = {}
  for i = 1, 3 do
    local p1 = shifted(i, PROBE)
    local n = p1 and shifted(i, -PROBE)
    local p2 = n and shifted(i, PROBE)
    if not p2 then return nil, "Lucia is busy" end
    moved[i] = {}
    for key, p in pairs(p1) do
      if n[key] and p2[key] then
        moved[i][key] = mulv(sub(mix(p, p2[key], 0.5), n[key]), 0.5 / PROBE)
      end
    end
  end
  vh.bone_transform_clear(ped)
  vh.wait(150)
  if not free(ped) then return nil, "Lucia is busy" end
  local base = positions(ped)

  local function delta(key, i) return moved[i][key] end
  local s, bad = {}, {}
  for key, p in pairs(base) do s[key] = {p = p} end
  for key, child in pairs(CHILD) do
    local axes = {}
    for i = 1, 3 do
      local a, b = delta(child, i), delta(key, i)
      axes[i] = a and b and sub(a, b)
    end
    if axes[1] and axes[2] and axes[3] then
      s[key].w = frame_from(axes[1], axes[2], axes[3])
    end
    if not (s[key] and s[key].w) then
      bad[#bad + 1] = key .. " [" .. show(axes[1] or nil) .. " / " .. show(axes[2] or nil) .. " / " .. show(axes[3] or nil) .. "]"
    end
  end
  for _, text in ipairs(bad) do log("axes not measured: " .. text) end
  local a, b, c = delta("l_thigh", 1), delta("l_thigh", 2), delta("l_thigh", 3)
  local frame = a and b and c and frame_from(a, b, c)
  if not frame then log("pelvis: " .. show(a) .. " / " .. show(b) .. " / " .. show(c)) end
  for _, key in ipairs(NEEDED) do
    if not (s[key] and s[key].w) then return nil, "missing " .. key end
  end
  if not (s.l_foot and s.r_foot and s.l_hand and s.r_hand) then return nil, "hands or feet missing" end
  if not frame then return nil, "pelvis not measured" end
  return {ped = ped, s = s, frame = frame}
end

-- The order in which ViceHook applies angles: tried on the arm
local function find_order(ped, m)
  local arm, fore = m.s.l_arm, m.s.l_fore
  local dl = app(tr(arm.w), sub(fore.p, arm.p))
  vh.bone_rotation(ped, BONES.l_arm[1], 40, 35, 50)
  vh.wait(120)
  if not free(ped) then return false end
  local p = positions(ped)
  vh.bone_rotation_clear(ped, BONES.l_arm[1])
  if not (p.l_arm and p.l_fore) then return false end
  local real = sub(p.l_fore, p.l_arm)
  local best = 1e9
  for _, order in ipairs({"A", "B"}) do
    for _, sign in ipairs({1, -1}) do
      local e = len(sub(app(mul(arm.w, compose(40, 35, 50, order, sign)), dl), real))
      if e < best then best, euler = e, {order = order, sign = sign} end
    end
  end
  vh.wait(60)
  return true
end

local function measure(ped)
  if measured and measured.ped == ped then return measured end
  local m, why
  for try = 1, 3 do
    m, why = probe(ped)
    if m then break end
    log("measurement " .. try .. " failed: " .. why)
    if not free(ped) then return nil, why end
  end
  if not m then return nil, why end
  m.len = {}
  for _, side in ipairs({"l_", "r_"}) do
    for _, c in ipairs({{"thigh", "calf"}, {"calf", "foot"}, {"arm", "fore"}, {"fore", "hand"}}) do
      local l = len(sub(m.s[side .. c[1]].p, m.s[side .. c[2]].p))
      if l < 0.1 or l > 0.7 then return nil, ("odd measurement %s%s %.3f"):format(side, c[1], l) end
      m.len[side .. c[1]] = l
    end
  end
  if not find_order(ped, m) then return nil, "angle order not found" end
  measured = m
  return m
end

local function set_bones(ped, list)
  if vh.bones then return vh.bones(ped, list) end
  for _, e in ipairs(list) do
    if e.rot then vh.bone_rotation(ped, e.bone, e.rot[1], e.rot[2], e.rot[3]) end
    if e.pos then vh.bone_transform(ped, e.bone, e.pos[1], e.pos[2], e.pos[3], 1, 1, 1) end
  end
  return #list, {}
end

---------------------------------------------------------------- choreography
-- Which foot hops on each beat: right, left, right, right, then mirrored
local STEPS = {"r", "l", "r", "r", "l", "r", "l", "l"}

local function wrists(beat)
  local bounce = 0.05 * math.cos(beat * 2 * math.pi)
  -- reins: wrists crossed in front
  local lr, rr = V(0.05, 0.27, -0.22 + bounce), V(-0.05, 0.33, -0.18 + bounce)
  -- lasso: the right arm circles above the head
  local a = beat * 2 * math.pi
  local ll = V(0.04, 0.27, -0.14 + bounce * 0.5)
  local rl = V(0.16 + 0.10 * math.cos(a), 0.06 + 0.10 * math.sin(a), 0.42)
  -- 16 beats of reins, 16 of lasso
  local t = beat % 32
  local k = t < 16 and 1 - smooth(t) or smooth(t - 16)
  if beat < 1 then k = 0 end
  return mix(lr, ll, k), mix(rr, rl, k), mix(V(0.8, -0.2, -0.7), V(1, 0.3, 0.1), k)
end

local function frame_pose(d, beat, w)
  local s, list = d.s, {}
  local function turn(key, r)
    list[#list + 1] = {bone = BONES[key][1], rot = angles(part(r, w))}
  end
  -- Turns a bone from its current direction to the wanted one; carried = how much its parent already moves it
  local function aim(key, child, carried, dir)
    local wc = mul(carried, s[key].w)
    local q = swing(app(carried, sub(s[child].p, s[key].p)), dir)
    turn(key, mul(tr(wc), mul(q, wc)))
    return mul(q, carried)
  end

  local step = math.floor(beat)
  local ph = beat - step
  local foot = STEPS[step % 8 + 1]
  local up = math.sin(ph * math.pi)

  -- Torso and head are left alone: hair and cloth would not follow moved bones.
  -- The bounce moves the whole character (d.drop) and the legs bend to stay on the ground.
  d.drop = (-0.12 + 0.06 * up) * w

  -- Legs
  local mid = mulv(add(s.l_foot.p, s.r_foot.p), 0.5)
  local ground = math.min(s.l_foot.p.z, s.r_foot.p.z)
  for _, side in ipairs({"l", "r"}) do
    local out = side == "l" and -1 or 1
    local lift = side == foot and up or 0
    local hip = s[side .. "_thigh"].p
    local ankle = V(mid.x + out * 0.17, mid.y + 0.06 * lift, ground - d.low + 0.17 * lift)
    local knee, reach = joint(hip, ankle, d.len[side .. "_thigh"], d.len[side .. "_calf"], V(out * 0.45, 1, 0))
    local c1 = aim(side .. "_thigh", side .. "_calf", I, sub(knee, hip))
    local c2 = aim(side .. "_calf", side .. "_foot", c1, sub(reach, knee))
    local fw = s[side .. "_foot"].w
    if fw then turn(side .. "_foot", mul(tr(mul(c2, fw)), mul(rx(-22 * lift), fw))) end
  end

  -- Arms
  local shoulder = {l = s.l_arm.p, r = s.r_arm.p}
  local chest = mulv(add(shoulder.l, shoulder.r), 0.5)
  local lt, rt, rpole = wrists(beat)
  for _, side in ipairs({"l", "r"}) do
    local target = add(chest, side == "l" and lt or rt)
    local pole = side == "l" and V(-0.8, -0.2, -0.7) or rpole
    local elbow, reach = joint(shoulder[side], target, d.len[side .. "_arm"], d.len[side .. "_fore"], pole)
    local c1 = aim(side .. "_arm", side .. "_fore", I, sub(elbow, shoulder[side]))
    aim(side .. "_fore", side .. "_hand", c1, sub(reach, elbow))
    d.want[side .. "_hand"] = reach
  end
  return list
end

---------------------------------------------------------------- start and end
local function release(ped)
  if vh.native("ENTITY::DOES_ENTITY_EXIST", ped) then
    clear_bones(ped)
    if usable(ped) then vh.anim.stop(ped, POSE, CLIP) end
  end
  vh.anim.release(POSE)
end

local function place(d, dz)
  vh.native("ENTITY::SET_ENTITY_COORDS_NO_OFFSET", d.ped, V(d.home.x, d.home.y, d.home.z + dz), true, true, false, -1.0)
end

-- Puts Lucia back at her old height and lets her go
local function let_go(d)
  if not vh.native("ENTITY::DOES_ENTITY_EXIST", d.ped) then return end
  if free(d.ped) then place(d, 0.0) end
  vh.native("ENTITY::FREEZE_ENTITY_POSITION", d.ped, false)
end

vh.on_unload(function()
  if dance then let_go(dance) end
end)

local function finish(d, why)
  if dance == d then dance = nil end
  let_go(d)
  release(d.ped)
  log("dance ended: " .. why)
end

local function fail(ped, why)
  release(ped)
  log("moves did not start: " .. why)
  vh.notify("The Gangnam moves did not start")
end

local function start()
  local ped = find_lucia()
  if not ped then return vh.notify("Lucia is not here: switch to Lucia and try again") end
  if not free(ped) then return vh.notify("Lucia must be standing, outside vehicles") end
  if not load_dict(POSE) then return fail(ped, "pose not loaded") end
  if not free(ped) then return end
  vh.native("TASK::CLEAR_PED_TASKS", ped, true, false)
  hold_pose(ped)
  local on = false
  for _ = 1, 50 do
    vh.wait(50)
    if not free(ped) then return end
    if vh.anim.playing(ped, POSE, CLIP) then on = true break end
  end
  if not on then return fail(ped, "pose did not start") end
  vh.wait(400)
  if not free(ped) then return end
  local m, why = measure(ped)
  if not m then return fail(ped, why) end
  local home = vh.native("ENTITY::GET_ENTITY_COORDS", ped, true)
  if not home then return fail(ped, "position not read") end
  vh.native("ENTITY::FREEZE_ENTITY_POSITION", ped, true)
  dance = {ped = ped, s = m.s, len = m.len, want = {}, t0 = now(), checks = 0, home = home, drop = 0, low = 0}
  log(("dance started; angles %s %d, torso %s, feet %s"):format(euler.order, euler.sign,
      tostring(m.s.spine and m.s.spine.w ~= nil), tostring(m.s.l_foot.w ~= nil)))
  vh.notify("Gangnam Style!")
end

local function toggle()
  if starting then return end
  if dance then
    dance.ending = dance.ending or now()
    return
  end
  starting = true
  vh.after(0, function()
    local ok, err = pcall(start)
    starting = false
    if not ok then log("error while starting: " .. tostring(err)) end
  end)
end

---------------------------------------------------------------- keyboard
local typed, first = 0, 0
vh.on_key(function(key, down)
  if not down or type(key) ~= "string" or #key ~= 1 or not key:match("%a") then return end
  key = key:upper()
  local t = now()
  if typed > 0 and t - first > WINDOW_MS then typed = 0 end
  if key == WORD:sub(typed + 1, typed + 1) then
    typed = typed + 1
  else
    typed = key == WORD:sub(1, 1) and 1 or 0
  end
  if typed == 1 then first = t end
  if typed == #WORD then
    typed = 0
    log("word typed")
    toggle()
  end
end)

vh.on_frame(function()
  -- While you type "balla" the game does not get A and L, so Lucia does not walk
  if typed >= 2 and now() - first <= WINDOW_MS then
    vh.block_input("A")
    vh.block_input("L")
  end

  local d = dance
  if not d then return end
  local t = now()
  if not free(d.ped) then return finish(d, "Lucia is busy") end
  if t - d.t0 > 1000 and not vh.anim.playing(d.ped, POSE, CLIP) then
    return finish(d, "animation interrupted")
  end
  if not d.ending and (vh.key_down("W") or vh.key_down("S") or vh.key_down("D") or vh.key_down("SPACE")) then
    d.ending = t
  end
  if d.ending and t - d.ending >= FADE_MS then return finish(d, "stopped by the player") end

  -- How much lower she really is now: the feet adjust to this
  local at = vh.native("ENTITY::GET_ENTITY_COORDS", d.ped, true)
  if not at then return finish(d, "position not read") end
  d.low = math.max(-0.16, math.min(0.03, at.z - d.home.z))

  local w = smooth((t - d.t0) / FADE_MS)
  if d.ending then w = w * (1 - smooth((t - d.ending) / FADE_MS)) end
  local done, refused = set_bones(d.ped, frame_pose(d, (t - d.t0) / BEAT_MS, w))
  if not done then
    log("bones refused: " .. tostring(refused))
    return finish(d, "bones not available")
  end
  place(d, d.drop)
  if not d.told then
    d.told = true
    local names = {}
    for _, n in ipairs(type(refused) == "table" and refused or {}) do names[#names + 1] = tostring(n) end
    log(("bones moved %d, refused: %s"):format(done, #names > 0 and table.concat(names, ", ") or "none"))
  end
end)

log("ready")
