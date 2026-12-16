# TULAY · Pag-uwi

## Playing the chapter

1. Choose **Simulan**. Look to the left on Tita Bebe’s porch for the photograph. Press **E** to pick it up and **Tab** to inspect it.
2. Walk inside. Point at a relative and press **E** to talk. **Space** joins the meal when you’re near the table, even with a relative in the way.
3. After dinner, talk to Johann outside. Mark’s reply changes if he has the photo. Watch the bridge and listen for the knocks.
4. At the grandparents’ house, use the open side of the double doors. The folded note by the pillow changes Mark’s thoughts before he sleeps. Look at the bed and press **E** to finish the night.

![The dinner table with both interaction choices](Supper.png)

[Lola Puring](Puring.png) · [Johann in the yard](Johann.png) · [Mark’s bag](Bag.png) · [Village court at dusk](Court.png) · [Nagas Bridge](Bridge.png) · [Golden boat spoiler](Boat.png)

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

The hidden player provided camera renders only. The balanced run also captured the interface from the visible window. The separate Windows build opened to the title screen after removing the review scripts. Its 134 files total 112.07 MiB. The build command is **TULAY > Build Windows Chapter 1**.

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

The review used the Unity craft, scene lighting, character motion and IMGUI guides. The interface uses Unity 6 [IMGUI controls](https://docs.unity3d.com/6000.0/Documentation/Manual/gui-Controls.html), [fixed layout](https://docs.unity3d.com/6000.0/Documentation/Manual/gui-Layout.html) and [custom styles](https://docs.unity3d.com/6000.0/Documentation/Manual/gui-Customization.html).
