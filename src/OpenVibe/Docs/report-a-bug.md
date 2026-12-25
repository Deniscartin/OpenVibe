# Report a bug or ask for help

What to send when something doesn't work, and where, so it can be fixed the first time.

## Before you report

1. Check that you have [the newest version](https://github.com/0x000NULL/vicehook/releases/latest). The first line of `ViceHook.log` says which one you have.
2. Look for your problem in [Troubleshooting](../TROUBLESHOOTING.md) and [Limits](limits.md).
3. If you have other mods, take them out and start the game with only ViceHook and ViceMenu. If the problem is gone, put them back one at a time. The mod that brings it back is the one to report to.

For questions and help with installing, ask in the [Discord server](https://discord.gg/JMUHz5CDF3). Bugs go on GitHub, so they don't get lost in the chat.

## Report a bug

1. If the game still runs, open ViceMenu, go to **About** and pick **Copy for bug report**.
2. Close the game and don't start it again yet. The next start makes a new log.
3. Open <https://github.com/0x000NULL/vicehook/issues/new/choose> and pick **Bug report**. You need a free GitHub account.
4. Paste what you copied in the first box.
5. Fill in your ViceHook version, your launcher (the form calls it the layer) and its version, the game build, and where you got `ViceHook.dll`. The versions are in what you copied. If you couldn't open the menu, the first line of `ViceHook.log` has the ViceHook version, and the line with `game image at` has the build.
6. Say what you did just before it happened, and what you saw. "I spawned a car, got in, and the game closed" is a good one.
7. Drag these files into the form. They're all [in your mods folder](files-and-logs.md):
   - `ViceHook.log`, the whole file
   - `ViceHook-crash.txt`, if it's there and from today
   - `ViceConsole.log`, if you used the console

You can also type `bundle` in the console. It makes [one zip with all of that](files-and-logs.md#zip-everything-for-a-bug-report).

What's on GitHub is public. The log has folder paths in it, and those can have your Windows user name. Replace it if you don't want it there. The zip from `bundle` already does that.

If a ViceHook file from the release page is flagged by your antivirus, read [Check your download](check-your-download.md) first.

## Tell us it works

Reports that it works help too, above all with a launcher or graphics card nobody has tried yet.

1. Copy your save folder. The test changes things in the game, so you put the copy back when you're done.
2. Make an empty file named `ViceMenu.selftest` next to `ViceMenu.asi`.
3. Start the game, load your save and wait. ViceMenu goes through its own test, and you'll see things happen by themselves.
4. When `ViceHook.log` has a line with `selftest: done`, close the game, delete `ViceMenu.selftest` and put your save folder back.
5. Open <https://github.com/0x000NULL/vicehook/issues/new/choose> and pick **Compatibility report**.
6. Fill in the launcher and its version, the `selftest: done` line, your graphics card and its driver version. Add `ViceHook.log`.

What people tested so far is in [the compatibility list](../COMPAT.md).

## Ask for a feature

Open a normal issue on the same page and say what you want to do in the game, not only which button is missing. If you make mods, name the game function you need if you know it.

## Report a problem with a mod

Mods that aren't from the ViceHook release have their own makers. Report it to them, on the page where you got the mod. If the mod's maker says the problem is in ViceHook, report it here and link what they said.
