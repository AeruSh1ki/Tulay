# TULAY

A first-person Filipino psychological horror prototype set in Purok Spillway, Nagas, Tiwi, Albay.

## Chapter 1

Visit the family for a boodle fight, talk to Johann about Atan and Nine, see the bridge, return home, and sleep through the golden-boat nightmare.

## Open in Unity

1. Open the `TULAY-Unity` folder through Unity Hub using Unity 6 (6000.0).
2. Let Unity import the project. The editor setup script creates `Assets/Chapter1.unity` automatically on first import.
3. If needed, choose **TULAY > Open Chapter 1**.
4. Press **Play**, then **Start chapter**.

## Explore the environment

Choose **TULAY > Open Spillway Environment** or open `Assets/SpillwayEnvironment.unity`.
The scene contains a preview camera, lighting, and an instance of the environment.
Open `Assets/Resources/SpillwayEnvironment.prefab` in Prefab Mode to edit the
layout shared with Chapter 1. Changes made only to the scene instance stay in
the preview scene.

![Spillway aerial preview](Documentation/SpillwayAerial.png)

The Scene view includes colored location labels matching the supplied map.
The village road connects to the elevated highway beside the bridge. The
river includes a gravel bed, a winding channel, and concrete riprap banks.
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
Family house doors have one panel open for walking inside. Door interaction
is not yet implemented.

![Neighborhood house types](Documentation/HouseGallery.png)

The six neighborhood types, left to right, are plank and tin, low tin roof,
raised nipa, raised timber, bamboo and tin, and timber with a concrete base.
The family locations remain in their marked positions.

## Controls

- WASD to move
- Mouse to look
- E to interact and advance dialogue
- Space or click to advance dialogue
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

The dinner and Johann scenes use directed camera shots. Advance dialogue
with E, Space, or click. The dream leads to the golden boat reveal.
Pause to adjust mouse sensitivity, volume, or graphics quality.

## Windows build

Choose **TULAY > Build Windows Chapter 1** in Unity to create
`Builds/Windows/Tulay.exe`. Keep the accompanying data folder beside the
executable. The Windows build requires the Unity Windows build support module.

## Prototype notes

The environment is an editable 3D prefab built from procedural geometry.
Surfaces use generated color and normal maps. The village includes foot
lanes, broadleaf and papaya trees, coconut palms, fences, potted plants,
banana plants and grass.
Its layout approximates the supplied references and is not a surveyed map.
Character animation and the nightmare remain first-pass prototypes. A headless
Windows build smoke test checks interaction sightlines and the cutscene flow.
Visual quality, controls, and performance on low-end hardware still need
manual playtesting.
