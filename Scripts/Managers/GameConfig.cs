using UnityEngine;

/// <summary>
/// Centralized game configuration for easy tweaking.
/// Create a ScriptableObject from this to store game settings.
/// Right-click in Project > Create > Game Config
/// </summary>
[CreateAssetMenu(fileName = "GameConfig", menuName = "Game Config", order = 1)]
public class GameConfig : ScriptableObject
{
    [Header("Lane Settings")]
    [Tooltip("Distance between lanes (must match in all scripts)")]
    public float laneDistance = 2.5f;

    [Tooltip("Number of lanes (typically 3)")]
    public int numberOfLanes = 3;

    [Header("Player Movement")]
    [Tooltip("How fast player switches between lanes")]
    public float laneChangeSpeed = 10f;

    [Tooltip("Jump force applied to player")]
    public float jumpForce = 12f;

    [Tooltip("Custom gravity value")]
    public float gravity = -35f;

    [Tooltip("How long the slide lasts")]
    public float slideDuration = 0.5f;

    [Header("Scrolling Speed")]
    [Tooltip("Initial ground/obstacle scroll speed")]
    public float initialScrollSpeed = 8f;

    [Tooltip("How much to increase speed during difficulty progression")]
    public float speedIncrease = 0.5f;

    [Header("Obstacle Spawning")]
    [Tooltip("Minimum time between obstacle spawns")]
    public float minSpawnInterval = 1.5f;

    [Tooltip("Maximum time between obstacle spawns")]
    public float maxSpawnInterval = 3f;

    [Tooltip("How far ahead of player to spawn obstacles")]
    public float spawnDistance = 40f;

    [Tooltip("Absolute minimum spawn interval (difficulty cap)")]
    public float absoluteMinInterval = 0.8f;

    [Header("Scoring")]
    [Tooltip("Score points earned per second")]
    public float scorePerSecond = 10f;

    [Tooltip("Initial score multiplier")]
    public float scoreMultiplier = 1f;

    [Tooltip("How much to increase multiplier on difficulty increase")]
    public float multiplierIncrease = 0.1f;

    [Header("Difficulty Progression")]
    [Tooltip("Seconds between difficulty increases")]
    public float difficultyIncreaseInterval = 30f;

    [Tooltip("How much to decrease spawn intervals each difficulty increase")]
    public float difficultyIncreaseRate = 0.1f;

    [Header("WebGL Optimization")]
    [Tooltip("Number of objects to pre-instantiate in object pool per type")]
    public int poolSize = 10;

    [Tooltip("Number of ground tiles to keep active")]
    public int numberOfTiles = 5;

    [Tooltip("Length of each ground tile")]
    public float tileLength = 10f;

    [Header("Visual Settings")]
    [Tooltip("Camera offset from player")]
    public Vector3 cameraOffset = new Vector3(0, 5, -10);

    [Tooltip("Camera smoothing speed")]
    public float cameraSmoothSpeed = 0.125f;

    // Validation
    private void OnValidate()
    {
        // Ensure reasonable values
        laneDistance = Mathf.Max(0.1f, laneDistance);
        numberOfLanes = Mathf.Clamp(numberOfLanes, 1, 5);
        jumpForce = Mathf.Max(1f, jumpForce);
        gravity = Mathf.Min(-1f, gravity);
        initialScrollSpeed = Mathf.Max(1f, initialScrollSpeed);
        minSpawnInterval = Mathf.Max(0.1f, minSpawnInterval);
        maxSpawnInterval = Mathf.Max(minSpawnInterval + 0.1f, maxSpawnInterval);
        scorePerSecond = Mathf.Max(0f, scorePerSecond);
        poolSize = Mathf.Max(1, poolSize);
        numberOfTiles = Mathf.Max(3, numberOfTiles);
    }
}
