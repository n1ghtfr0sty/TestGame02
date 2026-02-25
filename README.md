# Wave Defense Game - Unity Project

## Overview

This is a wave defense game where defenders (human or AI) must survive against waves of alien monsters. The game features a unique mutation system that activates after 15 minutes, giving aliens elemental abilities and making them larger, stronger, and faster.

## Game Features

### Teams
- **Defenders**: Default human player, with option for AI control
- **Attackers**: Alien monsters, default AI, with option for human control

### Alien Types
- **Grunt**: Basic melee unit
- **Runner**: Fast, weak melee unit
- **Brute**: Large, slow, heavy hitter
- **Spitter**: Ranged attacker (forces defenders to venture out)
- **Crawler**: Low profile, hard to hit
- **Elder**: Boss-level unit
- **Mutant**: Post-mutation enhanced unit

### Mutation System
After 15 minutes, mutations activate giving aliens:
- **Fire**: Burning damage over time
- **Ice**: Slow effect
- **Lightning**: Chain lightning to nearby units
- **Acid**: Armor dissolution
- **Void**: Life drain, armor ignore

Aliens also grow larger, faster, and deal more damage after mutations begin.

## Setup Instructions

### Prerequisites
- Unity 2021.3 LTS or newer
- TextMeshPro package

### Creating the Project

1. **Open Unity Hub** and create a new 3D project
2. **Import Scripts**: Copy all files from `Assets/Scripts/` into your project's Assets folder
3. **Create Scenes**:
   - Main Menu scene
   - Game scene

### Scene Setup

#### Game Scene Objects
Create an empty GameObject called "GameManager" and attach:
- `GameManager.cs`
- `WaveManager.cs`
- `MutationManager.cs`
- `SpawnManager.cs`
- `UIManager.cs`

#### Player Setup
1. Create a 3D character for the defender
2. Add a Rigidbody component (freeze rotation X, Y, Z)
3. Attach `DefenderController.cs`
4. Create weapon prefab with `ProjectileController.cs`

#### Alien Prefabs
Create alien prefabs with:
- Rigidbody (freeze rotation)
- Collider
- Animator
- `AlienController.cs`
- Different prefabs for each AlienType

#### UI Setup
1. Create Canvas with Screen Space - Overlay
2. Add HUD panel with:
   - Time display (TextMeshPro)
   - Wave counter
   - Unit counts
   - Mutation progress bar
3. Add Main Menu panel
4. Add Game Over / Victory panels

### Controls
- **WASD / Arrow Keys**: Move defender
- **Mouse Click / Space**: Attack
- **Escape**: Pause game

### Configuration
In `GameManager` inspector:
- Game Duration: 1800 (30 minutes)
- Mutation Time: 900 (15 minutes)
- Max Defenders: 10
- Max Aliens: 100

## Project Structure
```
Assets/
├── Scripts/
│   ├── Controllers/
│   │   ├── UnitController.cs
│   │   ├── DefenderController.cs
│   │   ├── AlienController.cs
│   │   └── ProjectileController.cs
│   ├── Managers/
│   │   ├── GameManager.cs
│   │   ├── WaveManager.cs
│   │   ├── MutationManager.cs
│   │   └── SpawnManager.cs
│   └── UI/
│       └── UIManager.cs
├── Prefabs/
│   ├── Defenders/
│   ├── Aliens/
│   └── Projectiles/
└── Scenes/
    ├── MainMenu.unity
    └── Game.unity
```

## Game Flow

1. **Start**: Player selects human/AI control for defenders
2. **Waves 1-10**: Pre-mutation (0-15 min), easier alien waves
3. **15 Minutes**: Mutation alert triggers
4. **Waves 11+**: Post-mutation, harder waves with elemental aliens
5. **Victory**: Survive 30 minutes
6. **Defeat**: All defenders eliminated

## Customization

### Alien Stats
Modify `SetAlienTypeProperties()` in `AlienController.cs`

### Wave Difficulty
Edit `InitializeDefaultWaves()` in `WaveManager.cs`

### Mutation Effects
Configure in `MutationManager.cs` inspector

---

**Note**: This is a framework - you'll need to create your own 3D models, animations, materials, and fine-tune the balance. The code provides the complete game logic system.
