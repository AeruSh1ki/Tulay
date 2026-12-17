# TULAY Story Bible

This document separates shipped canon from future ideas. Every item labelled **PROPOSED** is not game canon and requires approval.

## 1. Canon summary

### Chapter 1 — Pag-uwi

1. Mark returns from Manila to Nagas Spillway in 2017 and reaches his grandparents, Lolo Santor and Lola Puring (README.md; TulayArrival.cs; TulayCheckpoint.cs).
2. The family gathers at Tita Bebe's house for dinner. Mark can collect a photograph and a folded note (TulayInventory.cs; TulaySupper.cs; Documentation/Chapter1/Playtest.md).
3. Johann tells Mark that Atan and Nine are missing. Mark looks toward the bridge; the three knocks and the river motif begin (TulayConversations.cs; TulayCinematics.cs; Documentation/Chapter1/Soundtrack.md).
4. Mark returns to the grandparents' house and sleeps. The nightmare shows a river stranger, a golden boat, the grab, and Mark waking beside the bed (TulayCinematics.cs; TulayGoldenShip.cs; TulayRiverStranger.cs; Documentation/Chapter1/Playtest.md).
5. Chapter 1 ends by clearing its checkpoint and exposing KABANATA II after the chapter is unlocked (TulayGame.cs; TulayInterface.cs; TulayCheckpoint.cs).

### Chapter 2

1. The KABANATA II start always begins in the grandparents' interior (TulayChapterTwo.cs:223-242).
2. Mark reads Lolo's note: “2:17 — Sunduin si Atan,” then must leave (TulayChapterTwo.cs:333-337).
3. At Boby's posting, names have been erased; Johann and Nine direct Mark toward the rice-drying slabs (TulayChapterTwo.cs:338-351).
4. Nine appears, knocks three times, a voice says the key is held, and Lolo is seen by the river; the golden boat appears (TulayChapterTwo.cs:352-368; TulayGoldenShip.cs).
5. Mark boards the boat and reads the passenger ledger. Nine is “Nakauwi,” Atan “Naiwan,” and Mark “Nakauwi” (TulayChapterTwo.cs:369-383).
6. The ledger reveals Johann as “Naiwan”; Nine takes the book to find them (TulayChapterTwo.cs:384-388).
7. Lolo sends Mark home to tell Puring about coffee (TulayChapterTwo.cs:389-400).
8. At Bebe's house, Nine says Atan is asleep; younger Mark appears. Lola says, “Kaninang umaga lang kita sinundo, Mark” (TulayChapterTwo.cs:401-415).
9. Lolo asks for Mark's full name; the chapter ends on the existing Wakas ng Kabanata II screen and returns to the title (TulayChapterTwo.cs:416-425; TulayInterface.cs).

## 2. Open questions in canon

These are unresolved in the shipped game. The recommendations below are **APPROVED** story decisions for future writing.

### What is the golden boat?

- **PROPOSED A — A river-bound memory vessel.** Pros: matches the time-slip and passenger ledger; keeps the supernatural intimate. Cons: less literal folklore explanation.
- **PROPOSED B — A ferryman's vessel that crosses memory and water.** Pros: gives the stranger a clear function. Cons: risks over-explaining the mystery.
- **APPROVED — Recommended A.** Keep the boat's rules experiential rather than encyclopedic.

### What is the bridge?

- **PROPOSED A — A boundary where names can cross.** Pros: pays off the title and repeated bridge gaze. Cons: abstract.
- **PROPOSED B — A damaged crossing built over an older river path.** Pros: ties the real spillway to history. Cons: makes the supernatural less central.
- **APPROVED — Recommended A, with the physical bridge remaining real.**

### What does the ledger do?

- **PROPOSED A — It records whether a person returned or was retained.** Pros: directly matches “Nakauwi/Naiwan.” Cons: requires careful rules.
- **PROPOSED B — It is only a witness; the names erase themselves when memory rejects them.** Pros: preserves ambiguity. Cons: less mechanically actionable.
- **APPROVED — Recommended B until later chapters establish a cost.**

### Why do names erase?

- **PROPOSED A — The living world forgets those claimed by the river.** Pros: reinforces missing-child horror. Cons: emotionally bleak.
- **PROPOSED B — The ledger erases names when someone answers the river's call.** Pros: gives players a danger they can understand. Cons: risks implying victim blame.
- **APPROVED — Recommended A.**

### Why was Mark “taken first”?

- **PROPOSED A — Mark crossed the boundary as a child and was returned incomplete.** Pros: explains the nightmare and time-slip. Cons: requires reliable flashback rules.
- **PROPOSED B — Mark was the first name the stranger tried, but someone else interrupted.** Pros: preserves agency and uncertainty. Cons: needs a future reveal.
- **APPROVED — Recommended B.**

### What does Mark owe?

- **PROPOSED A — A promise made at the bridge that he no longer remembers.** Pros: connects memory, debt, and the four-note phrase. Cons: can feel retroactive.
- **PROPOSED B — Nothing supernatural; he owes his family the truth about what he saw.** Pros: grounded and character-led. Cons: less mythic.
- **APPROVED — Recommended B first, with A as a later possibility.**

### What does Lolo know?

- **PROPOSED A — He remembers previous crossings and protects the family by omission.** Pros: explains keys, notes, and caution. Cons: makes him morally compromised.
- **PROPOSED B — He only knows the local warnings and has never seen the boat.** Pros: keeps him human. Cons: reduces his mystery.
- **APPROVED — Recommended A, revealed gradually.**

### Rejected options (for continuity)

The unselected alternatives remain reference-only: a literal ferryman vessel; a bridge whose main meaning is only its older construction; a ledger that mechanically erases names; names erased only after answering; Mark being interrupted as the first attempted victim; a supernatural promise as Mark's sole debt; and Lolo knowing only local warnings. These are not the approved direction unless explicitly revisited.

## 3. Character arcs

- **Mark:** Built: returning grandson, photo/letter holder, nightmare survivor, name requested by Lolo. Missing: an active choice about answering or refusing the river.
- **Atan:** Built: missing boy, ledger “Naiwan,” seen in the Bebe time-slip. Missing: his own perspective and the reason he was left.
- **Nine:** Built: missing/returned entry, appears in Chapter 2, carries the ledger onward. Missing: whether he is alive, remembered, or displaced.
- **Lolo Santor:** Built: family elder, note author, river presence, coffee message. Missing: the extent and cost of his knowledge.
- **Lola Puring:** Built: grandmother, one working eye, warning voice, time-slip witness. Missing: why she remembers a different morning.
- **Tita Bebe:** Built: teacher, host of dinner, safer home. Missing: her role in protecting or documenting the children.
- **Johann:** Built: Mark's cousin and first rumor source; ledger marks him “Naiwan.” Missing: his current location and whether the ledger predicts or records.
- **River stranger:** Built: nightmare grabber, skull-like face, mantle, gold clasp, golden ship association (TulayRiverStranger.cs; Chapter1 Playtest). Missing: name, motive, and limits.

## 4. **PROPOSED** Chapters 3–6 outline

These four chapters are a proposed 3–4 hour continuation. Each has a distinct core beat and a distinct scare language; existing interaction, inventory, objectives, bicycle, flashlight, and map systems are reused rather than replaced.

### Chapter 3 — The Names Underwater
- Location: **PROPOSED** spillway banks, bridge underside, rice slabs.
- Core gameplay beat: **PROPOSED** hide-and-listen investigation.
- Goal: **PROPOSED** find the erased names without answering the river.
- Puzzle: **PROPOSED** use the map to reach three marked viewing points, use the flashlight only for brief inspection, then hide behind the riprap and listen for three knocks before photographing the matching mark.
- Scare: **PROPOSED** directional whispers and a knock pattern that moves around the hiding place (audio scare only).
- Reveal: **PROPOSED** the ledger records returns, not deaths.
- End beat: **PROPOSED** Mark's name appears faintly beneath Johann's, but the player can leave without speaking.

### Chapter 4 — The House That Remembers
- Location: **PROPOSED** Bebe's house and grandparents' house during overlapping mornings.
- Core gameplay beat: **PROPOSED** fair stealth/chase through familiar rooms.
- Goal: **PROPOSED** identify which family memory is current and recover a misplaced photograph.
- Puzzle: **PROPOSED** compare the photo, note, and three room objects with the objective list; when the pursuer begins a predictable route, use the map to choose a safe exit and hide in a room whose door can be closed.
- Scare: **PROPOSED** a clearly telegraphed, avoidable room-to-room pursuit (chase scare only).
- Reveal: **PROPOSED** Lola's “morning” is a displaced memory and the family has been repeating one missing moment.
- End beat: **PROPOSED** the teal bicycle is found at the bridge with wet tires.

### Chapter 5 — The Ferryman's Ledger
- Location: **PROPOSED** river landing, golden boat cabin, and the bicycle route between them.
- Core gameplay beat: **PROPOSED** inventory-and-objective deduction.
- Goal: **PROPOSED** return the ledger without reading Mark's erased line aloud.
- Puzzle: **PROPOSED** combine the note marked 2:17, the photo, and the four-note phrase in the objective order; ride the bicycle to collect the final clue, then place the ledger at the marked landing.
- Scare: **PROPOSED** the stranger appears only in water and window reflections (reflection scare only).
- Reveal: **PROPOSED** Lolo once made the same choice Mark now faces.
- End beat: **PROPOSED** Atan answers from below the boat, confirming that a name can be retained without being dead.

### Chapter 6 — The Crossing
- Location: **PROPOSED** grandparents' house, bridge, spillway, and final crossing at dawn.
- Core gameplay beat: **PROPOSED** a timed route and an explicit final choice.
- Goal: **PROPOSED** reach the final crossing before 2:17 ends and decide whether to speak the called name.
- Puzzle: **PROPOSED** read the map, mount the bicycle, use the flashlight at two dark landmarks, and follow the objective markers in a timed route; the inventory must contain the photo and ledger clue, but no new combat system is needed.
- Scare: **PROPOSED** the world briefly freezes while the river continues moving (environmental time-stop scare only).
- Reveal: **PROPOSED** the river can return memories, but not without a keeper; Mark chooses whether to become that keeper or refuse the call.
- Resolution: **PROPOSED** speaking the called name leads to the approved tragic ending; refusing it leads to the approved earned ending. Both resolve the Chapter 1–2 questions and return to the title flow; there is no Chapter 3-availability cliffhanger here.

## 5. **APPROVED** endings

- **APPROVED — Earned:** Mark refuses to answer, preserves the names, and tells the family what he saw.
- **APPROVED — Tragic:** Mark answers to bring Atan back, and his own name is added to the ledger.
- **APPROVED deciding choice:** whether Mark speaks the called name at the final crossing.

## 6. Motifs and **PROPOSED** payoffs

- Four-note phrase (A–F–E–D): already links family table and river music; **PROPOSED** becomes the safe recognition signal.
- Knocks in threes: already used in Chapter 1/2; **PROPOSED** three knocks mean the river is near, not that a person is safe.
- Golden clasp: already echoes stranger and ship trim; **PROPOSED** identifies the current keeper.
- Teal bicycle: already belongs to Lolo and is rideable; **PROPOSED** becomes evidence of a displaced journey.
- Rice drying slabs: already host the river sighting; **PROPOSED** become a place where wet footprints stop.
- 2:17: already appears in Lolo's note; **PROPOSED** marks the repeating minute of a crossing.
- Ledger: already records Nakauwi/Naiwan; **PROPOSED** becomes a moral record, not an objective truth.

## 7. Bikol language flavor

These are optional and **PROPOSED**. Native-speaker review is recommended before use.

- “Marhay na banggi.” — “Good evening.” **CHECK WITH NATIVE SPEAKER.**
No existing dialogue is changed by this document.

## 8. Sensitivity flags

The project uses a real place reference and a missing-children theme. Names/likenesses found include Mark, Lolo Santor, Lola Puring, Bebe, Netnet, Sho, Padang, Johann, Ivan, Cynna, Daniel, David, Danica, Atan, Nine, Boby, Mang Isko, Avelino, Junior, Johnpaul, Anono, Shat, Baltik, Tiya Sora, Tiyo Erning, Tiya Erlina Avelino, Belinda, Jerson, Jbert, Mica, Mayet, Vanessa, Andre, Gemma, Erna, Katsoy, Junior, Jolo Belen, Joko Kading, Tiya Annie, Ate Aryan, Tiyo Yhe, and characters in `TulayResidentLooks.cs`, `TulayConversations.cs`, `TulayChapterTwo.cs`, `Documentation/CharacterConcepts/README.md`, and the README. The location is Purok Spillway, Nagas, Tiwi, Albay (`README.md`; `TulayWorld.cs`; documentation images).

**PROPOSED** alternatives: fictionalize the purok name, use composite family names, and obtain consent for any recognizable likeness. Do not change names in this document or code automatically. Add a content warning for missing children, drowning/river peril, grief, and frightening imagery before Chapter 1.

## 9. **PROPOSED** Chapter 3 build brief

- Reuse InteractionSystem query/execute and existing prompt priorities.
- Add objective entries using the existing objective/HUD path.
- Reuse InventorySystem for photo, note, ledger, and key-like clues.
- Add SaveSystem checkpoints without changing Chapter 1 checkpoint semantics; extend schema only with migration tests.
- Reuse existing cinematic/dialogue coroutines, river/boat assets, map, interiors, and title-state flow.
- Add pure NUnit tests for objective transitions, completion flags, and checkpoint preservation before Unity playtesting.

## 10. Pre-release checklist

- Obtain permission for every real person or rename that person before release (see the names and likeness list in section 8).
- Decide whether “Purok Spillway, Nagas, Tiwi, Albay” should be renamed or used with explicit permission.
- Add an on-screen content warning covering missing children, river/drowning peril, grief, and frightening imagery.
- Do not change any names in code or this bible until the permission/fictionalization decision is recorded.

## 11. Chapter 3 build brief — **APPROVED**

This brief is approved for implementation planning. It describes the intended Chapter 3 work; it does not imply that every required system already exists.

### Objectives

1. Leave Bebe's house after the time-slip and follow the younger Mark's wet footprints to the grandparents' yard.
2. Ask Lolo why he requested Mark's full name, then use the map to locate the same three-knock sound beyond the rice-drying slabs.
3. Reach the slabs and hide-and-listen through the three-knock sequence without answering.
4. Photograph the newly revealed mark and compare it with the existing note and ledger clue.
5. Return to the grandparents' house by bicycle and report what the mark changed.
6. Follow the flashlight route to the bridge underside and inspect the boundary mark.
7. Reach the chapter-end marker and leave the called name unspoken.

### Locations and interactions

- Grandparents' yard and house: conversation with Lolo, note/ledger inspection, and the opening wet-footprint clue.
- Village paths and rice slabs: map navigation, flashlight inspection, hide-and-listen trigger.
- Riprap/bridge underside: pickup/photo interaction, three-knock audio event, conversation with the available family witness.
- Bicycle route: mount, ride, dismount; no new vehicle system.

### Inventory, checkpoints, and tests

- Inventory items: existing photograph and folded note, plus the **APPROVED** wet ledger fragment as a read-only clue item.
- Checkpoints: before the posting objective, after the three-knock listening beat, before the bridge route, and at the chapter-end marker. Chapter 1 checkpoint semantics remain untouched.
- Pure NUnit tests: objective order rejects out-of-order completion; hide-and-listen requires the correct three knocks; photo/note possession gates the bridge clue; bicycle route completion persists; reload returns to each checkpoint; inventory-only saves do not change the checkpoint; leaving the called name unspoken selects the earned branch.
- Unity manual tests: load Chapter 3 from its entry point, perform every objective in order, quit/reload at each checkpoint, verify prompts and flashlight/map behavior, and confirm no Chapter 1 save or Chapter 2 completion flag is overwritten.

### New systems required

The following are required but do **not** exist in the current codebase and must be built before the approved flow can be implemented:

- **HideSystem:** enter and exit a hiding spot, plus a hidden-and-listening state. While hidden, movement is locked, the flashlight is off, and Esc/pause remain available.
- **Photograph interaction:** an interactable that aims at the mark, captures the appropriate photo, and persists the taken-photo flag.
- **Inventory expansion:** the current inventory is capped at five items; SaveSystem validation rejects mask bits above 31. Chapter 3 needs room for at least twelve items and the wet ledger fragment.
- **Chapter 4 pursuer:** design only for now; no pursuer AI, chase controller, or NavMesh exists yet. It is not part of Chapter 3 implementation.

The current code also has no photograph interaction and no hide state, so those steps cannot be playtested until their dedicated systems are delivered. The existing interaction, objective, bicycle, flashlight, map, and save infrastructure is the reusable foundation.
