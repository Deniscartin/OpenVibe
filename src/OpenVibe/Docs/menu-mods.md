# Turn mods on and off in ViceMenu, and check for updates

The Mods page in ViceMenu shows every mod you have for GTA VI story mode and lets you switch, install or remove one without leaving the game. This page also covers the Lua mods page, the Plugins page and the update check.

## The Mods page

<!-- picture: menu-mods | the Mods page with two or three Lua mods and two plugins listed with their ms -->

Since 0.12.0. Open **Mods** from the main page.

| Row | What it does |
|---|---|
| Install from a zip | Opens [the list of zips](#install-from-a-zip) you can install. |
| Check for newer versions | Asks GitHub about every Lua mod that names its GitHub repo. |
| Save backups | Opens [the copies of your saves](#save-backups). Since 0.32.0. |
| Lua mods | A heading. Your Lua mods are under it. |
| A Lua mod, like "Speedo 1.0.0: 0.04 ms" | Opens [that mod's page](#a-lua-mods-page). It ends in its time per frame, "off" or "error". |
| Plugins (.asi) | A heading. Your plugins are under it. |
| A plugin, like "MyMod.asi: 0.02 ms" | Opens [that plugin's page](#a-plugins-page). It ends in its time per frame, "on", "off", "not loaded" or "switched off by ViceHook". Since 0.32.0 also "set aside" and "off for this start". |
| Data mods (they change with the game closed) | A heading. It's only there if you have a mod that changes the game's files. |
| "... : install.bat -RemoveMod ..." | One line per data mod. Close the game and run that command to remove it. |

### A Lua mod's page

| Row | What it does |
|---|---|
| On | Switches the mod off or on, and loads the Lua mods again. A mod you switch off stays off the next time you play. |
| Open its page | Goes to the mod's own menu page, if it has one. |
| Its settings | Goes to the mod's settings page, if it has one. |
| Version | The version from its `manifest.ini`. |
| Time per frame | The average, and the most it took. |
| The error | Why the mod stopped. The whole error is in `ViceHook.log`. |
| Check for a newer version | One request to GitHub. The row is there if the mod's `manifest.ini` has `repo = owner/name`. |
| Remove (to the Recycle Bin) | Moves the mod's folder to the Recycle Bin, so you can get it back. |

Time is built into ViceMenu. You can switch it off, but not remove it. Its page says "Built into ViceMenu: it can be switched off, not removed". Once it has saved something, it says "Built into ViceMenu: scripts\time holds what it saved".

### A plugin's page

| Row | What it does |
|---|---|
| On | Switches the plugin off or on. Off renames it to `<name>.asi.off`. |
| Time per frame | The average, and the most it took. |
| ViceHook switched it off after its code faulted three times | The plugin kept crashing, so ViceHook stopped it. |
| Not loaded: Windows error | Windows couldn't load the file. `ViceHook.log` has more. |
| Set aside | The plugin crashed the game or kept faulting, so ViceHook leaves it out. **On** loads it again. See [set aside after a crash](asi-mods.md#set-aside-after-a-crash). Since 0.32.0. |
| Off for this start | [Safe mode](add-mods.md#safe-mode) or the [search for a bad mod](add-mods.md#find-the-mod-behind-a-problem) left it out. Since 0.32.0. |
| Remove (to the Recycle Bin) | Moves the `.asi` to the Recycle Bin. |

Switching or removing a plugin loads all plugins again, ViceMenu too, so the menu closes for a moment. ViceMenu's own page has no switch, only "ViceMenu itself: remove ViceMenu.asi to stop it". Close the game before you do that.

## Save backups

Since 0.32.0. This page shows the [copies ViceHook makes of your saves](files-and-logs.md#copies-of-your-saves), the newest first, and says when the last one was made.

| Row | What it does |
|---|---|
| Back up now | Makes a copy now, if anything is new since the last one. |
| A copy | Puts that copy back. The menu asks first, and it opens on **No, keep my saves**. |
| Cancel the restore | Drops it, until the start that puts it in. |
| Put the chosen backup back | It's there when your saves are newer than your choice, so the page asks again. |

After a yes, the copy goes in at the next start. Your saves from before that are kept as a copy too, marked `before a restore`. A notice then says once if it worked, or why not.

Lines you may see on this page:

| Line | What it means |
|---|---|
| Last backup: ..., 1 save | When the newest copy was made, and how many saves are in it. |
| Reading the backups..., Working on the backups... | Wait a moment. |
| No backups yet | There's no copy. **Back up now** makes the first one. |
| A new backup is made | It's done. |
| Nothing is new since the last backup | Your saves haven't changed, so there's no new copy. |
| No backup made: ViceHook.log says why | It didn't work. The reason is in [the log](files-and-logs.md). |
| Choose one to put it back: | A heading. Your copies are under it. |
| Backups | The same heading, when you can't choose one right now. |
| Chosen backup: ... | The copy that waits to be put back. |
| Restart the game to finish | A copy is waiting for the next start. |
| Not put back yet: your saves are newer than your choice, or the PC's clock was set back | It asks again before it goes over newer saves. |
| The next start finishes the restore. It is too late to cancel it. | Restart the game. |
| The record of the restore can't be read | Pick **Cancel the restore** to delete it. |
| The restore is cancelled, Your saves are back in place | The restore is dropped, or it's done. |
| Off: ViceHook doesn't know the save folder | ViceHook can't tell where your launcher keeps the saves, so it makes no copies. |
| Any other line | ViceHook's own words about the last restore, the same as in [the log](files-and-logs.md). |

- While a copy is queued, you can't choose another one. Cancel the restore first.
- If the page tells you to close the game without saving, do that. Your saves are set aside then. The next start puts them back first, finishes the restore and keeps them as a copy.
- A restore that still waits is told once. ViceMenu keeps that in `ViceMenu.ini`, as `told` under `[saves]`.
- The row isn't there when your `ViceHook.dll` is too old for it.

[Put a copy back](files-and-logs.md#put-a-copy-back) says when a restore waits.

## Install from a zip

This lists the zips in your Downloads folder and beside `ViceMenu.asi`, newest first, 15 at most. If there are none, it says "No .zip in Downloads or beside ViceMenu.asi".

1. Download the mod's zip. Don't unpack it.
2. Open **Mods > Install from a zip**.
3. Select **Install** and the zip's name.

ViceMenu checks the name of every file in the zip first. It takes two kinds:

| The zip | Where it goes |
|---|---|
| A Lua mod | `scripts\<id>\`. Files the mod saved there are kept. |
| A mod package (it has a `vicemod.json`) | Its plugins go beside `ViceMenu.asi`, its Lua part in `scripts\<id>\`. |

Since 0.16.0, ViceMenu unpacks the zip itself. It only uses Windows' own `tar.exe` for a zip it can't read. Older versions always use `tar.exe`, which can be missing on Linux.

A plugin it replaces is copied to `ViceHook-backup` first. That folder is next to your mods folder. A package also gets a record in `ViceHook-mods`, so you can remove all of it with this:

```bat
install.bat -RemoveMod <id>
```

A package that changes the game's files can't be installed here, because the game has them open. The page says so too: "A package with game data: install.bat -Mod". Close the game and use `install.bat -Mod`. Since 0.31.0, that goes for an update too, if the version you have put in game data or loose files. See [adding mods](add-mods.md).

Since 0.31.0, an update takes out the plugins the new version doesn't have, unless you changed them. A Lua part it doesn't have goes to `ViceHook-backup`.

Only install mods from people you trust. The check looks at file names and where they go. It doesn't tell you if a plugin is safe.

## Lua mods

Since 0.9.0. **Lua mods** on the main page is the short way to your mods' own pages.

| Row | What it does |
|---|---|
| A mod's name | Opens the mod's menu page. |
| "...: settings" | Opens the mod's settings page. |
| "...: running, no page" | The mod works, but it has no menu page. |
| "...: off (...)" | The mod isn't running, and why. |
| Reload Lua mods | Loads every Lua mod again. Use it after you add or change one. |
| Time per frame | Shows how long each running mod takes. Since 0.12.0. |

If you have none, it says where to put one: `No Lua mods: each goes in scripts\<name>\main.lua beside ViceMenu.asi`. To write one, see [your first Lua mod](first-lua-mod.md).

## Plugins

Since 0.12.0. **Plugins** on the main page lists the pages your `.asi` plugins added to the menu. If no plugin added one, it says so: `No plugin has added a page (menuPageAdd in docs/PLUGINS.md)`. A page goes away when its plugin does, and comes back when the plugin loads again. A page that says "(empty)" is there, but its mod put nothing on it.

If it says "This ViceHook has no menu pages for plugins (0.12.0 and newer)", your `ViceHook.dll` is older than your ViceMenu. [Update both](install.md).

What's on those pages is up to each plugin. To add one from your own plugin, see [menu pages in C++](cpp-menu-pages.md).

## Update check

The update check is off until you say yes. The first time you open the menu it asks "Check for new versions at start?". Under it are the lines "Yes: at each start, ViceHook asks GitHub" and "for the latest release; nothing else is sent". Pick Yes or No. If you press Back, it asks again the next time you start the game.

You can change it later with **Misc > Check for a new version at start**. The answer is `check` under `[updates]` in [ViceHook.ini](vicehook-ini.md). Other menus on ViceHook share it.

With it on, ViceHook asks GitHub once per game start for the newest ViceHook release. It asks the same for each plugin that names its releases. It sends nothing about you or your game, only the request itself: `GET https://api.github.com/repos/0x000NULL/vicehook/releases/latest`, with the name ViceHook as its User-Agent. It doesn't download anything. If something newer is out, you see a message.

**Misc > Updates** shows what it found:

| Row | What it means |
|---|---|
| The update check is off: nothing goes online / Misc turns it on | You said no, or haven't answered yet. |
| Asking GitHub... | It's waiting for the answer. |
| "... is the latest" | You have the newest one. |
| "... is out (this is ...)" | A newer one is out. Its file, SHA-256 and web address are under it. |
| "...: no answer from GitHub" | GitHub didn't answer. Try again later. |
| Check now | Asks again. Once a minute at most. |
| This ViceHook has no update check | Your `ViceHook.dll` is older than your ViceMenu. [Update both](install.md). |

To compare the SHA-256 with your file, see [check your download](check-your-download.md).

The two "newer version" rows on the Mods page are separate. They ask GitHub only when you pick them, even with the update check off.

## Next

- [Add mods](add-mods.md)
- [Settings, profiles and language](menu-settings.md)
- [Problems and fixes](../TROUBLESHOOTING.md)
