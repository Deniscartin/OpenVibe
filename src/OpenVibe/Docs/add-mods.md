# Add mods

How to put each kind of mod in your game, turn it off, update it and remove it. You need [ViceHook](install.md) first.

ViceHook works with the Xbox Series build of the game, 1.0.2.1, run on a PC by a [launcher](launchers.md).

Only install mods you trust. An `.asi` or `.dll` mod is a program, and it can do anything a program on your PC can do. ViceHook doesn't check what's in a mod.

## Which kind do you have

Look at what you downloaded:

| You have | It's a | Do this |
|---|---|---|
| A zip with `scripts\<name>\main.lua` in it | Lua mod | [From the menu](#from-the-menu) |
| A zip with `vicemod.json` in it | ViceHook package | [From the menu](#from-the-menu). If it has a `data` folder, [with the installer](#with-the-installer) |
| An `.asi` file | Plugin | [Copy it](#asi-files) |
| A zip with `vicerpf-mod.json` in it | Game file mod | [With vicerpf](#mods-that-change-game-files) |
| A `.luau` file, or a zip with `mods.json` or `vise.mod.json` | VISE script or package | [VISE scripts](#vise-scripts) |
| A `.cs`, `.js` or `.ts` file | Script | [C#](../csharp.md) or [JavaScript](../javascript.md) |

If the mod has its own instructions, follow those.

## From the menu

This works for Lua mods and for packages that don't change game files. You need ViceMenu, and you can do it while the game runs.

1. Download the mod's zip. Leave it in your Downloads folder and don't extract it.
2. Press F4 and open **Mods**, then **Install from a zip**.
3. Pick the line with the zip's name, like **Install garage-1.2.0.zip**.

That's it. The menu reloads your mods by itself. A Lua mod with a page shows up under **Lua mods**.

The list has the 15 newest zips from your Downloads folder and from the mods folder. If yours isn't there, it's older than those, or it's a `.7z` or `.rar`.

<!-- picture: install-from-a-zip | ViceMenu > Mods > Install from a zip with garage-1.2.0.zip on top of the list. Any launcher, player standing outside in daylight -->

## With the installer

Use this if you don't have ViceMenu, or if the mod changes game files.

1. Close the game.
2. Open the ViceHook folder, the one with `install.bat`.
3. Drag the mod's zip onto `install.bat` and let go. Don't extract the zip first.
4. Read what the window says, then press a key to close it.

Since 0.30.0 you can drop several zips at once. It checks them all first, and if one is bad, none goes in. In older versions, drop one at a time.

Since 0.31.0, the zip can also be in a shared folder on another PC (`\\server\share`). A zip with two Lua mods in it isn't installed, and the window names them. Get each mod's own zip, or copy the folders in yourself.

You can do the same from a command prompt in that folder:

```bat
install.bat -Mod my-mod.zip
```

To install two, use `install.bat -Mod a.zip,b.zip`. Add `-DryRun` to see what it would do first.

It puts the mod in every mods folder it finds. If a mod has `.asi` files, it shows their SHA-256 and tells you ViceHook didn't check them.

The installer takes Lua mod zips, ViceHook packages, Keystone packages that only have plugins, and VISE packages. It doesn't take a plain `.asi` or a zip with only an `.asi` in it. Copy those yourself. ViceHook's own zip doesn't go this way either: [unzip it](install.md) and double-click the `install.bat` in it.

## From the mod list

The [mod list](https://vicehook.com/mods/) links to mods made for ViceHook. Each one is the author's own release on GitHub.

```bat
install.bat -ListMods
install.bat -FromList garage
```

The first line shows the list. The second downloads that mod, checks that it's the same file that was approved for the list, and installs it. Somebody looks at each entry before it goes on the list, but the mods themselves are not checked by ViceHook.

## .asi files

1. Close the game.
2. If it came in a zip, extract it.
3. Copy the `.asi` file into your launcher's mods folder, next to `ViceHook.dll`. If the mod has its own folder or an `.ini`, copy that too.
4. Start the game.

[Launchers](launchers.md) says where the mods folder is.

**Don't copy a `ViceHook.dll` that came with the mod.** Keep the one you have. A game can only run one, and an old copy can stop your other mods.

If the game is already running, you can copy the file in and press **Insert**. That reloads the plugins.

## Lua mods by hand

A Lua mod is a folder with a `main.lua` in it. It goes in the `scripts` folder inside the mods folder:

```text
mods\
  ViceHook.dll
  ViceMenu.asi
  scripts\
    garage\
      main.lua
      manifest.ini
```

If the game is running, open **Lua mods** and pick **Reload Lua mods**.

## Mods that change game files

New car models, textures, text and map changes are in the game's archives. Two things can put those in:

**A ViceHook package with a `data` folder.** Close the game and use [the installer](#with-the-installer). If the `data` folder has a `vicerpf-mod.json` in it, it asks for the game folder the first time, the one with `game_scarlett_master.exe` in it. It also wants 40 GB of free space, because it may have to build a large game file again. Install a mod like that with the `install.bat` from 0.31.0 or newer. Up to 0.30.0, the installer stops part way with many of them, and the game files may not go in. That happens, for example, when the mod makes a game file bigger or smaller, adds a new one, or changes the same file as another mod.

If that happened to you, download the new ViceHook zip, extract it and install the mod with the `install.bat` in it. `install.bat -Update` isn't enough here, because it doesn't replace the installer itself.

Without a `vicerpf-mod.json` it only copies the files into the mods folder. If it then says `No vicerpf_mods.dll here`, the mod needs vicerpf's mod loader. Steps 1 to 3 below put it in.

**A vicerpf mod**, which has `vicerpf-mod.json` in the zip. [vicerpf](https://github.com/0x000NULL/vicerpf) is a separate tool. ViceHook's installer puts a copy in `%LOCALAPPDATA%\ViceHook\vicerpf`.

1. Close the game.
2. Open a command prompt in that folder.
3. Install vicerpf's mod loader in your mods folder. You only do this once, and it asks before it downloads:

```bat
vicerpf mod loader --mods "D:\Games\larp\mods"
```

4. Install the mod. The first path is the game folder, the second is the mod's zip:

```bat
vicerpf mod install "D:\Games\GTA VI" "C:\Users\you\Downloads\my-mod.zip" --mods "D:\Games\larp\mods"
```

Use your own folders in both. If you leave out `--mods`, vicerpf uses VIctory's mods folder.

Your game folder isn't changed. The changed files go in the mods folder. They need vicerpf's loader, `vicerpf_mods.dll`, so don't delete that while a mod like this is installed. The game stops without it.

[vicerpf's README](https://github.com/0x000NULL/vicerpf#readme) has the rest, also how to make these mods.

## VISE scripts

ViceHook runs VISE's Luau scripts, but not every one works. [VISE's Luau scripts on ViceHook](../luau.md) says what does.

- **A `.luau` file:** put it in the `scripts` folder inside your mods folder. A module it needs goes in `scripts\lib`.
- **A zip with `mods.json` or `vise.mod.json`, or a `.vmod` file with plugins:** drag it onto `install.bat`, like any other mod.

The scripts start with the game. If you change one while the game runs, it reloads by itself. `ViceHook.log` gets a line like this one:

```text
ViceLuau: Luau scripts: 3 of 3 running
```

## Turn a mod off

- **In ViceMenu:** open **Mods**, pick the mod, and turn off **On**. It works for Lua mods and `.asi` files, and it stays off the next time you start.
- **Without ViceMenu:** close the game and run `install.bat -Toggle SomeMod.asi`. Run it again to turn it back on. It renames the file to `SomeMod.asi.off`.

The **Mods** page also shows how long each mod takes per frame. If your game got slow, look there first.

## Safe mode

Since 0.32.0. Hold F8 while the game starts, and no plugin and no Lua mod is loaded for that start. ViceMenu is a plugin, so it's off too. ViceHook and its console stay on.

- **Another key:** set `safe_key` under [`[keys]` in ViceHook.ini](vicehook-ini.md#keys), or `none` for no key. The key counts in whichever window is in front, because the game has no window yet when ViceHook looks. So if another program uses F8, pick another key.
- **Every start:** set `mode=1` under `[safe]` in that file, until you set it to 0. [`mods safe on` and `mods safe off`](console.md#mods) in the console write that line for you.

No mod file is changed. ViceHook can't stop a plugin that another ASI loader has loaded. It tells you which one, and `ViceHook.log` names it. Safe mode doesn't turn off mods that change game files either.

## Find the mod behind a problem

Since 0.32.0, the console can find it for you:

1. Open [the console](console.md) and type `culprit start`. If the game doesn't get that far with your mods on, hold F8 while it starts, then type it there.
2. Close the game and start it again, without F8. Each start leaves out about half of the mods that could be the cause, plugins and Lua mods alike.
3. Look for the problem. Type `culprit bad` if it happened, or `culprit good` if it didn't.
4. Do steps 2 and 3 again until it names a mod.

At the end ViceHook sets that mod aside, and every other mod is back on. Turn it on again on ViceMenu's Mods page, or with `mods on Name.asi`. `culprit` alone says how far it is, and `culprit stop` ends it.

**When the game crashes,** a crash that ViceHook writes a crash report for counts as bad by itself. If the game hangs, or closes with no crash report, ViceHook can't count it, and the next start runs the same mods again. Then hold F8 while the game starts, type `culprit bad`, and start the game again without F8. If safe mode is on in `ViceHook.ini`, type `mods safe off` first.

One crash or hang can be chance. If that's all that points at the last mod, ViceHook runs that mod once more before it names it. If that start goes well, the search ends and names no mod.

- A half that was off in a bad start stays off until the end. So does a mod you add during the search.
- Leave the mods it looks through in place. If you remove one or switch it off, the search stops and names that mod. It also stops if ViceHook sets one of them aside after a crash or a fault. Type `culprit start` again if the problem is still there.
- When two mods each cause the problem, it names one of them. Type `culprit start` again for the other one.
- When two mods only fail together, it names one of the two.
- It can't leave out ViceMenu, a plugin that another ASI loader has loaded, or mods that change game files.
- The search is kept in `ViceHook-culprit.txt` in the mods folder.

## Update a mod

Install the new zip the same way you did the first time. A Lua mod's files are replaced, and what it saved stays.

An update of a ViceHook package takes out the old loose files the new version doesn't have. Since 0.31.0, it does the same for old plugins and game data, and for all the loose files when the new version has none. A file you changed stays, and a plugin you turned off stays off. If the new version has no Lua part, the old one goes to `ViceHook-backup`, with what it saved.

For a mod that names its GitHub page, **Mods** > the mod > **Check for a newer version** tells you if there's one. It doesn't download it. **Mods** > **Check for newer versions** does it for all of them.

## Remove a mod

| It's a | Do this |
|---|---|
| Lua mod, also one from the list | **Mods** > the mod > **Remove (to the Recycle Bin)**. Or close the game and delete its folder in `scripts` |
| `.asi` file | The same button. Or close the game and delete the file |
| ViceHook package | Close the game and run `install.bat -RemoveMod <id>` |
| vicerpf mod | Close the game and run `vicerpf mod uninstall "<game folder>" <name>` with the same `--mods` as before |
| VISE script | Delete the `.luau` file |

Removing a Lua mod takes what it saved in its folder too. For Garage that's your cars, so copy `scripts\garage\garage.txt` first if you want to keep them.

`-RemoveMod` also deletes the mod's folder in `scripts`, with everything it saved. It doesn't go to the Recycle Bin, so copy that folder first if you want to keep it. Since 0.31.0, it also takes out a plugin of the mod that you turned off.

`-RemoveMod` only knows mods that have a file in `ViceHook-mods`. For a plain Lua mod, like Garage, it says `not installed here`. Use the menu for those, or delete the folder.

A package's ID is the name of its file in `ViceHook-mods`, in the mods folder. `radio-wheel.json` is `radio-wheel`.

## If it doesn't work

1. Open **Mods**. A mod that didn't start says `error` or `not loaded`. Pick it to see why.
2. Open `ViceHook.log` in your mods folder and search for the mod's name.
3. Turn off your other mods and try again, in case two of them get in each other's way. Since 0.32.0, ViceHook can [look for the bad one](#find-the-mod-behind-a-problem).

What the installer can say:

| Message | What to do |
|---|---|
| `is not in the mod list` | You dropped more than one zip on an older version. Drop one at a time, or [update ViceHook](install.md#update) |
| `is a plugin, not a zip` | If you trust who made it, copy it into the mods folder yourself |
| `is not a zip` | It's another kind of file, or the download stopped early. Download it again, or look on the mod's page for a zip |
| `is not a mod install.bat knows` | Do what the next line in the window says. Often that's to copy a plugin yourself, or to get another zip from the mod's page |
| `No ViceMenu.asi or ViceLua.asi here` | [Install ViceHook](install.md) too, or the mod won't run |

Since 0.30.0 it also tells you what to do about these:

- **A folder:** drop the zip as you downloaded it, not the extracted folder.
- **ViceHook itself:** extract it and double-click the `install.bat` in there.
- **A `.rar` or `.7z`:** look on the mod's page for a zip, or for its own install steps.

More in [Troubleshooting](../TROUBLESHOOTING.md). To make your own, start with [your first Lua mod](first-lua-mod.md).
