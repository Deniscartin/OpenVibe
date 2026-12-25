# ViceHook with your launcher: mods folder, setup and what was tested

Where ViceHook goes for each launcher, what to turn on so mods load, and what we've run there. A launcher here means the program that runs the Xbox version of GTA VI on your PC.

In most of them there's nothing to turn on. [Install ViceHook](install.md), then start the game like you always do.

| Launcher | Mods folder | Anything to turn on |
|---|---|---|
| [VIctory and its forks](#victory-and-its-forks) | `%LOCALAPPDATA%\victory\mods` | No |
| [larp (LarpCity)](#larp) | `mods` next to `larp.exe` or its `bin` folder, or `%LOCALAPPDATA%\larp\mods` | No |
| [VODKA](#vodka) | `mods` next to `vodka.exe`, or `%LOCALAPPDATA%\VODKA\mods` | No |
| [Nerr](#nerr) | The same as larp | Yes, **Load local DLL and ASI mods** |
| [GIMZZY's larp build](#gimzzys-larp-build) | `mods` next to `larp.exe` or its `bin` folder | Yes, the ViceHook loader |
| [darner](#darner) | `%LOCALAPPDATA%\darner\mods` | No |
| [Kelvaroq](#kelvaroq) | Any folder you pick | Yes, add a script hook |
| [ReVIctory](#more-launchers-that-load-mods) | `mods` in the game's folder, or `%LOCALAPPDATA%\revictory\mods` | Yes, `VICTORY_MODS=1` |
| WinMac (Mac) | See [Linux and Mac](linux-mac.md#winmac) | Yes |
| Florida Driving Sim (Mac) | See [Linux and Mac](linux-mac.md#florida-driving-sim) | Yes, **Mods**, then **Add mod** |

Yours isn't in the table? [Other launchers](#other-launchers) has more of them, also the ones that load no mods.

Paste a path like `%LOCALAPPDATA%\victory\mods` into the File Explorer address bar to open it. If the `mods` folder isn't there, make it.

To see if it worked, open `ViceHook.log` in the mods folder. If the launcher loaded ViceHook, the file is there and new.

The keys below are for ViceMenu. It opens with **F4**, or **RB + d-pad right**, in every launcher. Kerosene's key changes with the launcher, so that's in the table under [which menu to pick](install.md#which-menu-to-pick).

## VIctory and its forks

This is VIctory, VIctory-NVIDIA, foxhound and the other builds made from it that load mods.

1. Start the game once and close it.
2. Run `install.bat`. It uses `%LOCALAPPDATA%\victory\mods`, and makes the folder if it isn't there.
3. Start the game like normal.

If you've set `VICTORY_HOME`, the installer uses the `mods` folder in there instead. foxhound doesn't use `VICTORY_HOME`. For foxhound, add `-ModsFolder "%LOCALAPPDATA%\victory\mods"`.

VIctory uses **F1 to F3** and **F7 to F9** itself, so don't give those to a mod.

**Tested:** VIctory-NVIDIA c71899d with ViceHook 0.20.0 on 2026-12-19. ViceMenu's whole self-test passed, 84 of 84. We haven't built plain VIctory here. foxhound has no full test. It keeps mods and saves in VIctory's folder.

DLSS frame generation (2x) was tested under VIctory-NVIDIA too, with [`in_frame=1`](vicehook-ini.md#overlay) set. The menu draws fine that way. FSR frame generation wasn't tested.

## larp

This is LarpCity's larp.

1. Start the game once and close it.
2. Run `install.bat`. It looks for `larp.exe` on your drives.
3. Start the game like normal.

larp can have three mods folders. It goes through them in this order and runs the first `ViceHook.dll` it finds:

1. `mods` next to the `bin` folder that `larp.exe` is in
2. `mods` next to `larp.exe`
3. `%LOCALAPPDATA%\larp\mods`

If you've set `LARP_MODS_DIR`, the installer looks in that folder too. Since 0.31.0, it doesn't do that for a larp with its own launcher (`larp-launcher.exe`) or for larp-more-better, because they set it themselves. So keep ViceHook in one of them only. The installer updates the one that already has it. A new install goes in the first one that exists.

If the installer says it skipped your larp, or found it with no mods folder, make a `mods` folder next to that `larp.exe` and run it again.

**If mods are gone after a crash:** larp starts in its Safe Mode after a run that was force-closed, and Safe Mode has no mods. Close the game the normal way and start it again.

larp uses **F5 to F10** itself. F10 is its Controls page.

**Tested:** larp 3384f9f with ViceHook 0.20.0 on 2026-12-18. The self-test passed twice, 84 of 84. Most new features get their first run under larp, so it's the launcher ViceHook is tested on the most.

## VODKA

VODKA is a fork of larp.

1. Start the game once and close it.
2. Run `install.bat`. It looks for `vodka.exe`, VODKA's own folder, and the extra mods folder set in its launcher.
3. Start the game like normal.

If VODKA's launcher turned one of ViceHook's files off, the installer leaves it off. Turn it back on in the launcher.

**If AmericasLauncher built your VODKA,** its mods folder is somewhere else. See [VODKA from AmericasLauncher](#vodka-from-americaslauncher).

VODKA uses **F5 to F10** itself, the same as larp.

**If VODKA stays on a black window** the first time you start it right after closing another larp game, close it and start it again. VODKA 0.8.1 does that sometimes, and it isn't ViceHook. Its log says `stall: no frame begun for 20 s (frame 1)`.

**Tested:** VODKA 1891845 with ViceHook 0.20.0 on 2026-12-19, 84 of 84.

## Nerr

Nerr is a build of larp, and it uses the same folders. It doesn't load mods until you tell it to.

1. Run `install.bat`.
2. In Nerr, open the Mods page and turn on **Load local DLL and ASI mods**. Ticking an ASI or DLL mod there turns it on too.
3. Start the game.

Since 0.31.0, ViceHook copies your saves, but not under Nerr unless you [name the save folder](vicehook-ini.md#saves).

**Tested:** no full run yet with a recent ViceHook.

## GIMZZY's larp build

This build has no way to load mods, so ViceHook needs a small file next to `larp.exe` that starts it. That's the ViceHook loader.

1. Download `ViceHook-loader-<version>-x64.zip` from the [release page](https://github.com/0x000NULL/vicehook/releases/latest).
2. In your ViceHook folder, the one with `install.bat`, make a folder named `loader`. Extract the zip into it.
3. Open a command prompt in the ViceHook folder and run both lines, with your own folder:

```bat
install.bat -Loader "D:\Games\larp\bin"
install.bat -ModsFolder "D:\Games\larp\bin\mods"
```

The folder in the first line is the one `larp.exe` is in. The second line puts ViceHook where the loader looks for it.

To take the loader off:

```bat
install.bat -RemoveLoader "D:\Games\larp\bin"
```

**Don't put the loader with any other launcher in this list.** They load mods themselves, and it can start a different copy of ViceHook than the one you want. [The loader's own page](../../loader/LOADER.md) has more on it.

**Tested:** build 8156883 with ViceHook 0.20.0 on 2026-12-19. ViceHook started and found the game. Then the build ran out of memory, which it does on our PC without ViceHook too. So we haven't seen it play.

## darner

1. Start the game once and close it.
2. Run `install.bat`. It uses `%LOCALAPPDATA%\darner\mods`, or the `mods` folder in `DARNER_HOME` if you've set that.
3. Start the game like normal.

darner uses **F1**, **F5**, **F6** and **F8** to **F10** itself, so don't put a mod on those keys.

**With a PlayStation pad:** darner reads it itself in the DualSense (Native) mode, and as a fallback in the Gamepad mode. ViceHook reads the pad on its own too, so the menu should see it, but nobody has tested that under darner. The game can get the same button presses while the menu is open. If the pad doesn't work in the menu, use the keyboard. ViceMenu can't keep that pad's buttons from the game there.

**Tested:** nothing we can count. ViceHook didn't load from our test folder with darner 229cf1c. If you use darner, a [compatibility report](report-a-bug.md#tell-us-it-works) helps.

## Kelvaroq

Kelvaroq loads one file that you pick, and that file starts ViceHook. The installer can't do that for you, so you do this by hand. Since 0.31.0, it tells you so when it finds Kelvaroq.

1. Make a folder for your mods. Copy `ViceHook.dll` and the `.asi` files from the ViceHook zip's `bin` folder into it.
2. Download `ViceHook-loader-<version>-x64.zip` from the [release page](https://github.com/0x000NULL/vicehook/releases/latest) and extract it.
3. Copy `ViceHookKelvaroq.dll` from its `kelvaroq` folder into your mods folder.
4. In Kelvaroq, open the Mods page, click **Add a script hook…** and pick that `ViceHookKelvaroq.dll`.
5. Start the game.

If Kelvaroq says it refused the file, the number says why:

| Number | What's wrong |
|---|---|
| 1 | This Kelvaroq version is one the file doesn't know |
| 2 | `ViceHook.dll` isn't in the same folder |
| 3 | `ViceHook.dll` wouldn't load |
| 4 | That `ViceHook.dll` is too old |
| 5 | ViceHook refused the game. `ViceHook.log` says why |

`ViceHookKelvaroq.log` in the same folder says what it did.

**Tested:** Kelvaroq 0.3.1-test.46 with a build of ViceHook from 2026-12-18. ViceHook started, found the game and loaded a plugin.

## Other launchers

We haven't run ViceHook in the game with any launcher in this part. The folders come from the launchers' own source code or files. ViceHook looks for the game itself, not for the launcher, so it can work in one that loads DLL files from a folder.

Put the files there, start the game and look for `ViceHook.log`. Then [tell us how it went](report-a-bug.md#tell-us-it-works).

### More launchers that load mods

Since 0.31.0, the installer finds these by itself. In older versions, name the folder with [`-ModsFolder`](install.md#where-the-files-go).

| Launcher | Mods folder |
|---|---|
| VODKA built by AmericasLauncher | `%LOCALAPPDATA%\AmericasLauncher\sources\vodka\target\release\mods` |
| larp-more-better | The same folders as [larp](#larp). AmericasLauncher installs it in `%LOCALAPPDATA%\larp-more-better` |
| larp (LarpCity) from AmericasLauncher | `%LOCALAPPDATA%\CNF-Larp-Community\mods` |
| ReVIctory | `mods` in the game's folder, then `%LOCALAPPDATA%\revictory\mods`. Set `VICTORY_MODS=1` under **Launch Overrides** in its launcher, or it loads no mods |
| A build from VILauncher | `mods` in the launcher it built, in VILauncher's `target` folder. A VIctory it built uses `%LOCALAPPDATA%\victory\mods` |

### VODKA from AmericasLauncher

The files go in `mods`, not in `release` and not in `release\deps`. Make the `mods` folder if it isn't there.

AmericasLauncher 3.5.4 and newer also has VODKA look in `%LOCALAPPDATA%\vodka\mods` first. If ViceHook is in there too, that's the one that runs. Since 0.31.0, the installer updates both.

### Launchers we know less about

We haven't seen the code that loads mods in these. The folder is the one AmericasLauncher uses, or for Bogdy's the one its files come in. Since 0.31.0, the installer uses it if it's already there.

| Launcher | Mods folder |
|---|---|
| Vodka-RDNA | `%APPDATA%\app.vglalala.vodka-rdna\mods` |
| Kovak | `%APPDATA%\app.kovak\mods` |
| Larp-AMD | `%LOCALAPPDATA%\CNF-Larp-AMD\mods` |
| MiniXS | `%LOCALAPPDATA%\minixs\mods` |
| Bogdy's VIctory | `mods` next to `victory-amd.exe`, `victory-nvidia.exe` or `victory-intel.exe`. It comes with its own `ViceHook.dll`. When the installer replaces that one, it keeps the old one in `ViceHook-backup` |

### Launchers that don't load ViceHook by themselves

Since 0.31.0, the installer tells you when it finds one of these, and what to do. It puts ViceHook in the first two once they have a `mods` folder. Both are named `larp.exe`, like the larps that load mods. It puts nothing new in the others.

| Launcher | What you can do |
|---|---|
| The original CNF-Larp | It loads no mods. Put the ViceHook loader next to `larp.exe`, and make a `mods` folder there too, like for [GIMZZY's build](#gimzzys-larp-build). We haven't tested that |
| [GIMZZY's larp build](#gimzzys-larp-build) | Use the ViceHook loader |
| [Kelvaroq](#kelvaroq) | Add `ViceHookKelvaroq.dll` as a script hook |
| Vesper | It has no way to load mods, and we haven't tested ViceHook there |
| Keystone | It only loads mods with a `mod.json`. If ViceHook is already in its mods folder, the installer updates it there, and `-Uninstall` takes it out |
| Leonida | It only loads mods with a `mod.json` |
| PengVIn (Linux) | It only loads Linux mods (`.so`) |

We don't know if LARPSLOP loads mods. We couldn't find its source code.

## Good to know

- **Two launchers on one PC** is fine. The installer puts ViceHook in both. Each one has its own settings, log and mods.
- **Pads:** ViceHook reads Xbox pads, and since 0.15.0 also the DualSense and DualSense Edge, by cable or Bluetooth, and the DualShock 4 by cable. Since 0.31.0 it also reads a DualShock 4 over Bluetooth. No real pad has tried that part yet, only made-up reports. After you plug a pad in again, or change from cable to Bluetooth, it takes a few seconds until ViceHook finds it. These pads' buttons reach the menu and the game at the same time. If it can't open a PlayStation pad, `ViceHook.log` says `couldn't be opened for reading`. It also has a line with `input: PlayStation pad` when ViceHook starts to read one and when it stops.
- **DS4Windows:** make sure it hides the real pad. If it doesn't, ViceHook reads the real pad and the made-up Xbox pad together. Then one press can count as two, and the menu shows PlayStation buttons.
- **An old larp build can load plugins twice.** Newer ones leave the `.asi` files next to `ViceHook.dll` to ViceHook. If a mod runs twice, get a newer larp.
- **Another mod's ViceHook.dll:** only one can run in a game. The installer [says what it does with the one that's there](install.md#if-another-mod-put-its-own-vicehookdll-there).
- [COMPAT.md](../COMPAT.md) has every test run with its date and build, and what happened next to other mods.
- If you make a launcher, [ViceHook for launcher authors](../LAUNCHERS.md) says how to ship ViceHook with it.
