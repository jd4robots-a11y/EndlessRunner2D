using UnityEngine;

/// <summary>
/// Simple camera controller that follows the player smoothly.
/// For a 2D lane-based runner, the camera typically stays at a fixed position.
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -10); // Camera offset from player
    [SerializeField] private float smoothSpeed = 0.125f; // How smoothly camera follows
    [SerializeField] private bool followPlayer = true;

    [Header("References")]
    [SerializeField] private Transform playerTransform;

    private Vector3 velocity = Vector3.zero;

    private void Start()
    {
        // Auto-find player if not assigned
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        // Set initial position
        if (playerTransform != null && followPlayer)
        {
            transform.position = playerTransform.position + offset;
        }
    }

    private void LateUpdate()
    {
        if (playerTransform == null || !followPlayer) return;

        // Calculate desired position
        Vector3 desiredPosition = playerTransform.position + offset;

        // For a lane-based runner, you might want to keep Z fixed
        // and only follow X (lane switching) and Y (jumping)
        // Uncomment the line below if you want fixed Z:
        // desiredPosition.z = transform.position.z;

        // Smoothly move camera to desired position
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);
        transform.position = smoothedPosition;
    }

    /// <summary>
    /// Alternative: Fixed camera position (common for endless runners)
    /// Enable this if you want the camera to stay completely still
    /// </summary>
    public void SetFixedCamera(Vector3 position, Quaternion rotation)
    {
        followPlayer = false;
        transform.position = position;
        transform.rotation = rotation;
    }
}
