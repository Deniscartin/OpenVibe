# ViceHook.ini: every setting

`ViceHook.ini` changes ViceHook's own keys and a few options. You don't need the file. Without it, everything has its default.

The menu has its own file, `ViceMenu.ini`. That one is on [ViceMenu's settings page](menu-settings.md).

## Make the file

1. Open your `mods` folder, the one with `ViceHook.dll` in it. [Where the files go](install.md#where-the-files-go) has the folder for each launcher.
2. Make a new text file there and name it `ViceHook.ini`. If Windows hides file endings, turn on **View > Show > File name extensions** first, so it doesn't end up as `ViceHook.ini.txt`.
3. Put in only the lines you want to change.
4. Save it and start the game again. ViceHook reads the file once, when it starts.

This one has the settings people use most:

```ini
; ViceHook.ini, beside ViceHook.dll
[keys]
console_key=F12
reload_key=Insert

[updates]
check=1

[overlay]
in_frame=1

[ui]
skip_intro=1
```

A line that starts with `;` is a note. Put notes on their own line, not after a value. Start the file with a note line like above: if your editor saves the file with a UTF-8 mark at the front, Windows can't read the first line, and `ViceHook.log` warns about it.

For the settings with 0 and 1, 1 is on and 0 is off.

## [keys]

| Key | Default | What it does |
|---|---|---|
| `console_key` | the key left of 1 | Opens [the console](console.md). On some keyboards [it's another key](#the-console-key-on-other-keyboards), and on more of them in 0.30.0 and older |
| `reload_key` | `Insert` | Unloads every plugin and loads them again, see [Hot reload](hot-reload.md) |
| `safe_key` | `F8` | Hold it while the game starts for [safe mode](add-mods.md#safe-mode). Since 0.32.0 |

A key can be:

- a name: `Insert`, `Home`, `Page Up`, `F12`, `Num 5`, `Num *`, `K`
- a Windows key code: `0x2D`
- `none` or `0` for no key at all. The 0 key itself is `0x30`

Pick keys you never type. Every press of the reload key reloads every plugin.

Mouse buttons and controller buttons don't work here. If ViceHook doesn't know the key, it keeps the default and says so in the log. If both lines name the same key, the console keeps it. Plugins and menus don't see the console key and the reload key, ViceHook takes them first.

Look for this line in `ViceHook.log` to see what it took:

```text
ready: console key `, plugin reload key Insert (ViceHook.ini [keys] console_key, reload_key)
```

A menu can change these keys for you and writes them to this file. Kerosene does that under **Settings > Hotkeys > Reload Plugins**. Move `reload_key` if you use OptiScaler, because its own menu opens with Insert too.

Since 0.9.1.

### The console key on other keyboards

On a US keyboard the key left of 1 is `` ` ``. Since 0.31.0, it's the key left of 1 on most other keyboards too, like `²` on a French one and `^` on a German one. Before that, a French keyboard had the console on `ù` and a German one on `ö`.

- A `console_key` line works like it did. So `` console_key=` `` is still `ù` on a French keyboard. Take the line out to get the key left of 1.
- Some keyboards keep the old key. That's when the key left of 1 is a digit, like on a Hungarian one, or changes how you type, like on a Japanese one.
- If the key types a character, like `\` on an Italian keyboard, it types it once there's text in the console's line. On an empty line it closes the console. `` ` `` and Esc always close it.
- A mod that already uses that key as a hotkey doesn't get it anymore. Pick another key in the mod, or set `console_key`.

## [safe]

Since 0.32.0.

| Key | Default | What it does |
|---|---|---|
| `mode` | 0 | 1 starts every time in [safe mode](add-mods.md#safe-mode), with no plugin and no Lua mod |

## [padkeys]

Some VISE plugins open their menu with a keyboard key only. This gives that key a controller combo:

```ini
[padkeys]
F5=LB+RB+Y
```

Now holding LB, RB and Y counts as F5 for those plugins. The key is down for as long as you hold the whole combo.

- The buttons are `A` `B` `X` `Y` `START` `BACK` `LB` `RB` `LT` `RT` `UP` `DOWN` `LEFT` `RIGHT`.
- You can have up to 8 lines.
- The game still sees the buttons, so the combo also does whatever it does in the game.
- Only VISE plugins that read the keyboard themselves see it. ViceMenu and ViceHook's own plugins don't.
- A line ViceHook can't read is skipped, and the log says which.

Since 0.29.2.

## [updates]

| Key | Default | What it does |
|---|---|---|
| `check` | not set | 1 lets ViceHook ask GitHub for newer versions, 0 doesn't |

With no line, ViceMenu asks you once and writes your answer here. You can change it later in the menu, see [Update check](menu-mods.md#update-check).

With `check=1`, ViceHook asks GitHub about 15 seconds after the game's first picture, and again when you press the button in a menu. It asks for the newest ViceHook release. It also asks once for each plugin whose maker named a GitHub page for updates. It only reads the version number. It doesn't send anything about you, and it never downloads or installs an update.

Since 0.21.0. Before that the answer was in `ViceMenu.ini`, and it's taken over once.

## [overlay]

| Key | Default | What it does |
|---|---|---|
| `in_frame` | 0 | 1 draws menus and messages in the game's own picture |

ViceHook normally draws in a window above the game. A recording of only the game doesn't show that window. Set `in_frame=1` if you record with OBS **Game Capture** and want the menu in the video.

If ViceHook sees no game pictures for 2 seconds, it goes back to its window. With HDR on, the menu can look too dark in this mode.

Since 0.14.0.

## [ui]

| Key | Default | What it does |
|---|---|---|
| `hide_cursor` | 0 | 1 hides the mouse pointer after 3 seconds without moving it. It comes back when you move it or a menu needs it |
| `skip_intro` | 0 | 1 presses A for you every 2 seconds on the start screens, until the story has loaded |

`skip_intro` never presses Y, because that opens the account picker. The log says how many times it pressed A.

Since 0.29.2.

## [input]

Since 0.31.0.

| Key | Default | What it does |
|---|---|---|
| `pad_holds` | 1 | 0 gives the game your whole controller, whatever plugins ask. At 1, a plugin can keep some buttons or sticks from the game while it uses them itself |

START always reaches the game, so you can always open the pause menu. `ViceHook.log` says which plugin keeps what. In the console, [`pad HOLDS`](console.md#pad-and-key) says it too.

## [saves]

Since 0.31.0. ViceHook makes [a copy of your saves](files-and-logs.md#copies-of-your-saves) each time it starts.

| Key | Default | What it does |
|---|---|---|
| `backup` | 1 | 0 turns the copy at the start off. A copy you ask for is still made. A copy you asked to put back still goes in at the next start, and the saves it replaces are still kept |
| `folder` | found by itself | Your launcher's data folder, the one with `7952987A` in it, as a full path. Only for a launcher ViceHook doesn't know |

## [vicerpf]

Only for [mods that change game files](add-mods.md#mods-that-change-game-files). ViceHook normally finds both by itself.

| Key | Default | What it does |
|---|---|---|
| `game` | found by itself | The game's folder, the one with `game_scarlett_master.exe` in it |
| `exe` | found by itself | Your own copy of `vicerpf.exe` |

If you set `game` and the folder is wrong, ViceHook doesn't look anywhere else. A path that isn't complete starts at ViceHook's folder.

Since 0.13.0.

## When something crashes

Leave these alone unless you're looking for a problem. Each one turns a part off, so you can see if that part is the cause.

| Section and key | Default | What stops working at 0 | Since |
|---|---|---|---|
| `[natives] file_bytes` | 1 | ViceHook can't find game functions another program changed first. Try it if the game crashes at startup and `ViceHook.log` stops before `natives bound` | 0.27.1 |
| `[textures] storage_hook` | 1 | Mods can't swap textures while the game runs | 0.28.1 |
| `[phone] read` | 1 | Mods can't see what's on the phone's home screen. Adding an app still works | 0.28.1 |
| `[phone] tiles` | 1 | Plugins and Lua mods can't add tiles to the phone's home screen. Reading it still works | Since 0.32.0 |
| `[phone] scroll` | 1 | The phone's home screen doesn't scroll, so the lowest rows can be cut off | Since next |
| `[text] labels` | 1 | ViceHook doesn't change the game's texts. Mods can't set one. The text of rows, pages and tabs that plugins add to the pause menu and Settings, and the names of added radio stations, are missing too | Since 0.32.0 |

If one of these fixes a crash, please [report it](report-a-bug.md) and say which one.

Since 0.31.0, `file_bytes=0` also moves the hook that runs all plugins to the first bytes of the game function `PLAYER_PED_ID`. Another mod can clash with it there.

ViceHook reads `tiles` and `labels` when a plugin first uses them, and again after each plugin reload. `ViceHook.log` says when one is off.

- A tile that's already on the phone stays there until the plugins reload.
- A text hook that's already in stays in until the game restarts, but it changes no text.
- A pause menu row that a plugin added without a function stays through a plugin reload. So after `labels=0` and back to 1, it has no text until the game restarts.

One more key works the other way round. It's off by default:

| Section and key | Default | What it does at 1 | Since |
|---|---|---|---|
| `[debug] tick_entry` | 0 | Puts that hook on the first bytes of `PLAYER_PED_ID`, as versions up to 0.30.0 do. Set it only if plugins stop running after an update | Since 0.31.0 |

The line `tick on PLAYER_PED_ID` in `ViceHook.log` says which way is in use, and why.

## For mod makers

| Section and key | Default | What it does | Since |
|---|---|---|---|
| `[debug] perf_log` | 0 | 1 writes how long ViceHook and the plugins take to `ViceHook.log`, every 10 seconds. The console's [perf](console.md#perf) shows it live | 0.9.1 |
| `[pipe] on` | 0 | 1 opens the [control pipe](control-pipe.md), so a program on this PC can run console lines in the game | 0.12.0 |
| `[pipe] name` | `ViceHook` | The pipe's name. Two games on one PC [each need their own](control-pipe.md#two-games-on-one-pc) | Since 0.31.0 |

Since 0.32.0, each `perf_log` line ends with how often ViceHook called Windows' `VirtualQuery` in that time:

```text
...; VirtualQuery 8 calls, in 2 frames, most 5 in one
```

That call looks up a piece of memory and can hold up the game. A few calls now and then are normal. Some things make a few each time a mod uses them: animated scenes, a spawn or a give that waits, and `worldGetAll` and `worldGetNear` when part of a pool can't be read. The mission events can make many at once. If nearly every frame has calls and no mod does any of those, please [report it](report-a-bug.md) with that log. The count is for all of ViceHook's threads.

### Test keys

These are for testing ViceHook itself. Never leave one on while you play. All are off by default, except `fixtures`. `detour_drill`, `tick_drill`, `tick_call_drill` and `pool_bulk_fail` write `TEST DRILL ON` in the log.

| Section and key | What it does | Since |
|---|---|---|
| `[debug] pretend_build` | A number. ViceHook acts as if the game were that build, so everything tied to one game version turns itself off | 0.14.0 |
| `[debug] detour_drill` | Changes the first bytes of four game functions, as another mod can, and checks that ViceHook still finds them | 0.25.0 |
| `[debug] tick_drill` | Turns ViceHook's normal way of starting plugins off, so only the spare one runs | 0.29.2 |
| `[debug] tick_call_drill` | Puts a jump on the first bytes of `PLAYER_PED_ID`, as another mod can, and checks that plugins still run | Since 0.31.0 |
| `[debug] pool_bulk_fail` | Makes the fast way of listing cars and people fail, also in `worldGetNear`, so the slow one runs | 0.26.0 |
| `[debug] pause_probe` | Logs what the pause menu's list holds, for a plugin's row that doesn't show | 0.28.1 |
| `[debug] pad_probe` | Logs when the game sees A held and no ViceHook press holds it | 0.28.1 |
| `[updates] fixtures` | 0 makes the update check ask GitHub while the `ViceHookTest` plugin is loaded. Without that plugin it does nothing. Default 1 | 0.21.0 |
