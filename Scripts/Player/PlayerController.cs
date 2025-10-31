using UnityEngine;

/// <summary>
/// Controls the player movement in a lane-based endless runner.
/// Handles lane switching, jumping, and sliding mechanics.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Lane Settings")]
    [SerializeField] private int currentLane = 1; // 0 = left, 1 = middle, 2 = right
    [SerializeField] private float laneDistance = 2.5f; // Distance between lanes
    [SerializeField] private float laneChangeSpeed = 10f; // How fast player moves between lanes

    [Header("Movement Settings")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float gravity = -35f;
    [SerializeField] private float slideSpeed = 5f;
    [SerializeField] private float slideDuration = 0.5f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    // Component references
    private Rigidbody2D rb;
    private Collider2D playerCollider;

    // State variables
    private bool isGrounded;
    private bool isSliding;
    private float slideTimer;
    private Vector3 targetPosition;
    private Vector3 originalColliderSize;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();

        // Store original collider size for slide mechanic
        if (playerCollider is BoxCollider2D boxCollider)
        {
            originalColliderSize = boxCollider.size;
        }

        // Set initial position
        UpdateTargetPosition();
        transform.position = targetPosition;

        // Configure Rigidbody2D
        rb.gravityScale = 0; // We'll handle gravity manually for more control
    }

    private void Update()
    {
        // Check if player is on the ground
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Handle input
        HandleInput();

        // Handle sliding timer
        if (isSliding)
        {
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0)
            {
                StopSlide();
            }
        }
    }

    private void FixedUpdate()
    {
        // Apply custom gravity
        if (!isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y + gravity * Time.fixedDeltaTime);
        }
        else
        {
            // Reset vertical velocity when grounded
            if (rb.velocity.y < 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, 0);
            }
        }

        // Smoothly move to target lane position
        Vector3 currentPos = transform.position;
        currentPos.x = Mathf.Lerp(currentPos.x, targetPosition.x, laneChangeSpeed * Time.fixedDeltaTime);
        transform.position = currentPos;
    }

    private void HandleInput()
    {
        // Only allow input if game is running (you'll connect this to GameManager later)
        // Lane switching - Left
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveLane(-1);
        }
        // Lane switching - Right
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveLane(1);
        }

        // Jump
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && isGrounded && !isSliding)
        {
            Jump();
        }

        // Slide
        if ((Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) && isGrounded && !isSliding)
        {
            StartSlide();
        }
    }

    private void MoveLane(int direction)
    {
        // Change lane (0 = left, 1 = middle, 2 = right)
        currentLane += direction;
        currentLane = Mathf.Clamp(currentLane, 0, 2); // Limit to 3 lanes
        UpdateTargetPosition();
    }

    private void UpdateTargetPosition()
    {
        // Calculate target X position based on lane
        // Lane 0 (left) = -laneDistance, Lane 1 (middle) = 0, Lane 2 (right) = +laneDistance
        float targetX = (currentLane - 1) * laneDistance;
        targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    private void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;

        // Shrink collider for sliding under obstacles
        if (playerCollider is BoxCollider2D boxCollider)
        {
            boxCollider.size = new Vector2(originalColliderSize.x, originalColliderSize.y * 0.5f);
            boxCollider.offset = new Vector2(0, -originalColliderSize.y * 0.25f);
        }
    }

    private void StopSlide()
    {
        isSliding = false;

        // Restore original collider size
        if (playerCollider is BoxCollider2D boxCollider)
        {
            boxCollider.size = new Vector2(originalColliderSize.x, originalColliderSize.y);
            boxCollider.offset = Vector2.zero;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Handle collision with obstacles
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // Game Over - will be connected to GameManager
            Debug.Log("Hit obstacle! Game Over!");
            // GameManager.Instance.GameOver();
        }
    }

    // Visualize ground check in editor
    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    // Public method to reset player (for game restart)
    public void ResetPlayer()
    {
        currentLane = 1;
        UpdateTargetPosition();
        transform.position = targetPosition;
        rb.velocity = Vector2.zero;
        if (isSliding)
        {
            StopSlide();
        }
    }
}
