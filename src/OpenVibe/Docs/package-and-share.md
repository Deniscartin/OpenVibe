# Package and share your mod

This page is about giving your finished mod to other people: what goes in the zip, how players put it in, and what to write on the download page.

## What to ship

| Your mod is | Ship |
|---|---|
| A Lua mod | Its `scripts\<your mod>\` folder in a zip |
| One `.asi` | The `.asi`, its [manifest](asi-mods.md#the-manifest) and its settings file, in a zip |
| An `.asi` with Lua or changed game files | A mod package, see below |

Don't put `ViceHook.dll` in it. Say which ViceHook the mod needs and link the [releases page](https://github.com/0x000NULL/vicehook/releases). A mods folder has one `ViceHook.dll`, and every mod in it uses that one. An old copy in your zip can break the player's other mods.

If you have to ship it, read [Shipping ViceHook with your mod](../SHIPPING.md) first. It has the rules for the file, the licence and your installer.

## Make a mod package

A mod package is one zip that ViceHook's installer can put in, update and take out again.

```text
vicemod.json
asi/            your .asi and .dll files, nothing else
scripts/<id>/   a Lua mod
data/           changed game files
```

Use only the folders you need, but at least one. The installer refuses a package with any other file in `asi/`, so a plugin's `MyMod.manifest.ini` and its settings file can't go in. Let the plugin write its own settings file the first time it runs. If it needs its manifest, ship a plain zip.

1. Write `vicemod.json`. `id`, `name` and `version` are required. The id can have letters, digits, `-` and `_`. Since 0.31.0, a name Windows keeps for a device, like `nul`, `con` or `com1`, is refused:

```json
{
  "id": "my-mod",
  "name": "My mod",
  "version": "1.0.0",
  "author": "you",
  "game_build": "1.0.2.1",
  "needs": { "vicehook": "0.21.0" }
}
```

2. Make the zip. `vicemod.ps1` isn't in the release zip, so get the [ViceHook source](https://github.com/0x000NULL/vicehook) first. Run this in its folder, with the full paths to your own files, and leave out the parts you don't have. `-Scripts` is the folder that has your `main.lua` in it:

```bat
powershell -ExecutionPolicy Bypass -File tools\vicemod.ps1 -Manifest vicemod.json -Asi build\Release\MyMod.asi -Scripts lua -Data data -Out my-mod-1.0.0.zip
```

If you made a Lua, C++ or Rust mod with `vh new`, you can run `vh.bat package` from the unzipped release in the mod's folder instead, like `C:\vicehook\vh.bat package`. You don't need the source for that. The zip is then in `dist`. See [the vh tool](../vh.md). For C++ and Rust:

- Run `vh.bat test` first. It builds the `.asi`.
- The version in the package is always 1.0.0, and it has no `author` or `needs`. Use `vicemod.ps1` for the next version.

3. See what the installer would do. This changes nothing. Open a command prompt in the folder of the unzipped ViceHook release, where `install.bat` is, and give the full path to your zip:

```bat
install.bat -Mod C:\code\my-mod-1.0.0.zip -DryRun
```

If you update your mod, leave out what it no longer needs. The installer takes old loose files out of the player's game when the new version still has some. Since 0.31.0, it also takes out plugins and game data the new version doesn't have, and all the loose files when it has none.

4. Close the game and install it. It goes into every mods folder the installer finds. Start the game and [try the mod](test-a-mod.md):

```bat
install.bat -Mod C:\code\my-mod-1.0.0.zip
```

5. Take it out again, and check that nothing of it is left:

```bat
install.bat -RemoveMod my-mod
```

The installer doesn't check `needs` and `game_build`. They are for people who read the file. For a check in the game, use the plugin's [manifest](asi-mods.md#the-manifest), in a plain zip.

A package can't have ViceHook's own files, its loader or `vicerpf_mods.dll` in it. The installer refuses one that does. It also refuses the name of any other loader DLL, like `version.dll` or `dinput8.dll`. `asi/` takes only `.asi` and `.dll` files. Use plain file names in the whole zip, ones Windows keeps as you wrote them.

Changed game files go in `data`, as a vicerpf mod folder or as loose files. Loose files are quicker to install, because nothing is built again. If your package has a vicerpf mod folder, tell your players to install it with the `install.bat` from ViceHook 0.31.0 or newer. An older one stops part way with many of them. [Mod packages](../PACKAGE.md#loose-files) has the folder layout, and also the [other launchers' formats](../PACKAGE.md#other-formats) that the installer takes. Don't ship game files you didn't change.

## Before you publish

1. Build the Release version, not Debug.
2. Try the zip in a mods folder that has only ViceHook in it.
3. Read `ViceHook.log`. There should be no line about your mod that you don't expect.
4. Reload the plugins with Insert and check that your mod still works. See [Reload a plugin](hot-reload.md).
5. Raise the version in `vicemod.json`, and in the manifest if you ship one.

## What to write on the page

- What it does, and which key or menu page opens it.
- The oldest ViceHook it needs.
- The game build and the launcher you tested it on.
- How to put it in and take it out.
- What it changes for good, like the save or the game's files.

If your plugin uses `natives.h`, ship the `NOTICE.md` from the plugin template with it. The names and descriptions in that file come from the NativeDB, and its licence (CC BY 4.0) asks for that.

ViceHook's own files are signed since 0.29.2. Yours aren't, unless you sign them. The installer shows the SHA-256 of each plugin it copies, so put the SHA-256 of your files on the page too. This gives you one:

```bat
certutil -hashfile my-mod-1.0.0.zip SHA256
```

## Get found

- Give your GitHub repository the topic `vicehook`. It then shows on [github.com/topics/vicehook](https://github.com/topics/vicehook).
- The [mod list](https://vicehook.com/mods/) links to mods on GitHub that we looked at. A player installs one with `install.bat -FromList <id>`. [Mod packages](../PACKAGE.md#from-the-mod-list) says what an entry has in it.
- If you ship a plain zip, put `github` and `version` in your manifest. Players who turned the [update check](cpp-compatibility.md#the-update-check) on are then told about a new release.

## Next

- [Mod packages, all the details](../PACKAGE.md)
- [Compatibility, versions and updates](cpp-compatibility.md)
- [Add mods, the player's side](add-mods.md)
