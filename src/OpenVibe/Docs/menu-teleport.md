# ViceMenu Teleport: waypoint, places, interiors and no-clip

The Teleport page of ViceMenu takes you anywhere on the GTA VI map: your waypoint, a spot you saved, 3,276 places or the inside of a building. It also has no-clip, to fly through walls.

<!-- picture: menu-teleport | the Teleport page open on a rooftop with the city behind it -->

## Main rows

| Row | What it does |
|---|---|
| To map waypoint | Takes you to the waypoint on your map. Set one first. |
| Saved positions | [Your own spots](#saved-positions). |
| Landmarks (mission starts) | 149 places by name. They're where the story's missions start. |
| Places (the map's regions) | [Towns, areas, shops, stunt jumps and more](#places). |
| Into the nearest vehicle | Puts you in the nearest vehicle within 50 m. |
| To the other character | Puts you 2.5 m behind the other lead. It says no if the game has parked them off the map. |
| Forward 5 m | Moves you 5 m ahead. Good for a locked door. |
| Up 5 m | Moves you 5 m up. |
| Down 5 m | Moves you 5 m down. |
| No-clip (W/S, Space/Ctrl, Shift) | [Fly through anything](#no-clip). It isn't saved. |

After a jump across the map, the game has to load the ground. ViceMenu holds you in the air until it's there: up to 8 seconds for the waypoint, up to 20 seconds for a place. So you may hang there for a moment. If the ground never loads, you land at the waypoint's own height, or on the water. If it knows neither, it leaves you in the air and says so. If the spot is under water, ViceMenu looks for dry ground within 150 m.

Since 0.32.0, ViceMenu also holds you on the spot until the ground is loaded and has stayed at one height for 2 seconds. That takes 30 seconds at most. If the ground doesn't get there, you go back to where you were, and a notice says so. For 10 seconds after it lets go, it still checks the landing, and holds you and your car again if the ground unloads.

Right after a save loads, the game plays a short scene of its own and then puts you on the save's spot. Since 0.32.0, a teleport you ask for in that time waits until 3 seconds after the scene, 35 seconds at most. A notice says that it waits. "Back to where I was", a saved position or an interior ends the wait. If you load a save while the game is already running, a teleport in the few seconds before the scene can still be undone.

**Known issue up to 0.31.0:** after a waypoint teleport you can end up about 4 m above the ground at some spots. In our tests it was one street, on one PC. You drop down from there. A car you spawn in the first seconds after a teleport can also sink into the ground or disappear, so wait until the street has loaded. With the two changes above we didn't see either in three test starts at that street.

## Saved positions

| Row | What it does |
|---|---|
| Save this position (type a name) | Type a name and press Enter. Letters, digits, space, `-` and `_` work. |
| Save this position now | Saves it right away as "Position 1", "Position 2" and so on. |
| Your saved positions | Pick one to go there. |
| Forget a saved position | Lists them. Pick one to delete it. |

You can save as many as you want. A position can have a [hotkey](vicemenu.md#hotkeys), so one key can take you home. They're kept in [ViceMenu.ini](menu-settings.md#other-sections).

## Places

| Row | What it does |
|---|---|
| Back to where I was | Takes you back to where you were before you went to the waypoint, a landmark, a place, an interior or coordinates. It remembers the last 20. Saved positions and the other rows on the Teleport page don't count. |
| Go to coordinates (type x y z) | Type two or three whole numbers with a space between them, like `-250 1200`. Leave z out and it finds the ground. |
| Nearest places | The 20 closest places, with how far they are. |
| Interiors (the game's own) | [Inside buildings](#interiors). |

**Misc > Show position** shows the numbers of where you are.

Then comes a row for each kind of place:

| Row | Places |
|---|---|
| State | 1 |
| Counties | 5 |
| Districts | 2 |
| Cities and towns | 50 |
| Neighbourhoods | 172 |
| Smaller areas | 790 |
| Water | 66 |
| Stunt jumps | 309 |
| Base jumps | 50 |
| Bridges to fly under | 145 |
| Knife flights | 39 |
| Drone races | 83 |
| Photo spots | 243 |
| Discoverables | 164 |
| Puzzles | 75 |
| Secrets | 63 |
| Activities and strangers | 74 |
| Points of interest | 67 |
| Shops | 581 |
| Gas stations | 175 |
| Properties | 46 |
| Sports | 76 |

A kind with more than 40 places is split by region, so you pick the area first.

These come from the game's own map data. Only 94 regions have a name in the game's text, like Little Cuba and Port Gellhorn. The rest are named after the area they're in, like "Downtown, area 1" or "Little Cuba, shop 2".

[Search](vicemenu.md#search) finds places too, so you don't have to go through the lists.

### Interiors

This lists about 2,590 rooms and buildings, by kind: Apartments, Bars, Banks, Clubs, Clothes shops, Convenience stores, Fast food, Gas stations, Gun shops, Gyms, Hangars, Hotels, Houses, Hospitals, Jewellers, Liquor stores, Mod shops, Motels, Offices, Police, Pawn shops, Stores, Tattoo parlours and Warehouses. The others are listed by the letters in their name, or under "?".

<!-- picture: teleport-interior | the player standing inside a shop interior reached from Teleport > Places > Interiors, menu open -->

Going in takes a bit longer. ViceMenu waits up to 15 seconds for the room to load, and up to 10 more for its floor. If there's no floor, it puts you back where you were.

If it says "0 interiors" and the page is empty, ViceMenu can't read them on your game build. `ViceHook.log` says so.

## No-clip

Turn on **No-clip** and you float through walls, floors and vehicles. If you're in a vehicle, it goes with you. You need a keyboard, a controller doesn't move you.

| Key | What it does |
|---|---|
| W, S | Forward and back, where the camera points |
| Space | Up |
| Ctrl | Down |
| Shift (hold) | Faster: 60 m/s instead of 15 |

Turn it off when you're over solid ground. It's always off when the game starts.

To fly a vehicle, use [Vehicle > Fly](menu-vehicle.md#fly).

## Next

- [World and weather](menu-world.md)
- [Teleport from a Lua mod](lua-game.md)
