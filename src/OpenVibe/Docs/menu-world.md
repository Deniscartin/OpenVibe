# ViceMenu Time, Weather, World and Misc

These four pages of ViceMenu change the world around you in GTA VI story mode: the clock, the weather, traffic, police and gravity. Misc has the speedometer, the menu's look, profiles and updates.

## Time

<!-- picture: menu-time | the Time page open at sunset with Freeze clock ON -->

| Row | What it does |
|---|---|
| Hour +1 | One hour later. |
| Hour -1 | One hour earlier. |
| Morning (07:00) | Sets the clock to 07:00. |
| Noon (12:00) | Sets the clock to 12:00. |
| Evening (19:00) | Sets the clock to 19:00. |
| Midnight (00:00) | Sets the clock to 00:00. |
| Freeze clock | The time stands still. Off at first. |
| Follow PC clock | The game's time is your PC's time. Off at first. |
| Game speed | x1.00, x0.75, x0.50 or x0.25. Below x1.00 is slow motion. It starts at x1.00. |

Time is a small Lua mod that's built into ViceMenu, so you also see it on the [Mods](menu-mods.md) page. It keeps Freeze clock, Follow PC clock and Game speed in `scripts\time\store.json`, not in ViceMenu.ini. A mod of your own in `scripts\time\` takes its place.

## Weather

<!-- picture: menu-weather | a thunderstorm with the Weather page open, Weather on Thunderstorm and Keep this weather ON -->

| Row | What it does | At first |
|---|---|---|
| Weather | Sunny, Clear, High pressure, Mixed, Fog, Heavy fog, Heavy rain, Thunderstorm, Lightning, Tropical storm or Hurricane. | Sunny |
| Apply | Sets the weather you picked. | |
| Keep this weather | The game can't change it again. | Off |
| Back to normal weather | The game decides again. | |
| Rain | How hard it rains: 0.00, 0.25, 0.50 or 1.00. | 0.00 |
| Wind speed | 0, 3, 8 or 12 m/s. | 0 |
| Every weather type | All 167 weather types in the game's files, by their own names. | |
| Time-cycle presets | 4,591 screen looks. See below. | |
| Lightning flash | One flash of lightning. | |
| Thermal vision | You see heat. It isn't saved. | Off |
| Night vision | You see in the dark. It isn't saved. | Off |
| Waves | x0.0, x0.5, x1.0, x2.0 or x3.0. How high the waves are. It isn't saved. | x1.0 |

**Time-cycle presets** are the colours and light the game uses for missions, interiors, water and so on. The first row, **Clear the time-cycle preset**, takes the look away again. Then there's a page for each of the game's files. The names are the game's own, so try a few.

There's no snow to pick. None of the 167 weather types in build 1.0.2.1 is a snow one.

## World

| Row | What it does | At first |
|---|---|---|
| Traffic | How many cars are on the road: x0.00, x0.25, x0.50, x0.75, x1.00, x1.50 or x2.00. | x1.00 |
| Pedestrians | How many people are around, with the same values. | x1.00 |
| No random police | No police driving around by chance. | Off |
| No random trains | No trains. | Off |
| No random boats | No boats driving around by chance. | Off |
| Pedestrians flee | People run away from you. | Off |
| Gravity | Normal, Low, Very low or None. | Normal |
| Clear the area (50 m) | Clears the game's area within 50 m of you. | |
| Explosion ahead | An explosion 12 m in front of you. | |

<!-- picture: menu-world | a street with no cars, Traffic at x0.00, the World page open -->

## Misc

| Row | What it does | At first |
|---|---|---|
| Show position | Shows X, Y and Z at the top of the screen. | Off |
| Speedometer | Shows your speed in km/h at the bottom right. | Off |
| Warn when a save starts with mods on | [A note when the game saves](#the-save-warning). | On |
| Clear screen effects | Takes away a colour filter the game left on the screen. | |
| Next radio track | Skips to the next song. | |
| Stop camera shake | Stops the camera shaking. | |
| Log position | Shows where you are, and writes it to `ViceHook.log`. | |
| Accent | [The menu's colour](vicemenu.md#the-look). | Pink |
| Layout | [Where the menu sits](vicemenu.md#the-look). | Left |
| Language | [The menu's language](menu-settings.md#language). | Automatic |
| Profiles | [Keep sets of settings](menu-settings.md#profiles). | |
| Check for a new version at start | [Looks for updates once per game start](menu-mods.md#update-check). | asks you |
| Updates | [What the check found](menu-mods.md#update-check). | |

### The save warning

When the game's autosave starts and you have a mod on, you see "Saving with mods on: ... The save may not load without them." It names up to three mods. It shows at most once in two minutes.

ViceMenu, ViceHook and the built-in Time mod don't count. It can't see a save you make from the pause menu.

To be safe, keep a copy of your save from before you added mods.

## Next

- [Teleport](menu-teleport.md)
- [Settings and profiles](menu-settings.md)
- [Make your own world mod in Lua](lua-game.md)
