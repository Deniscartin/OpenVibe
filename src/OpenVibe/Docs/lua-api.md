# ViceMenu Lua API

The Lua guide moved to the wiki. Start at [Your first Lua mod](wiki/first-lua-mod.md) if you are new, or at [Lua mods: folder, manifest and limits](wiki/lua-basics.md).

## Without ViceMenu

`ViceLua.asi` runs the same mods on its own: [Without ViceMenu](wiki/lua-basics.md#without-vicemenu).

## The sandbox

Which parts of Lua a mod gets: [What a mod can use](wiki/lua-basics.md#what-a-mod-can-use).

## manifest.ini

Name, version and what the mod needs: [manifest.ini](wiki/lua-basics.md#manifestini).

## Values

Entities, vectors, model keys and buttons: [Values](wiki/lua-basics.md#values).

## Natives

Call the game's own functions: [Call the game from Lua](wiki/lua-natives.md).

### `vh.native(name, ...) -> result`

By name: [Functions](wiki/lua-natives.md#functions) and [Types](wiki/lua-natives.md#types).

### `vh.native(id, ...)`

By number: [Call a native by id](wiki/lua-natives.md#call-a-native-by-id).

#### Example: Jason's and Lucia's body

Now `vh.ped_body` and `vh.ped_body_set` do this: [Clothes and body](wiki/lua-game.md#clothes-and-body). The sample with a buffer is under [Buffers](wiki/lua-natives.md#buffers).

### `vh.buffer(size) -> buffer`

Memory for a native that fills in a pointer: [Buffers](wiki/lua-natives.md#buffers).

### The API level and hashes

`vh.api` and `vh.has`: [About the mod and the machine](wiki/lua-basics.md#about-the-mod-and-the-machine). `vh.joaat`: [Hashes](wiki/lua-natives.md#hashes).

## Menu

[Menu pages in Lua](wiki/lua-menu.md).

### `vh.page(title, kind) -> page`

Actions, switches, choices, links and info rows: [Pages](wiki/lua-menu.md#pages).

### `vh.back()`

Close the page that's open: [Pages](wiki/lua-menu.md#pages).

### `vh.ask_text(title, start, fn)`

A text box in the menu: [Ask for a text](wiki/lua-menu.md#ask-for-a-text).

### `vh.asking()`

Whether a name page is open: [Ask for a text](wiki/lua-menu.md#ask-for-a-text).

## Hotkeys and frames

[Keys, the pad and the mouse in a Lua mod](wiki/lua-keys-and-frames.md).

### `vh.hotkey(key, fn)`

Key names: [Hotkeys](wiki/lua-keys-and-frames.md#hotkeys).

### `vh.on_frame(fn)`

[Every frame](wiki/lua-keys-and-frames.md#every-frame).

### `vh.on_unload(fn)`

[Clean up when the mod closes](wiki/lua-modules.md#clean-up-when-the-mod-closes).

## Drawing

Text, shapes, pictures, fonts and layers: [Draw on the screen from a Lua mod](wiki/lua-drawing.md).

## Input

Held keys, the pad, the mouse, and keeping input from the game: [Functions](wiki/lua-keys-and-frames.md#functions).

## Widgets

[Windows with buttons and sliders in a Lua mod](wiki/lua-widgets.md).

## Settings

A settings page from one table: [Settings](wiki/lua-settings-and-files.md#settings).

## Timers and waiting

`vh.after`, `vh.every` and `vh.wait`: [Timers](wiki/lua-timers-and-events.md#timers).

## Events

The table of events is under [Events](wiki/lua-timers-and-events.md#events). Sending your own is under [Send events between mods](wiki/lua-timers-and-events.md#send-events-between-mods-the-event-bus).

## JSON

[JSON](wiki/lua-settings-and-files.md#json).

## Storage

Values that stay after a restart: [Store](wiki/lua-settings-and-files.md#store).

## Game features

Markers, weapons, clothes, items and the story: [Map markers, weapons, clothes and story in a Lua mod](wiki/lua-game.md).

## The phone: its pictures, and opening an app

[Swap the phone's icons and wallpaper](wiki/lua-hud-and-phone.md#swap-the-phones-icons-and-wallpaper) and [Open one of the phone's apps](wiki/lua-hud-and-phone.md#open-one-of-the-phones-apps).

## Animations

Clips from the game: [Play an animation](wiki/lua-animation-and-sound.md#play-an-animation). Bones: [Turn, move or grow a bone](wiki/lua-animation-and-sound.md#turn-move-or-grow-a-bone).

## Sound

Files from your mod's folder: [Play a sound at a place](wiki/lua-animation-and-sound.md#play-a-sound-at-a-place).

## The game's HUD

Objectives, hints, prompts and toasts: [Messages on the HUD](wiki/lua-hud-and-phone.md#messages-on-the-hud).

## Editing a mod while the game runs

Reload on save, and `vh.keep`: [Editing a mod while the game runs](wiki/lua-modules.md#editing-a-mod-while-the-game-runs).

## Modules and other mods

`require`, `vh.exports` and `vh.import`: [Split a mod into files](wiki/lua-modules.md#split-a-mod-into-files) and [Offer functions to other mods](wiki/lua-modules.md#offer-functions-to-other-mods).

## Missions

[Missions](wiki/lua-modules.md#missions).

## Drawing in the world

`require("debugdraw")`: [Draw in the world](wiki/lua-drawing.md#draw-in-the-world).

## Getting a ped or a car somewhere

`require("nav")`: [Send a ped or a car somewhere](wiki/lua-characters.md#send-a-ped-or-a-car-somewhere).

## Pieces for your HUD

`require("hudkit")`: [HUD pieces](wiki/lua-hudkit.md).

## A cast of characters

`require("npc")`: [Characters and trips](wiki/lua-characters.md).

## Messages and time

`vh.notify` and `vh.log`: [Messages and the log](wiki/lua-basics.md#messages-and-the-log).

## Files

Read and write in your mod's folder: [Files](wiki/lua-settings-and-files.md#files).

## Spawning and models

[Spawn cars, people and objects from a Lua mod](wiki/lua-spawning.md).

## Vehicle parts

Parts, and also paint, the plate and the wheels: [Change a car from a Lua mod](wiki/lua-vehicles.md).
