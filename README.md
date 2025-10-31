# 2D Lane-Based Endless Runner

A beginner-friendly Unity project for creating a Subway Surfers-style endless runner game optimized for WebGL.

## Project Structure

```
EndlessRunner2D/
├── Scripts/
│   ├── Player/
│   │   └── PlayerController.cs      # Lane switching, jumping, sliding
│   ├── Level/
│   │   ├── TileManager.cs           # Infinite scrolling ground
│   │   └── ObjectPool.cs            # Object pooling system
│   ├── Obstacles/
│   │   ├── ObstacleSpawner.cs       # Spawns obstacles in lanes
│   │   └── Obstacle.cs              # Individual obstacle behavior
│   ├── Managers/
│   │   ├── GameManager.cs           # Main game logic & states
│   │   └── CameraController.cs      # Camera following player
│   └── UI/
│       └── UIManager.cs             # UI screens & score display
├── Prefabs/                         # Store prefabs here
├── Scenes/                          # Game scenes
├── Materials/                       # Materials and sprites
└── Audio/                          # Sound effects and music
```

## Getting Started

### 1. Create New Unity Project
1. Open Unity Hub
2. Create a new project with the **2D** template
3. Name it "EndlessRunner2D"

### 2. Import Scripts
1. Copy all the scripts from this folder into your Unity project's `Assets/` directory
2. Maintain the folder structure (Scripts/Player, Scripts/Level, etc.)

### 3. Install TextMeshPro
1. Go to `Window > TextMeshPro > Import TMP Essential Resources`
2. Click "Import"

### 4. Set Up the Scene

#### Create the Player
1. Create a 2D Sprite GameObject: `GameObject > 2D Object > Sprite`
2. Name it "Player"
3. Add tag "Player" (Inspector > Tag > Add Tag > "Player")
4. Add components:
   - `Rigidbody2D` (set Constraints: Freeze Rotation Z)
   - `BoxCollider2D`
   - `PlayerController` script
5. Create a child Empty GameObject named "GroundCheck"
   - Position it at the player's feet (Y: -0.5 from player center)
6. Assign the GroundCheck transform to the PlayerController

#### Create the Ground Tile
1. Create a 2D Sprite: `GameObject > 2D Object > Sprite`
2. Name it "GroundTile"
3. Scale it to 10 units long (or match your tileLength setting)
4. Add a `BoxCollider2D`
5. Set Layer to "Ground" (Create new layer if needed)
6. Drag into Prefabs folder to create prefab
7. Delete from scene

#### Create the Tile Manager
1. Create Empty GameObject: `GameObject > Create Empty`
2. Name it "TileManager"
3. Add `TileManager` script
4. Assign:
   - Tile Prefab: Your GroundTile prefab
   - Player Transform: Your Player GameObject
   - Tile Length: Match your tile size (default: 10)
   - Scroll Speed: 8

#### Create Obstacles
1. Create a 2D Sprite for obstacle
2. Name it "Obstacle_01"
3. Add tag "Obstacle"
4. Add components:
   - `BoxCollider2D` (set as Trigger)
   - `Obstacle` script
5. Drag into Prefabs folder
6. Delete from scene
7. Repeat for different obstacle types

#### Set Up Object Pool (Optional but Recommended)
1. Create Empty GameObject: `GameObject > Create Empty`
2. Name it "ObjectPool"
3. Add `ObjectPool` script
4. Add pools for each obstacle type:
   - Tag: "Obstacle_01" (or unique name)
   - Prefab: Your obstacle prefab
   - Size: 10 (or more)

#### Create Obstacle Spawner
1. Create Empty GameObject
2. Name it "ObstacleSpawner"
3. Add `ObstacleSpawner` script
4. Assign:
   - Player Transform: Your Player
   - Obstacle Prefabs: Drag your obstacle prefabs here
   - Object Pool: Your ObjectPool GameObject
   - Lane Distance: 2.5 (must match PlayerController)

#### Set Up Camera
1. Select Main Camera
2. Add `CameraController` script
3. Assign Player Transform
4. Set camera position (suggested: X:0, Y:5, Z:-10)
5. Adjust offset as needed

#### Create Game Manager
1. Create Empty GameObject
2. Name it "GameManager"
3. Add `GameManager` script
4. Assign all references (will auto-find if not assigned):
   - PlayerController
   - TileManager
   - ObstacleSpawner
   - UIManager

#### Set Up UI

1. **Create Canvas**
   - `GameObject > UI > Canvas`
   - Set Render Mode to "Screen Space - Overlay"
   - Add `UIManager` script

2. **Start Panel**
   - Create Empty child: "StartPanel"
   - Add TextMeshPro Text: "Title" with text "Endless Runner"
   - Add Button: "StartButton" with text "Start Game"
   - Add TextMeshPro Text: "HighScoreText"

3. **Gameplay Panel**
   - Create Empty child: "GameplayPanel"
   - Add TextMeshPro Text: "ScoreText" (top-left)

4. **Game Over Panel**
   - Create Empty child: "GameOverPanel"
   - Add TextMeshPro Text: "GameOverTitle" with text "Game Over"
   - Add TextMeshPro Text: "FinalScoreText"
   - Add TextMeshPro Text: "GameOverHighScoreText"
   - Add Button: "RestartButton" with text "Restart"

5. **Assign UI References in UIManager**
   - Drag each panel and text element to the corresponding field

### 5. Configure Layers and Physics

1. **Create Layers**
   - Edit > Project Settings > Tags and Layers
   - Add "Ground" layer
   - Add "Obstacle" layer

2. **Physics Settings**
   - Edit > Project Settings > Physics 2D
   - Set up layer collision matrix:
     - Player collides with: Ground, Obstacle
     - Obstacle collides with: Player

### 6. Configure for WebGL

1. **Player Settings**
   - `File > Build Settings > WebGL > Player Settings`
   - Company Name: Your name
   - Product Name: Endless Runner

2. **Quality Settings**
   - `Edit > Project Settings > Quality`
   - For WebGL, use "Low" or "Medium" quality preset
   - Disable shadows for better performance

3. **Optimization Tips**
   - Use sprite atlases to reduce draw calls
   - Keep texture sizes reasonable (512x512 or less)
   - Use object pooling (already implemented)
   - Limit particle effects

### 7. Testing

1. Press Play in Unity
2. Controls:
   - **A/Left Arrow**: Move left lane
   - **D/Right Arrow**: Move right lane
   - **W/Up Arrow/Space**: Jump
   - **S/Down Arrow**: Slide

## Customization

### Adjusting Difficulty
In `GameManager.cs`:
- `difficultyIncreaseInterval`: How often difficulty increases
- In `ObstacleSpawner.cs`: Adjust spawn intervals

### Changing Speeds
- `PlayerController`: Jump force, slide duration
- `TileManager`: Scroll speed
- `Obstacle`: Move speed (should match TileManager)

### Adding New Obstacle Types
1. Create new prefab
2. Add `Obstacle` script
3. Add to `ObstacleSpawner` obstacle array
4. Add to Object Pool if using

### Lane Configuration
To change from 3 lanes to different number:
- `PlayerController.cs`: Modify MoveLane() clamp values
- `ObstacleSpawner.cs`: Modify Random.Range(0, 3) to your lane count

## Building for WebGL

1. `File > Build Settings`
2. Select "WebGL"
3. Click "Switch Platform"
4. Click "Build" or "Build and Run"
5. Choose output folder
6. Wait for build to complete
7. Host the build folder on a web server

## Common Issues

**Player falls through ground**
- Check that GroundCheck is positioned correctly
- Verify Ground layer is set on tile
- Check Physics 2D collision matrix

**Obstacles don't spawn**
- Ensure obstacle prefabs are assigned in ObstacleSpawner
- Check that game has started (click Start button)
- Verify player transform is assigned

**UI doesn't show**
- Check that panels are assigned in UIManager
- Ensure Canvas is set to Screen Space - Overlay
- Verify EventSystem exists in scene

**Performance issues on WebGL**
- Use object pooling (already implemented)
- Reduce texture sizes
- Lower quality settings
- Disable post-processing effects

## Next Steps

1. Add visual polish (animations, particles)
2. Add sound effects and music
3. Create multiple obstacle types
4. Add power-ups (invincibility, magnets, etc.)
5. Add lane decorations and background
6. Implement mobile touch controls
7. Add more visual feedback (screen shake, etc.)

## Learning Resources

- Unity 2D Documentation: https://docs.unity3d.com/Manual/2D.html
- Object Pooling: https://docs.unity3d.com/Manual/BestPracticeUnderstandingPerformanceInUnity2.html
- WebGL Optimization: https://docs.unity3d.com/Manual/webgl-performance.html

## License

Free to use for learning and commercial projects. No attribution required.

---

**Happy Game Development! 🎮**
