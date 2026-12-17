# Splitting TulayGame

[Baseline dependency map](GameDependencies.md). Keep TulayGame as the MonoBehaviour that wires services, forwards Unity callbacks and starts coroutines. Pass state snapshots and typed events across boundaries. Keep scene objects, transforms and the Unity clock out of persistence.

## Public contracts and migration sequence

Each row is one proposed commit. Only the first extraction is in this change. Signatures after the first row are proposals. Shared types such as Stage, ItemId and ObjectiveId will move out of private nested declarations with their first consumer. Use a ChapterLayout ScriptableObject for authored spawn points and a dialogue catalogue for localized strings when their owning concerns move.

|Order and class|Public API|Call site before → after|Files to change in addition to the new class|Manual checks|
|---|---|---|---|---|
|1 SaveSystem| `SaveSystem(string directory, int trailLength, Action<string> warn)` · `Progress Load(Func<Progress> legacy)` · `bool TrySave(Progress progress)`| `PlayerPrefs.SetInt(CheckpointKey,value)` → `saves.TrySave(new Progress(value,nightTrailStep))`|TulayCheckpoint, TulayGame, TulayArrival, TulayCinematics, TulayInterface|Follow the save checklist below.|
|2 InventorySystem| `bool Owns(ItemId id)` · `bool Collect(ItemId id)` · `void Restore(int mask)` · `int Mask { get; }`| `Owns(3)` → `inventory.Owns(ItemId.Photo)`|TulayInventory, TulayCheckpoint, TulayGame, TulayCinematics, TulayInterface|Pick up photo and note, resume, verify dialogue and new-game reset.|
|3 AudioManager| `void PlayTheme(Sound track,float fade)` · `void Cue(Sound sound)` · `void SetMix(float music,float effects)`| `Theme(Sound.Anino,2.15f)` → `audioManager.PlayTheme(Sound.Anino,2.15f)`|TulayScore, TulayGame, TulayAtmosphere, TulayInterface, music callers|Change volume, pause, enter dinner, listen for crossfade and knocks.|
|4 GameStateMachine| `Stage Current { get; }` · `bool TryEnter(Stage next)` · `void Restore(Stage saved)`| `stage=Stage.Meal` → `state.TryEnter(Stage.Meal)`|TulayGame, TulayArrival, TulayCinematics, TulayCheckpoint, stage readers|Try dinner early, resume each stage, finish the nightmare.|
|5 ObjectiveSystem| `Objective Current { get; }` · `void Set(ObjectiveId id,Vector3 point)` · `void Complete(ObjectiveId id)`| `ChapterTwoObjective(point,text)` → `objectives.Set(id,point)`|TulayNavigation, TulayNightTrail, TulayFamilyRooms, TulayChapterTwo, TulayInterface|Compare map and HUD inside and outside, complete three clues.|
|6 InteractionSystem| `bool LookingAt(Collider target,float range)` · `bool TryUse(InteractionInput input)`| `LookingAt(bedTarget,3.5f)` → `interactions.LookingAt(bedTarget,3.5f)`|TulayGame, TulayStreet, TulayOpenHomes, TulayConversations, TulayInventory, TulayBicycle, TulayChapterTwo|Check occlusion, adjacent interactions, both doors, dismount and Space at dinner.|
|7 DialogueSystem| `IEnumerator Speak(SpeakerId speaker,string line)` · `void Advance()` · `bool Busy { get; }`| `SpokenLine("Mark",line)` → `dialogueSystem.Speak(SpeakerId.Mark,line)`|TulayConversations, TulayCinematics, dialogue callers, TulayInterface|Test greeting, optional lines, input lock, moving speaker and release.|
|8 CinematicDirector| `IEnumerator Play(SequenceId id)` · `void Skip()` · `bool Playing { get; }`| `StartCoroutine(Arrival())` → `StartCoroutine(director.Play(SequenceId.Arrival))`|TulayArrival, TulayCinematics, TulayGoldenBoat, TulayGame, TulayCheckpoint|Skip bus intro, verify camera, controls and fade after each cut.|
|9 ChapterManager| `IEnumerator Begin(ChapterId chapter,bool resume)` · `IEnumerator EnterRoom(Interior room)` · `IEnumerator ExitRoom()`| `BeginChapter(resume)` → `StartCoroutine(chapters.Begin(ChapterId.One,resume))`|TulayCheckpoint, TulayChapterTwo, TulayFamilyRooms, TulayInterface, TulayGame|Play both chapters, revisit houses, restart at title, verify unlock.|
|10 UIController| `void Draw(HudSnapshot model)` · `event Action<MenuCommand> Selected`| `DrawHud()` → `ui.Draw(snapshot)`|TulayInterface, TulayNavigation, TulayInventory, TulayGame|Check title, pause, dialogue, focus, inventory, map and end screen at two resolutions.|

## Save boundary

Before, BeginChapter read two PlayerPrefs keys and wrote them separately. After, the title reads cached Progress. BeginChapter owns placing Mark and restoring the trail. SaveSystem writes one snapshot at each checkpoint and clue. The legacy loader runs only when there is no JSON or backup. Inventory, settings and Chapter 2 unlock keep their existing stores.

The chapter1.json file lives under Application.persistentDataPath. Schema 1 requires schemaVersion, checkpoint and nightTrailStep. Preserve numeric IDs 0 cleared, 1 legacy dinner, 2 Johann, 3 home, 4 arrival and 5 invited. Only home accepts nonzero clue progress. Keep a previous valid .bak and stage writes in .tmp. Reject future schema writes. Never silently downgrade a newer save.

## Before merging each extraction

Run a clean Unity 6000.0.60f1 compile and play Chapter 1 from bus to credits. Repeat the relevant row above. Stop on any regression and revert the individual extraction before continuing.

- Back up persistent data first. Start with no progress. Skip the bus on one run and watch it on another.
- Restart after arrival, invitation and dinner. Verify the porch, dinner objective and Johann at night. Load old checkpoint 1 as well.
- Resume at the bridge aftermath and after each of the three clues. Check that the bed unlocks only after the last clue.
- Keep the photo and note through resume. Finish the nightmare, check that Continue clears, and enter Chapter 2.
- Import an old PlayerPrefs save once. In a disposable profile truncate the primary, then both files. Check backup recovery and clean start. Try a newer schema and verify its bytes survive.
- Check that an unwritable directory reports failure and the HUD never claims a successful save.
