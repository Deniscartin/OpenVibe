# ViceMenu Garage and Story: save vehicles, pass missions

The Garage page of ViceMenu keeps a vehicle with all its parts, so you can spawn it again later. The Story page passes a mission in GTA VI story mode, or arms one so it gets passed when it starts.

## Garage

Open **Vehicle > Garage (saved vehicles)**.

<!-- picture: garage | the Garage page with three saved cars, one highlighted with its picture beside the menu -->

| Row | What it does |
|---|---|
| Save this vehicle (with the looks set here) | Keeps the vehicle you're in, with every part it has: paint, wheels, trims, performance parts and the rest. It says how many parts it saved. |
| Your saved vehicles | Pick one and it spawns in front of you with its parts on. |
| Forget a saved vehicle | Lists your vehicles. Pick one to delete it. You see this row once you have one. |

- You can keep 200 vehicles.
- It only saves vehicles that are in the [Spawn list](menu-spawn.md#vehicles).
- The picture shows the stock vehicle, not your paint.
- [Put me in spawned vehicles](menu-spawn.md) decides if you start in the driver's seat.
- Saved vehicles can't have a hotkey. To spawn one with a key, put the hotkey on the plain model under Spawn.
- They're saved in [ViceMenu.ini](menu-settings.md#other-sections), so copy that file to take your garage along.

Before 0.14.0 it kept only the looks set through ViceMenu, for 10 vehicles.

This is ViceMenu's own garage. It has nothing to do with the garages in the game, and it doesn't change your save.

## Story

This page is EXPERIMENTAL, and it only knows game build 1.0.2.1. On another build it says so and does nothing.

**Save first. A pass can't be undone.**

<!-- picture: story-offers | the Story > Missions on offer page with two missions listed, on build 1.0.2.1 -->

| Row | What it does |
|---|---|
| Flow status | Shows where the story is now. The flow is the game's own list of missions and what comes after what. |
| Missions on offer: pass one | Lists the missions you could start right now. Pick one, like `Pass: <title> (chapter 2)`, and the game counts it as done. |
| Arm a mission that starts by itself | Some missions start on their own, so they're never on offer. Pick one here, and it's passed the moment it comes up, before it can start. |
| Show armed missions | Lists the ones you armed. |
| Clear armed missions | Disarms them all. |
| Save first: a pass can't be undone | A note, not a button. |
| Pass only missions on offer, never one in progress | A note, not a button. |

What to know before you use it:

- Never pass a mission you're playing. Pass it before you start it, or finish it.
- 220 of the story's 266 missions have a name here. The ones without a name aren't listed.
- Missions on offer can't have a hotkey, because the list changes as the story goes on.

The [console](console-flow.md) has the same tools as `flow pass` and `flow arm`, and more. `flow jump` is only there. A jump in a running game loses story data, so read that page first.

## Next

- [Vehicle options](menu-vehicle.md)
- [The story flow in the console](console-flow.md)
