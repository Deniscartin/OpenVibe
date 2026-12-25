# Check your download, and what to do about antivirus warnings

How to make sure your ViceHook files are the real ones, and why an antivirus can complain about them.

## Where to download

There are two official places:

- <https://github.com/0x000NULL/vicehook/releases>
- <https://vicehook.com/>

A copy from anywhere else can be old or changed. The checks below work on those copies too.

## Check who signed it

This is the quickest way. Since 0.29.2 `ViceHook.dll`, the `.asi` files and the loader are signed.

1. Right-click `ViceHook.dll` and pick **Properties**.
2. Open the **Digital Signatures** tab.
3. The name of the signer has to be **Ethan Aldrich**.
4. Click the name, then **Details**. It has to say **This digital signature is OK**.

If there's no such tab, the file is older than 0.29.2 or it's not from us. If Windows says the signature isn't valid, somebody changed the file. Delete it.

`vicerpf.exe` and `vicerpf_mods.dll` aren't signed in 0.29.2. Since 0.30.0 they are.

## Check the hash

A hash is a long number made from a file. If one byte differs, the number is different. Every zip on the release page has a `.sha256` file with the right one.

1. Download the zip and the `.sha256` file with the same name.
2. Open your Downloads folder. Right-click an empty spot and pick **Open in Terminal**.
3. Type this, with your version in place of `<version>`, and press Enter:

```bat
certutil -hashfile ViceHook-<version>-windows-x64.zip SHA256
```

4. Open the `.sha256` file with Notepad and compare. The two have to be the same. Big or small letters don't matter.

In PowerShell, `Get-FileHash ViceHook-<version>-windows-x64.zip` does the same. The release page also lists the hashes of `ViceHook.dll` and `ViceMenu.asi`, so you can check a copy that came with another mod.

## Check where it was built

Releases after 0.10.0 are built on GitHub from the public source code, and GitHub keeps a record for every file. With the [GitHub CLI](https://cli.github.com/) you can check it:

```bat
gh attestation verify ViceHook-<version>-windows-x64.zip -R 0x000NULL/vicehook
```

It only passes for a file that this project's release build made. It also works on one file, like `ViceHook.dll`, `ViceMenu.asi` or the loader's `xinput1_4.dll`.

## Why does my antivirus complain

ViceHook does some things that bad programs do too, so a scanner can stop it even when the file is real:

- It changes code in the running game, so mods can use the game's functions.
- It reads the keyboard and the controller, so the menu gets your keys.
- It loads other files into the game: every `.asi` in the mods folder.
- `install.bat` starts PowerShell with `-ExecutionPolicy Bypass`. Windows doesn't run a downloaded script without it. The script it runs, `install.ps1`, isn't signed. You can open it in Notepad and read it.

Every program that loads mods into a game has to do the first three.

## What to do about a warning

1. Check the file first, with one of the ways above. If it doesn't match, delete it.
2. If it matches, it's a false alarm. Add an exclusion for that one file or for your `mods` folder. Don't exclude the whole drive, and don't turn the antivirus off.
3. If the antivirus already removed the file, run `install.bat` again after you added the exclusion.
4. Please tell the antivirus maker. For Microsoft Defender that's <https://www.microsoft.com/wdsi/filesubmission>.
5. Then [open an issue](report-a-bug.md) with the name the antivirus gave it, so others can find it.

### Windows protected your PC

Windows can show a blue window with that title when you open `install.bat` from a download. Check the zip first. If it matches, click **More info**, then **Run anyway**.

## Other mods

These checks only say that ViceHook is real. A plugin (`.asi`) can do anything a program on your PC can do. Only add plugins from people you trust. Lua mods can't start programs or read files outside their own folder.
