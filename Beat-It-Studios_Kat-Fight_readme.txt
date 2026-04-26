# Kat Fight!

A 3D rhythm-combat action game built in Unity where you play as a cat navigating a city, engaging enemies in beat-timed combat encounters.

---

## Getting Started

**Starting Scene:** `Assets/Scenes/MainMenu.unity`

**Game Flow:** Main Menu → Tutorial → Level 1 → Defeat all three enemies → Defeat the boss → Victory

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
- Several objects are interactable and use dialogue trees to converse with the player.
- You can enter and leave a combat encounter to practice parrying and movement.

### Level 1
- Several enemies patrol the map. When an enemy gets within detection range of the player, it initiates a combat encounter limited to a defined area (indicated by the **red circle** on the ground).
- An NPC quest giver is available to speak with.
- Some buildings are enterable via door triggers (note: interiors are not yet fully furnished).

---

## Known Problem Areas

- Building interiors are placeholder — doors open but rooms are sparsely decorated.
- The game currently has only one level (Level 1) beyond the tutorial.
- Some edge cases in enemy combat behavior may occur at zone boundaries.

---

## Manifest of Files

### C# Scripts

| Script | Primary Author | Also Contributed |
|---|---|---|
| `PlayerController.cs` | Victor Martinez | Wilson Chow, Samuel Pak |
| `EnemyMovement.cs` | Victor Baez | Samuel Pak, Gabriel Amaral |
| `Projectile.cs` | Victor Baez | Victor Martinez |
| `ProjectileHandler.cs` | Victor Baez | Wilson Chow, Victor Martinez |
| `ParticleCollision.cs` | Victor Baez | Victor Martinez |
| `EnemyEncounter.cs` | Wilson Chow | — |
| `DrawCombatZone.cs` | Wilson Chow | — |
| `EscapeEncounter.cs` | Wilson Chow | — |
| `InterfaceInteractable.cs` | Wilson Chow | Victor Martinez |
| `Pickup.cs` | Wilson Chow | Victor Martinez, Samuel Pak |
| `DialogueNode.cs` / `DialogueTree.cs` | Gabriel Amaral | — |
| `DialogueInteractable.cs` / `DialogueUIController.cs` | Gabriel Amaral | Wilson Chow |
| `GameManager.cs` | Gabriel Amaral | Samuel Pak |
| `GameOverUI.cs` | Gabriel Amaral | — |
| `VictoryUI.cs` | Gabriel Amaral | Samuel Pak |
| `LevelIntroController.cs` | Gabriel Amaral | — |
| `HUDController.cs` | Gabriel Amaral | Samuel Pak |
| `DoorTrigger.cs` | Gabriel Amaral | Victor Martinez |
| `BackgroundMusicController.cs` | Samuel Pak | Gabriel Amaral, Victor Martinez |
| `MenuController.cs` | Samuel Pak | Gabriel Amaral |
| `PauseMenuController.cs` | Samuel Pak | Wilson Chow |
| `TutorialController.cs` / `TutorialStartpoint.cs` | Samuel Pak | — |
| `ExitTutorial.cs` | Samuel Pak | Wilson Chow, Victor Martinez |
| `QuestCopController.cs` | Samuel Pak | Gabriel Amaral |

### 3D Models

| Asset | Contributor |
|---|---|
| `Betta Cat_Animations.fbx` — player character model | Sourced from [Sketchfab "Cartoon Cat" by Baydinman](https://sketchfab.com/3d-models/cartoon-cat-4a738eaed9d34547a3f5a705a0e37c6a) (CC BY 4.0); imported and integrated by Victor Martinez |
| Enemy models (`CrossEnemy`, `CubeEnemy`, `YakusaMan`) | Victor Baez |
| Cop NPC model | Victor Martinez |
| City building meshes and props | Gabriel Amaral (sourced/placed) |
| Kenney Game Assets (modular city kit) | Third-party (imported by Gabriel Amaral) |

### Animation

| Asset | Contributor |
|---|---|
| `Cat.controller` — player animator controller | Victor Martinez (primary) |
| Player animations: walk, attack, damage, death, dance, footsteps | Victor Martinez |
| Kevin Iglesias Human Animations pack (walk/run/idle/dance FBXs) | Third-party (imported by Victor Martinez) |
| MoCapCentral dance FBXs | Third-party (imported by Victor Martinez) |
| Motion Cast Vol.2 MJ choreography FBXs | Third-party (imported by Victor Martinez) |
| Projectile animations | Victor Baez |

### Prefabs

| Prefab | Primary | Also Contributed |
|---|---|---|
| `CatPlayer.prefab` | Victor Martinez | Wilson Chow |
| `Cop.prefab` | Victor Martinez | — |
| `PatrollingEnemy.prefab` | Victor Baez | Victor Martinez, Wilson Chow |
| `CrossEnemy.prefab` / `CubeEnemy.prefab` / `YakusaMan.prefab` | Victor Baez | Victor Martinez, Wilson Chow |
| `Bullet.prefab` / `Cross Bullet.prefab` / `Cube Bullet.prefab` | Victor Baez | — |
| `Catnip.prefab` | Samuel Pak | — |
| `CombatZone.prefab` | Wilson Chow | — |
| `UICanvas.prefab` | Wilson Chow | — |
| `PauseCanvas.prefab` | Wilson Chow | — |
| `EscapePanel.prefab` | Wilson Chow | Samuel Pak |
| `BrickBuilding.prefab` | Gabriel Amaral | — |
| `RhythmIndicator.prefab` / `RhythmPanel.prefab` | Samuel Pak | — |
| `TutorialPanel.prefab` | Samuel Pak | Gabriel Amaral |
| `MusicController.prefab` | Samuel Pak | — |

### Scenes

| Scene | Primary | Also Contributed |
|---|---|---|
| `MainMenu.unity` | Samuel Pak | Gabriel Amaral |
| `Tutorial.unity` | Wilson Chow + Samuel Pak (even split) | Victor Martinez |
| `Level1.unity` | Wilson Chow + Victor Martinez + Gabriel Amaral (even split) | — |
| `BasicCity.unity` | Victor Martinez | Gabriel Amaral, Samuel Pak |
| `CityBattle.unity` | Victor Martinez | Gabriel Amaral, Samuel Pak |

### Dialogue Data

| Asset | Contributor |
|---|---|
| `BlueCube_Tree`, `RedCylinder_Tree` (tutorial NPC trees) | Gabriel Amaral |
| `QuestCop_DialogueTree` (quest giver NPC) | Gabriel Amaral + Samuel Pak |

### Audio Clips

| Asset | Contributor |
|---|---|
| `Ether_Disco.mp3`, `Juniper.mp3`, `Living_Voyage.mp3`, `Lone_Harvest.mp3` — background music | Kevin MacLeod (incompetech.com, CC BY 3.0); sourced/integrated by Samuel Pak |
| `Loneliness.mp3` — background music | Late Night Dream 深夜の夢 future funk edit of Anri's "I Can't Stop The Loneliness"; sourced/integrated by Samuel Pak |
| `Enemy_Encounter.mp3` — combat music | Samuel Pak |
| `Door_Chime.wav` — door SFX | Sourced from [Mixkit](https://mixkit.co/free-sound-effects/doors/) (Mixkit Free SFX License); integrated by Victor Martinez |
| `Parry.wav`, `Enemy_Attack.wav`, `Enemy_Death.wav`, `enemy_step.mp3`, `enemy_step2.mp3` — combat SFX | Sourced from Mixkit; integrated by Victor Baez |
| `Footstep.mp3` | Victor Martinez |
| `Cat Meow Death.mp3` | Victor Martinez |

> Full third-party attribution list: see [CREDITS.md](CREDITS.md) at the project root.

### UI & Materials

| Asset | Contributor |
|---|---|
| Icons and UI fonts | Wilson Chow |
| City materials (building, ground, sidewalk, street) | Gabriel Amaral |
| Cat body/eye textures and materials | Victor Martinez |
| Bullet color materials | Victor Baez |
| TextMesh Pro | Third-party |

---

## Team

### Victor Martinez — `vmartinez43@gatech.edu`
**Player, Animation & Scene Assembly**

Built and animated the player character. Imported the cat model (sourced from Sketchfab — see Manifest), rigged it with a full animation set including movement, attacks, damage, death, and multiple dance packs. Owned `PlayerController.cs` throughout the project (19 commits), implementing movement, rotation, attack logic, health/pickups, and player state management. Also co-authored the door trigger and interaction systems, fixed camera rotation bugs and audio issues, and assembled the Level 1 scene layout.

---

### Wilson Chow — `wchow30@gatech.edu`
**Combat Zone, Interaction System & UI**

Designed the full combat encounter system — how enemies initiate combat, the red zone drawn on the ground via `DrawCombatZone.cs`, and the rules for escaping via `EscapeEncounter.cs`. Built the early interaction system (proximity detection, dialogue prompts, pickup objects) and managed most in-game UI elements including the HUD, pause menu, escape panel, and combat zone prefabs. Also updated `PlayerController.cs` for combat state transitions and dialogue gating, and fixed pause logic, tutorial sidewalks, and enemy colliders.

---

### Gabriel Amaral — `gneto7@gatech.edu`
**Dialogue System, Level Design & Game State**

Built the full data-driven dialogue system (`DialogueNode.cs`, `DialogueTree.cs`, `DialogueInteractable.cs`, `DialogueUIController.cs`) that NPCs use to converse with the player, with support for branching choices. Designed the Level 1 city environment including buildings, NavMesh baking, and prefab-based layout. Implemented game state systems — game over screen, victory screen, and the Level 1 cop intro cutscene. Also upgraded the project to Unity 6000.0.70f1.

---

### Samuel Pak — `spak42@gatech.edu`
**Audio, Rhythm System, Menus & Tutorial**

Owned the audio and rhythm systems (`BackgroundMusicController.cs`, 10 commits), including BPM calculation, on-beat detection, track loading, and rhythm feedback UI. Created the main menu, pause menu, and the entire tutorial level including its popup sequence and entry point. Implemented the boss spawn logic and win condition (`QuestCopController.cs`, `VictoryUI.cs`), added catnip healing pickups, and authored the rhythm indicator panel.

---

### Victor Baez — `vmorales34@gatech.edu`
**Enemy AI & Combat Mechanics**

Focused on enemy behavior and the projectile combat system. Added the three main enemies with parry logic and built the projectile system (`Projectile.cs`, `ParticleCollision.cs`). Iterated extensively on enemy AI — adding health systems, attributes, and sensory feedback so enemies give visual and audio cues when detecting the player or changing states. Co-authored `EnemyMovement.cs` as the enemy base class.