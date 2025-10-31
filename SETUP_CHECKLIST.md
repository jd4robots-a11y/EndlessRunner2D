# Setup Checklist

Use this checklist to ensure you've set up everything correctly.

## Unity Project Setup
- [ ] Created new Unity 2D project
- [ ] Imported all scripts maintaining folder structure
- [ ] Installed TextMeshPro Essential Resources

## Scene Setup

### Player Setup
- [ ] Created Player sprite GameObject
- [ ] Added "Player" tag
- [ ] Added Rigidbody2D (Freeze Rotation Z)
- [ ] Added BoxCollider2D
- [ ] Added PlayerController script
- [ ] Created GroundCheck child object
- [ ] Positioned GroundCheck at player's feet
- [ ] Assigned GroundCheck to PlayerController

### Ground/Tiles Setup
- [ ] Created GroundTile sprite
- [ ] Sized to 10 units (or your preference)
- [ ] Added BoxCollider2D
- [ ] Set Layer to "Ground"
- [ ] Created prefab in Prefabs folder
- [ ] Removed from scene

### Tile Manager Setup
- [ ] Created TileManager empty GameObject
- [ ] Added TileManager script
- [ ] Assigned GroundTile prefab
- [ ] Assigned Player transform
- [ ] Set Tile Length to match tile size
- [ ] Set Scroll Speed (default: 8)

### Obstacles Setup
- [ ] Created obstacle sprite(s)
- [ ] Added "Obstacle" tag to obstacles
- [ ] Added BoxCollider2D (set as Trigger)
- [ ] Added Obstacle script
- [ ] Created prefabs in Prefabs folder
- [ ] Removed from scene

### Object Pool Setup (Optional)
- [ ] Created ObjectPool empty GameObject
- [ ] Added ObjectPool script
- [ ] Added pool entries for each obstacle type
- [ ] Set pool size (recommended: 10+ per type)

### Obstacle Spawner Setup
- [ ] Created ObstacleSpawner empty GameObject
- [ ] Added ObstacleSpawner script
- [ ] Assigned Player transform
- [ ] Assigned obstacle prefabs array
- [ ] Assigned ObjectPool (if using)
- [ ] Set Lane Distance (default: 2.5)

### Camera Setup
- [ ] Selected Main Camera
- [ ] Added CameraController script
- [ ] Assigned Player transform
- [ ] Set camera position (suggested: 0, 5, -10)
- [ ] Adjusted offset if needed

### Game Manager Setup
- [ ] Created GameManager empty GameObject
- [ ] Added GameManager script
- [ ] Assigned PlayerController
- [ ] Assigned TileManager
- [ ] Assigned ObstacleSpawner
- [ ] Assigned UIManager (after creating UI)

### UI Setup
- [ ] Created Canvas
- [ ] Set Canvas to Screen Space - Overlay
- [ ] Added UIManager script to Canvas
- [ ] Created StartPanel with:
  - [ ] Title text
  - [ ] Start button
  - [ ] High score text
- [ ] Created GameplayPanel with:
  - [ ] Score text
- [ ] Created GameOverPanel with:
  - [ ] Game Over title
  - [ ] Final score text
  - [ ] High score text
  - [ ] Restart button
- [ ] Assigned all UI elements to UIManager

## Configuration

### Layers
- [ ] Created "Ground" layer
- [ ] Created "Obstacle" layer
- [ ] Set GroundTile to Ground layer
- [ ] Set obstacles to Obstacle layer

### Tags
- [ ] Created "Player" tag
- [ ] Created "Obstacle" tag
- [ ] Assigned Player tag to player
- [ ] Assigned Obstacle tag to obstacles

### Physics 2D
- [ ] Configured layer collision matrix
- [ ] Player collides with Ground ✓
- [ ] Player collides with Obstacle ✓

### WebGL Settings
- [ ] Switched platform to WebGL
- [ ] Set Company Name
- [ ] Set Product Name
- [ ] Set Quality to Low/Medium for WebGL

## Testing
- [ ] Pressed Play
- [ ] Start screen appears
- [ ] Click Start button works
- [ ] Player spawns correctly
- [ ] Ground tiles scroll
- [ ] Can move between lanes (A/D or Arrow Keys)
- [ ] Can jump (W/Space/Up Arrow)
- [ ] Can slide (S/Down Arrow)
- [ ] Obstacles spawn
- [ ] Obstacles scroll with ground
- [ ] Collision detection works
- [ ] Score increases over time
- [ ] Game Over screen appears on collision
- [ ] Restart button works
- [ ] High score saves

## Common Setup Mistakes

### Player Falls Through Ground
**Issue**: GroundCheck not positioned correctly
**Fix**: Position GroundCheck child at player's feet (Y: -0.5 from center)

### Obstacles Don't Spawn
**Issue**: Prefabs not assigned
**Fix**: Drag obstacle prefabs to ObstacleSpawner array

### Lane Switching Doesn't Work
**Issue**: Lane distance mismatch
**Fix**: Match lane distance in PlayerController and ObstacleSpawner (default: 2.5)

### UI Doesn't Appear
**Issue**: Panels not assigned
**Fix**: Assign all panel references in UIManager inspector

### Game Doesn't Start
**Issue**: GameManager missing references
**Fix**: Assign all manager references or let it auto-find on Start()

### No Collisions Detected
**Issue**: Physics layers not configured
**Fix**: Check layer collision matrix in Physics 2D settings

## Performance Checklist (WebGL)
- [ ] Using object pooling for obstacles
- [ ] Texture sizes ≤ 512x512
- [ ] Quality set to Low/Medium
- [ ] Shadows disabled
- [ ] No more than 20 GameObjects active at once
- [ ] Using sprite atlases (advanced)

## Ready to Build?
Once all items are checked, you're ready to build for WebGL!

`File > Build Settings > WebGL > Build`

---

**Need help?** Check README.md for detailed instructions.
