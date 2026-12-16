# TULAY

A first-person Filipino psychological horror prototype set in Purok Spillway, Nagas, Tiwi, Albay.

## Chapter 1

Start a new game to see Mark step off the bus and the aerial view of Nagas, Spillway in 2017. Press Esc to skip the opening. Follow the map to Lolo and Lola’s house and press E to hear their invitation. Then join the family for dinner at Auntie Bebe’s, talk to Johann about Atan and Nine, see the bridge, return home, and sleep through the golden-boat nightmare.

The opening flyover passes the bridge and tilts up toward the western mountains. At the bus stop, face west to see the village below the highway. Follow the concrete turnoff downhill to the store and basketball court. In Play mode, look for nine vegetable gardens on the former house lots, a striped fruit stand opposite the bus stop, and villagers walking the gravel road. Starting a new game resets the existing chapter checkpoint.

![Supper at Bebe's house](Documentation/Chapter1/Supper.png)

See the [Chapter 1 playtest and screenshots](Documentation/Chapter1/Playtest.md) for the latest village, character, and camera changes.

## Get the latest game project

[Download the latest main branch](https://github.com/AeruSh1ki/Tulay/archive/refs/heads/main.zip) and extract it. Open the outer project folder directly. The nested `TULAY-Chapter1.zip` is a separate project snapshot with the Windows launcher. Existing Windows copies need a fresh build to pick up changes.

## Build and play on Windows

Extract the full project and double-click `Build-and-Play.cmd`. It uses activated Unity 6000.0.60f1 with Windows build support, builds Chapter 1 in the background and launches `Builds/Windows/Tulay.exe`. Close this project in the editor first. Other installations of the game stay untouched.

## Open in Unity

1. In Unity Hub, open the repository folder containing `Assets`, `Packages`, and `ProjectSettings` using Unity 6 (6000.0.60f1).
2. Let Unity import the project. The editor setup script creates `Assets/Chapter1.unity` automatically on first import.
3. If needed, choose **TULAY > Open Chapter 1**.
4. Press **Play**, then **Simulan** or **Ituloy ang laro**.

## Explore the environment

Choose **TULAY > Open Spillway Environment** or open `Assets/SpillwayEnvironment.unity`.
The scene contains a preview camera, lighting, and an instance of the environment.
Open `Assets/Resources/SpillwayEnvironment.prefab` in Prefab Mode to edit the
layout shared with Chapter 1. Changes made only to the scene instance stay in
the preview scene.

Open Chapter 1 in Play mode to see the furnished interiors, family, animated sky, court details and river sequence. These are assembled at runtime. The environment preview shows the underlying village layout.

![Spillway aerial preview](Documentation/SpillwayAerial.png)

The Scene view includes colored location labels matching the supplied map.
The village road connects to the elevated highway beside the bridge. The
river includes a gravel bed, a winding channel, and concrete riprap banks.

In Chapter 1, open the map with **M** and look for **Biladan ng palay**.
Three sets of village-side steps lead onto the raised riprap. Walk up without
jumping and follow the open strip beside the drying rice. Avelino walks near
the eastern stairs. The rice gets covered during rain and at night.
The stairs, handrails and harvest appear in Play mode.
The family house positions follow the marked reference approximately.
The road curves through the village along the latest blue-line reference.
The village has gently rolling ground and a dirt basketball court with a
wooden post, plank backboard, and steel rim.
The expanded layout keeps the houses at their original size while spreading
the village and surrounding landscape. Windows, water drums, laundry, yard
plants, foraging hens and butterflies add detail around the neighborhood.

![Dirt basketball court](Documentation/DirtCourt.png)

See the [village entrance](Documentation/VillageEntrance.png),
[Bebe's gray house](Documentation/BebeGray.png),
[Netnet's house](Documentation/NetnetHouse.png), and
[Lolo Santor and Lola Puring's house](Documentation/LolaHouse.png).
In Chapter 1, aim at a wooden family-house door and press E or click to swing it.
Step back if you are in its way. Look at the sari-sari store counter along the
main road and press E to read the sign. The power poles and streetlights follow
the road toward the raised bridge.

![Neighborhood house types](Documentation/HouseGallery.png)

The six neighborhood types, left to right, are plank and tin, low tin roof,
raised nipa, raised timber, bamboo and tin, and timber with a concrete base.
The family locations remain in their marked positions.

## Lolo’s bicycle

Look for the teal bicycle just outside the grandparents’ front porch. Look at the bicycle and press **E** to ride. Pedal with **W**, steer with **A/D** or the mouse, hold **Left Shift** to ride faster and brake with **S** or **Space**. Press **E** to park and step off before talking or opening a door. Leave room beside the bike. **M** shows its parked location as *Bisikleta*. Reloading Chapter 1 returns it to the grandparents’ yard.

## Controls

- WASD to move
- Space to jump while walking, running or standing on the ground
- Mouse to look
- E to interact and advance dialogue
- Space near the dinner table to join the meal, even if someone is between you and the food
- Space or click during dialogue to advance
- M to open the village map, M or Escape to return
- Tab or I to inspect the bag
- F to switch the flashlight on or off at night
- Left Shift to run
- Escape to pause

Look at the meal, Johann, or the bed and press E or click when the interaction
prompt appears. The objective display gives a direction and distance.
Look at a family member or a neighbor to start a short character scene.
Advance the dialogue with E, Space, or click.
Press F at night to toggle Mark's flashlight. Chapter 1 saves progress at
story checkpoints. Use **Ituloy ang laro** on the title screen to resume.
The pause menu can return to the title screen and freezes the scene and audio.
Press Tab or I to open Mark's backpack. Select an item to inspect it.
The flashlight can also be toggled from the bag at night. Look at the
photograph on Bebe's porch and the folded letter near the bed to collect them.
Collected items are saved with the chapter and reset when starting a new game.

The two clues change what Mark says during the chapter. Both are optional.
The dinner and Johann scenes use directed camera shots. The bridge looks back
toward the house before Mark returns to his grandparents.
Pause to adjust mouse sensitivity, volume, or graphics quality.

## Windows build

Choose **TULAY > Build Windows Chapter 1** in Unity to create
`Builds/Windows/Tulay.exe`. Keep the accompanying data folder beside the
executable. The Windows build requires the Unity Windows build support module.
Build from the current checkout. In Chapter 1, look for “Space   Talon” on the title screen to confirm you have the jump controls. The new banana groves and river current load during Play mode.

## Prototype notes

The environment is an editable 3D prefab built from procedural geometry.
Surfaces use generated color and normal maps. The village includes foot
lanes, broadleaf and papaya trees, coconut palms, fences, potted plants,
banana plants and grass.
Its layout approximates the supplied references and is not a surveyed map.
Character movements use short idle animations and procedural poses. Dialogue is
subtitled. Performance on low-end integrated graphics still needs hardware testing.
