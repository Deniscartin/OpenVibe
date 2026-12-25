# Lessons from mods made on this setup

Each line comes from a test that failed in the game, or from what then worked. Read this before writing a mod.

## Plan before writing
- Decide which part is least certain (a missing animation, an unknown native, a measurement) and test only that part first, with a small mod and clear log lines. Build the rest after it works. The dance mod was written whole and needed four versions because its uncertain part, measuring bones, was never tried alone.
- Tell the player before the first test when the game has no ready-made version of what they asked for, and say what they will see instead.
- If the request leaves the key open, choose a free one and say so. Check with list_mods and read_mod_file which keys the player's other mods use. A letter key may also do something in the game: tell the player.

## Never hide a failure
- Do not play or show something similar when the real thing fails. In the dance mod a spare hip hop dance started, so the player judged the wrong dance and a whole test was lost. Stop, show a short vh.notify that says it did not start, and log the exact reason.
- Log each step that can fail, with the numbers: started, animation playing, measured, applied, refused. One test should be enough to find the cause.
- Put a version number in the "ready" log line during testing, so the log shows which version the player tried.

## Is there an animation?
- Search source "animations" with several words (dance, hand chest, wave). The names describe the movement only roughly: ask the player how it looks.
- Known gestures and dances from outside the game, such as Gangnam Style, are not there. Mods found online for VISE (VI-Emotes, GTA-6-Emotes) do not run on this ViceHook setup: do not spend a test on them. Download nothing without asking.
- With no clip, move the bones yourself: read example-bone-dance.lua, which works.

## Moving bones
- Hold a nearly still pose first with TASK::PLAY_ENTITY_SCRIPTED_ANIM (rate about 0.002) and block the walking keys while the player types or triggers it.
- Wait until the pose has settled before measuring: compare bone positions every 100 ms until they move less than about 7 mm three times in a row. Characters keep moving for seconds after the animation has started. Measuring too early gave wrong numbers in every try.
- Read positions with ENTITY::GET_ENTITY_BONE_INDEX_BY_NAME (hash of the bone name) and ENTITY::GET_WORLD_POSITION_OF_ENTITY_BONE. Working out bone axes from offsets passed to PED::GET_PED_BONE_COORDS did not work here.
- To find how a bone is turned, move its child bone a little (0.12 m) along each axis, forwards, backwards, forwards, and take the average: leftover movement cancels out. 0.06 m was too small. Try again up to three times.
- ENTITY::GET_ENTITY_HEADING gives radians.
- Do not move or tilt the pelvis, spine or head with bone functions: hair and clothes are simulated separately and come off the body. For a bounce, move the whole character with ENTITY::SET_ENTITY_COORDS_NO_OFFSET and bend the legs so the feet stay on the ground. Arms and legs are safe; wide sleeves may still deform a little.
- Bone changes last one frame: set them every frame with vh.bones, and clear them at the end.

## Starting and stopping
- If the mod freezes, moves or changes a character, undo it in one function used by every way out: normal end, error, character busy or dead, and vh.on_unload. Otherwise a reload leaves the character frozen.
- Give an easy way to stop: the same trigger again, or a movement key.
- Run a long start inside pcall and log the error, and ignore a second trigger while it is starting.

## A word typed on the keyboard
- Use vh.on_key, accept only single letters, and reset when the time runs out or a letter is wrong.
- Letters also move the character: call vh.block_input for the ones in the word, every frame, once two letters match.

## Saving and testing
- Every save reloads the mod in the running game, half-finished changes included. For more than two changes, write the whole file once with write_mod_file instead of many edit_mod_file calls.
- In the test steps say what should appear and after how many seconds, and what the player should not touch meanwhile.
- When the player says "it does not work", compare the log with what they saw before changing code: did the part they judged start at all?
- After the player confirms, remove diagnostic lines in one save, then ask for one last quick try: that version has not been tested.
