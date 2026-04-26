# Kat Fight!

A 3D rhythm-combat action game built in Unity where you play as a cat navigating a city, engaging enemies in beat-timed combat encounters.

---

## Getting Started

**Starting Scene:** `Assets/Scenes/MainMenu.unity`

**Game Flow:** Main Menu → Tutorial → Level 1 → Defeat all enemies → Defeat the boss → Level 2 → Defeat all enemies → Defeat the boss → Victory

---

## How to Play

| Action | Keyboard & Mouse | Controller |
|---|---|---|
| Move | WASD | Left joystick |
| Look | Mouse move | Right joystick |
| Interact | E | Triangle (PS) / Y (Xbox) |
| Parry enemy attacks | Enter | Square (PS) / X (Xbox) |

---

## Where to Observe

### Tutorial
- Tutorial panels guide the player through movement, combat, and escape mechanics with gamepad support.
- Several objects are interactable and use dialogue trees to converse with the player.
- You can enter and leave a combat encounter to practice parrying and movement.

### Level 1
- Several enemies patrol the map. When an enemy gets within detection range of the player, it initiates a combat encounter limited to a defined area (indicated by the **red circle** on the ground).
- Enemies have a **patience mechanic** — wait them out instead of fighting for a pacifist playthrough.
- **Dance spots** spawn during combat encounters — dance on them to damage enemies without fighting.
- An NPC quest giver is available to speak with (quest log accessible via Q).
- Three buildings are enterable via door triggers: an apartment, an arcade (with a dance machine puzzle), and a store.
- Yuri NPC offers a fetch quest (find his lost glasses).

### Level 2
- Continues from Level 1 with player level and XP carried over.
- New enemy types (YakusaDoctor, YakusaWoman) with customized attack patterns.

### Dance Equip Menu
- Accessible from the main menu to browse and equip dances by quality tier.
- Some dances unlock at higher player levels.

---

## Known Problem Areas

- Some edge cases in enemy combat behavior may occur at zone boundaries.

---

## Manifest of Files

### C# Scripts

#### Base Classes (`Scripts/BaseClasses/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `Enemy.cs` — enemy base class with aggro, health, patience, audio, particles | Victor Baez | Gabriel Amaral, Wilson Chow, Samuel Pak, Victor Martinez |
| `EnemyStateMachine.cs` — AI state machine (Idle/Patrol/Pursue/Attack/Dying) | Victor Baez | Wilson Chow |
| `NPC.cs` — idle animation for non-combat characters | Victor Baez | — |

#### Combat (`Scripts/Combat/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `Projectile.cs` — projectile with parry mechanic and expiry | Victor Baez | Victor Martinez, Wilson Chow |
| `ProjectileHandler.cs` — enemy projectile spawning with barrage patterns | Victor Baez | Wilson Chow, Victor Martinez |
| `ParticleCollision.cs` | Victor Baez | Victor Martinez |
| `EnemyEncounter.cs` | Wilson Chow | — |
| `DrawCombatZone.cs` | Wilson Chow | — |
| `EscapeEncounter.cs` | Wilson Chow | — |

#### Dance System (`Scripts/DanceSpots/`, `Scripts/Dances/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `DanceSpot.cs` — dance spot that damages enemies when used | Victor Martinez | — |
| `DanceSpotSpawner.cs` — spawns dance spots at random intervals in combat zones | Victor Martinez | — |
| `Dance.cs` — ScriptableObject defining a dance (id, level, clip, unlock) | Victor Martinez | — |
| `DanceLibrary.cs` — manages all dances, equipped slots, level-based unlocking | Victor Martinez | — |

#### Dialogue (`Scripts/Dialogue/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `DialogueNode.cs` / `DialogueTree.cs` | Gabriel Amaral | — |
| `DialogueInteractable.cs` / `DialogueUIController.cs` | Gabriel Amaral | Wilson Chow |
| `YuriDialogHandler.cs` — Yuri NPC quest dialogue transitions | Victor Martinez | — |

#### Game State (`Scripts/GameState/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `GameManager.cs` — singleton game state, enemy tracking, scene transitions, events | Gabriel Amaral | Samuel Pak, all |
| `GameOverUI.cs` | Gabriel Amaral | — |
| `VictoryUI.cs` | Gabriel Amaral | Samuel Pak |
| `AlternateVictoryUI.cs` — pacifist victory screen | Victor Baez | — |
| `GameStateHandler.cs` — ScriptableObject for return scene index persistence | Victor Martinez | — |
| `LevelTransitionUI.cs` — countdown UI between levels | Gabriel Amaral | — |
| `LevelIntroController.cs` | Gabriel Amaral | — |
| `PlayerEvents.cs` — event bus for XP and level changes | Wilson Chow | — |
| `MiscEvents.cs` — event bus for misc gameplay events | Wilson Chow | — |

#### Interaction (`Scripts/Interaction/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `InterfaceInteractable.cs` | Wilson Chow | Victor Martinez |
| `Pickup.cs` | Wilson Chow | Victor Martinez, Samuel Pak |
| `DoorTrigger.cs` | Gabriel Amaral | Victor Martinez |
| `BuildingEntrance.cs` — enter interior scenes with door audio | Gabriel Amaral | Victor Martinez |
| `BuildingExit.cs` — exit interior scenes back to the level | Gabriel Amaral | — |
| `DanceMachinePuzzle.cs` — rhythm-based puzzle in the arcade | Gabriel Amaral | — |

#### Player (`Scripts/Player/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `PlayerController.cs` | Victor Martinez | Wilson Chow, Samuel Pak |
| `PlayerLevelManager.cs` — XP accumulation and level-up logic | Wilson Chow | — |

#### Quest System (`Scripts/QuestSystem/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `Quest.cs` — quest data model with step tracking | Wilson Chow | — |
| `QuestManager.cs` — loads quests from Resources, manages state transitions | Wilson Chow | — |
| `QuestInfoSO.cs` — ScriptableObject defining quest metadata and steps | Wilson Chow | — |
| `QuestStep.cs` — abstract base for individual quest steps | Wilson Chow | — |
| `QuestPoint.cs` — marks NPCs as quest start/finish points | Wilson Chow | Gabriel Amaral |
| `QuestIcon.cs` — quest indicator icons above NPCs | Wilson Chow | — |
| `QuestLogUI.cs` — quest log panel display | Wilson Chow | — |
| `QuestCardUI.cs` — individual quest card in log | Wilson Chow | — |
| `QuestState.cs` / `QuestStepState.cs` / `QuestData.cs` / `QuestEvents.cs` | Wilson Chow | — |
| `QuestCopController.cs` | Samuel Pak | Gabriel Amaral |
| `CollectCatnipQuestStep.cs` — quest step: collect N catnip items | Wilson Chow | — |
| `FindGlasses.cs` — quest step: find Yuri's sunglasses | Victor Martinez | Wilson Chow |

#### UI (`Scripts/UI/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `HUDController.cs` | Gabriel Amaral | Samuel Pak |
| `MenuController.cs` | Samuel Pak | Gabriel Amaral |
| `PauseMenuController.cs` | Samuel Pak | Wilson Chow |
| `DanceSelect.cs` — dance selection row in equip menu | Victor Martinez | — |
| `DanceSelectMenuController.cs` — dance equip scene controller | Victor Martinez | — |
| `PlayerLevelUI.cs` — XP slider and level text on HUD | Wilson Chow | — |
| `TutorialPanel.cs` — tutorial overlay with gamepad support | Wilson Chow | Victor Martinez |
| `TutorialController.cs` / `TutorialStartpoint.cs` | Samuel Pak | — |
| `ExitTutorial.cs` | Samuel Pak | Wilson Chow, Victor Martinez |

#### Utility (`Scripts/Utility/`)

| Script | Primary Author | Also Contributed |
|---|---|---|
| `BackgroundMusicController.cs` | Samuel Pak | Gabriel Amaral, Victor Martinez |
| `GlobalConstants.cs` — global constants (e.g. XP per level) | Wilson Chow | — |

### 3D Models

| Asset | Contributor |
|---|---|
| `Betta Cat_Animations.fbx` — player character model | Sourced from [Sketchfab "Cartoon Cat" by Baydinman](https://sketchfab.com/3d-models/cartoon-cat-4a738eaed9d34547a3f5a705a0e37c6a) (CC BY 4.0); imported and integrated by Victor Martinez |
| Enemy models (`CrossEnemy`, `CubeEnemy`, `YakusaMan`, `YakusaDoctor`, `YakusaWoman`) | Victor Baez |
| Cop NPC model | Victor Martinez |
| Yuri NPC model | Victor Martinez |
| City building meshes and props | Gabriel Amaral (sourced/placed) |
| Interior props (stairs, statues, vehicles) | Gabriel Amaral |
| BushGrassBend foliage pack | Third-party (imported by Gabriel Amaral) |
| Kenney Game Assets (modular city kit) | Third-party (imported by Gabriel Amaral) |

### Animation

| Asset | Contributor |
|---|---|
| `Cat.controller` — player animator controller | Victor Martinez (primary) |
| `Enemy.controller` — enemy animation state machine | Victor Baez |
| `DanceSelect.controller` — dance preview in equip menu | Victor Martinez |
| Player animations: walk, attack, damage, death, dance, footsteps | Victor Martinez |
| Dance FBXs (BallBalance, Cine, Drill, Drunk, etc.) | Victor Martinez |
| Kevin Iglesias Human Animations pack (walk/run/idle/dance FBXs) | Third-party (imported by Victor Martinez) |
| MoCapCentral dance FBXs | Third-party (imported by Victor Martinez) |
| Motion Cast Vol.2 MJ choreography FBXs | Third-party (imported by Victor Martinez) |
| Projectile animations | Victor Baez |

### Prefabs

| Prefab | Primary | Also Contributed |
|---|---|---|
| `CatPlayer.prefab` | Victor Martinez | Wilson Chow |
| `Cop.prefab` | Victor Martinez | — |
| `Yuri.prefab` — Yuri NPC (glasses quest) | Victor Martinez | — |
| `PatrollingEnemy.prefab` | Victor Baez | Victor Martinez, Wilson Chow |
| `CrossEnemy.prefab` / `CubeEnemy.prefab` / `YakusaMan.prefab` | Victor Baez | Victor Martinez, Wilson Chow |
| `YakusaDoctor.prefab` / `YakusaWoman.prefab` — Level 2 enemies | Victor Baez | — |
| `Bullet.prefab` / `Cross Bullet.prefab` / `Cube Bullet.prefab` | Victor Baez | — |
| `Cylinder Bullet.prefab` / `Diamond Bullet.prefab` / `Hollowed Cube Bullet.prefab` | Victor Baez | — |
| `DanceSpot.prefab` | Victor Martinez | — |
| `Catnip.prefab` | Samuel Pak | — |
| `CombatZone.prefab` | Wilson Chow | Victor Martinez |
| `UICanvas.prefab` | Wilson Chow | — |
| `PauseCanvas.prefab` | Wilson Chow | — |
| `EscapePanel.prefab` | Wilson Chow | Samuel Pak |
| `HUDCanvas.prefab` — health, XP, quest log | Gabriel Amaral | Wilson Chow |
| `GameOverCanvas.prefab` | Gabriel Amaral | — |
| `GameManager.prefab` — singleton game manager | Gabriel Amaral | — |
| `DialogueUI.prefab` — reusable dialogue panel | Gabriel Amaral | — |
| `PressECanvas.prefab` — interaction prompt | Gabriel Amaral | — |
| `EntranceTriggerApartment/Arcade/Store.prefab` | Gabriel Amaral | — |
| `BrickBuilding.prefab` | Gabriel Amaral | — |
| `QuestManager.prefab` / `QuestLogPanel.prefab` / `QuestCard.prefab` / `QuestIcon.prefab` | Wilson Chow | — |
| `PlayerLevelManager.prefab` | Wilson Chow | — |
| `GlobalConstants.prefab` | Wilson Chow | — |
| `DanceSelect.prefab` — dance selection row | Victor Martinez | — |
| `RhythmIndicator.prefab` / `RhythmPanel.prefab` | Samuel Pak | — |
| `TutorialPanel.prefab` | Samuel Pak | Gabriel Amaral |
| `MusicController.prefab` | Samuel Pak | — |

### Scenes

| Scene | Primary | Also Contributed |
|---|---|---|
| `MainMenu.unity` | Samuel Pak | Gabriel Amaral |
| `Tutorial.unity` | Wilson Chow + Samuel Pak (even split) | Victor Martinez |
| `Levels/Level1.unity` | Wilson Chow + Victor Martinez + Gabriel Amaral (even split) | — |
| `Levels/Level2.unity` | Gabriel Amaral | Victor Baez, Victor Martinez |
| `Levels/PFuckingR.unity` — Yuri quest level | Victor Martinez | Victor Baez |
| `Interior_Apartment.unity` | Gabriel Amaral | Victor Martinez, Victor Baez |
| `Interior_Arcade.unity` | Gabriel Amaral | Victor Martinez, Victor Baez |
| `Interior_Store.unity` | Gabriel Amaral | Victor Martinez, Victor Baez |
| `DanceEquipMenu.unity` | Victor Martinez | — |
| `Templates/Level.unity` — reusable level scene template | Gabriel Amaral | — |

### Dialogue Data

| Asset | Contributor |
|---|---|
| `BlueCube_Tree`, `RedCylinder_Tree` (tutorial NPC trees) | Gabriel Amaral |
| `QuestCop_DialogueTree` (quest giver NPC) | Gabriel Amaral + Samuel Pak |
| `TutorialCop` dialogue tree + warning node | Samuel Pak |
| `DanceMachineNPC` dialogue tree (Greeting, Rules, Prizes, Farewell) | Gabriel Amaral |
| `Roommate` dialogue tree (Greeting, Boast, Humble) | Gabriel Amaral |
| `Shopkeeper` dialogue tree (Greeting, Catnip, Farewell) | Gabriel Amaral |
| `Yuri` dialogue trees (YuriDialogTree, YuriGreatfulTree) | Victor Martinez |

### Quest Data

| Asset | Contributor |
|---|---|
| `CollectCatnipQuest` — collect catnip quest with step and prefab | Wilson Chow |
| `PFuckingRQuest` (HelpFindGlasses) — Yuri's sunglasses fetch quest | Victor Martinez + Wilson Chow |

### Dance Data

| Asset | Contributor |
|---|---|
| `DanceLibrary.asset` — master dance library | Victor Martinez |
| `DefaultGood.asset`, `DefaultOk.asset`, `DefaultPerfect.asset` — default dances per tier | Victor Martinez |
| `CareAboutUs.asset`, `DanceSpaceMichael.asset`, `Thriller Part 2.asset` — unlockable dances | Victor Martinez |

### Audio Clips

| Asset | Contributor |
|---|---|
| `Ether_Disco.mp3`, `Juniper.mp3`, `Living_Voyage.mp3`, `Lone_Harvest.mp3` — background music | Kevin MacLeod (incompetech.com, CC BY 3.0); sourced/integrated by Samuel Pak |
| `Loneliness.mp3` — background music | Late Night Dream future funk edit of Anri's "I Can't Stop The Loneliness"; sourced/integrated by Samuel Pak |
| `Anri - Stay By Me (Future Funk Bootleg).mp3` — background music | Sourced/integrated by Samuel Pak |
| `Kvtvlv - Flyday Chinatown (Kvtvlv Remix).mp3` — background music | Sourced/integrated by Samuel Pak |
| `Late Night Dream & Tangerine Girl - If I Ever See You Again.mp3` — background music | Sourced/integrated by Samuel Pak |
| `Daddy Yankee Gasolina 8-Bit Cover.mp3` — background music | Sourced/integrated by Samuel Pak |
| `ducktales-moon-theme.mp3` — background music | Sourced/integrated by Samuel Pak |
| `Enemy_Encounter.mp3` — combat music | Samuel Pak |
| `Door_Chime.wav` — door SFX | Sourced from [Mixkit](https://mixkit.co/free-sound-effects/doors/) (Mixkit Free SFX License); integrated by Gabriel Amaral |
| `Parry.wav`, `Enemy_Attack.wav`, `Enemy_Death.wav`, `enemy_step.mp3`, `enemy_step2.mp3` — combat SFX | Sourced from Mixkit; integrated by Victor Baez |
| `Footstep.mp3` | Victor Martinez |
| `Cat Meow Death.mp3` | Victor Martinez |

> Full third-party attribution list: see [CREDITS.md](CREDITS.md) at the project root.

### UI & Materials

| Asset | Contributor |
|---|---|
| Icons and UI fonts | Wilson Chow |
| City materials (building, ground, sidewalk, street) | Gabriel Amaral |
| Interior materials (grass, realistic textures for apartment/store/arcade) | Gabriel Amaral |
| Cat body/eye textures and materials | Victor Martinez |
| Bullet color materials (including CylinderPurple, DiamondBrown, HollowChrome) | Victor Baez |
| DanceSpot material and particle effect | Victor Martinez |
| Patience icon (`Patience_Icon.png`) | Victor Baez |
| Game Buffs Free Realistic Textures pack | Third-party (imported by Gabriel Amaral) |
| TextMesh Pro | Third-party |

---

## Team

### Victor Martinez — `vmartinez43@gatech.edu`
**Player, Animation, Dance System & Scene Assembly**

Built and animated the player character. Imported the cat model (sourced from Sketchfab — see Manifest), rigged it with a full animation set including movement, attacks, damage, death, and multiple dance packs. Owned `PlayerController.cs` throughout the project, implementing movement, rotation, attack logic, health/pickups, and player state management. Designed and implemented the full dance system — `DanceLibrary`, `Dance` ScriptableObjects, the dance equip menu scene, dance spots in combat zones, and level-gated dance unlocks. Created the Yuri NPC and glasses quest dialogue, and built the PFuckingR scene. Also co-authored the door trigger and interaction systems, fixed camera rotation bugs and audio issues, and assembled the Level 1 scene layout.

---

### Wilson Chow — `wchow30@gatech.edu`
**Combat Zone, Quest System, Player Leveling & UI**

Designed the full combat encounter system — how enemies initiate combat, the red zone drawn on the ground via `DrawCombatZone.cs`, and the rules for escaping via `EscapeEncounter.cs`. Built the entire quest system from scratch — `QuestManager`, `Quest`, `QuestInfoSO`, `QuestStep`, `QuestPoint`, `QuestLogUI`, and related scripts — with ScriptableObject-based quest definitions, multi-step tracking, and NPC quest icons. Implemented the player leveling and XP system (`PlayerLevelManager.cs`, `PlayerLevelUI.cs`, `PlayerEvents.cs`). Built the early interaction system (proximity detection, dialogue prompts, pickup objects) and managed most in-game UI elements including the HUD, pause menu, escape panel, tutorial panels with gamepad support, and combat zone prefabs.

---

### Gabriel Amaral — `gneto7@gatech.edu`
**Dialogue System, Level Design, Interiors & Game State**

Built the full data-driven dialogue system (`DialogueNode.cs`, `DialogueTree.cs`, `DialogueInteractable.cs`, `DialogueUIController.cs`) that NPCs use to converse with the player, with support for branching choices. Authored dialogue trees for interior NPCs (DanceMachineNPC, Roommate, Shopkeeper). Designed the Level 1 and Level 2 city environments including buildings, NavMesh baking, and prefab-based layout. Built the building interior system — three enterable interiors (Apartment, Arcade, Store) with scene transitions and state persistence (`BuildingEntrance.cs`, `BuildingExit.cs`), plus the dance machine puzzle in the arcade. Implemented game state systems — game manager singleton, game over screen, victory screen, level transition UI with countdown, and player state carry-over across levels. Also upgraded the project to Unity 6000.0.70f1.

---

### Samuel Pak — `spak42@gatech.edu`
**Audio, Rhythm System, Menus & Tutorial**

Owned the audio and rhythm systems (`BackgroundMusicController.cs`), including BPM calculation, on-beat detection, track loading, and rhythm feedback UI. Sourced and integrated all background music tracks. Created the main menu, pause menu, and the entire tutorial level including its popup sequence and entry point. Implemented the boss spawn logic and win condition (`QuestCopController.cs`, `VictoryUI.cs`), added catnip healing pickups, and authored the rhythm indicator panel.

---

### Victor Baez — `vmorales34@gatech.edu`
**Enemy AI, Combat Mechanics & Patience System**

Focused on enemy behavior and the projectile combat system. Rewrote the enemy base class (`Enemy.cs`) with a full AI state machine (`EnemyStateMachine.cs` — Idle/Patrol/Pursue/Attack/Dying). Built five enemy types (CrossEnemy, CubeEnemy, YakusaMan, YakusaDoctor, YakusaWoman) with varied attack patterns, audio cues, and particle death effects. Implemented the patience mechanic — enemies can be pacified without combat — and the alternate/pacifist victory screen. Built the projectile system (`Projectile.cs`, `ProjectileHandler.cs`) with parry mechanics and multiple bullet types. Created the NPC idle animation script for non-combat characters.