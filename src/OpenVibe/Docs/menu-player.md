# ViceMenu Player options: god mode, wanted level, models, money

The Player page of ViceMenu changes your own character in GTA VI story mode: health, police, running, models, animations and money. This page lists every row in menu order.

<!-- picture: menu-player | the Player page with God mode and Never wanted ON, in the street in daylight -->

Unless a row says otherwise, on/off options are off at first and are saved in [ViceMenu.ini](menu-settings.md).

## Health and police

| Row | What it does |
|---|---|
| God mode | You can't be hurt. |
| Heal and restore vitals | Fills your health and the six vitals. |
| Never wanted | The police never give you stars. It sets the highest wanted level to 0. Turn it off and the old limit comes back. |
| Clear wanted level | Takes your stars away once. |
| Wanted level to set | Pick 0 to 5 stars for the next row. |
| Set wanted level | Gives you that many stars now. |
| Police ignore you | The police don't react to you. |
| Everyone ignores you | Nobody reacts to you. |

## Moving

| Row | What it does |
|---|---|
| No ragdoll | You don't fall over when something hits you. |
| Invisible | Nobody sees your character, and neither do you. |
| Unlimited stamina | You can sprint without getting tired. |
| Fast run | You run faster, by the amount in the next row. |
| Run speed | x1.25, x1.50, x2.00, x2.50 or x3.00. It starts at x2.00. |
| Freeze in place | You can't move until you turn it off. It isn't saved. |
| Super jump | Your jumps go much higher. |
| Walk on water (on foot) | You can walk on calm water. It only works on foot. |
| Launch up | Throws you up in the air. Turn on God mode first. |

Walk on water uses the height of calm water, so waves can go over your feet. If you fall through, it puts you back on top.

## Characters, models and animations

| Row | What it does |
|---|---|
| Bring the other character here | Puts the other lead 2.5 m in front of you. |
| Change model | [Become any ped or animal](#change-model). |
| Animations | [Play a dance, a pose or an animal's moves](#animations). |
| Switch to the other character | Swaps between Jason and Lucia. You have to be on foot, and in your own character's model. |

## Health back, focus and stamina

| Row | What it does |
|---|---|
| Health regeneration | How fast your health comes back: Normal, Off, x2, x5 or x10. It starts on Normal. |
| Fill focus | Fills your focus once. |
| Unlimited focus | Your focus never runs out. |
| Refill stamina | Fills your stamina once. |

With x2, x5 and x10 you get 2, 5 or 10 health points each second. On game build 1.0.2.1 the game gives none back by itself, so Normal gives none there.

## Money and what the game keeps

| Row | What it does |
|---|---|
| Show wallet and stash | Shows how much is in your wallet and your stash. |
| Show heat | Shows how much heat you have. |
| Show relationship (Jason and Lucia) | Shows their level, like "Relationship: 2 of 4". 1 is "Running on Empty" and 4 is "Hot Together". |
| Show bank (checking and savings) | Shows Lucia's two accounts. |
| Show cash | Shows the cash you carry. |
| Add cash (story cheat, +$250,000) | Runs the game's own cash cheat. |

The cash you carry stops at $20,000, so **Show cash** doesn't go up by the whole $250,000.

### What isn't here

ViceMenu can't read or change these on build 1.0.2.1, so there's no row for them: armour, training levels and the criminal profile. It can't switch to first person either.

## Change model

This turns you into any ped or animal in the game. It's marked EXPERIMENTAL. **Save first**: missions expect your own character.

**Don't save from the pause menu until you're back to your own character.** ViceMenu holds the game's autosave while you're a model. Since 0.32.0, it refuses the pause menu's Save too. Older versions don't. A save made as a model can load with the wrong lead. In the one we tried, Jason's game loaded with Lucia as the player and Jason as the other lead.

<!-- picture: change-model-animal | the player as a large animal (an alligator) in the street, with the Change model page open and an animal's picture beside the menu -->

| Row | What it does |
|---|---|
| Save first: missions expect your own character | A note, not a button. |
| A save made as a model may load another lead | A note, not a button. |
| Back to my own character | Makes you Jason or Lucia again. |
| Play as the nearest NPC | You move into the person you aim at, or the nearest one within 30 m. Don't save from the pause menu while you're them. |
| Wear the nearest NPC's look | You get that person's model, but as a new ped. The person stays. The clothes can be different. |
| Saved looks | Looks you kept. See below. |
| Animal abilities | Things to do as an animal. See below. |
| Ambient women, Ambient men and the rest | One page per group, 24 in all. Pick a model to become it. Animals have a picture. |

The groups are the same as on [Spawn > Peds](menu-spawn.md#peds).

It only works on foot, and not while the game is saving. The models and your saved looks can't have a hotkey. The other rows can, like **Back to my own character**.

Your own character waits where you changed. They're hidden, and nothing can hurt them. If you die as the model, you get "Wasted" and come back as the same model. A mission that switches Jason and Lucia takes you out of the model.

**Saving while you're a model.** The game's autosave would keep the wrong character. So ViceMenu makes you yourself again, lets the save run, and puts you back in the model. If you're in a vehicle, the save waits until you get out. If a mission switches your character, the waiting autosave is dropped. If the game has deleted your own character, there's no way back. Then nothing is saved until you load a save, and ViceMenu tells you so.

**The pause menu's Save.** Since 0.32.0, it's refused while you're a model. Nothing is written, and a line at the bottom left says why. It isn't made later. So select **Back to my own character** first, then save. Load works as before. In older versions that save isn't caught.

These three cases aren't covered:

- a save screen that was already open when you changed
- a change while a save from the pause menu is still being written
- a game version where ViceHook can't find the save function. `ViceHook.log` says so

### Saved looks

| Row | What it does |
|---|---|
| Save this look | Keeps the model you are now. The clothes can be different the next time, because the game picks them. |
| Your saved looks | Pick one to become it again. |
| Forget a saved look | Lists your looks. Pick one to delete it. You see this row once you have one. |

You can keep 200.

### Animal abilities

Become an animal first, from one of the Animals groups. The page says so too: "Become an animal first (Change model, Animals)".

| Row | What it does |
|---|---|
| Jump | A hop. |
| Attack the nearest ped | Goes for the nearest person. Within 3 m the bite takes 40 health. Further away you only run at them. |
| Fly ahead (birds) | A bird takes off and flies ahead. Other animals can't: "Only birds fly". |

## Animations

These only work on foot. The scenarios and clips can't have a hotkey or be a favourite. **Stop the animation** can.

<!-- picture: animations-dance | the player dancing in the street with the Clips > Dances page open -->

| Row | What it does |
|---|---|
| Stop the animation | You stand up and move normally again. |
| The animal ones play when you are that animal (Change model) | A note, not a button. |
| Sit, Stand, Lean, Lie down, Kneel, Squat, Carry, With a prop, Use an item, Player, Cower, Short ones, Shared, Big ones, Swim, With a vehicle | Things people in the game do. Pick one and you do it. |
| Birds, Mammals, Reptiles, Other animals | The same for animals. You have to be that animal. |
| Clips | Single animation clips in six groups: Dances, Gestures, Faces, Club, Sports and Scenario loops. |

There are 1,212 scenarios in the 20 groups. Clips has 37,525 clips from 6,959 dictionaries. Pick a group, a dictionary, then a clip. A clip repeats until you select **Stop the animation**.

The names are the game's own, so many are short codes.

## Next

- [Weapons](menu-weapons.md)
- [Teleport](menu-teleport.md)
- [Do the same from a Lua mod](lua-game.md)
