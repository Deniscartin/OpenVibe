# The console and its commands

ViceHook has a console you can open in the game. This page lists every command it takes, what each one prints, and how to call one of the game's functions (natives) from it.

<!-- picture: console-open | the console open over the game in story mode after `GET_ENTITY_COORDS me false` and `pools`, with a half typed native so the suggestions and the bottom bar show -->

## Open it

1. Load into story mode.
2. Press the key left of 1. That's `` ` `` on a US keyboard.
3. Type `help` and press Enter.

Press the same key or Esc to close it. On some keyboards [it's another key](vicehook-ini.md#the-console-key-on-other-keyboards). In 0.30.0 and older that was more of them, like `ù` on a French one. You can pick your own with `console_key` in [ViceHook.ini](vicehook-ini.md#keys).

While the console is open, the keyboard doesn't reach the game or any plugin. Since 0.32.0, a key you hold as it opens counts as let go for plugins and Lua mods.

| Key | What it does |
|---|---|
| Enter | Runs the line |
| Tab | Completes the name with the first suggestion. Suggestions show from 2 letters on, up to 8 |
| Up, Down | Goes through the lines you typed before |
| Left, Right, Home, End | Moves in the line |
| Page Up, Page Down | Scrolls the output 8 lines |
| Ctrl+V | Pastes. Line breaks become spaces |
| Esc | Closes the console |

The bar at the bottom shows the parameters of the native you're typing, and how sure its name is.

Every line you run and every answer also goes to `ViceConsole.log`, next to `ViceHook.dll`. That's the easy way to copy an answer out of the game.

## Call a native

Type the name, then its arguments with spaces between them. Capital letters don't matter. Brackets and commas are fine too, so a line copied from code works.

```text
> GET_ENTITY_COORDS me false
$1 = (-2353.66, -5527.43, 6.40)
> GET_ENTITY_MODEL me
$2 = 0xFBF1DAE41545B75D
> SET_CLOCK_TIME 22 0 0 false
done
```

Each result gets a number. `$1` is the first one, and you can use it as an argument in a later line:

```text
> GET_ENTITY_COORDS me false
$3 = (-2353.66, -5527.43, 6.40)
> SET_ENTITY_COORDS me $3 false false false false -1.0
```

It doesn't work for a parameter with decimals (`float`). Type the number there.

`done` means the native ran and returns nothing. It doesn't say that the game did what you wanted.

### Arguments

| You type | It passes |
|---|---|
| `12`, `-5`, `0x1F` | A whole number |
| `1.5` or `1.5f` | A number with decimals |
| `true`, `false`, `on`, `off`, `yes`, `no` | Yes or no |
| `"text"` | The hash of the text, in lower case |
| `me` or `player` | Your character |
| `veh` or `vehicle` | The vehicle you're in |
| `here` or `pos` | Your position, for a vector |
| `100 200 30` | A vector: x, y and z |
| `$1`, `$2` and so on | An earlier result |
| `&0` to `&7` | An empty 64 byte buffer, for a native that writes its answer through a pointer. The console prints it after the call |
| `none`, `null` or `0` | No entity |

A native that writes through pointers looks like this:

```text
> GET_GROUND_Z_AND_NORMAL_FOR_3D_COORD -4759.5 4093.5 1000 &0 &1
$12 = true
&0 = 0x42327146 (44.6106f?), 0, 0, 0
```

The console doesn't know what type a buffer holds, so it shows the raw value and a guess. `44.6106f?` means "this is 44.6106 if it's a float".

Since 0.31.0, `&0` to `&7` start on a 16-byte boundary. In older versions a native that writes a vector, like this one, can fail with `faulted`.

### When a call is refused

| It prints | What to do |
|---|---|
| `missing argument 4 (bool); expected 4 arguments` | Add the argument. The bar at the bottom shows them all |
| `argument 4 (bool): can't read fals` | Fix that argument |
| `too many arguments: expected 3` | Take the extra ones off |
| `NAME is not in this game build` | That native is gone from your version of the game |
| `NAME faulted (0xC0000005): wrong arguments?` | The native crashed on what you gave it. ViceHook caught it |
| `no native or command NAME (help lists the commands)` | Check the name with `find` |

ViceHook can't catch every bad call. A wrong argument can still crash the game or change your story, so work on a copy of your save.

## All commands

| Command | What it does | Since |
|---|---|---|
| [`help`](#help-clear-and-notes), `?` | Lists the commands | 0.2.0 |
| [`clear`](#help-clear-and-notes) | Empties the console's screen | 0.2.0 |
| [`# text`](#help-clear-and-notes) | Writes a note in the log | 0.2.0 |
| [`find`](#find-and-info), [`info`](#find-and-info) | Look up natives | 0.2.0 |
| [`call`](#call) | Calls a native by its number | 0.2.0 |
| [`peek`](#peek) | Shows memory | 0.2.0 |
| [`pin`, `unpin`](#pin-and-unpin) | Keep an object of the game's scripts alive | 0.3.0 |
| [`tasktypes`](#tasktypes) | Lists a script program's task types | 0.3.0 |
| [`spawn`](#spawn) | Makes a car, a person or a prop near you | 0.3.0 |
| [`plate`](#plate) | Reads or sets a plate's text | 0.21.0 |
| [`part`](#part) | Lists, adds and removes a vehicle's parts | 0.21.0 |
| [`money`](#money) | Prints your four balances | 0.20.0 |
| [`cash`](#cash) | Runs the story's cash cheat | 0.5.0 |
| [`perf`](#perf) | Each plugin's time per frame | 0.12.0 |
| [`pools`](#pools) | How full the game's object lists are | 0.21.0 |
| [`reload`](#reload) | Loads the plugins again | 0.2.0 |
| [`where`](#where-and-log), [`log`](#where-and-log) | The folder in use, and the log's last lines | 0.16.0 |
| [`mods`](#mods) | The plugins set aside after a crash, and safe mode | Since 0.32.0 |
| [`culprit`](#culprit) | Finds the mod behind a problem | Since 0.32.0 |
| [`saves`](#saves) | Copies of your saves: list, make one, put one back | Since 0.32.0 |
| [`bundle`](#bundle) | Zips the logs for a bug report | 0.21.0 |
| [`updates`](#updates) | The update check | 0.21.0 |
| [`lua`](#lua) | Runs a line of Lua | 0.16.0 |
| [`menu`](#menu) | Prints the menu as JSON | 0.17.0 |
| [`rpfmod`](#rpfmod) | Installs mods that change game files | 0.13.0 |
| [`textures`](#textures) | Swaps a texture, for testing | 0.25.0 |
| [`phone`](#phone) | The phone's screen, for testing | 0.24.0 |
| [`overlayshot`, `frameshot`](#overlayshot-and-frameshot) | Save a picture | 0.6.0, 0.14.0 |
| [`pad`, `key`](#pad-and-key) | Press buttons and keys, for test scripts | 0.14.0 |
| [`view`](#view) | Says if a pad reaches the game now | 0.26.0 |
| [`cursor`](#cursor) | The hidden mouse cursor | 0.29.0 |
| [`settingstab`, `pauserow`](#settingstab-and-pauserow) | Pause menu checks, through the control pipe only | 0.29.0, 0.28.1 |
| [`trace`, `untrace`](call-tracer.md) | Log the calls the game makes | 0.2.0 |
| [`flow`](console-flow.md) | Reads and moves the story's mission graph | 0.4.0 |

In the examples below, a line that starts with `>` is what you type.

## Look things up

### help, clear and notes

`help` or `?` lists the commands. `clear` empties the screen, and `ViceConsole.log` keeps everything. A line that starts with `#` is a note for the log:

```text
> # standing at the pier, 22:00
noted in ViceConsole.log
```

### find and info

`find TEXT` lists the natives with `TEXT` in their name. It shows the first 40.

```text
> find AUTOSAVE
VI_START_FREE_ROAM_AUTOSAVE() -> bool  [verified-descriptive]
1 found
```

`info NAME` or `info 0xID` prints one native's parameters, number and address:

```text
> info _QUEUE_SAVEGAME_OPERATION
_QUEUE_SAVEGAME_OPERATION(int) -> bool  [guide]
id 0x25B9A814D864F969, handler at game+0x3E8EB30
```

The word in square brackets says how sure the name is. [How native names are checked](../NATIVE-NAMES.md) explains them.

### call

`call 0xID cells...` calls a native by its number. Use it for a native that has no name. ViceHook doesn't know the parameters then, so it passes what you type as it is and prints four raw values.

```text
> call 0x5F92584040AFFA8B $4 0x6111A819
$5 = 0xFFFFFFFFFFFFFFFF, 0, 0, 0
```

Each word you type fills one 8 byte cell. Write a float with a point in it (`1.0`), or it goes in as a whole number. A vector takes two cells: x and y share the first one, and z is the second. An entity takes two cells as well, and `$n` passes only the first cell of its result. So a native that takes a vector or an entity works better by name.

### peek

`peek ADDR|$n|&n [bytes]` prints memory as 64 bit numbers, 16 bytes a line. It shows 64 bytes unless you give a number from 8 to 512. This is the form of each line:

```text
> peek &0 16
+000  0000000042327146 0000000000000000
```

It prints `not readable` for an address that isn't there. It only reads.

### pin and unpin

`pin ADDR|$n` keeps a task object that a native returned alive, so the game doesn't clean it up while you look at it. You can hold 8. It's for people who study how the game's scripts work.

`unpin` lists what is held, and `unpin N` lets go of one:

```text
> unpin
nothing pinned
```

With 8 held it prints `all 8 pins are in use: unpin one`.

### tasktypes

`tasktypes` lists the task type ranges of the script program the console runs in. `tasktypes TOKEN` shows the record that one token picks. Like `pin`, it's for studying the scripts. It answers `tasktypes does not know this game build's programs` on a build ViceHook has no layout for.

## Vehicles, people and money

### spawn

`spawn object|vehicle|ped KEY [plate TEXT]` makes one about 3 m north of you, whichever way you face. `KEY` is a 64 bit model number, or a `$n` that holds one. `GET_ENTITY_MODEL veh` gives you the number of the car you're in.

```text
> spawn vehicle 0x4892BE1F9E76DE37 plate LARP__77
$1 = entity 59d13cd2eed475e2:200a96b0ef3ad
plate text set
> plate get $1
plate 'LARP  77'
```

It prints `the game refused it (ViceHook.log says why)` when nothing was made. Names like `banshee` don't work here. Use ViceMenu's Spawner or [`vh.spawn_vehicle`](lua-spawning.md) for those.

### plate

`plate get $n` reads the plate of the vehicle in `$n`. `plate set $n TEXT` sets it, and `_` stands for a space. The text is 1 to 8 letters and digits.

You can only set a plate the game hasn't drawn yet, so do it right after `spawn`. Later it prints `not set: the text isn't 1 to 8 of A-Z 0-9, or the plate is drawn already`.

### part

`part list $n` prints the ids of the parts on the vehicle in `$n`. The other forms take one of those ids:

| Line | What it prints |
|---|---|
| `part list $n` | `N parts:` and the ids, 8 hex digits each |
| `part fits $n ID` | `fits 1`, `fits 0` or `fits -1`: yes, not in this model's list, can't tell |
| `part add $n ID` | `done` or `refused` |
| `part remove $n ID` | `done` or `refused` |
| `part value ID FIELD` | `value` and one number of the part, or `no such value`. Both are hex |

### money

`money` prints your four balances on one line:

```text
> money
wallet $5919, stash $20000, checking not open, savings $0
```

`not open` means the game hasn't opened that account in your save yet. `unreadable` means ViceHook couldn't read it.

### cash

`cash` runs the story's own `playercash` cheat, the same as "Add cash" in ViceMenu.

```text
> cash
the playercash cheat ran: +$250,000, as far as the carried cash has room
```

It works on game build 1.0.2.1 only. On another build it prints `cash does not know this game build's programs`.

## Plugins, logs and updates

### perf

`perf` prints a line for each plugin: its average time per frame, then the most it took in one frame. The numbers here are only an example:

```text
> perf
ViceMenu.asi 0.12 ms a frame (most 0.50)
```

A plugin that takes over 5 ms is also named once in `ViceHook.log`.

### pools

`pools` prints how many people, vehicles and objects the game has now, and how many it has room for.

```text
> pools
peds 58/600, vehicles 222/700, objects 2947/27500
```

When a list is full, the game can't make more of that kind.

### reload

`reload` loads all plugins again, the same as the reload key (Insert). It prints `reloading the plugins`. See [reload a plugin](hot-reload.md) for what a plugin has to do for that to work.

### mods

`mods` lists the plugins that were [set aside after a crash](asi-mods.md#set-aside-after-a-crash), and what each one did.

| Line | What it does |
|---|---|
| `mods on Foo.asi` | Turns that plugin back on and reloads the plugins. Type the name as it is, with or without quotes |
| `mods safe on` | Starts with no plugin and no Lua mod, from the next start. See [safe mode](add-mods.md#safe-mode) |
| `mods safe off` | Back to normal, from the next start |

Since 0.32.0.

### culprit

Looks for [the mod behind a problem](add-mods.md#find-the-mod-behind-a-problem) by leaving out about half of them in each start.

| Line | What it does |
|---|---|
| `culprit start` | Starts the search |
| `culprit bad` | The problem happened in this start |
| `culprit good` | It didn't |
| `culprit` | Says how far it is |
| `culprit stop` | Ends the search |

Since 0.32.0.

### saves

`saves` lists the [copies of your saves](files-and-logs.md#copies-of-your-saves) with a number, the newest first.

| Line | What it does |
|---|---|
| `saves backup` | Makes a copy now |
| `saves restore 2` | Checks copy 2 and puts it in at the next start |
| `saves restore NAME` | The same by the copy's name. ViceHook gives you the name when it asks again |
| `saves cancel` | Takes that back |

Your saves don't change while the game runs. Since 0.32.0.

### where and log

`where` prints two lines, the folder ViceHook uses and its log:

```text
> where
mods folder: D:\Games\GTA VI\mods
log: D:\Games\GTA VI\mods\ViceHook.log
```

`log [N] [TEXT]` prints the last `N` lines of `ViceHook.log`, or only the lines with `TEXT` in them. `N` is 20 unless you give one, and 500 at most. `log 50 error` looks for "error", and `log error` does the same in 20 lines. Capital letters matter in `TEXT`. It reads the last 4 MB of the log and prints `no line has TEXT` when there is none.

### bundle

`bundle` puts the logs, the crash report, the settings, the plugin list and the versions in one zip and prints `support bundle:` with its path. Nothing is sent. Attach the file when you [report a bug](report-a-bug.md).

### updates

`updates` prints how the update check stands.

```text
> updates
update check: not asked yet, no pass yet, 0 requests since start
```

`updates yes` turns it on, `updates no` turns it off, and `updates check` asks GitHub now. It asks at most once a minute. ViceHook makes no request until you say yes.

### lua

`lua CODE` runs a line of Lua in a new, empty sandbox and prints what it prints and returns. `lua @MOD CODE` runs it inside a mod that is loaded, so you can read that mod's variables. `MOD` is the mod's folder name. A Lua host from before 0.17.0 doesn't know `@MOD`: it runs the code in an empty sandbox, and a line says so.

```text
> lua return 1 + 1
2
> lua @my-mod return count
```

It needs ViceMenu with Lua mods on, or `ViceLua.asi`. It waits 5 seconds, then prints `lua: no Lua host answered within 5 s (ViceLua.asi, or ViceMenu.asi with Lua mods on)`. A program can send code with line breaks in it as `lua b64:BASE64`. Through the [control pipe](control-pipe.md) that's about 3,000 characters of code, because a pipe line is at most 4,096 bytes.

`lua` runs with everything a Lua mod can do. Don't paste code you haven't read.

### menu

`menu` prints the pages plugins added to the menu, one JSON line for each page, and then ViceMenu's own pages. It's for programs and test scripts. If ViceMenu doesn't answer in a second it says so, and prints only the plugins' pages.

## Game files

### rpfmod

These lines install mods that change the game's archives. They need `vicerpf.exe`. See [add mods](add-mods.md) for the easy way.

| Line | What it does |
|---|---|
| `rpfmod info` | Prints where vicerpf, the game and the mods folder are, and if the loader is installed |
| `rpfmod list` | Lists the installed mods, as a job |
| `rpfmod install PATH` | Installs a mod folder or zip, as a job. The path can have spaces |
| `rpfmod uninstall NAME` | Takes one out, as a job |
| `rpfmod job N` | Prints how job `N` stands and vicerpf's last 20 lines |

```text
> rpfmod install D:\Downloads\my mod.zip
vicerpf job 1 started: rpfmod job 1 shows how it goes
> rpfmod job 1
job 1: done: the game uses it from the next start
```

The game uses the change after a restart, not before.

### textures

`textures` prints how the texture swaps stand. The other forms make and remove one. It's for testing a swap by hand. A mod uses the [functions for game files](cpp-game-files.md) instead. `FILE` can't have spaces in its path.

| Line | What it does |
|---|---|
| `textures` | Says if the hook is on, and lists the swaps with how often each was read |
| `textures replace STORE KEY FILE.png` | Swaps the texture with that key (hex) for a PNG |
| `textures add STORE OFFSET STORED SIZE FILE` | Swaps the bytes at an offset of a store file |
| `textures remove ID` | Takes a swap out |

It does nothing with `storage_hook=0` under `[textures]` in ViceHook.ini.

### phone

`phone` prints how the phone's screen stands. `phone show LAYER` puts a drawing layer a plugin recorded on it, and `phone hide` gives the game's own screen back. Write `show` and `hide` in lower case. It's for testing a phone app.

## Pictures and test input

These are here for scripts that test a mod in a running game. [Test in the game](test-in-the-game.md) shows how they fit together.

### overlayshot and frameshot

`overlayshot` saves what ViceHook draws (menus, messages) as `ViceOverlay.png`. `frameshot` saves the game's next frame as `ViceFrame.png`. Both files go next to `ViceHook.dll`, and each new picture replaces the last one.

```text
> frameshot
the next frame the game presents goes to ViceFrame.png
```

`frameshot` has the menus in it only with `in_frame=1` under `[overlay]` in ViceHook.ini. It works while the game isn't in front.

If ViceHook can't get at the game's frames, it prints `the swap chain's Present can't be hooked here` and saves nothing.

### pad and key

`pad BUTTON... [ms]` presses controller buttons, with or without a controller plugged in. The game and the plugins both see them. `key NAME... [ms]` presses keys for plugins only. The game doesn't get those.

```text
> pad A
pad: pressed for 150 ms
> key F4
key: pressed for 150 ms
```

| | Names |
|---|---|
| `pad` | `A` `B` `X` `Y` `START` `BACK` `LB` `RB` `LT` `RT` `LS` `RS` `UP` `DOWN` `LEFT` `RIGHT`, and the sticks `LX=` `LY=` `RX=` `RY=` with -1 to 1 |
| `key` | `F1` to `F24`, `ENTER` `ESC` `BACK` `UP` `DOWN` `LEFT` `RIGHT` `TAB` `SPACE` `DELETE`, a letter or a digit |

You can give several at once. The time is 1 to 5000 ms, and 150 when you leave it out. `pad LX=-1 RT 3000` steers full left with the throttle down for 3 seconds.

After the first press, controller 1 stays connected until you close the game. A game with no controller looks for one only now and then, so the first press can get lost. Send `pad CONNECT` first:

```text
> pad CONNECT
pad: slot 0 reads as a connected pad from now on
```

LT and RT came in 0.23.0, and the sticks in 0.26.0. `LS` and `RS`, the clicks of the two sticks, work since 0.31.0.

Since 0.31.0, a plugin can [keep some buttons or sticks from the game](cpp-input.md#keep-input-from-the-game) while it uses them itself. If a button does nothing in the game, look here first:

| Line | What it does |
|---|---|
| `pad HOLDS` | Says which plugin keeps what. `pad: nothing is kept from the game` means the game gets all of it. |
| `pad FREE` | Gives the game your whole pad, whatever plugins ask. It stays that way until `pad KEEP` or the next start of the game. |
| `pad KEEP` | Lets plugins keep buttons again. |

To turn it off for good, set [`pad_holds=0`](vicehook-ini.md#input) in `ViceHook.ini`.

### view

`view` says if a real controller reaches the game now. ViceHook holds it back while another program covers the game.

```text
> view
view: the game is in front (pads reach it)
```

The other answers start with `view: in plain view`, `view: covered` or `view: no game window`, and name the program in front.

### cursor

`cursor` prints how `hide_cursor` from ViceHook.ini stands. `cursor hide MS` keeps the mouse cursor hidden for up to 10000 ms, and `cursor off` gives the game its own cursor handling back until the next start.

### settingstab and pauserow

These two only answer through the [control pipe](control-pipe.md), because the pause menu stops the console. `settingstab` says how the tabs plugins added to the Settings screen stand. `pauserow ID` does the same for a plugin's row in the pause menu.

```text
pauserow 9
pauserow 9: no such row
```

## Run lines from a file

Put a text file named `ViceConsole.run` next to `ViceHook.dll`, with one console line per line. ViceHook runs it when you save it, with the console open or closed, and again each time it changes. The answers go to `ViceConsole.log`.

```text
# after the save has loaded
wait 2000
GET_ENTITY_COORDS me false
pools
```

`wait MS` pauses that many milliseconds. It works in this file only. ViceHook looks at the file twice a second, and also runs one that is there when the game starts. Take it out when you're done.

To send lines from a program and read the answers, use the [control pipe](control-pipe.md).
