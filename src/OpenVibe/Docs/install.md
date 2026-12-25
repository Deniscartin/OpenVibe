# Install ViceHook

How to put ViceHook and a menu on your PC, update them, and take them off again. You don't need a command line for any of it.

ViceHook is for story mode only. It works with one version of the game, the Xbox Series build 1.0.2.1, on Windows. For Linux or a Mac, see [Linux and Mac](linux-mac.md).

## Download the right file

1. Open <https://github.com/0x000NULL/vicehook/releases/latest>.
2. Under **Assets**, click `ViceHook-<version>-windows-x64.zip`. `<version>` is the release's number.

That's the only file you need. The others on that page are for something else:

| File | Who it's for |
|---|---|
| `ViceHook-<version>-windows-x64.zip` | **You.** ViceHook, the menu and the installer |
| `ViceHook-loader-<version>-x64.zip` | Two launchers that don't load mods by themselves. See [Launchers](launchers.md) |
| `ViceHook-dotnet-<version>-x64.zip` | Mods written in C# |
| `garage-<version>.zip` | A mod that keeps your cars. You can [add it later](add-mods.md) |
| `ViceHook-conformance-<version>-x64.zip`, `.vsix`, `vicehook-bundle.json`, Source code | People who make mods and launchers |
| `.sha256` | [Checking a download](check-your-download.md) |

## Install

1. Start the game once with your launcher, then close it. That makes the folders ViceHook goes in.
2. Right-click the zip and pick **Extract All**. Don't run the installer from inside the zip.
3. Open the new folder and double-click `install.bat`. A black window opens.
4. If it says `Looking for ...`, wait. It goes through your drives, and that can take a minute.
5. It asks `Menu: Kerosene (default) / ViceMenu / none`. Type `v` and press Enter for ViceMenu. The next section says what the choice means.
6. Read the end of the window. `Changed:` lists the folders it put ViceHook in. Then press any key to close it.
7. Start the game like you always do. Once you can walk around, press **F4**.

If Windows shows a blue window, "Windows protected your PC", see [what to do](check-your-download.md#windows-protected-your-pc).

If nothing opens, go to [Troubleshooting](../TROUBLESHOOTING.md).

<!-- picture: install-window | the install.bat window after a new install with ViceMenu picked: the menu question, the copied files and the Changed list with one folder. Use a stand-in folder, no real user name in the path -->

## Which menu to pick

ViceHook runs mods. The menu is a separate file, and you can pick one of two or none.

| You type | You get | Opens with |
|---|---|---|
| `v` + Enter | ViceMenu, which comes with ViceHook | F4, or RB + d-pad right |
| Enter | [Kerosene](https://github.com/ACDevkit/Kerosene), ACDevkit's menu | F4 under larp and VODKA, F5 under Nerr, F6 under darner, F7 under VIctory. RB + d-pad left on all of them |
| `n` + Enter | No menu. Mods still run | |

**Pick ViceMenu if you want Lua mods with menu pages**, like Garage. Lua mods run without ViceMenu too, but their pages only show in ViceMenu. This wiki also uses ViceMenu for its steps.

Kerosene isn't in the zip. The installer downloads its latest release from GitHub and checks it first. If that fails, you get ViceMenu instead. Since 0.31.0, you keep the menu you have, and get ViceMenu only when there's none. With `-NoPrompt`, a ViceMenu you turned off stays off.

The question only comes up for a folder that has no menu yet. After that the installer keeps the one you have.

To change it later, close the game and open a command prompt in the ViceHook folder (click the address bar in File Explorer, type `cmd`, press Enter).

**From ViceMenu to Kerosene:**

```bat
install.bat -Menu Kerosene
```

This turns ViceMenu off, it doesn't delete it. The file is renamed to `ViceMenu.asi.off`, and your settings and Lua mods stay. Since 0.31.0, it also turns Kerosene back on if you had turned it off. Up to 0.30.0 it didn't, and you had no menu.

**From Kerosene to ViceMenu:**

```bat
install.bat -Menu ViceMenu
```

Since 0.31.0, that turns Kerosene off too. Up to 0.30.0 Kerosene stays on, so run `install.bat -Toggle Kerosene.asi` after it. Don't do that since 0.31.0, because it turns Kerosene on again.

**To no menu:** turn off the one you have, with `install.bat -Toggle ViceMenu.asi` or `install.bat -Toggle Kerosene.asi`. The same line turns it back on. `-Menu None` doesn't take off a menu that's already there.

**Both are on:** since 0.31.0, the next install or update keeps ViceMenu and turns Kerosene off.

The next install or update asks for a menu again, because a menu that's turned off counts as none. Type `n`, because Enter installs Kerosene, and since 0.31.0 it turns on a Kerosene you had turned off. With `-NoPrompt`, add `-Menu None`. Up to 0.30.0, that goes for every launcher, so one that still uses ViceMenu keeps its old version of it.

## Where the files go

Every launcher has a **mods folder**, and that's where ViceHook goes. The installer finds it for you:

| Launcher | Mods folder |
|---|---|
| VIctory and its forks | `%LOCALAPPDATA%\victory\mods` |
| darner | `%LOCALAPPDATA%\darner\mods` |
| larp and its forks | The `mods` folder next to `larp.exe` or next to its `bin` folder, else `%LOCALAPPDATA%\larp\mods` |
| VODKA | The `mods` folder next to `vodka.exe`, or `%LOCALAPPDATA%\VODKA\mods` |

You can paste a path like `%LOCALAPPDATA%\victory\mods` into the File Explorer address bar. [Launchers](launchers.md) has the details for each one.

Since 0.31.0, the installer also finds [more launchers](launchers.md#more-launchers-that-load-mods), and the ones AmericasLauncher and VILauncher put on your PC. If it finds one that loads no mods, it tells you what to do.

Since 0.31.0, the installer can also say `Nothing installed: the runners found load no mods, or need the step above first`. Then do what the lines above it say.

If the installer says `No layer found`, or `Skipped` and `make that folder`, tell it the folder yourself. If it says `Skipped` because VISE is there, don't: two script hooks in one game crash it.

```bat
install.bat -ModsFolder "D:\Games\larp\mods"
```

This adds that folder. The installer still updates the other ones it finds.

## Update

1. Close the game.
2. Download the new zip, extract it and double-click `install.bat`, the same as the first time.

Your settings, your Lua mods and your other mods stay.

Or let the installer you already have do it. Open a command prompt in the ViceHook folder and run:

```bat
install.bat -Update
```

It downloads the latest release and checks its SHA-256 before it installs anything. It doesn't replace `install.bat` itself. To get the new installer too, download the zip. Since 0.32.0, a mod that changes game files also uses the new vicerpf after an `-Update`. Your old `install.bat` can't do that, so download the zip once.

ViceMenu can tell you when there's a new version. The first time you open it, it asks **Check for new versions at start?** You can change that answer later in [vicehook.ini](vicehook-ini.md#updates).

If the installer says `NOT copied (in use? close the game and run this again)`, the game is still running. Close it and run `install.bat` again. If only some files could be copied, the installer puts the old ones back. If it says `NOT put back`, run it again before you play.

**Kerosene's files you changed**, like a theme: since 0.31.0, the installer copies yours to `ViceHook-backup` before it puts the new one there.

**The loader for game file mods.** Since 0.31.0, the installer also replaces an older `vicerpf_mods.dll` of ours with the one in the zip. It copies the old one to `ViceHook-backup` first. It keeps a build it doesn't know and tells you, and it doesn't add the file to a folder that has none. An update of it that stopped halfway is finished the next time. `install.bat -Update` from 0.30.0 or older can't do this yet. For that one time, download the new zip and run its `install.bat`.

## Uninstall

1. Close the game.
2. Open a command prompt in the ViceHook folder and run:

```bat
install.bat -Uninstall
```

It removes the files it put there, `ViceHook.dll` too. Other `.asi` mods that need ViceHook stop working. It keeps your settings, the `scripts` folder with your Lua mods, and any file that changed since the install.

- **Every folder:** it does this in every mods folder it finds. To take ViceHook out of one launcher only, delete its files there by hand.
- **Mods stay:** mods that change game files stay on, so [remove those first](add-mods.md#remove-a-mod).
- **The loader for GIMZZY's build stays:** `install.bat -RemoveLoader <folder>` takes it off.
- **A file you turned off, up to 0.30.0:** turn it back on and run `install.bat` once before you uninstall. Otherwise it can say `kept: it changed` and leave `ViceHook.dll` there. If that happened, delete the files by hand, see below.
- **A menu you turned off, up to 0.30.0:** it stays. Delete its `.asi.off` file by hand.
- **Since 0.31.0,** uninstall takes out every file it installed, on or off, also after an install that stopped halfway. It still keeps a file you changed. Delete that file and run it again to finish.
- **The menu you had before, since 0.31.0:** it goes too, if you switched with that version or a later one. After a switch with an older version, delete the other menu's files by hand: `ViceMenu.asi.off`, or `Kerosene.asi` (or `Kerosene.asi.off`) and the `Kerosene` folder.
- **It can't read its list of files:** it says so and removes nothing. Since 0.31.0, it does the same when the list is empty, or only names files outside the mods folder. Run `install.bat` once, then `install.bat -Uninstall`. The new list only has the menu you have now, so delete the other one's files by hand.

To do it by hand, delete `ViceHook.dll`, `ViceMenu.asi`, `ViceLua.asi`, `ViceLuau.asi`, `ViceModSdk.asi` and `ViceJS.asi` from the mods folder. If you have other `.asi` mods that need ViceHook, leave `ViceHook.dll` there.

To turn ViceHook off for a while, use `install.bat -Toggle ViceHook.dll`. Run it again to turn it back on. It switches the file in every mods folder it finds. If it's off in one and on in another, they swap.

## If another mod put its own ViceHook.dll there

Some mods ship their own copy of `ViceHook.dll`, and a game can only run one. The installer looks at the copy you have before it does anything:

| What's in the mods folder | What the installer does |
|---|---|
| An older official ViceHook | Replaces it |
| Another project's build of ViceHook | Backs it up, replaces it, and says which mod it likely came from |
| A newer ViceHook | Keeps it, and its `ViceMenu.asi` too |
| A file with that name that isn't ViceHook | Keeps it, and installs nothing in that folder |
| The one next to Leonida Undead's `ZombieMode.asi` | Looks in `ZombieMode.asi` for `getTextWidthFont`. If it's there, that version runs on this ViceHook, so the installer backs the old one up and replaces it. If not, it keeps the old one and installs nothing in that folder |
| VISE's own | Keeps it, and installs nothing in that folder |
| Any of the files, turned off (`.off` or `.disabled`) | Leaves it off |

Backups go in a `ViceHook-backup` folder next to the mods folder.

If that other mod's updater puts its copy back later and that copy is too old for ViceMenu, a message in the game tells you. Close the game and run `install.bat` again.

`install.bat -Replace` installs over the ones it would keep.

**VISE next to your launcher:** the installer asks `Enter skips this layer, or type Y to install ViceHook anyway`. Two script hooks in one game crash it, so press Enter unless you've already turned VISE off. The installer doesn't change any of VISE's files.

## Check your install

```bat
install.bat -Doctor
```

This looks at every mods folder and changes nothing. Each line starts with `ok` or `PROBLEM`. It finds a missing `ViceHook.dll`, a menu from another release, a second ViceHook, files that are turned off, and plugins that need a newer ViceHook.

## Install by hand

Close the game. Copy `ViceHook.dll` and all the `.asi` files from the zip's `bin` folder into your launcher's mods folder. Make the `mods` folder if it isn't there. Leave the rest of the zip where it is.

What each file does:

| File | What it does |
|---|---|
| `ViceHook.dll` | The script hook. Everything else needs it |
| `ViceMenu.asi` | The menu. It also runs Lua mods |
| `ViceLua.asi` | Runs Lua mods when ViceMenu isn't there |
| `ViceLuau.asi` | Runs VISE's Luau scripts |
| `ViceModSdk.asi` | Runs mods made with gta6-mod-sdk |
| `ViceJS.asi` | Runs JavaScript mods |

## All installer options

Run these from a command prompt in the ViceHook folder. Put a path with spaces in quotes.

| Option | What it does |
|---|---|
| `-DryRun` | Says what it would do and changes nothing |
| `-Menu Kerosene`, `ViceMenu` or `None` | Picks the menu for every folder. Up to 0.30.0 it [doesn't always turn the other one off](#which-menu-to-pick) |
| `-ModsFolder <folder>` | Adds a mods folder |
| `-Update` | Downloads and installs the latest release |
| `-Uninstall` | Removes what the installer put there |
| `-Doctor` | Checks each mods folder |
| `-ListFolders` | Lists the mods folders it would install into, one per line, and changes nothing |
| `-Toggle <file>` | Turns an `.asi` or `.dll` off, or back on |
| `-Replace` | Installs over a `ViceHook.dll` it would normally keep |
| `-NoPrompt` | Asks nothing. You get Kerosene in a folder with no menu. A Kerosene you turned off stays off |
| `-SearchRoot <folder>` | Looks for `larp.exe` and `vodka.exe` there instead of on every drive |
| `-Depth <number>` | How many folders deep it looks. It's 5 unless you change it |
| `-Mod <zip>` | [Installs a mod](add-mods.md#with-the-installer). `-Mod a.zip,b.zip` installs two |
| `-RemoveMod <id>` | [Removes a mod package](add-mods.md#remove-a-mod) |
| `-ListMods`, `-FromList <id>` | Shows the [mod list](add-mods.md#from-the-mod-list), or installs a mod from it |
| `-ListUrl <address>` | Uses another mod list |
| `-GameDir <folder>` | The game folder, for mods that change game files |
| `-MinFreeGB <number>` | The free space it wants before it changes game files. It's 40 unless you change it |
| `-Vicerpf <file>`, `-GetVicerpf` | Uses the `vicerpf.exe` you name, or downloads one without asking |
| `-Loader <folder>`, `-LoaderFrom <folder>`, `-RemoveLoader <folder>` | Adds or removes the [ViceHook loader](launchers.md#gimzzys-larp-build) |

The script takes a few more, like `-UpdateUrl` and `-LocalAppData`. Those are for our tests, and you don't need them.

You can only use one of `-Mod` (or `-FromList`), `-RemoveMod`, `-Update`, `-Uninstall`, `-Doctor`, `-Toggle` and `-ListFolders` at a time.

## Next

- [Your first ten minutes](first-ten-minutes.md)
- [Add mods](add-mods.md)
