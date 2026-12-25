# ViceMenu settings, profiles and language (ViceMenu.ini)

ViceMenu keeps its settings in one text file, `ViceMenu.ini`, next to `ViceMenu.asi`. You don't have to open it, the menu writes it for you. This page is for when you want to edit it, copy it or start over.

## How the file works

- It's written within 2 seconds of a change, and when you close the menu.
- It's read when the game starts. Options that were on come back on once you're in the world.
- Since 0.31.0, if another program has the file open when the game starts, ViceMenu starts with its defaults and saves nothing. It keeps trying, and uses your settings once it can read them. `ViceHook.log` says so both times.
- You can edit it while the game runs. ViceMenu reads it again within about a second, and your change works as if you'd made it in the menu.
- If ViceMenu can't read a value, that setting keeps its default. ViceMenu tells you how many it skipped.
- Your own notes in the file are gone the next time ViceMenu saves. So are lines it doesn't know.
- A note has to be a whole line that starts with `;` or `#`. Don't put one after a value.
- To start over, delete the file. That also deletes your saved positions, garage, loadouts, profiles and hotkeys.

These are never saved and always start off: Freeze in place, No-clip, Fly, Auto drive, Siren, Thermal vision, Night vision, Waves and Performance parts.

A short example:

```ini
[menu]
language=auto
god=1
runRate=2
[keys]
open=F4
up=NUMPAD8
up2=UP
[hotkeys]
PRIOR=God mode
CTRL+F5=Repair and clean
[teleports]
1=-2349.900 -5538.300 6.950 1.571 Home
[profile: Driving]
god=0
vehGod=1
```

## On and off options

These go under `[menu]`. `1` is on and `0` is off.

| Key | Row in the menu | At first |
|---|---|---|
| `god` | God mode | 0 |
| `neverWanted` | Never wanted | 0 |
| `policeIgnore` | Police ignore you | 0 |
| `everyoneIgnore` | Everyone ignores you | 0 |
| `noRagdoll` | No ragdoll | 0 |
| `invisible` | Invisible | 0 |
| `stamina` | Unlimited stamina | 0 |
| `focus` | Unlimited focus. Since 0.14.0. | 0 |
| `fastRun` | Fast run | 0 |
| `superJump` | Super jump | 0 |
| `walkOnWater` | Walk on water (on foot). Since 0.10.0. | 0 |
| `explosiveAmmo` | Explosive bullets (aimed target) | 0 |
| `oneShot` | One-shot kills (aimed target) | 0 |
| `infAmmo` | Infinite ammo (no reload) | 0 |
| `vehGod` | Indestructible | 0 |
| `vehAutoRepair` | Auto repair | 0 |
| `seatbelt` | Seatbelt (never fall off) | 0 |
| `vehInvisible` | Invisible vehicle | 0 |
| `enterSpawned` | Put me in spawned vehicles | 1 |
| `holdWeather` | Keep this weather | 0 |
| `noCops` | No random police | 0 |
| `noTrains` | No random trains | 0 |
| `noBoats` | No random boats | 0 |
| `fleePeds` | Pedestrians flee | 0 |
| `showCoords` | Show position | 0 |
| `showSpeed` | Speedometer | 0 |
| `saveWarning` | Warn when a save starts with mods on. Since 0.24.0. | 1 |

## Options with a list

These also go under `[menu]`. The number is the place in the list, and the first one is 0.

| Key | Row in the menu | Values | At first |
|---|---|---|---|
| `regen` | Health regeneration. Since 0.14.0. | 0 Normal, 1 Off, 2 x2, 3 x5, 4 x10 | 0 |
| `gunMode` | Gun mode (what a shot does to the target). Since 0.14.0. | 0 Normal, 1 Delete, 2 Push, 3 Freeze, 4 Set on fire, 5 Teleport to | 0 |
| `runRate` | Run speed | 0 x1.25, 1 x1.5, 2 x2, 3 x2.5, 4 x3 | 2 |
| `wanted` | Wanted level to set | 0 to 5 stars | 0 |
| `power` | Engine power | 0 x1, 1 x2, 2 x5, 3 x10, 4 x25, 5 x50 | 0 |
| `weather` | Weather | 0 Sunny, 1 Clear, 2 High pressure, 3 Mixed, 4 Fog, 5 Heavy fog, 6 Heavy rain, 7 Thunderstorm, 8 Lightning, 9 Tropical storm, 10 Hurricane | 0 |
| `rain` | Rain | 0 0.00, 1 0.25, 2 0.50, 3 1.00 | 0 |
| `wind` | Wind speed | 0 0 m/s, 1 3 m/s, 2 8 m/s, 3 12 m/s | 0 |
| `accent` | Accent. Since 0.12.0. | 0 Pink, 1 Orange, 2 Teal, 3 Green, 4 Purple, 5 Red | 0 |
| `layout` | Layout. Since 0.12.0. | 0 Left, 1 Right, 2 Centre, 3 Compact, 4 Sidebar | 0 |
| `traffic` | Traffic | 0 x0, 1 x0.25, 2 x0.5, 3 x0.75, 4 x1, 5 x1.5, 6 x2 | 4 |
| `peds` | Pedestrians | The same as `traffic` | 4 |
| `gravity` | Gravity | 0 Normal, 1 Low, 2 Very low, 3 None | 0 |

`language` is the last one: `auto`, `en` or a [language code](#language).

If you have a `ViceMenu.theme` file, its colours win over `accent`. Its layout wins too, if it sets one. See [your own colours](vicemenu.md#your-own-colours-vicemenutheme).

## Menu keys

These go under `[keys]`. The [Keys page](vicemenu.md#change-the-menu-keys) in the menu writes them for you. Second keys came in 0.7.0. Set one to `none` to have no second key.

| Key | Default | Second key | Default |
|---|---|---|---|
| `open` | F4 | `open2` | none |
| `up` | NUMPAD8 | `up2` | UP |
| `down` | NUMPAD2 | `down2` | DOWN |
| `left` | NUMPAD4 | `left2` | LEFT |
| `right` | NUMPAD6 | `right2` | RIGHT |
| `select` | NUMPAD5 | `select2` | RETURN |
| `back` | NUMPAD0 | `back2` | BACK |
| `favourite` | MULTIPLY | `favourite2` | END |
| `hotkey` | DIVIDE | `hotkey2` | HOME |

Key names you can use: `F1` to `F24`, `NUMPAD0` to `NUMPAD9`, `A` to `Z`, `0` to `9`, `RETURN` or `ENTER`, `ESCAPE`, `SPACE`, `TAB`, `BACK`, `INSERT`, `DELETE`, `HOME`, `END`, `PRIOR` or `PAGEUP`, `NEXT` or `PAGEDOWN`, `UP`, `DOWN`, `LEFT`, `RIGHT`, `MULTIPLY`, `ADD`, `SUBTRACT`, `DIVIDE`, `DECIMAL`. Since 0.32.0 also `SHIFT`, `CTRL` and `ALT`. For any other key, use its Windows key code, like `0xBA`.

## Hotkeys

These go under `[hotkeys]`, since 0.9.0. It's easier to [set them in the menu](vicemenu.md#hotkeys). Each line is the key, then the row's English name, whatever language your menu is in.

```ini
[hotkeys]
F5=God mode
CTRL+F6=Repair and clean
F7 ON FOOT=Super jump
PAD LB+A IN VEHICLE=Flip upright
F13=Go to Home
```

- Put `CTRL+`, `SHIFT+` or `ALT+` in front of the key to hold one with it.
- `ON FOOT` or `IN VEHICLE` after the key says where it works.
- A controller hotkey starts with `PAD` and needs two or more buttons: `LB`, `RB`, `A`, `B`, `X`, `Y`, `UP`, `DOWN`, `LEFT`, `RIGHT`, `START`, `BACK`, `LS`, `RS`.
- A page has `(page)` after its name, like `PAD LB+Y=Teleport (page)`.
- `Go to` and a name goes to that [saved position](menu-teleport.md).

## Other sections

ViceMenu writes these too. You only need to touch them if you want to share or fix something.

| Section | What's in it | Most it keeps |
|---|---|---|
| `[teleports]` | Your saved positions, one per line: `1=x y z heading name`. The heading is in radians. Since 0.9.0. | No limit |
| `[loadouts]` | Your weapon loadouts. Since 0.14.0. | 20 |
| `[spawn]` | `favourites` and `recent`, the models on those two Spawn pages. | 100 and 20 |
| `[favourites]` | `items`, the rows on your Favourites page, by English name with a `\|` between them. Since 0.12.0. | 50 |
| `[looks]` | `saved`, your saved looks. Since 0.13.0. | 200 |
| `[garage]` | `car1`, `car2` and so on, your saved vehicles. | 200 |
| `[profile: name]` | One profile. It uses the same keys as `[menu]`. Since 0.12.0. | 8 |
| `[mods]` | `off`, the Lua mods you switched off, by folder name. | |

There's one line you can add yourself. `memory_mb` under `[lua]` sets how much memory each Lua mod can use, from 8 to 1024 MB. The default is 64. ViceMenu reads it at the start of the game, but up to 0.30.0 it drops the line the next time it saves, so you have to add it again. Since 0.31.0 it keeps the line. If you take it out while the game runs, the next start uses 64 MB again.

Hour, Freeze clock, Follow PC clock and Game speed aren't in this file. The clock switches and Game speed are in `scripts\time\store.json`. The update check's answer is in [ViceHook.ini](vicehook-ini.md).

## Profiles

A profile is a set of all your on/off options and lists, under a name. Make one for driving and one for shooting, for example. Since 0.12.0, on **Misc > Profiles**.

| Row | What it does |
|---|---|
| Save these settings as a profile (type a name) | Keeps your settings as they are now. |
| Use, then the name | Switches to that profile. Only what's different changes. |
| Save these settings to, then the name | Replaces that profile with your settings now. |
| Delete, then the name | Deletes that profile. |
| No profiles yet | You see this until you make one. |
| Turn everything off | Turns off every saved on/off option. That includes Put me in spawned vehicles and the save warning. Lists stay as they are. |
| Reset every setting | Puts every option and list back to how it was the first time. |

- You can have 8.
- A profile includes the accent and the layout. It doesn't include your keys, hotkeys, positions, garage or language.
- The "Use" row can have a hotkey, so you can switch profiles with one key. The save and delete rows can't.

## Language

**Misc > Language** changes the menu's language. **Automatic** follows your Windows display language.

| Language | Code |
|---|---|
| English | `en` |
| Arabic | `ar` |
| Chinese, Simplified | `zh-CN` |
| Chinese, Traditional | `zh-TW` |
| French | `fr` |
| German | `de` |
| Japanese | `ja` |
| Korean | `ko` |
| Polish | `pl` |
| Portuguese (Brazil) | `pt-BR` |
| Russian | `ru` |
| Spanish | `es` |
| Turkish | `tr` |

Every translation except English is machine-made, so some lines may read oddly. Corrections from native speakers are welcome. The files are in [lang/](../../lang).

Model and colour names stay as the game has them. The log stays in English.

### Add your own language

Since 0.12.0.

1. Make a folder called `ViceMenu-lang` beside `ViceMenu.asi`.
2. Put a `.txt` file in it, saved as UTF-8.
3. Start with the three lines below. Then put one text per line: the English text, a tab, and your translation.
4. Start the game and pick it under **Misc > Language**.

```text
# language: Nederlands
# code: nl
# machine-made: no
Player	Speler
Weapons	Wapens
```

A text you leave out stays in English. A file with the same code as a built-in language replaces it.

To see every English text, run this in a copy of the ViceHook source:

```bat
python tools\langcheck.py --list
```

There's also a separate Chinese version by YorangSama, [vicehook-zh](https://github.com/YorangSama/vicehook-zh), with its own translation.

## Files from an older version

You can keep your old `ViceMenu.ini`. ViceMenu moves these over by itself:

- The three saved positions from 0.7 become "Position 1" to "Position 3", and hotkeys on them move too.
- Freeze clock, Follow PC clock and Game speed (`clockFrozen`, `clockSync` and `timeScale`) from 0.11 and older go to `scripts\time\store.json`.
- The old update check answer goes to `ViceHook.ini`.

## Next

- [Keys, mouse and look](vicemenu.md)
- [Mods page and update check](menu-mods.md)
- [ViceHook.ini, every setting](vicehook-ini.md)
