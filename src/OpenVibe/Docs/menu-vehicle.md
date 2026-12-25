# ViceMenu Vehicle options: paint, engine power, fly, garage

The Vehicle page of ViceMenu works on the vehicle you're in: paint and rims, repairs, engine power, flying and driving by itself. This page lists every row in menu order.

<!-- picture: menu-vehicle | the Vehicle page open while driving a sports car, Indestructible and Auto repair ON -->

Get in a vehicle first. Most rows say "Get in a vehicle first" or "Not in a vehicle" if you aren't in one. A few just do nothing, like Jump, Explode and the lock, lights and engine rows.

On/off options are off at first. They're saved in [ViceMenu.ini](menu-settings.md) unless the row says it isn't.

## Main rows

| Row | What it does |
|---|---|
| Looks | [Paint, window tint, neon, wheels and rims](#looks). |
| Performance parts | [Engine, transmission, brakes and suspension parts](#performance-parts). |
| Garage (saved vehicles) | [Keep a vehicle and get it back later](menu-garage-story.md#garage). |
| Repair and clean | Fixes and washes the vehicle once. |
| Indestructible | The vehicle takes no damage. |
| Auto repair | Repairs the vehicle twice a second while it's on. |
| Engine power | x1, x2, x5, x10, x25 or x50. It starts at x1. |
| Speed boost | Pushes the vehicle 15 m/s faster (54 km/h). |
| Jump | The vehicle jumps. |
| Fix tyres | Fixes the tyres only. |
| Open all doors | Opens every door. |
| Close all doors | Closes every door. |
| Lock doors | Locks the doors. |
| Unlock doors | Unlocks them. |
| Lights on | Keeps the lights on. |
| Lights normal | The game decides about the lights again. |
| Stop | Stops the vehicle at once. |
| Flip upright | Puts it back on its wheels. |
| Engine on | Starts the engine. |
| Siren | Off, Lights only, or Lights and sound. It isn't saved. |
| Seatbelt (never fall off) | You don't get knocked off a bike. |
| Invisible vehicle | Nobody sees the vehicle. |
| Explode | Blows it up, with you in it. |
| Fly (W goes where the camera points) | [Fly the vehicle](#fly). It isn't saved. |
| Auto drive | Drives around by itself at 20 m/s (72 km/h) and obeys the traffic lights. It isn't saved. |
| Drive me to the waypoint | Drives you to the waypoint on your map at 25 m/s (90 km/h). Set one first. |

## Fly

Up to 0.30.0, W flies almost straight north, wherever the camera points. Since 0.31.0 it goes where the camera points.

Turn on **Fly** and gravity stops for your vehicle. It works on whatever you're driving. You need a keyboard, a controller doesn't steer it.

- Hold **W** and it goes where the camera points, at 40 m/s (144 km/h).
- Hold **S** and it backs up at 15 m/s (54 km/h).
- Let go and it stays where it is, in the air.

When you turn it off, the vehicle drops. Get close to the ground first.

<!-- picture: vehicle-fly | a car in the air over the city with Fly ON, camera behind it -->

## Looks

These change how the vehicle looks. Not every vehicle has every part, so some rows may do nothing on yours.

| Row | Values |
|---|---|
| Paint 1 to Paint 5 | Harbor Grey, Mahogany, Yellow Bird, Brown, Dark Beige, Pistachio Green, Dark Blue, Met Blue, Harbor Blue, Pure Violet, Pink |
| Window tint | 20 tints, from "Front 10% Back 40%" to Murdered Out, and coloured ones |
| Neon | Blue, White, Hot Pink, Green |
| Wheels | 1 to 14. The game's data has no names for these. |
| Rims | 475 rims, on a page per first letter. Each has a picture. |

<!-- picture: vehicle-rims | the Looks > Rims page of one letter, with a rim's picture beside the menu and the car behind it -->

To keep a vehicle with its looks, use [Garage > Save this vehicle](menu-garage-story.md#garage).

## Performance parts

This page is EXPERIMENTAL. It puts the game's own tuning parts on your vehicle.

| Row | Parts |
|---|---|
| Engine | 44 |
| Transmission | 3 |
| Brakes | 8 |
| Suspension | 60 |
| Not tried in game yet: what each part does is not known (README) | A note, not a button. |

The parts only have numbers. We haven't tested what each one does. They aren't saved.

If you just want a faster car, use **Engine power**.

## Good to know

- **Indestructible**, **Auto repair**, **Engine power**, **Seatbelt** and **Invisible vehicle** carry over to the next vehicle you get in.
- [Spawn > Put me in spawned vehicles](menu-spawn.md) decides if you start in the driver's seat.
- You can put a [hotkey](vicemenu.md#hotkeys) on any of the rows. **Works: in a vehicle** is handy here, so the key is free on foot.

## Next

- [Spawn a vehicle](menu-spawn.md)
- [Save a vehicle in the garage](menu-garage-story.md#garage)
- [Vehicles from a Lua mod](lua-vehicles.md)
