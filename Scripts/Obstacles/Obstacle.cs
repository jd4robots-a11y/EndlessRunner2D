using UnityEngine;

/// <summary>
/// Base obstacle script that moves with the level and handles cleanup.
/// Attach this to obstacle prefabs.
/// </summary>
public class Obstacle : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f; // Should match TileManager scroll speed
    [SerializeField] private float destroyDistance = 20f; // How far behind player before cleanup

    private Transform playerTransform;
    private ObjectPool objectPool;

    private void Start()
    {
        // Find player (cache for performance)
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        // Find object pool
        objectPool = FindObjectOfType<ObjectPool>();
    }

    private void Update()
    {
        // Move obstacle backwards (creating forward movement illusion)
        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

        // Cleanup if obstacle is too far behind player
        if (playerTransform != null)
        {
            if (transform.position.z < playerTransform.position.z - destroyDistance)
            {
                CleanupObstacle();
            }
        }
    }

    private void CleanupObstacle()
    {
        // Return to pool or destroy
        if (objectPool != null)
        {
            objectPool.ReturnToPool(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Synchronize speed with tile manager
    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }
}
