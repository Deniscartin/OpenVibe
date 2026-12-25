# ViceMenu Spawn: vehicles, peds, bodyguards and props

The Spawn page of ViceMenu puts any vehicle, person, animal or object from GTA VI story mode in front of you. It also has a search, a squad of bodyguards and an editor to build with props.

![The Spawn page](../../assets/spawn.png)

## The Spawn page

| Row | What it does |
|---|---|
| Search | [Finds any menu option or model by name](vicemenu.md#search). |
| Favourites | The models and options you marked with Num *, End or controller Y. |
| Recently spawned | The last 20 things you spawned. |
| Prop editor | [Place props, move them, and save them as a set](#prop-editor). |
| Put me in spawned vehicles | You start in the driver's seat. It's on at first, and it's saved. |
| Vehicles | [325 vehicles in 45 groups](#vehicles). |
| Peds | [2,715 people and animals in 24 groups](#peds). |
| Bodyguards | [People who follow and protect you](#bodyguards). |
| Spawn by name or key (type it) | Type a model's name, or its key, and it spawns. Handy for a model that isn't in the lists. |
| Props | [26,566 objects](#props). |

Vehicles, peds and props appear 5 m in front of you. Leave some room for a big one. A bodyguard appears beside you. Since 0.31.0, a ped looks at you. Up to 0.30.0 it could look any way.

Press select on a model to spawn it. You can spawn it as often as you like, but a lot of vehicles or people at once will slow the game down.

To clean up props, use **Delete all these props** in the [prop editor](#prop-editor). If the game says no to a model, the menu tells you, and `ViceHook.log` says why.

## Vehicles

<!-- picture: spawn-vehicles | the Vehicles > Cars sport page with the preview picture of the highlighted car beside the menu -->

The groups, with how many each has:

| Group | Vehicles | Group | Vehicles | Group | Vehicles |
|---|---|---|---|---|---|
| Ambulance | 2 | Cars custom | 3 | Industrial | 3 |
| Bicycles-scooters-mobility | 12 | Cars electric | 2 | Military | 7 |
| Boats fishing | 3 | Cars hyper | 3 | Motorbikes | 17 |
| Boats misc | 3 | Cars luxury | 3 | Police | 4 |
| Boats sail | 1 | Cars muscle | 15 | Quads | 3 |
| Boats small | 5 | Cars off-road | 9 | Security | 1 |
| Boats speed | 6 | Cars pickup | 23 | Trailers | 26 |
| Boats sports | 3 | Cars sedan | 25 | Trains | 9 |
| Boats swamp | 1 | Cars sport | 11 | Trucks | 11 |
| Boats tour | 1 | Cars sport-classic | 6 | Utility | 5 |
| Boats util-transport | 2 | Cars super | 3 | Vans | 15 |
| Boats yachts | 6 | Cars suv | 18 | | |
| Bus | 5 | Coastguard | 1 | | |
| Cars classic | 8 | Construction | 5 | | |
| Cars compact | 2 | Farm | 6 | | |
| Cars convertible | 2 | Fire | 1 | | |
| Cars coupe | 9 | Flyers | 19 | | |

Planes and helicopters are in Flyers. Boats and yachts need water, so stand at the edge of it.

To change its paint or keep it, see [Vehicle](menu-vehicle.md) and [Garage](menu-garage-story.md#garage).

## Peds

A ped is any person or animal in the game.

| Groups | What's in them |
|---|---|
| Ambient women (195), Ambient men (222) | People on the street. |
| Service women (221), Service men (312) | People at work. |
| Gangs (62) | Gang members. |
| Leads (2) | Jason and Lucia. |
| Story characters (394) | People from the story. |
| Story scene characters (csc) (66), Mission characters (m) (221), Encounter characters (ie) (224) | People from scenes, missions and street encounters. |
| Characters (cmp) (70), Extras (ex) (58), Characters (cti) (39), Characters (sws) (31), Characters (com) (23) | More characters. The letters are the start of the game's own names. |
| Mannequins (15) | Shop dummies. |
| Animals: mammals (98), birds (72), fish (53), reptiles (28), frogs and toads (6), crabs (3) | 260 animals. |
| More characters (82) | The rest that have a name. |
| Unnamed (by key) (218) | Models whose name nobody has found yet. They're listed by their key. |

To become one of them, use [Player > Change model](menu-player.md#change-model).

## Bodyguards

<!-- picture: bodyguards | the player with four bodyguards around them on foot, the Bodyguards page open -->

| Row | What it does |
|---|---|
| Spawn a bodyguard | A new one, armed with a Fairview Kalinga .50. |
| Recruit the nearest NPC | The nearest person joins your squad and gets the same gun. |
| Follow me | The squad follows you. |
| Stay here | They stay where they are. |
| Attack what I aim at | They attack the person you aim at. |
| Dismiss the squad | Sends them away for good. They disappear. |

You can have 7. A guard who falls more than 8 m behind runs to catch up. They don't do that while they fight, while they stay, or while you're in a vehicle.

## Props

A prop is an object: a chair, a sign, a tree, a whole building. They're in groups, and big groups are split into smaller ones.

| Group | Props | Group | Props |
|---|---|---|---|
| Animation | 2 | Roadside | 2,601 |
| Building | 1,030 | Rural | 78 |
| Code | 18 | Secmotion hair | 26 |
| Commercial | 4,376 | Signs | 3,823 |
| Cvar | 126 | Statues | 78 |
| Destruction | 252 | Storage | 612 |
| Doors | 450 | Structures | 31 |
| Electronics | 222 | Tools | 175 |
| Furniture | 2,019 | Vegetation bushes | 612 |
| Garden | 186 | Vegetation crops | 72 |
| Industrial | 534 | Vegetation far-away cards | 801 |
| Interiors | 1,696 | Vegetation grass | 194 |
| Level design | 2,524 | Vegetation palms | 146 |
| Lighting | 1,715 | Vegetation rocks | 187 |
| Minigame | 241 | Vegetation trees | 416 |
| Motorsport | 131 | Vegetation underwater | 68 |
| Recreational | 485 | Vehicles static | 461 |
| | | Vendor | 26 |
| | | Vfx | 152 |

To move or turn a prop, use the prop editor. Every prop you spawn from the lists shows up there. One you type by name doesn't if it isn't in the lists.

## Prop editor

Use this to build something: a ramp, a camp, a road block.

<!-- picture: prop-editor | a few props placed in an open lot, the Edit page of one of them open with Move step 0.25 m -->

1. Open **Spawn > Prop editor > Spawn a prop** and pick one.
2. Back on the Prop editor page, open its row, `Edit: <prop>`.
3. Move and turn it until it fits. Once you've moved it, it's frozen there and won't fall over.
4. When you're done, pick **Save these props as a set** and type a name.

| Row | What it does |
|---|---|
| Spawn a prop | Opens the Props groups. |
| `Edit: <prop>` | One row per prop you spawned. |
| Save these props as a set | Keeps all of them in a file under the name you type. |
| Load a set | Lists your sets. Pick one to put its props back where they were. |
| Delete all these props | Takes away every prop you spawned. With none you see "No props yet: spawn one first". |

The rows on an Edit page:

| Row | Values |
|---|---|
| Move step | 0.05, 0.25, 1 or 5 m. It starts at 1 m. |
| Move east / west | One step for each press left or right. |
| Move north / south | The same. |
| Move up / down | The same. |
| Turn step | 1, 5, 15 or 45 degrees. It starts at 15. |
| Turn (heading) | Turns it on the spot. |
| Tilt forward / back | Leans it forward or back. |
| Roll left / right | Leans it sideways. |
| Level it (no tilt or roll) | Stands it up straight again. |
| Delete this prop | Takes this one away. |

A set is a text file in the `ViceMenu props` folder beside `ViceMenu.asi`. Each line is one prop: its model key, then `x y z pitch roll yaw`. To share one, send the file. To use somebody else's, put it in that folder. ViceMenu only spawns props that are in its own list. If a line can't be read or a prop isn't in the list, it tells you how many. Since 0.31.0, a save that fails leaves the old set whole.

## Pictures beside the menu

When you highlight a model, ViceMenu shows its picture next to the menu. It reads them from your own game files, so there's nothing to download.

| What | How many have a picture |
|---|---|
| Vehicles | 278 of 325 |
| Animals | 243 of 260 (since 0.29.2) |
| Weapons and items | 113 |
| Props | 26 |
| Rims | 475 of 475 |

People never get a picture. If a picture doesn't show, ViceMenu tries again after 30 seconds.

Saved vehicles in the garage show the stock vehicle, without your paint or parts. Several animals can share one picture.

### No pictures at all?

ViceHook looks for the game folder by itself. If it can't find yours, set the `VICEHOOK_GAME_DIR` environment variable to your game folder before you start the launcher. `ViceHook.log` says which file it uses.

### The VicePreviews folder

For the vehicles, props and weapons with no picture you can add your own. Make a `VicePreviews` folder beside `ViceMenu.asi` and put pictures in it:

| File | For |
|---|---|
| `vehicles/<model>.webp` | A vehicle, by its model name |
| `props/<model>.webp` | A prop, by its model name |
| `weapons/<key>.webp` | A weapon, by its key: eight small hexadecimal digits, without `0x` |

A size of 400 x 225 works well. `.png` works too, when there's no `.webp` with the same name. Restart the game after you change the files. The game's own picture always comes first.

There are two ways to get a full set:

- Unzip [VicePreviews.zip](https://github.com/afkarxyz/vicehook/releases/tag/VicePreviews) by afkarxyz (121 MB, 13,948 pictures) into your mods folder.
- Make them from your own game. You need Blender, Python and [vicerpf](https://github.com/0x000NULL/vicerpf) 0.3.4 or later:

```bat
vicerpf index "C:\Games\GTA VI"
python tools/previews.py "C:\Games\GTA VI" "%LOCALAPPDATA%\vicerpf\index\<file>.tsv" "C:\mods\VicePreviews" --vicerpf vicerpf.exe
```

`vicerpf index` writes the `.tsv` file into that `index` folder. Put its name in place of `<file>`, and run the second line from a copy of ViceHook's source.

It takes about a second for each model, so all the props take most of a day. Add `--only 20` for a quick try, or `--kinds vehicles` for only the vehicles. Pictures you already have are kept.

## Next

- [Vehicle options](menu-vehicle.md)
- [Spawn from a Lua mod](lua-spawning.md)
- [Find a model's name with the console](console.md)
