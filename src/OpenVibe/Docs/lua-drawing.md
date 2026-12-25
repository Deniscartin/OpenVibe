# Draw on the screen from a Lua mod

Draw boxes, lines, text and pictures over the game from a Lua mod, with the fonts and pictures you can use. You can also draw [at places in the world](#draw-in-the-world).

This whole mod shows the clock and your speed in the top right corner:

```lua
local WHITE, ORANGE, BACK = 0xFFFFFFFF, 0xFF8000FF, 0x101418C0

vh.on_frame(function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  local car = vh.native("PED::GET_VEHICLE_PED_IS_USING", me, false)
  local clock = ("%02d:%02d"):format(vh.native("CLOCK::GET_CLOCK_HOURS"), vh.native("CLOCK::GET_CLOCK_MINUTES"))

  vh.draw.rect(0.86, 0.03, 0.12, car and 0.10 or 0.055, BACK)
  vh.draw.text(clock, 0.97, 0.035, 0.04, WHITE, 2)
  if car then
    local kmh = vh.native("ENTITY::GET_ENTITY_SPEED", car) * 3.6
    vh.draw.text(("%d km/h"):format(kmh // 1), 0.97, 0.08, 0.025, WHITE, 2)
    vh.draw.rect(0.87, 0.115, 0.10 * math.min(kmh / 200, 1), 0.006, ORANGE)
  end
end)
```

## How drawing works

- What you draw shows for one frame, so draw in a function you give to `vh.on_frame`.
- Places and sizes run from 0 to 1 of the game's window, from the top left. `0.5, 0.5` is the middle.
- A colour is `0xRRGGBBAA`: two digits each for red, green, blue and how solid it is. `0xFF0000FF` is solid red, `0xFF000080` half see-through, and an ending of `00` draws nothing.
- Things drawn later go on top.
- The size of a text and the width of a line are fractions of the window's height.

It's the same layer the menu is drawn on.

## Shapes and text

| Function | What it draws |
|---|---|
| `vh.draw.rect(x, y, w, h, color)` | Since 0.12.0. A filled box. |
| `vh.draw.outline(x, y, w, h, thick, color)` | Since 0.16.0. The edge of a box, the same width on all sides. |
| `vh.draw.gradient(x, y, w, h, from, to [, across [, radius [, line]]])` | Since 0.24.0. A box that fades from one colour to another, top to bottom, or left to right when `across` is true. `radius` rounds the corners. A `line` over 0 draws only the edge, that wide. |
| `vh.draw.line(x1, y1, x2, y2, width, color)` | Since 0.12.0. A line. A width of 0 is the thinnest line. |
| `vh.draw.poly(points, color)` | Since 0.12.0. A filled shape. `points` is a list `{x1, y1, x2, y2, ...}` of 3 to 64 points. |
| `vh.draw.text(text, x, y, size, color [, align [, font]])` | Since 0.12.0. Text. `align` puts `x` at its left (0, the default), its middle (1) or its right (2). |
| `vh.text_width(text, size, font) -> w` | Since 0.12.0. How wide `vh.draw.text` draws that text, as a fraction of the window's width. 0 until ViceHook has found the game's window. `font` is 0 when left out. It counts since 0.32.0: before, you always get the width in font 0. |
| `vh.text_height(text, size, font) -> h, or nil and why` | Since 0.32.0. How high it draws that text, as a fraction of the window's height, from `y` to the end of the last line. That's more than `size`, since a line has room above and below its letters. `"\n"` starts a new line. 0 for an empty text, and until ViceHook has found the game's window. |
| `vh.draw.clip(x, y, w, h)` | Since 0.16.0. What you draw after it shows only inside this box. `vh.draw.clip()` ends it. |
| `vh.draw.blur(x, y, w, h, strength [, tint])` | Since 0.21.0. Blurs the game behind a panel, then puts the colour `tint` over it. `strength` is 0 to 1 of the window's height, so try 0.01. |
| `vh.screen() -> w, h` | Since 0.16.0. The size of the game's window in pixels. nil when ViceHook can't find it. |

Measure a text again after the window changes size. Where ViceHook draws in software, as on Wine, a text is always one line and is measured as one.

Clip boxes can go inside each other. One you forget to end is ended when your function returns, so it can't cut off another mod. Before 0.24.0 its edges are a little soft.

Blur needs the overlay to be drawn in the game's own frame, which is `in_frame=1` under `[overlay]` in [ViceHook.ini](vicehook-ini.md). Without that you only see the tint. It blurs the game, not what mods drew.

A box as wide as it is high in numbers isn't square on the screen, since the window is wider than it is high. For a square, multiply the width by height over width:

```lua part
vh.on_frame(function()
  local w, h = vh.screen()
  if not w then return end
  local size = 0.05
  vh.draw.rect(0.5, 0.5, size * h / w, size, 0x3E9AFFFF)
end)
```

A wrong argument is an error, and an error turns the mod off until it is reloaded: a colour that isn't a whole number, a shape with too few or too many points, an `align` or `font` that doesn't exist.

## Fonts

`font` is one of these numbers, or a number from `vh.font`:

| Number | Font |
|---|---|
| 0 | Segoe UI SemiBold, the default |
| 1 | Impact |
| 2 | Bahnschrift, bold and narrow |
| 3 | Bahnschrift, semibold and a little narrow |
| 4 | Bahnschrift, light |
| 5 | Georgia |

| Function | What it does |
|---|---|
| `vh.font(name [, weight [, italic]]) -> font or nil` | Since 0.16.0. A `.ttf`, `.otf` or `.ttc` file from your mod's folder, or a font installed in Windows by its name. `weight` is 1 to 999, where 400 is regular and 700 is bold. nil when there is no such font. |

Ask for the font once, when the mod loads. The same font gives the same number. A font from Windows may not be on another player's PC, so put the file in your mod's folder if its licence lets you.

```lua
local big = vh.font("Arial Black") or 1

vh.on_frame(function()
  vh.draw.text("VICE", 0.5, 0.08, 0.08, 0xFF4FA3FF, 1, big)
end)
```

## Text with an outline, a shadow or a gradient

Make a style once, then draw with it.

```lua
local style = vh.text_style{
  size = 0.06, font = 1, align = 1, fit = "wrap",
  color = 0xFFE08AFF, gradient = 0xFF5FA2FF,
  outline = 0.003, outline_color = 0x000000FF,
  shadow_x = 0.003, shadow_y = 0.004, shadow_blur = 0.004, shadow_color = 0x000000A0,
}

vh.on_frame(function()
  if style then vh.draw.text_styled("Welcome to Leonida", 0.3, 0.2, 0.4, 0, style) end
end)
```

| Function | What it does |
|---|---|
| `vh.text_style(fields) -> style or nil, why` | Since 0.21.0. Makes a style from the fields below. The same fields give the same number. nil and why after 256 styles. |
| `vh.draw.text_styled(text, x, y, w, h, style)` | Since 0.21.0. Text in that style in the box `x, y, w, h`, from its top. A `w` of 0 means no box: `x` is then where the text starts, its middle or its end. An `h` of 0 means no limit on the height. |
| `vh.draw.game_text(font, text, x, y, w, h, style)` | Since 0.21.0. The same in one of the game's own fonts, by name, such as `"pricedown"`. Nothing shows until its [atlas](#the-games-fonts-and-button-icons) is made. |

| Field | What it is |
|---|---|
| `size` | The height of the text. 0.025 when left out. |
| `font`, `align` | As for `vh.draw.text`. |
| `color`, `gradient` | The colour, white when left out. With `gradient` it fades to that colour at the bottom. |
| `outline`, `outline_color` | How wide the outline is, and its colour. |
| `shadow_x`, `shadow_y`, `shadow_blur`, `shadow_color` | How far the shadow is moved, how soft it is, and its colour. |
| `tracking` | Extra space after each letter, as a fraction of the size. |
| `kerning` | false turns off the pairing of letters like AV. |
| `fit` | `"line"` for one line, `"wrap"` for new lines at the width of the box, `"shrink"` to make it fit the box. |
| `line_spacing` | The space between lines. |

A field it doesn't know is an error, so a typing mistake shows at once.

Each styled text is made into a picture once and kept. The same text costs little after the first frame. For a text that changes every frame, like a speed, `vh.draw.text` is cheaper.

## Your own picture on the screen

Put a PNG or JPEG in your mod's folder and draw it anywhere. This is there since 0.12.0.

| Function | What it does |
|---|---|
| `vh.texture(name) -> id or nil` | Since 0.12.0. Loads a PNG, JPEG, BMP or GIF from your mod's folder. nil when the file isn't there. |
| `vh.draw.image(id, x, y, w [, h [, opacity]])` | Since 0.12.0. Draws it. With `h` 0 or left out it keeps its shape. `opacity` is 0 to 1. |
| `vh.draw.image_part(id, sx, sy, sw, sh, x, y, w [, h [, opacity]])` | Since 0.20.0. Draws only the part `sx, sy, sw, sh` of it, in the picture's own pixels. |
| `vh.pixels(data, w, h [, id]) -> id or nil` | Since 0.16.0. Makes a picture from pixels your mod worked out. With an `id` it gave you before, it changes that picture. |
| `vh.thumb(kind, key [, size]) -> id, or nil and why` | Since 0.22.0. A small square picture of a vehicle, a weapon or an animal. |

Load a picture once, when the mod loads, and keep its id:

```lua
local logo = vh.texture("logo.png")
if not logo then vh.log("logo.png is not in the mod's folder") end

vh.on_frame(function()
  if logo then vh.draw.image(logo, 0.02, 0.02, 0.08) end
end)
```

A picture's name is a file name with no folders in it. The rules are on [settings and files](lua-settings-and-files.md#files).

Since 0.17.0 you can also load a picture of the game's own menus and HUD by its name, with `vh.texture("game-picture:NAME")`, or by its 16-digit key with `"game-picture:#KEY"`. It gives nil and `"pending"` while the game's picture store opens, so ask again on a later frame. nil and `"no such picture"` means it isn't there.

`vh.pixels` takes a string or a [buffer](lua-natives.md#buffers) with 4 bytes for each pixel: `string.pack("<I4", 0xAARRGGBB)`, with the colour already multiplied by its alpha. A picture is 1 to 8192 pixels each way. A mod can make 64 of them, so change one in place of making a new one each time. Another size, or a 65th picture, is an error.

```lua
local W, H = 64, 8
local rows = {}
for _ = 1, H do
  for x = 0, W - 1 do rows[#rows + 1] = string.pack("<I4", 0xFF000000 | (x * 4) << 16 | (255 - x * 4)) end
end
local bar = vh.pixels(table.concat(rows), W, H)

vh.on_frame(function()
  if bar then vh.draw.image(bar, 0.4, 0.9, 0.2, 0.02) end
end)
```

### Pictures of vehicles and weapons

`vh.thumb("vehicle", key, size)` makes a picture from the player's own game files. `kind` is `"vehicle"` or `"weapon"`. Since 0.28.1 it's also `"ped"`, but only for animals. A person gives nil and a reason. `size` is 16 to 1024 pixels, 256 when left out.

`key` is text, 8 or 16 lower-case hex digits. A name like `"banshee"` is refused, so make the key from it:

- A vehicle: `string.format("%016x", (vh.find_model("banshee")))`. `vh.find_model` gives nil for a name it doesn't know, and `string.format` stops on that.
- A weapon: `string.format("%08x", hash)`, with the `weapon` hash that [`vh.ped_ammo`](lua-game.md) gives.

The first call starts it and gives nil and `"pending"`. It takes a few seconds the first time, so ask again on a later frame. The picture is then kept on disk. An id of 0 is a real one, so test for nil.

```lua part
local key = ("%016x"):format(vh.find_model("banshee"))
local picture

vh.on_frame(function()
  if not picture then picture = vh.thumb("vehicle", key) end
  if picture then vh.draw.image(picture, 0.45, 0.3, 0.1) end
end)
```

It needs vicerpf 0.8.0 or newer, or 0.8.1 for animals, set as `exe=` under `[vicerpf]` in ViceHook.ini.

## Draw in the world

Since 0.31.0. `require("debugdraw")` draws lines, boxes, spheres and labels at places in the world. Use it to see where your mod thinks things are. This whole mod marks a spot 10 metres ahead of you, with a 5 metre area round it:

```lua
local dd = require("debugdraw")
local GREEN = 0x5CE07AFF
local spot

local page = vh.page("Debug view")
page:action("Mark a spot ahead", function()
  local me = vh.native("PLAYER::PLAYER_PED_ID")
  spot = vh.native("ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS", me, {x = 0, y = 10, z = 0})
  dd.show(true)
end)

page:action("Show or hide it", function() dd.show() end)

vh.on_frame(function()
  if not (dd.shown() and spot) then return end
  dd.sphere(spot, 5, GREEN)
  dd.text(spot, "the spot", GREEN)
end)
```

It starts off, and each mod has its own switch. So you can leave the calls in your mod. Call the drawing functions every frame.

| Function | What it does |
|---|---|
| `debugdraw.show([on]) -> on` | Turns the drawing on or off. With no argument it switches. |
| `debugdraw.shown() -> bool` | Whether it's on. |
| `debugdraw.line(a, b [, color [, width]])` | A line between two places. `width` is a fraction of the window's height, 0.002 when left out. |
| `debugdraw.box(center, size [, color [, heading]])` | A box, `size` metres on x, y and z. `heading` turns it, in radians. |
| `debugdraw.sphere(center, radius [, color])` | A sphere, drawn as three rings. |
| `debugdraw.text(pos, text [, color [, size]])` | A label. `size` is its height, 0.018 when left out. |
| `debugdraw.entity(entity [, text [, opts]])` | A label over a ped, a vehicle or an object. With no `text` it shows what it is and how many metres it is from the player. `opts` can have `color`, `range` in metres from the player (100 when left out) and `box`. |
| `debugdraw.project(pos) -> x, y, metres` | Where a place is in the window, and how far ahead of the camera. 0 to 1 is inside the window, and a place outside it gives a number below 0 or above 1. nil when it's behind the camera or there's no camera to read. This one works while the drawing is off too. |

- A place is `{x = , y = , z = }`. A colour is `0xRRGGBBAA`, amber when left out.
- The drawing functions give true when they drew something in the window. A label just outside it can give true too.
- Marks can sit a little to the side of the real place. In the one window size we tested, they were up to 1% of its width off.
- While it's off they give false and don't check what you pass. So call `debugdraw.show(true)` in your [test](test-a-mod.md) to find wrong arguments.
- `box = true` draws a box of a usual size for a ped or a vehicle. It's a guide, not the edge of the model. An object needs its own size, like `box = {x = 1, y = 1, z = 2}`.
- If a label takes work to build, put that inside `if debugdraw.shown() then`.
- It uses the gameplay camera. In a cutscene or with a scripted camera, the drawing is in the wrong place.
- Walls don't hide it.
- A `debugdraw.lua` of your own, in the mod's folder or in `scripts\lib`, is used instead of this one.

[examples/xray](../../examples/xray) shows a ped, a car and an area round the player.

## Keep a panel in a layer

A panel with many texts and boxes costs time every frame, also when nothing in it changed. Record it into a layer, and draw the layer in one call.

```lua
local panel, coins = nil, 0

local function record()
  local layer, why = vh.layer_begin(panel)
  if not layer then return vh.log("no layer: " .. why) end
  panel = layer
  vh.draw.rect(0.02, 0.3, 0.14, 0.25, 0x101418D0)
  vh.draw.text("Coins", 0.03, 0.31, 0.03, 0xFF8000FF)
  for i = 1, 5 do
    vh.draw.text("Row " .. i .. ": " .. coins * i, 0.03, 0.32 + i * 0.035, 0.025, 0xFFFFFFFF)
  end
  vh.layer_end()
end

record()
vh.every(5000, function() coins = coins + 1 record() end)
vh.on_frame(function() if panel then vh.draw.layer(panel) end end)
```

| Function | What it does |
|---|---|
| `vh.layer_begin([layer]) -> layer or nil, why` | Since 0.21.0. What your mod draws from here on goes into the layer. Give it one of your own layers to record that one again. |
| `vh.layer_end()` | Since 0.21.0. Ends the recording. |
| `vh.draw.layer(layer [, dx, dy])` | Since 0.21.0. Draws all of it, moved by `dx, dy`. An id that isn't one of your mod's own layers draws nothing, and there is no error. |
| `vh.layer_free(layer) -> bool` | Since 0.21.0. Lets a layer go. |

You can record one layer at a time. One you don't end is ended when the function returns. A mod's layers go when it closes or reloads. A layer can also be [the screen of the phone in the game](lua-hud-and-phone.md).

## The game's fonts and button icons

ViceHook can make a picture, an atlas, with the letters of the game's own fonts and its button icons. It makes it from the player's game files, so it has to find the game's folder. If it doesn't, set `game` under `[vicerpf]` in ViceHook.ini. Since 0.32.0, that's all it needs. ViceHook 0.31.0 and older also need vicerpf. The first call starts it and gives nil and `"making"`. It's ready a few seconds later.

```lua
local style = vh.text_style{size = 0.09, align = 1, color = 0xFFFFFFFF, outline = 0.003, outline_color = 0x000000FF}
local ready, waited = false, 0

vh.on_frame(function()
  if not ready then
    waited = waited + 1
    if waited % 30 ~= 1 then return end
    local atlas, why = vh.game_atlas_sdf("pricedown")
    if not atlas then
      if why ~= "making" and waited == 1 then vh.log("no game font: " .. why) end
      return
    end
    ready = true
  end
  if style then vh.draw.game_text("pricedown", "Vice City", 0.5, 0.1, 0, 0, style) end
end)
```

`vh.draw.game_text` is enough for most text. These are for placing letters and icons yourself:

| Function | What it does |
|---|---|
| `vh.game_atlas([font, size]) -> atlas or nil, why` | Since 0.20.0. The letters of all fonts and the button icons, in white. With a `size` of 8 to 512 it makes one at that many pixels, for large text: `vh.game_atlas(nil, 64)` has every font and the icons, `vh.game_atlas("pricedown", 180)` one font and no icons. |
| `vh.game_atlas_sdf([font]) -> atlas or nil, why` | Since 0.20.0. The fonts as a distance field, which stays sharp at every size and takes any colour. It has no icons. |
| `vh.game_atlas_glyph(font, char [, atlas]) -> place or nil` | Since 0.20.0. Where a letter is in the atlas. `char` is the letter or its number. nil when the font lacks it. |
| `vh.game_atlas_icon(name [, atlas]) -> place or nil` | Since 0.20.0. Where a button icon is, such as `"Main_Button_23"`. |
| `vh.draw.image_part_sdf(id, sx, sy, sw, sh, x, y, w, h, color, spread)` | Since 0.20.0. Draws a part of a distance field picture in a colour. |

An atlas is a table with `texture`, `width`, `height`, `em` (the pixels to one unit of text size), `fonts` (a list of `{name, ascent, descent}`) and `icons` (a list of names). One made with a size also has `font` and `size`. One from `vh.game_atlas_sdf` has `font`, `sdf = true` and `spread`.

A place is a table with `x`, `y`, `w`, `h`, `origin_x`, `origin_y` and `advance`, in the picture's pixels. `origin_x, origin_y` is the point on the line of text where the letter starts, and `advance` is how far the next one is. Multiply them by the size you draw at over `em`.

- Give the atlas you got to `vh.game_atlas_glyph` and `vh.game_atlas_icon`. With none they use the default one.
- Every call to `vh.game_atlas` or `vh.game_atlas_sdf` builds its table again. Call it until it's ready and keep the table.
- For `vh.draw.image_part_sdf`, use the atlas's own `spread`. Its `w` and `h` have to be above 0, and a spread over 64 counts as 64.

## Limits

- What has no version in its row needs ViceHook 0.12.0 or newer.
- Your mod can draw only while the overlay works. If the menu shows, so does your drawing.

[examples/hud](../../examples/hud) is a small HUD with a picture, and [examples/clock-hud](../../examples/clock-hud) shows a clock.
