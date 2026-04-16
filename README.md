# SplitScreenEndLessRunner
## Endless Runner Game (Unity)
### Game Concept: 
This project is a 3D Endless Runner game where the player continuously moves forward through an infinite environment, avoiding obstacles and collecting items to increase score.
The objective is to survive as long as possible while the game gradually increases in difficulty through speed progression.

### Note : 
Inside the Assests > Split_Screen_task folder. Inside this folder all the work regarding the task will be available.

### Gameplay Mechanics : 
  1. Player moves forward automatically.
  2. Tap / Click to make the player jump.
  3. Avoid obstacles → collision results in Game Over.
  4. Collect collectibles → increases score.
  5. Speed increases over time → making gameplay more challenging.
  6. Score increases based on: Distance traveled and Collectibles picked.
  
### Key Features:
  1. Infinite procedural level generation.
  2. Object pooling for performance optimization.
  3. Speed-based difficulty progression.
  4. Particle effects for collectibles.Dissolve effect on player death.
  5. Motion blur effect based on speed (URP).
  6. Basic ghost synchronization system.

### 🎯 Core Features: 
  #### 🎮 Gameplay :
    Continuous forward movement using CharacterController
    Tap / Click to Jump (Mobile + PC support)
    Progressive speed increase over time
    Collision-based Game Over system
#### 🧱 Level Generation
    Tile-based procedural environment
    Dynamic enabling/disabling of tiles
    Randomized obstacle and collectible spawning
#### ⚡ Object Pooling System
    Efficient reuse of obstacles and collectibles
    Avoids runtime instantiation overhead
    Improves mobile performance
#### 👻 Ghost Sync System
    Custom SyncManager to record player state
    Syncs:
      1.Position
      2.Velocity
      3.Collect events
      4.Death events
    Ghost player replays delayed movement
#### 🎨 Visual Effects (URP)
    Motion Blur (Post Processing via URP Volume)
    Particle effects on collectible pickup
    Custom Dissolve Shader for player death effect
#### 📊 UI System
    Real-time score display
    Speed display based on player movement
    Game Over UI with restart functionality
#### 🧠 Game Management
    Centralized GameManager
    Event-driven game start system
    Score tracking (distance + collectibles)
    Restart and Quit functionality

### 🧩 Scripts Overview:
  1. PlayerMovement.cs : Handles player movement using CharacterController, including forward motion, jumping, gravity, and speed progression.Also manages collision detection, score updates, motion blur effect, and sync data for the ghost system.
  2. GameManager.cs : Manages overall game state including start, game over, score tracking, and UI updates.Provides event system for game start, along with restart and quit functionality.
  3. PoolManager.cs : Implements object pooling for obstacles and collectibles to improve performance.Pre-instantiates objects and reuses them instead of creating/destroying at runtime.
  4. TileContentSpawner.cs : Spawns obstacles and collectibles on tiles using predefined spawn points.Uses pooling system and event-based triggering to generate dynamic level content.
  5. CollectableAndObstacles.cs : Defines item types (Collectible or Obstacle) and their interaction behavior. Handles score value for collectibles and provides a unified structure for gameplay objects.
  6. SyncManager.cs : Stores and manages player state data (position, velocity, events) over time. Provides delayed state information for synchronizing the ghost player.
  7. GhostController.cs : Controls ghost player movement by replaying stored player states smoothly. Triggers visual feedback like collect effects and death events based on synced data.
### Gameplay Preview: 
  👉 [Watch Gameplay Video](https://drive.google.com/drive/folders/1QXMK_QuAt1hJnadGy_eZh4cu3MFsJkQG?usp=drive_link)

### Build (APK)
 👉 Download APK here: https://drive.google.com/drive/folders/1xGVA2exwdwCaIYnLG3y6e-IBA4qnYFog?usp=drive_link
