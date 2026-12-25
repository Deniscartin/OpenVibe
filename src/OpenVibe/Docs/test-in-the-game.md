# Test a plugin in the running game

This page shows how to check a plugin in a game that's already running, again and again, without starting the game each time. It's for plugin authors who want a PASS or FAIL after each build.

Try the checks that don't need the game first:

- A C++ plugin: [vhsim](../../sdk/sim/README.md), the plugin simulator that the template builds.
- A Lua mod: [Test a mod](test-a-mod.md).

To only see a change, you don't need this page. [Hot reload](hot-reload.md) is enough.

## What you need

- Python 3 and a clone of the [ViceHook repo](https://github.com/0x000NULL/vicehook), for `tools\live.py`.
- [The control pipe](control-pipe.md) turned on in `ViceHook.ini`.
- The game in story mode, on a copy of your save.
- A plugin that checks itself, like the one below.

## A plugin that checks itself

The test runner and the plugin talk through two files in the mods folder:

- `MyTest.selftest` holds a word that says which checks to run. The name is your plugin's, without `.asi`.
- `ViceHook.log` gets the results. The plugin writes them with `logLine`.

The word `hold` means "check nothing". This plugin has one part, `basics`:

```cpp
// MyTest.asi: runs the checks named in MyTest.selftest and writes the results to ViceHook.log.
#include "natives.h"
#include <stdio.h>
#include <string>

static HMODULE g_module;
static int g_pass, g_fail;

// The first word of MyTest.selftest, next to this plugin.
static std::string testWord() {
    wchar_t path[MAX_PATH];
    GetModuleFileNameW(g_module, path, MAX_PATH);
    std::wstring file = path;
    file = file.substr(0, file.find_last_of(L"\\/") + 1) + L"MyTest.selftest";
    char word[64] = "";
    FILE* f = nullptr;
    if (_wfopen_s(&f, file.c_str(), L"r") == 0 && f) {
        fscanf_s(f, "%63s", word, static_cast<unsigned>(sizeof(word)));
        fclose(f);
    }
    return word;
}

static void check(const char* what, bool ok, const char* detail) {
    char line[256];
    snprintf(line, sizeof(line), "selftest %s [strict]: %s (%s)", ok ? "PASS" : "FAIL", what, detail);
    logLine(line);
    (ok ? g_pass : g_fail)++;
}

static void basics() {
    const Ped me = PLAYER::PLAYER_PED_ID();
    char detail[64];

    const int health = ENTITY::GET_ENTITY_HEALTH(me);
    snprintf(detail, sizeof(detail), "health %d", health);
    check("the player is alive", health > 0, detail);

    const int page = menuPageAdd(g_module, "My test");
    snprintf(detail, sizeof(detail), "page %d", page);
    check("the menu page was added", page > 0, detail);
}

static void scriptMain() {
    const std::string word = testWord();
    if (word == "basics") {
        basics();
        char line[96];
        snprintf(line, sizeof(line), "selftest: done: %d PASS, %d FAIL", g_pass, g_fail);
        logLine(line);
    }
    for (;;) WAIT(0);
}

BOOL APIENTRY DllMain(HMODULE module, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) {
        g_module = module;
        scriptRegister(module, scriptMain);
    } else if (reason == DLL_PROCESS_DETACH) {
        scriptUnregister(module);
    }
    return TRUE;
}
```

Keep these two forms, because the runner looks for them:

- `selftest PASS` or `selftest FAIL` on each check's line
- `selftest: done` on the last line

Since 0.31.0, log `selftest SETUP: WHAT (WHY)` for a thing the part couldn't test, like `selftest SETUP: brake check (no road here)`. A part with that line and no failure ends as `SETUP`, not `PASS`.

Build it like [your first plugin](first-plugin.md).

## Run it

1. Copy `MyTest.asi` to the mods folder. Put a file named `MyTest.selftest` next to it with the word `hold`.
2. Start the game and load your save.
3. After each build, run this from the ViceHook clone. Use your own mods folder and build path:

   ```bat
   python tools\live.py run C:\path\to\mods basics --plugin MyTest --asi C:\path\to\build\Release\MyTest.asi
   ```

It copies the plugin in, writes `basics` to the word file with `settle 1` in front, for a wait of 1 s, reloads the plugins and reads the log until the done line. Then it puts `hold` back. It prints each check and one line at the end, such as `live: PASS part basics: 2 PASS, 0 FAIL, ...`. The word after `live:` is the verdict:

| Verdict | What it means |
|---|---|
| `PASS` | The part said done and nothing failed |
| `FAIL` | A check or a picture failed |
| `NO DONE LINE` | The part didn't finish in time. That's 10 minutes, or `--minutes N` |
| `RELOAD FAILED` | The game didn't answer `reload`. Check that the pipe is on |
| `GAME ENDED` | The game closed during the part. Only with `--pid` |
| `SETUP` | Since 0.31.0. The game on the pipe uses another mods folder than the one you gave, or it can't tell. Then the part didn't run and nothing was written. Or the part ran with no failure, but logged a `selftest SETUP` line for something it couldn't test |

It exits 0 for `PASS` and 1 for the others, so a script can use it.

| Option | What it does |
|---|---|
| `--plugin NAME` | Your plugin's name. Without it, ViceHook's own `ViceHookTest` |
| `--asi FILE ...` | Files to copy to the mods folder first |
| `--out FOLDER` | Where the results go. Without it, `live-results` in the mods folder |
| `--minutes N` | How long to wait for the done line |
| `--pid ID` | The game's process ID, so it can tell when the game ends |
| `--pipe NAME` | Since 0.31.0. Which game to use, when [two games run](control-pipe.md#two-games-on-one-pc) |
| `--any-folder` | Since 0.31.0. Go on when the game doesn't say its mods folder (ViceHook before 0.16.0) or the folder can't be seen from here. A folder known to be another one always stops |
| `--specs FOLDER` | Your picture specs. Without it, ViceHook's own in `tests\shots` |

The results folder gets the log of that part (`log.txt`), the check lines (`lines.txt`), what the part asked for (`asks.txt`), the result as JSON (`result.json`), the picture checks (`shotcheck.txt`) and the pictures (`shots`).

`python tools\live.py selftest` checks the runner itself, with no game.

### Limits

- A reload loads every plugin again, not only yours.
- `reload` doesn't change `ViceHook.dll`. A new one needs a restart of the game.
- The pause menu stops the game's scripts, so a part waits while it's open.
- A test that starts missions or spends money changes your save. Use a copy.

## Ask for a picture, a key or a ready state

A part can ask the runner to do something. It writes one of these lines to the log, and the runner answers with a file in the `shots` folder of the mods folder:

| Log line | What the runner does |
|---|---|
| `selftest: picture NAME overlay` | A picture of ViceHook's overlay |
| `selftest: picture NAME frame` | A picture of the game's own frame. ViceHook's menus are in it only with `[overlay] in_frame` on |
| `selftest: picture NAME window` | A picture of the game's window |
| `selftest: fixedpic NAME [window\|frame\|overlay] [SECONDS]` | A picture from a camera that stays put, 3 m behind the player and 8 m up. Use it for a before and an after |
| `selftest: press NAME KEYS` | Presses keys in the game, as [`key`](console.md#pictures-and-test-input) does |
| `selftest: pipeask NAME LINE` | Runs a console line and writes the answer to `shots\NAME.txt` |
| `selftest: fixture NAME [PLACE]` | Puts the game in a ready state, see below |
| `selftest: pausepic NAME` | A picture of the pause menu |
| `selftest: pausemappic NAME` | Pictures of the pause map's filter list, one for each tab |
| `selftest: legendpic NAME` | Pictures of each filter tab's own list |
| `selftest: legendpic NAME tab=K` | Only tab K's list, a page at a time, up to 4 pages |
| `selftest: legendpic NAME walk` | Each tab's list to its end, then the map after LB, RB, LT and RT |

When it's done, `shots\NAME.done` is there. When a ready state or a map picture can't be made, `shots\NAME.none` has the reason. A `picture`, `fixedpic` or `pausepic` that didn't come gets no file, so stop waiting after about 15 seconds, or 30 for `pausepic`.

Pictures of the window, the pause menu and the map need `--pid`, or a game process named `larp.exe` or `victory.exe`. The pause menu and map pictures go by the menu's colours on build 1.0.2.1.

This piece asks for a picture and waits for it:

```cpp part
logLine("selftest: picture my-page overlay");
const DWORD start = GetTickCount();
while (GetFileAttributesW(L"C:\\path\\to\\mods\\shots\\my-page.done") == INVALID_FILE_ATTRIBUTES &&
       GetTickCount() - start < 15000)
    WAIT(100);
```

The key and pad presses go to the game only, through the pipe. They aren't Windows key presses.

### Ready states

| Fixture | What it does |
|---|---|
| `onfoot` | Gets the player off any seat and out of any vehicle. With PLACE, moves there and waits for the world to load |
| `penthouse` | `onfoot`, in the penthouse |
| `keys` | `onfoot`, on a road in the Keys |
| `car` | `onfoot`, then in the driver's seat of a new car |
| `pausemap` | Opens the pause map. It closes at the end of the part |
| `checking` | Only checks that the save has a checking account. It can't make one |

PLACE is `penthouse`, `keys` or `x,y,z`.

## Check the pictures

After a part, the runner compares each picture with a spec, a small JSON file with the picture's name. This `my-page.json` says that something is drawn on the left and nothing on the right:

```json
{"kind": "overlay", "regions": [
  {"name": "the page", "box": [0, 0, 0.4, 1], "expect": "drawn"},
  {"name": "nothing else", "box": [0.6, 0, 0.4, 1], "expect": "empty"}]}
```

`box` is x, y, width and height, each from 0 to 1 of the picture.

| `expect` | Passes when |
|---|---|
| `drawn` | Something is there. In an overlay picture that's 2% of the region, or `min`. In the others the region isn't one flat colour |
| `empty` | Almost nothing is there: up to 0.5% of the region, or `max`. Overlay pictures only |
| `colour` | 20% of the region, or `min`, is close to `colour`. `tol` says how close, 30 when left out. With `max`, at most that share is close |
| `differs` | 1% of the region, or `min`, changed from the picture named in `from`. It takes `tol` and `max` too |
| `smoother` | The region is blurrier than in the picture named in `from`: at most 0.6 of its detail, or `max` |

A picture with no spec fails. Numbered pictures like `my-page-03` use `my-page.json` when they have no spec of their own.

You can compare a folder of pictures again without the game:

```bat
python tools\shotcheck.py C:\path\to\shots C:\path\to\specs
```

It prints a `shot PASS` or `shot FAIL` line for each region and exits with the number that failed, at most 100.

## Use ViceHook's own test plugin

`ViceHookTest.asi` checks ViceHook itself. It isn't in the release. You get it when you [build ViceHook](../BUILDING.md#vicehooks-self-test), and that page lists its parts. With `ViceHookTest.selftest` saying `hold`:

```bat
python tools\live.py run C:\path\to\mods pipe --asi build\Release\ViceHookTest.asi
```

## Compare runs

`tools\runsummary.py` sums up results folders. It lists the checks that passed, the ones that failed, and the flaky ones that differ between the runs:

```bat
python tools\runsummary.py C:\path\to\first-run C:\path\to\second-run
```

Each folder needs the run's `ViceHook.log`. The runner names its copy `log.txt`, so copy that to `ViceHook.log` first.

`tools\results.py` keeps an index of many runs, one line of JSON for each:

```bat
python tools\results.py index C:\path\to\results --pc main --out results-main.json
python tools\results.py list results-main.json --day 2026-12-19
python tools\results.py flaky results-main.json
```

`flaky` names each check that passed in one run and failed in another of the same build. A second `index` only reads folders that changed.

## Run jobs on a second PC

ViceHook's own long checks run on a second PC, from job files. The program that takes the jobs isn't in the repo, only the two tools around it:

- `python tools\jobcheck.py my-job.json --home \\SECOND-PC\share` checks a job before it's queued: the commit is pushed, the part exists and the paths are there. It prints `ERROR` and `WARN` lines, ends with `jobcheck: OK` or the number of errors, and exits 1 on an error. It also refuses a seventh run of the same piece of work.
- `python tools\status.py --here FOLDER --home \\SECOND-PC\share --out status.html` writes a status page with the queue, the running job and the last results of both PCs. It writes it again every 15 seconds. `--every 0` writes it once.

A job file is JSON with `from`, `repo`, `commit`, `run`, `layers` and `boots`. To stop a job that has started, put a file named `NAME.cancel` next to it. Don't remove or rename the job file.

## Without Python

Put console lines in `ViceConsole.run` and read `ViceConsole.log`. [Run lines from a file](console.md#run-lines-from-a-file) shows how.
