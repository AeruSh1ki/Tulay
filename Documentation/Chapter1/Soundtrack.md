# TULAY · Chapter 1 sound

Four notes connect the family table to the river. Listen for A, F, E and D on the picked strings in **PagUwi**. The last note arrives late in **Bulong**. In **Ginto**, a bell plays the same phrase over a wordless choir.

## What to listen for

| Moment | Cue | Playback |
| --- | --- | --- |
| Title and chapter end | Tulay | A bell and low strings. The reprise starts after Mark’s last line. |
| Arrival and family dinner | PagUwi | Twelve bars of plucked strings. The music dips under dialogue. |
| Yard and conversation | Bulong, Kuliglig | Distant harmonics and crickets. The conversation can take as long as the player needs. |
| Johann mentions the missing boys | Anino | A low pulse replaces the plucked rhythm. |
| Mark looks at the bridge | Tingin | The swell falls away before the camera looks back and the three knocks sound. |
| Grandparents’ house | Anino | The same pulse returns, including on checkpoint resume. |
| Bed | Himbing | A slow descent gives way to a quiet bedroom. |
| Stranger and landing | Sugod, Hila | A 0.54-second rush leads into the impact. A heartbeat and creaking boards follow the grab. |
| Ship and wake-up | Ginto, Gising | The bell fades to silence before Mark takes a breath. |

The mix uses a quiet lead-in to the lunge, following the [sound designers’ discussion of tension in Alien: Isolation](https://archive.thesoundarchitect.com/alienisolation/). All instruments, percussion, ambience and effects in these eleven tracks were synthesized for TULAY. No external recordings are required.

## Controls and implementation

Open **Esc → Mga setting**. **Lahat ng tunog** controls the listener. **Musika** controls the themes and short musical cues. **Mga epekto at gulat** controls the lunge, drag, wake-up, ambience and other effects. The master setting is preserved. New defaults are 83% music and 100% effects. The game saves changes when leaving settings or resuming.

[TulayScore.cs](../../Assets/Scripts/TulayScore.cs) crossfades two looping sources and lowers the music to 64% of its current level during dialogue. The five long stereo loops stream. Six short cues load into memory. Pause and inventory freeze gameplay audio while menu clicks remain available. The project uses direct source gains and the existing listener volume. No mixer asset or runtime package was added.

The [rendered audio](../../Assets/Resources/Score) is checked in. To revise a track, edit [the offline score](../../Tools/music/render.py). The renderer uses Python 3, NumPy, SciPy, SoundFile 0.13 or newer, and pyloudnorm. Run `python Tools/music/render.py Ginto` from the project root for the ship cue, or omit the name to rebuild all tracks. Keep the Unity metadata beside the audio.

## Windows checks

A temporary review player with separate preferences captured the stereo mix at 48 kHz on the RX 580. The test advanced the dialogue at a normal pace on Balanced and rapidly on Low. Both runs checked music startup, looping, quiet dialogue transitions, independent mute controls, pause and resume, inventory, pickups, checkpoint music and the sequence through wake-up. The Balanced run also checked the settled dialogue level for each line.

The loudest sample of the lunge landed 17 ms after the close-up marker on Balanced and 5 ms before it on Low. These are measurements of the game mix and camera events. Output devices can add latency. The recorded peak stayed below 0.35 on a scale of 0 to 1 at default volume. The hidden player did not render the settings panel for a screenshot. The label widths fit their allotted space in a Unity font check.

For the audio portion of the Unity visual scorecard, I rated feedback 2/5 before and 4/5 after. The earlier interactions had short sounds, but the key reveals shared the same ambient bed. The camera cuts now have recognizable cues and room for the knocks.

The review used the Unity craft guide’s game-audio and visual-scorecard references, the Unity CLI, and the audio import guide. Unity 6 references included [Audio Clip import settings](https://docs.unity3d.com/6000.0/Documentation/Manual/class-AudioClip.html), [Audio Source](https://docs.unity3d.com/6000.0/Documentation/Manual/class-AudioSource.html), [Audio Listener pause](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioListener-pause.html), [PlayOneShot](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioSource.PlayOneShot.html), [Audio Mixer](https://docs.unity3d.com/6000.0/Documentation/Manual/AudioMixer.html) and [SetFloat](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Audio.AudioMixer.SetFloat.html).
