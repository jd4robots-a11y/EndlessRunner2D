using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages the infinite scrolling ground tiles using object pooling.
/// Recycles tiles as they move off-screen for optimal performance.
/// </summary>
public class TileManager : MonoBehaviour
{
    [Header("Tile Settings")]
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private int numberOfTiles = 5; // Number of tiles visible at once
    [SerializeField] private float tileLength = 10f; // Length of each tile
    [SerializeField] private float scrollSpeed = 8f;

    [Header("References")]
    [SerializeField] private Transform playerTransform;

    // Tile management
    private List<GameObject> activeTiles = new List<GameObject>();
    private float spawnZ = 0f;
    private float lastTileEndZ = 0f;

    private bool isGameActive = true;

    private void Start()
    {
        // Spawn initial tiles
        for (int i = 0; i < numberOfTiles; i++)
        {
            SpawnTile();
        }
    }

    private void Update()
    {
        if (!isGameActive) return;

        // Move all tiles backwards (creating forward movement illusion)
        foreach (GameObject tile in activeTiles)
        {
            tile.transform.Translate(Vector3.back * scrollSpeed * Time.deltaTime);
        }

        // Check if we need to spawn a new tile and recycle old ones
        if (activeTiles.Count > 0)
        {
            float playerZ = playerTransform.position.z;

            // Spawn new tile if player is approaching the end of visible tiles
            if (spawnZ - playerZ < numberOfTiles * tileLength)
            {
                SpawnTile();
            }

            // Recycle tile if it's far behind the player
            if (activeTiles[0].transform.position.z < playerZ - tileLength * 2)
            {
                RecycleTile();
            }
        }
    }

    private void SpawnTile()
    {
        GameObject tile;

        // Create new tile
        tile = Instantiate(tilePrefab, transform);
        tile.transform.position = new Vector3(0, 0, spawnZ);

        activeTiles.Add(tile);
        spawnZ += tileLength;
        lastTileEndZ = spawnZ;
    }

    private void RecycleTile()
    {
        // Move the first tile to the end
        GameObject tile = activeTiles[0];
        activeTiles.RemoveAt(0);

        tile.transform.position = new Vector3(0, 0, lastTileEndZ);
        activeTiles.Add(tile);

        lastTileEndZ += tileLength;
    }

    // Public method to pause/resume tile movement
    public void SetGameActive(bool active)
    {
        isGameActive = active;
    }

    // Public method to get current scroll speed (useful for other systems)
    public float GetScrollSpeed()
    {
        return scrollSpeed;
    }

    // Public method to increase difficulty
    public void IncreaseSpeed(float amount)
    {
        scrollSpeed += amount;
    }

    // Reset tiles for new game
    public void ResetTiles()
    {
        // Clear all tiles
        foreach (GameObject tile in activeTiles)
        {
            Destroy(tile);
        }
        activeTiles.Clear();

        // Reset spawn position
        spawnZ = 0f;
        lastTileEndZ = 0f;

        // Respawn initial tiles
        for (int i = 0; i < numberOfTiles; i++)
        {
            SpawnTile();
        }
    }
}
