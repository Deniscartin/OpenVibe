# Glossary: words you'll see in modding

Short explanations of the words these pages, the log and other modders use.

## For players

| Word | What it means |
|---|---|
| `.asi` | A plugin file. It's a normal Windows `.dll` with another ending, so a mod loader knows to load it |
| Asset | On a GitHub release page, a file you can download |
| Backup | The copy the installer makes of a file before it replaces it. It's in `ViceHook-backup` |
| Build | One exact version of the game or of a tool. ViceHook is made for the game's build 1.0.2.1 |
| Console | A line in the game where you type commands. ViceHook's opens with the key left of 1, see [the console](console.md) |
| Crash report | A small text file about why the game closed, `ViceHook-crash.txt` |
| Garage | A Lua mod that keeps your cars. ViceMenu also has a page with that name |
| Kerosene | Another menu that runs on ViceHook, made by ACDevkit. It's what the installer picks if you only press Enter |
| Launcher, layer, runner | The program that runs the Xbox version of the game on your PC, like VIctory, larp or VODKA. The log says `layer` |
| Loader | A program that loads mods into the game. ViceHook is one. The ViceHook loader is a small extra for launchers that can't load ViceHook |
| Log | A text file a program writes what it does into. ViceHook's is `ViceHook.log` |
| Lua mod | A folder with a `main.lua` in it. It goes in `scripts` in your mods folder |
| Menu, trainer | The window with god mode, cars and teleports. ViceMenu and Kerosene are menus |
| Mods folder | The folder your launcher loads mods from. `ViceHook.dll` is in it |
| Overlay | What ViceHook draws on top of the game: the menu, messages and the console |
| Pad | A game controller |
| Plugin | A mod made as an `.asi` file |
| Script hook | A program that lets mods use the game's own functions. ViceHook is one |
| Story mode | The offline game for one player. ViceHook works only there |
| Waypoint | The mark you put on the map |
| ViceMenu | The menu that comes with ViceHook |
| vicerpf | A separate tool that opens and changes the game's files. ViceHook uses it for mods with new models or textures |
| VISE | Another mod loader. ViceHook can run plugins and scripts made for it |

## For mod makers

| Word | What it means |
|---|---|
| Archive, `.rpf` | One of the big files the game keeps its models, textures and text in |
| Entity | Something in the world: a person, a car or a prop |
| Export, API | A function ViceHook gives to plugins |
| Fiber, script | Your mod's own thread of work. It runs a bit each frame, until it waits |
| Frame | One picture of the game. At 60 fps there are 60 each second |
| Handle | The number the game gives an entity, so you can tell a native which one you mean |
| Hash | A number made from a name or a file. The game uses them in place of names. The hash on a download page [checks the file](check-your-download.md#check-the-hash) |
| Hook | Code that runs when the game calls one of its own functions |
| Hot reload | Loading your changed mod while the game runs, see [Hot reload](hot-reload.md) |
| Manifest | A small file with a mod's name, version and maker |
| Model | The shape of a car, person, weapon or prop. You ask for one by its name or hash |
| Native | One of the game's own functions, like the one that makes a car. Mods call them by name or by number |
| Package | A mod in one zip that the installer and ViceMenu can put in place, see [Package and share](package-and-share.md) |
| Ped | A person or animal in the game, the player too |
| Pool | The game's list of all the cars, people or props that are there right now |
| Prop | A thing in the world that isn't a person or a car, like a chair |
| Yield, wait | Giving the game its turn. A script that never waits freezes the game |
