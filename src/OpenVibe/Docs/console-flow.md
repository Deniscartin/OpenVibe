# The story flow in the console

The `flow` command shows where the story is, and can pass, start and skip story steps in a running game. This page has every `flow` command, what it prints, and what can go wrong.

The flow is the game's own list of story steps. Each step is a node with an id, like `0x531D79BB`. A mission on offer is an active node. When you finish it, the game stores a result on it and turns the next nodes on.

To skip part of the story, use the [save editor](https://vicehook.com/save-editor/). It changes the save with the game closed and keeps data that a jump in the running game loses. [What a jump loses](#what-a-jump-loses) has the numbers.

## Before you start

- Copy your save folder first. Most of these commands change the story, and the game autosaves after it changes.
- Be in free roam, not in a mission.
- It only works on game version Xbox Series 1.0.2.1. On any other version it answers `flow does not know this game build's programs` and does nothing.
- Since 0.4.0.

You type node ids in hex, with or without `0x`. All other numbers are decimal, or hex with `0x` in front.

## All flow commands

| Command | What it does | Changes the story |
|---|---|---|
| `flow` | Shows the runner it found and how many nodes are active | No |
| `flow active [N]` | Lists the active node ids | No |
| `flow finished [N]` | Lists the finished node ids | No |
| `flow node NODE` | Shows an active node's object | No |
| `flow guid NODE` | Shows an active mission node's content and what results it takes | No |
| `flow ctl` | Shows the flow's controller | No |
| `flow pass NODE [CODE]` | Gives a mission node its result, as if you had finished it | Yes |
| `flow arm NODE [NODE...] [code=N]` | Passes nodes the moment they come on | Yes |
| `flow post NODE PORT [KIND]` | Sends one event to the runner | Yes |
| `flow stop`, `flow start` | Stops and starts the flow | Yes |
| `flow jump NODE [NODE...]` | Runs the game's own jump to those nodes | Yes |

Most commands print two lines first, the program and the runner:

```text
> flow
program 0xEA7000000  runner type rec 0xEA7BDD578 (hash 0x8976664462BD8B56)  state rec 0xEA7C5B9D0  provider rec 0xEA7BBF428
runner 0x1A84632F30  state 0x1A847AD7B0  active nodes 1020  (runners: 0x1A84632F30:1020; the biggest is used)
```

The runner is the game object that moves the story on. If there is more than one, the reading commands use the one with the most active nodes. The examples below leave these two lines out.

## Look at the flow

### flow active and flow finished

They list node ids, 300 at most unless you give a number:

```text
> flow active 5000
B6927B8C 2DD677E3 9F8452C9 77A9DE2B A9634CD7 31249C66 ...
```

A list that was cut ends with `(listed 300 of 1020: give a larger N)`.

### flow node

`flow node 531D79BB` prints where the node's object is in memory, its type and its first 8 values. It's only of use when you study how the flow works. A node that isn't on gives `node 0x531D79BB is not active`.

### flow guid

It shows what a mission node is and which results it takes:

```text
> flow guid 531D79BB
node 0x531D79BB  content GUID CB6B1692E739F6459372E77F37916AC3  name unknown (only the chain to chapter 2 is known)  type 0x35D4C724 (codes 0..0)  behaviour 0x1A848F5C30  result 0  listening 1  deferred 0x1A848D74D0
```

- `codes 0..0`: the results it takes. Here that's only 0.
- `result`: the result it has now.
- `listening 1`: it waits for a result, so `flow pass` works on it.

The name is only known for the missions up to chapter 2.

### flow ctl

```text
> flow ctl
controller 0x1A84664B30  busy 0  +57 0  +58 1  IsRunning true  api 0x1A84651570  api context 0x1A847AD7B0  runner context 0x1A847AD7B0
```

`IsRunning` is false after `flow stop`. `busy 1` means a jump is running.

## Pass a mission

### flow pass

`flow pass NODE [CODE]` gives a mission on offer its result, the way the end of the mission does. The game then switches the mission off, stores the result and turns the next nodes on. On the story missions up to chapter 2 it also sets the mission's Discovery entry and stats, as a real finish does.

```text
flow pass 0xC86B8CD3
```

CODE is 0 when you leave it out. 0 is `completed`, or `option1` on a node with choices. 1 to 4 are `option2` to `option5`.

Only pass a mission you have not started. The next nodes come on at the runner's next tick, so check with `flow active`.

It changes nothing and says why when:

- the node isn't active, isn't a mission node or isn't waiting for a result
- the code isn't one the node takes
- it finds more than one runner
- a jump is running
- a mission is in progress: `the runner is paused (a mission is probably in progress): refused, nothing done`

The game pauses the runner for as long as a mission runs. That is the only check for a started mission. If it misses one, the pass switches the mission off under its own script.

### flow arm

Some missions start by themselves the moment their node comes on, so there's no time to type `flow pass`. Arm those nodes first, then pass the mission before them:

```text
> flow arm 531D79BB
armed: 0x531D79BB  (each is passed on the first frame it is active and waiting for its result while the runner ticks; arm again after loading a save)
> flow arm
armed: 0x531D79BB
> flow arm clear
no node armed
```

- `code=N` gives another result than 0. It goes for every node on that line.
- `flow arm` alone lists the armed nodes. `flow arm clear` drops them.
- A node that can't take the pass is dropped, and the console says why.
- Arm again after you load a save.

On 2026-12-10 this went through three missions that start by themselves, from the Recalibration autosave. None of them started. The game autosaved the start of chapter 2 4.7 minutes after the first pass:

```text
flow arm 9FD70CAD 553AED00 A03CE927
flow pass 0xC86B8CD3
```

### flow post

`flow post NODE PORT [KIND]` sends the runner one event from an active node, as the node does itself when it completes. PORT is the [joaat hash](glossary.md) of an output's name. `completed` is `0x362E5B2F` and `received` is `0xAA19692E`. KIND is 0 when you leave it out, and that completes the node.

It prints `posted {node ..., kind 0, port ...}: applies on the runner's next tick`.

It helps with a step that isn't a mission, for example a text message the game didn't deliver. On 2026-12-02 we took a save from the Lab Fees mission to the start of chapter 2 with `flow pass` for the missions and `flow post NODE 0xAA19692E` for the texts that didn't come. For a mission use `flow pass`: `post` only moves the flow on and doesn't store the result. It is refused while a jump or a mission runs, but it doesn't check for a second runner.

## Stop and start the flow

`flow stop` stops the whole flow and `flow start` starts it again. Both print the new state:

```text
StopFlow done, IsRunning false
```

While it's stopped, missions stay on the map and you can still start them.

Neither one is refused during a mission or a jump, so check first. Don't use `flow start` in a mission. It forces the runner on under the mission, and in our test the game then stopped autosaving.

## Jump to a step

`flow jump NODE [NODE...] [flags=30] [restart=1] [timeout=18000]` stops the flow and runs the game's own jump to those nodes.

Copy your saves first and jump from free roam. The jump makes the game autosave the new state over your autosave. A jump during a mission doesn't clean up the mission's script.

```text
> flow jump 33EE17F7 timeout=6000
StopFlow
Jump: set 0xFAB3C0280 with 1 ids, flags 30, restart 1
Jump returned task 0xD30DDDFA0, busy 1: the outcome is reported when busy clears (watching up to 6000 frames)
flow jump: done after 192 frames: IsRunning true, active nodes 577 -> 689, runner context changed 0xFAB79D750 -> 0xFABA0D420
```

The example leaves out the first lines, with the controller and the state before the jump.

It takes many frames. Keep the game open and out of the pause menu until the `done` line. Every 600 frames a line says what it waits on.

- `restart=0` leaves the flow stopped after a jump that took more than one frame. Leave it at 1.
- `timeout` is how many frames the console watches. The jump itself goes on after that.
- `flags` goes to the game's jump as it is. Leave it at 30.

It is refused while another jump runs and when the game's content list isn't loaded. It can also stop with `a garbage collection ran while the set was built`. Then it starts the flow again, and you can send the line once more.

### What a jump loses

We compared a save made after a jump with the save editor's skip to the same step. Both load, and both have the same story percent, completed missions and discoveries. The save after the jump also:

- dropped 22 older finished steps
- set 22 rows of mission stats back to 0
- had $0 cash, which may come from the step it landed on

The save editor's skip keeps all of those.

## When flow is refused

| It says | What to do |
|---|---|
| `flow does not know this game build's programs` | Your game version isn't known. There's no way around it |
| `the current script thread doesn't run the story program; try again` | Send the line again |
| `the runner is paused (a mission is probably in progress): refused, nothing done` | Finish or leave the mission |
| `more than one runner found (...): refused, nothing done` | An old runner is still in memory, for example from before a load. Restart the game |
| `a jump is being watched: wait for its result`, or `a jump is still being watched` | Wait for the `done` line |
| `refused: an earlier script call faulted, the script thread is suspect` | Restart the game. A call into the game's script crashed and it can't be repaired while the game runs |

After you load a save, some steps wait until you have control of the player. Press a key to end the camera shot first.

## From a plugin or the menu

ViceMenu has pass and arm as buttons, see [Garage and story](menu-garage-story.md). A C++ plugin runs a `flow` line with `flowRun` and reads the state with `getFlowState`, see [Scripts and natives](cpp-scripts-and-natives.md).

`flow phonecache` is there for our own phone tests. It isn't part of the story commands.
