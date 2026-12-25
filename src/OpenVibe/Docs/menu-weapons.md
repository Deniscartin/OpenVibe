# ViceMenu Weapons: get every weapon, infinite ammo, loadouts

The Weapons page of ViceMenu gives you any weapon in GTA VI story mode, changes what your shots do, and keeps your favourite set of weapons as a loadout. This page lists every row in menu order.

<!-- picture: menu-weapons | the Weapons > Give weapons > Assault rifles page with a weapon's picture beside the menu -->

## Main rows

| Row | What it does | At first |
|---|---|---|
| Explosive bullets (aimed target) | What you aim at blows up when you shoot. | Off |
| One-shot kills (aimed target) | A person you aim at dies from one shot. It only works on people and animals. | Off |
| Gun mode (what a shot does to the target) | [Shots do something else](#gun-mode). | Normal |
| Infinite ammo (no reload) | Your clip never runs out, so you never reload. | Off |
| Give every weapon | Gives you 96 weapons at once, then says how many you got. | |
| Loadouts | [Keep a set of weapons](#loadouts). | |
| Give weapons | [Pick weapons one by one](#give-weapons). | |

The options are saved in [ViceMenu.ini](menu-settings.md).

The first three work on what you **aim at**. A shot from the hip doesn't count.

## Gun mode

| Mode | What a shot does to the target |
|---|---|
| Normal | Nothing special. |
| Delete | The target disappears. |
| Push | Throws it away from you. Vehicles get pushed 4 times as hard. Up to 0.30.0 it goes almost straight north. Since 0.31.0 it goes where the camera points. |
| Freeze | It can't move. |
| Set on fire | It burns. |
| Teleport to | Puts you 2 m above it. |

It never works on you or on your own vehicle.

<!-- picture: gun-mode-push | a car flying away after a shot with Gun mode on Push -->

## Give weapons

One page per group. Each page starts with **Give all of these**, then lists the weapons. Many have a picture.

| Group | Weapons | In "Give every weapon" |
|---|---|---|
| Pistols | 8 | Yes |
| Revolvers | 5 | Yes |
| SMGs | 8 | Yes |
| Shotguns | 12 | Yes |
| Assault rifles | 7 | Yes |
| Tactical rifles | 5 | Yes |
| Sniper rifles | 5 | Yes |
| Machine guns | 2 | Yes |
| Launchers | 5 | Yes |
| Thrown | 4 | Yes |
| Special | 2 | Yes |
| Melee | 33 | Yes |
| Tools | 6 | No |
| Sports | 10 | No |
| Other | 5 | No |

That's 117 in all. You can put a hotkey or a favourite on any of them.

## Loadouts

A loadout is a list of weapons. Pick one and you get the weapons in it that you don't have yet. It doesn't take any away.

| Row | What it does |
|---|---|
| Save my weapons as a loadout | Keeps the weapons you have now as Loadout 1, Loadout 2 and so on. |
| Your saved loadouts | Pick one to get its weapons. |
| Preset: Street | The first pistol, SMG and melee weapon. |
| Preset: Assault | An assault rifle, a shotgun, a pistol and something to throw. |
| Preset: Sniper | A sniper rifle, a pistol and a melee weapon. |
| Preset: Heavy | A machine gun, a launcher and something to throw. |
| Forget a loadout | Lists your loadouts. Pick one to delete it. You see this row once you have one. |

You can keep 20. Loadouts can't have a hotkey. They're saved in [ViceMenu.ini](menu-settings.md#other-sections).

## Next

- [Player options](menu-player.md)
- [Your own weapon mod in Lua](first-lua-mod.md)
