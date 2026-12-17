# TulayGame dependencies at 647ce67

Baseline before the save extraction. Roslyn scanned every script and grouped direct references by partial file. Each section lists members defined there and references to other parts of TulayGame. Properties count as state. Methods include coroutine and callback references. References inside the same file, inherited Unity APIs, nested type internals and runtime dispatch are outside the cross-file lists. Unity assemblies were unavailable, so unresolved calls use candidate symbols where possible. TulayBackpack is a separate static helper invoked by TulayGame.Start.

## TulayArrival.cs

- **Defines state** — ArrivalSave, InvitationSave, arrivalPoint, hosts, welcomeTarget, locationOpacity, arriving, flying
- **Defines methods** — ProvincialBus, Arrival, PrepareWelcome, Invitation
- **Uses TulayChapterTwo.cs** — CloseChapterInterior()
- **Uses TulayCheckpoint.cs** — SaveCheckpoint()
- **Uses TulayCinematics.cs** — Frame(), SpokenLine()
- **Uses TulayConversations.cs** — conversations
- **Uses TulayGame.cs** — cam, cinematic, fade, Fade(), Grandparents, InteractionTarget(), markActor, performance, Place(), prompt, stage, wardrobe
- **Uses TulayStreet.cs** — HighwayY, PaintedSign()
- **Uses TulayTraffic.cs** — Crossing

## TulayAtmosphere.cs

- **Defines state** — flashlight, riverAudio, distantAudio, riverClip, knockClip, flashlightOn, nextUnease, atmosphereRandom
- **Defines methods** — SetupAtmosphere, AtmosphereClip, UpdateAtmosphere, LateUpdate, OnDestroy
- **Uses TulayArrival.cs** — arriving
- **Uses TulayChapterTwo.cs** — chapterTwo, interiorScene
- **Uses TulayConversations.cs** — conversationPartner, MoveNeighbors()
- **Uses TulayCulvert.cs** — BuildCulvert(), runoff, UpdateDrainage()
- **Uses TulayDailyLife.cs** — ClearHaunting(), rain, rainMaterial
- **Uses TulayGame.cs** — ambience, ApplyLightingProfile(), cinematic, Cue(), cueClip, night, paused, player, runtimeSky, stage, stepClip, strangerSkin, talking, view, wardrobe
- **Uses TulayGoldenBoat.cs** — DisposeShip(), Drift()
- **Uses TulayInterface.cs** — serif, vignette
- **Uses TulayInteriors.cs** — canopy, highlands, treeBark
- **Uses TulayInventory.cs** — DisposeInventory()
- **Uses TulayNavigation.cs** — arrow
- **Uses TulayPlanting.cs** — foliageGrain
- **Uses TulayScore.cs** — UpdateScore()
- **Uses TulayStreet.cs** — shopInk
- **Uses TulayTraffic.cs** — UpdateTraffic()
- **Uses TulayVillageDecor.cs** — windowGlass

## TulayBicycle.cs

- **Defines state** — BikeRadius, BikeAxle, bicycle, frontFork, frontWheel, rearWheel, crank, kickstand, bicycleTarget, motorcycle, motorcycleTarget, ridingMotorcycle, riding, bicycleSpeed, steering, bikeGrade, bikeSpace
- **Defines methods** — ParkAtGrandparents, BikeGround, BikeSpaceClear, FitBicycle, BikeNotice, OfferBicycle, StepOffBicycle, RideBicycle, AddMotorcycleBody
- **Uses TulayBicycleModel.cs** — BuildBicycle()
- **Uses TulayGame.cs** — controller, Cue(), Grandparents, interactionHits, LookingAt(), MoveMark(), offerMeal, pitch, Place(), player, prompt, view, wardrobe, yaw
- **Uses TulayInventory.cs** — itemNotice, itemNoticeUntil

## TulayBicycleModel.cs

- **Defines methods** — BuildBicycle
- **Uses TulayBicycle.cs** — bicycle, BikeAxle, BikeRadius, crank, frontFork, frontWheel, kickstand, rearWheel
- **Uses TulayGame.cs** — wardrobe

## TulayChapterTwo.cs

- **Defines state** — ChapterTwoUnlocked, chapterTwo, chapterTwoEnded, chapterTwoActors, chapterTwoStep, chapterTwoTarget, chapterTwoGoal, room, interiorScene, interiorRoot, youngerMark, suspendedExterior, exteriorFarClip, RoomOrigin, BankLanding, BobysWindow, GrandparentsPorch, BebePorch, DoorInside, TravelTarget
- **Defines methods** — OpenChapterInterior, ChapterTwoActor, ClearChapterTwoActors, CloseChapterInterior, ChapterTwoObjective, StartChapterTwo, UpdateChapterTwo, HousePressed, HandleHouseReturn, ChangeHouse, AdvanceChapterTwo
- **Uses TulayAtmosphere.cs** — flashlightOn, knockClip
- **Uses TulayCheckpoint.cs** — SetPaused()
- **Uses TulayCinematics.cs** — SpokenLine()
- **Uses TulayDailyLife.cs** — SetDark(), villageHour
- **Uses TulayFamilyRooms.cs** — FurnishFamilyRoom(), RestoreFamilyRoom()
- **Uses TulayGame.cs** — ApplyLightingProfile(), Bebe, boat, cam, cinematic, effects, fade, Fade(), Grandparents, Lock(), MoveMark(), offerMeal, paused, pitch, Place(), player, prompt, sensitivity, SetNight(), sun, talking, view, wardrobe, world, yaw
- **Uses TulayGoldenBoat.cs** — DisposeShip(), lampHaze, shipFabric, shipSurface
- **Uses TulayInteriors.cs** — Solid()
- **Uses TulayOpenHomes.cs** — bedsideLamp, screen
- **Uses TulayRiprap.cs** — BankBack, BankFront, BankScale, BankY
- **Uses TulaySupper.cs** — AddMealFood()

## TulayCheckpoint.cs

- **Defines state** — CheckpointKey, NightTrailKey, confirmNew, checkpointNoticeUntil, Checkpoint
- **Defines methods** — SaveNightTrail, SetPaused, SaveCheckpoint, BeginChapter
- **Uses TulayArrival.cs** — Arrival(), arrivalPoint, ArrivalSave, InvitationSave, PrepareWelcome()
- **Uses TulayCinematics.cs** — PlaceByJohann()
- **Uses TulayGame.cs** — Grandparents, Lock(), paused, Place(), SetNight(), showSettings, stage
- **Uses TulayInventory.cs** — LoadInventory()
- **Uses TulayNightTrail.cs** — nightTrail, nightTrailStep, RefreshNightTrail()
- **Uses TulayScore.cs** — Theme()

## TulayCinematics.cs

- **Defines methods** — AdvancePressed, Frame, Dolly, SpokenLine, DinnerScene, PlaceByJohann, JohannScene, BridgeShot
- **Uses TulayArrival.cs** — hosts
- **Uses TulayAtmosphere.cs** — knockClip
- **Uses TulayChapterTwo.cs** — CloseChapterInterior()
- **Uses TulayCheckpoint.cs** — SaveCheckpoint(), SaveNightTrail()
- **Uses TulayConversations.cs** — conversations
- **Uses TulayGame.cs** — Bebe, cam, cinematic, Cue(), dialogue, effects, Fade(), Grandparents, Johann, Lock(), markActor, mealLines, mealNames, Place(), SetNight(), speaker, stage, talkLines, talkNames, view
- **Uses TulayInventory.cs** — Owns(), RefreshItems()
- **Uses TulayNightTrail.cs** — nightTrailStep, RefreshNightTrail()
- **Uses TulayScore.cs** — FilmCue(), Theme()
- **Uses TulayStreet.cs** — DeckY

## TulayConversations.cs

- **Defines state** — conversations, walkers, movingTargets, conversationPartner
- **Defines methods** — RegisterConversation, StartWalk, TrackMovingTarget, SpawnNeighbors, StreetRoute, MoveNeighbors, FindConversation, LinesFor, CharacterScene
- **Uses TulayArrival.cs** — arriving
- **Uses TulayCinematics.cs** — Frame(), JohannScene(), SpokenLine()
- **Uses TulayDailyLife.cs** — rainAmount
- **Uses TulayGame.cs** — cam, cinematic, controller, Fade(), interactionHits, InteractionTarget(), Lock(), night, player, stage, talkLines, view, wardrobe
- **Uses TulayResidents.cs** — CourtPasses(), passers, residentLines
- **Uses TulayRiprap.cs** — palayCover

## TulayCulvert.cs

- **Defines state** — runoff, inletSound, outletSound
- **Defines methods** — BuildCulvert, DrainMouth, DrainChannel, UpdateDrainage
- **Uses TulayAtmosphere.cs** — riverClip
- **Uses TulayDailyLife.cs** — rainAmount
- **Uses TulayGame.cs** — wardrobe
- **Uses TulayInteriors.cs** — Solid()
- **Uses TulayRiprap.cs** — BankScale
- **Uses TulayScore.cs** — effectsVolume

## TulayDailyLife.cs

- **Defines state** — villageHour, rainAmount, weatherTimer, nextHaunting, hauntingTime, showers, rain, rainMaterial, apparition, riverGlow, haunting, weatherRandom
- **Defines methods** — SetDark, UpdateVillageClock, UpdateRain, UpdateHaunting, ClearHaunting
- **Uses TulayAtmosphere.cs** — distantAudio, flashlightOn, knockClip
- **Uses TulayGame.cs** — night, performance, player, stage, sun, view, villageLife, wardrobe, world
- **Uses TulayRiprap.cs** — UpdatePalayCover()
- **Uses TulayStreet.cs** — DeckY, streetLights

## TulayFamilyRooms.cs

- **Defines state** — roomItems, NeedGrandparents, LeaveRoom, VillageGoal, WalkingGoal
- **Defines methods** — BringInside, RestoreFamilyRoom, FurnishFamilyRoom
- **Uses TulayArrival.cs** — hosts, welcomeTarget
- **Uses TulayChapterTwo.cs** — BebePorch, DoorInside, GrandparentsPorch, interiorRoot, room, RoomOrigin
- **Uses TulayConversations.cs** — conversations
- **Uses TulayGame.cs** — Bebe, bedTarget, dinnerGuests, mealTarget, stage, world
- **Uses TulayInventory.cs** — itemObjects
- **Uses TulayNavigation.cs** — CurrentDestination
- **Uses TulayNightTrail.cs** — NightTrailComplete
- **Uses TulayOpenHomes.cs** — bedsideLamp, lampSwitch, screen, television

## TulayFarmland.cs

- **Defines methods** — PlantSpillway, KitchenGarden, PaddyMosaic, RiverReeds, BambooWindbreak, ProduceStand
- **Uses TulayGame.cs** — wardrobe, world
- **Uses TulayInteriors.cs** — canopy, Solid()

## TulayGame.cs

- **Defines state** — stage, world, wardrobe, player, dreamMan, boat, dreamHand, markActor, johannActor, strangerHead, strangerSkin, mealTarget, johannTarget, bedTarget, titleArt, cam, controller, view, yaw, pitch, fade, sensitivity, volume, nextStep, stepClip, cueClip, effects, showSettings, speaker, dialogue, prompt, talking, cinematic, paused, offerMeal, verticalSpeed, sun, fill, runtimeSky, night, interactionHits, performance, villageLife, ambience, mealNames, mealLines, talkNames, talkLines, dinnerGuests, Bebe, Grandparents, Johann
- **Defines methods** — Start, BuildFamilyMeal, InteractionTarget, LookingAt, BuildLanterns, SetNight, ApplyLightingProfile, TogglePerformance, Place, SetupAudio, MakeSound, Cue, OnApplicationFocus, BuildDream, Lock, NearSupper, MoveMark, Update, Fade, Nightmare
- **Uses TulayArrival.cs** — Invitation(), welcomeTarget
- **Uses TulayAtmosphere.cs** — distantAudio, flashlight, flashlightOn, knockClip, SetupAtmosphere(), UpdateAtmosphere()
- **Uses TulayBicycle.cs** — OfferBicycle(), ParkAtGrandparents(), RideBicycle(), riding
- **Uses TulayChapterTwo.cs** — chapterTwo, CloseChapterInterior(), HandleHouseReturn(), room, UpdateChapterTwo()
- **Uses TulayCheckpoint.cs** — SaveCheckpoint(), SetPaused()
- **Uses TulayCinematics.cs** — AdvancePressed(), DinnerScene(), Dolly(), Frame()
- **Uses TulayConversations.cs** — CharacterScene(), FindConversation(), MoveNeighbors(), RegisterConversation(), SpawnNeighbors()
- **Uses TulayDailyLife.cs** — SetDark(), UpdateVillageClock(), villageHour
- **Uses TulayGoldenBoat.cs** — BuildGoldenBoat(), DisposeShip(), landing, ReflectShip(), ShipEnd, ShipFocus, ShipLens, ShipStart, shipSurface
- **Uses TulayInteriors.cs** — DressSpillway()
- **Uses TulayInventory.cs** — CollectItem(), FindItem(), inventoryOpen, itemNames, Owns(), SetInventoryOpen(), SetupItems()
- **Uses TulayNavigation.cs** — mapOpen, SetMapOpen()
- **Uses TulayNightTrail.cs** — BuildNightTrail(), HandleNightTrail()
- **Uses TulayOpenHomes.cs** — HandleFurniture()
- **Uses TulayResidents.cs** — SpawnResidents()
- **Uses TulayScore.cs** — Accent(), Channel(), FilmCue(), SetupScore(), Theme(), windTarget
- **Uses TulayStreet.cs** — HandleDoors(), ReadStoreSign(), storeCounter, SwingDoors()
- **Uses TulayTraffic.cs** — SetupTraffic()

## TulayGoldenBoat.cs

- **Defines state** — ShipAnchor, ShipFocus, ShipStart, ShipEnd, shipSurface, shipFabric, lampHaze, river, reflection, water, landing, ShipLens
- **Defines methods** — BuildGoldenBoat, BuildLanding, Drift, ReflectShip, DisposeShip
- **Uses TulayGame.cs** — boat, cam, performance, world

## TulayHouseDetail.cs

- **Defines methods** — FinishHouse
- **Uses TulayGame.cs** — wardrobe
- **Uses TulayPlanting.cs** — PlantFrontage()

## TulayInterface.cs

- **Defines state** — Ink, Brass, Paper, Muted, Rule, Overlay, titleStyle, itemStyle, bodyStyle, taskStyle, caption, tagStyle, keyCap, serif, vignette, canvas, ModeName
- **Defines methods** — PrepareInterface, Panel, Diamond, ChapterLabel, ActionButton, DrawTitle, SettingRow, DrawPause, DrawInventory, DrawDialogue, DrawHud, OnGUI
- **Uses TulayArrival.cs** — arriving, locationOpacity
- **Uses TulayAtmosphere.cs** — flashlightOn
- **Uses TulayBicycle.cs** — bicycleSpeed, riding, ridingMotorcycle
- **Uses TulayChapterTwo.cs** — chapterTwo, chapterTwoEnded, chapterTwoGoal, chapterTwoStep, ChapterTwoUnlocked, CloseChapterInterior(), room, StartChapterTwo(), TravelTarget
- **Uses TulayCheckpoint.cs** — BeginChapter(), Checkpoint, checkpointNoticeUntil, confirmNew, SetPaused()
- **Uses TulayFamilyRooms.cs** — LeaveRoom, WalkingGoal
- **Uses TulayGame.cs** — ApplyLightingProfile(), cinematic, Cue(), dialogue, fade, Lock(), night, offerMeal, paused, performance, player, prompt, sensitivity, showSettings, speaker, stage, talking, titleArt, TogglePerformance(), volume
- **Uses TulayInventory.cs** — inventoryOpen, itemDescriptions, itemIcons, itemNames, itemNotice, itemNoticeUntil, Owns(), selectedItem, SetInventoryOpen()
- **Uses TulayNavigation.cs** — DrawDirection(), DrawVillageMap(), mapOpen
- **Uses TulayNightTrail.cs** — NightTrailGoal
- **Uses TulayScore.cs** — ApplyMix(), EffectsKey, effectsVolume, MenuClick(), MusicKey, musicVolume

## TulayInteriors.cs

- **Defines state** — canopy, treeBark, highlands
- **Defines methods** — DressSpillway, Solid, DressRoom, Bedroom
- **Uses TulayFarmland.cs** — PlantSpillway()
- **Uses TulayGame.cs** — Bebe, fill, Grandparents, Johann, wardrobe, world
- **Uses TulayOpenHomes.cs** — OpenNeighborhood()
- **Uses TulayPlanting.cs** — foliageGrain, FoliageGrain()
- **Uses TulayReferenceProps.cs** — AddBedroomProps(), AddSpillwayVegetation()
- **Uses TulayRiprap.cs** — DressRiprap()
- **Uses TulayStreet.cs** — DressStreet(), FitDoors(), RaiseBridge()
- **Uses TulaySupper.cs** — LaySupper()
- **Uses TulayVillageDecor.cs** — DressVillage()

## TulayInventory.cs

- **Defines state** — InventoryKey, InitialItems, itemMask, selectedItem, inventoryOpen, itemNames, itemDescriptions, itemObjects, itemTargets, itemIcons, itemNoticeUntil, itemNotice
- **Defines methods** — Owns, LoadInventory, SaveInventory, SetupItems, RefreshItems, FindItem, CollectItem, SetInventoryOpen, DisposeInventory
- **Uses TulayGame.cs** — Bebe, Cue(), Grandparents, InteractionTarget(), Lock(), LookingAt(), stage, world

## TulayNavigation.cs

- **Defines state** — arrow, mapOpen, CurrentDestination
- **Defines methods** — DrawDirection, SetMapOpen, MapLine, DrawVillageMap
- **Uses TulayArrival.cs** — welcomeTarget
- **Uses TulayBicycle.cs** — bicycle, riding
- **Uses TulayChapterTwo.cs** — BebePorch, GrandparentsPorch, room
- **Uses TulayFamilyRooms.cs** — VillageGoal
- **Uses TulayGame.cs** — bedTarget, johannTarget, Lock(), mealTarget, player, stage, world
- **Uses TulayInterface.cs** — Brass, canvas, caption, Diamond(), Ink, itemStyle, keyCap, Muted, Overlay, Panel(), Paper, tagStyle, taskStyle
- **Uses TulayNightTrail.cs** — nightTrail, NightTrailComplete, NightTrailGoal, nightTrailStep
- **Uses TulayRiprap.cs** — BankScale, StairRun, StairSites

## TulayNightTrail.cs

- **Defines state** — nightTrail, nightTrailStep, NightTrailComplete, NightTrailGoal
- **Defines methods** — BuildNightTrail, RefreshNightTrail, HandleNightTrail, ReadNightTrail
- **Uses TulayAtmosphere.cs** — knockClip
- **Uses TulayCheckpoint.cs** — SaveNightTrail()
- **Uses TulayCinematics.cs** — SpokenLine()
- **Uses TulayGame.cs** — bedTarget, effects, Grandparents, InteractionTarget(), LookingAt(), prompt, stage, talking, wardrobe
- **Uses TulayRiprap.cs** — BankFront, BankScale, BankY

## TulayOpenHomes.cs

- **Defines state** — drawers, television, screen, bedsideLamp, lampSwitch
- **Defines methods** — OpenNeighborhood, FurnishHome, AddInteriorDetails, AddDrawer, HandleFurniture
- **Uses TulayGame.cs** — Cue(), Grandparents, InteractionTarget(), LookingAt(), offerMeal, prompt, view, wardrobe, world
- **Uses TulayHouseDetail.cs** — FinishHouse()
- **Uses TulayInteriors.cs** — Solid()
- **Uses TulayInventory.cs** — itemNotice, itemNoticeUntil
- **Uses TulayStreet.cs** — doors

## TulayPlanting.cs

- **Defines state** — foliageGrain
- **Defines methods** — FoliageGrain, Blossom, Shrub, PlantFrontage
- **Uses TulayInteriors.cs** — canopy

## TulayReferenceProps.cs

- **Defines methods** — AddSpillwayVegetation, Bark, Fork, AddBedroomProps
- **Uses TulayGame.cs** — wardrobe
- **Uses TulayInteriors.cs** — canopy, Solid(), treeBark

## TulayResidents.cs

- **Defines state** — residentLines, passers, courtBall, passClock
- **Defines methods** — SetUpPasses, CourtPasses, SpawnResidents, Resident
- **Uses TulayConversations.cs** — RegisterConversation(), StartWalk(), StreetRoute(), TrackMovingTarget()
- **Uses TulayDailyLife.cs** — rainAmount
- **Uses TulayGame.cs** — night, performance, wardrobe, world
- **Uses TulayRiprap.cs** — BankFront, BankScale, BankY
- **Uses TulayStreet.cs** — storeCounter

## TulayRiprap.cs

- **Defines state** — BankScale, BankY, BankFront, BankBack, StairCount, StairRun, StairSites, palayCover, exposedPalay
- **Defines methods** — BankRamp, DressRiprap, BankStairs, UpdatePalayCover, LayPalay
- **Uses TulayDailyLife.cs** — rainAmount, showers
- **Uses TulayGame.cs** — night, wardrobe, world
- **Uses TulayInteriors.cs** — Solid()

## TulayScore.cs

- **Defines state** — sounds, theme, retiringTheme, sceneMusic, insects, menuSounds, themeGain, retiringGain, themeStart, retiringStart, blendTime, blendDuration, duck, fadeToSilence, musicVolume, effectsVolume, insectGain, windGain, windTarget, MusicKey, EffectsKey
- **Defines methods** — Channel, SetupScore, BeginBlend, Theme, FilmCue, Accent, MenuClick, ApplyMix, UpdateScore
- **Uses TulayAtmosphere.cs** — distantAudio, riverAudio
- **Uses TulayGame.cs** — ambience, cueClip, dialogue, effects, stage, volume

## TulayStreet.cs

- **Defines state** — HighwayY, BridgeRise, DeckY, DeckHalfLength, RampRun, streetLights, doors, storeCounter, shopInk
- **Defines methods** — FitDoors, SwingDoors, HandleDoors, RaiseBridge, HighwayVerge, StreetLamp, DressStreet, ReadStoreSign, PaintedSign, BuildStore
- **Uses TulayCinematics.cs** — SpokenLine()
- **Uses TulayGame.cs** — Cue(), InteractionTarget(), night, offerMeal, player, prompt, talking, view, wardrobe, world
- **Uses TulayInteriors.cs** — canopy, Solid()
- **Uses TulayRiprap.cs** — BankY
- **Uses TulayTraffic.cs** — Crossing

## TulaySupper.cs

- **Defines methods** — LaySupper, AddMealFood
- **Uses TulayGame.cs** — Bebe, wardrobe

## TulayTraffic.cs

- **Defines state** — AxleOffset, RoadStart, RoadEnd, Crossing, traffic
- **Defines methods** — SetupTraffic, MakeCar, Motorcycle, FinishVehicle, RoadHeight, PositionCar, UpdateTraffic
- **Uses TulayArrival.cs** — arriving, flying
- **Uses TulayBicycle.cs** — riding
- **Uses TulayDailyLife.cs** — rainAmount
- **Uses TulayGame.cs** — night, paused, player, stage, wardrobe
- **Uses TulayInteriors.cs** — Solid()
- **Uses TulayInventory.cs** — inventoryOpen
- **Uses TulayNavigation.cs** — mapOpen
- **Uses TulayStreet.cs** — BridgeRise, DeckHalfLength, HighwayY, RampRun

## TulayVillageDecor.cs

- **Defines state** — windowGlass
- **Defines methods** — DressVillage, Garland, Border, DressCourt, DressBridge
- **Uses TulayGame.cs** — Bebe, Grandparents, wardrobe, world
- **Uses TulayInteriors.cs** — Solid()
- **Uses TulayPlanting.cs** — Blossom(), Shrub()
- **Uses TulayStreet.cs** — DeckY
