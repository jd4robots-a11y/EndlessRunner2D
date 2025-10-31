using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Spawns obstacles in random lanes at varying intervals.
/// Difficulty increases over time by spawning more frequently.
/// </summary>
public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private float spawnDistance = 40f; // How far ahead to spawn
    [SerializeField] private float minSpawnInterval = 1.5f; // Minimum time between spawns
    [SerializeField] private float maxSpawnInterval = 3f; // Maximum time between spawns
    [SerializeField] private float laneDistance = 2.5f; // Must match PlayerController

    [Header("Obstacle Prefabs")]
    [SerializeField] private GameObject[] obstaclePrefabs; // Different obstacle types

    [Header("Difficulty Progression")]
    [SerializeField] private float difficultyIncreaseRate = 0.1f; // How much to decrease intervals
    [SerializeField] private float minInterval = 0.8f; // Don't go faster than this

    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private ObjectPool objectPool;

    // Spawning state
    private float nextSpawnTime;
    private bool isGameActive = true;
    private float currentMinInterval;
    private float currentMaxInterval;

    private void Start()
    {
        currentMinInterval = minSpawnInterval;
        currentMaxInterval = maxSpawnInterval;
        ScheduleNextSpawn();
    }

    private void Update()
    {
        if (!isGameActive) return;

        // Check if it's time to spawn
        if (Time.time >= nextSpawnTime)
        {
            SpawnObstacle();
            ScheduleNextSpawn();
        }
    }

    private void SpawnObstacle()
    {
        if (obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning("No obstacle prefabs assigned!");
            return;
        }

        // Choose random obstacle type
        GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

        // Choose random lane (0, 1, or 2)
        int lane = Random.Range(0, 3);
        float xPosition = (lane - 1) * laneDistance;

        // Spawn position (ahead of player)
        Vector3 spawnPosition = new Vector3(xPosition, 0, playerTransform.position.z + spawnDistance);

        // Use object pool if available, otherwise instantiate
        GameObject obstacle;
        if (objectPool != null)
        {
            obstacle = objectPool.SpawnFromPool(obstaclePrefab.name, spawnPosition, Quaternion.identity);
        }
        else
        {
            obstacle = Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        }
    }

    private void ScheduleNextSpawn()
    {
        // Random interval between min and max
        float interval = Random.Range(currentMinInterval, currentMaxInterval);
        nextSpawnTime = Time.time + interval;
    }

    /// <summary>
    /// Increase difficulty by reducing spawn intervals
    /// </summary>
    public void IncreaseDifficulty()
    {
        currentMinInterval = Mathf.Max(minInterval, currentMinInterval - difficultyIncreaseRate);
        currentMaxInterval = Mathf.Max(minInterval + 0.5f, currentMaxInterval - difficultyIncreaseRate);
    }

    /// <summary>
    /// Pause/resume spawning
    /// </summary>
    public void SetGameActive(bool active)
    {
        isGameActive = active;
    }

    /// <summary>
    /// Reset spawner for new game
    /// </summary>
    public void ResetSpawner()
    {
        currentMinInterval = minSpawnInterval;
        currentMaxInterval = maxSpawnInterval;
        ScheduleNextSpawn();
    }
}
