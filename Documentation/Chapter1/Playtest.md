# TULAY · Pag-uwi

## Playing the chapter

1. Choose **Simulan**. Look to the left on Tita Bebe’s porch for the photograph. Press **E** to pick it up and **Tab** to inspect it.
2. Walk inside. Point at a relative and press **E** to talk. **Space** joins the meal when you’re near the table, even with a relative in the way.
3. After dinner, talk to Johann outside. Mark’s reply changes if he has the photo. Watch the bridge and listen for the knocks.
4. At the grandparents’ house, use the open side of the double doors. The folded note by the pillow changes Mark’s thoughts before he sleeps. Look at the bed and press **E** to finish the night.

Press **Esc** and open **Mga setting** to adjust **Lahat ng tunog** (master), **Musika** (score) or **Mga epekto at gulat** (effects including the scare). [Music, cue timing and audio tests](Soundtrack.md)

![The dinner table with both interaction choices](Supper.png)

[Lola Puring](Puring.png) · [Johann in the yard](Johann.png) · [Mark’s bag](Bag.png) · [Village court at dusk](Court.png) · [Nagas Bridge](Bridge.png)

## Nightmare preview · spoilers

[The stranger](Stranger.png) · [The landing](Landing.png) · [The golden ship](Boat.png) · [View from the bow](Bow.png)

The first three frames come from the Chapter 1 story camera. The bow view uses a separate inspection angle. All four are Unity player renders without the interface or letterbox bars.

Mark’s false awakening starts beside the same blanket and bedside lamp he saw before sleep. The stranger uses Mark’s arm rig for the grab. His head is a separate mesh with recessed eyes and a moving jaw. The gold clasp on his collar echoes the trim on the ship.

The ship has two masts, eleven wind-driven sails, a swan figurehead and a raised stern gallery. Unity builds the four ship meshes during the fade to black. The water distorts one reflection captured at the start of the dream. Low uses 256 × 128 and Balanced uses 512 × 256. The ship and face use 26,370 and 24,400 triangles respectively.

## Windows playtest

Unity 6000.0.60f1, Windows x64, Direct3D 11, Radeon RX 580 2048SP, 1024 × 576.

The review player used a separate save profile. A temporary script moved the controller through both doorways, positioned the camera at interaction points, checked sightlines, and advanced the dialogue sequences automatically. The script jumped between test positions. Walking the full route with a mouse and keyboard remains a manual check.

| Check | Low graphics | Balanced graphics |
| --- | --- | --- |
| Starting inventory, photo and note within reach | Passed | Passed |
| Table shortcut and a separate conversation with Lola | Passed | Passed |
| Dinner, conversation with Johann and bridge views | Passed | Passed |
| Resume at the yard and the grandparents’ house | Passed | Passed |
| Save and reload items | Passed without the clues | Passed with both clues |
| Bed, dream, boat, wake and chapter end | Passed | Passed |
| Menu, subtitles, crosshair and bag | Title viewed separately | Verified in the visible player |

The earlier chapter review also captured the interface in a visible Balanced window. The build command is **TULAY > Build Windows Chapter 1**.

After replacing the boat and the stranger, a separate automated test started at the bed in both modes. It checked the bed sightline, ran the nightmare at normal speed, captured the lunge, grab, ship and wake-up, and verified that the checkpoint cleared, the camera and sky returned to normal, and the dream objects and reflection were released. A 4:3 camera check on Low kept both masts and the bowsprit in frame.

Both graphics settings ran on the same dedicated GPU. Integrated graphics, a low-memory machine and sustained gameplay frame rates remain untested.

## Visual review

These are subjective scores out of five using the Unity visual scorecard. The baseline interface ratings use the earlier layout and controls in source. The revised ratings use the visible playtest.

| Area | Before | After | Observation |
| --- | --- | --- | --- |
| Palette | 2 | 4 | Amber house lights and cooler river shadows separate the two parts of the night. |
| Style | 2 | 3 | The face textures blend at the jaw. Hair and shoulders still show their low-poly construction. |
| Lighting | 2 | 4 | The hanging lamp, bedside lamp and moon give each location a focal point. |
| Silhouette | 2 | 3 | Seated poses, hair and Mark’s pack distinguish characters. Neighbors still share family rigs. |
| Interface | 2 | 4 | The title art, brass controls, subtitles and bag use a consistent layout. |
| Feedback | 2 | 4 | The centered reticle, pickup notice, item slots and meal shortcut show available actions. |

For the nightmare alone, I rated the new silhouette 4/5, up from 2/5 for the open boat and featureless figure. The curved neck of the swan and the stranger’s eye sockets read even in the smaller frame. I rated lighting 4/5, up from 2/5. The lantern reflections separate the dark hull from the river, though the reflection does not track each movement of the cloth.

The review used the Unity craft, scene lighting, character motion and IMGUI guides. The interface uses Unity 6 [IMGUI controls](https://docs.unity3d.com/6000.0/Documentation/Manual/gui-Controls.html), [fixed layout](https://docs.unity3d.com/6000.0/Documentation/Manual/gui-Layout.html) and [custom styles](https://docs.unity3d.com/6000.0/Documentation/Manual/gui-Customization.html).
