using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Main game manager using Singleton pattern.
/// Handles game states, scoring, and difficulty progression.
/// </summary>
public class GameManager : MonoBehaviour
{
    // Singleton instance
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    [SerializeField] private bool isGameStarted = false;
    [SerializeField] private bool isGameOver = false;

    [Header("Scoring")]
    [SerializeField] private float score = 0f;
    [SerializeField] private float scoreMultiplier = 1f;
    [SerializeField] private float scorePerSecond = 10f;

    [Header("Difficulty Progression")]
    [SerializeField] private float difficultyIncreaseInterval = 30f; // Increase difficulty every 30 seconds
    [SerializeField] private float timeSinceLastIncrease = 0f;

    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private TileManager tileManager;
    [SerializeField] private ObstacleSpawner obstacleSpawner;
    [SerializeField] private UIManager uiManager;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Auto-find references if not assigned
        if (playerController == null)
            playerController = FindObjectOfType<PlayerController>();
        if (tileManager == null)
            tileManager = FindObjectOfType<TileManager>();
        if (obstacleSpawner == null)
            obstacleSpawner = FindObjectOfType<ObstacleSpawner>();
        if (uiManager == null)
            uiManager = FindObjectOfType<UIManager>();

        // Show start screen
        if (uiManager != null)
        {
            uiManager.ShowStartScreen();
        }
    }

    private void Update()
    {
        if (isGameStarted && !isGameOver)
        {
            // Increase score over time
            score += scorePerSecond * scoreMultiplier * Time.deltaTime;

            // Update UI
            if (uiManager != null)
            {
                uiManager.UpdateScore(Mathf.FloorToInt(score));
            }

            // Difficulty progression
            timeSinceLastIncrease += Time.deltaTime;
            if (timeSinceLastIncrease >= difficultyIncreaseInterval)
            {
                IncreaseDifficulty();
                timeSinceLastIncrease = 0f;
            }
        }
    }

    /// <summary>
    /// Start the game (called from UI button)
    /// </summary>
    public void StartGame()
    {
        isGameStarted = true;
        isGameOver = false;
        score = 0f;
        timeSinceLastIncrease = 0f;

        if (uiManager != null)
        {
            uiManager.ShowGameplay();
        }

        // Reset all systems
        if (playerController != null)
        {
            playerController.ResetPlayer();
        }
        if (tileManager != null)
        {
            tileManager.SetGameActive(true);
        }
        if (obstacleSpawner != null)
        {
            obstacleSpawner.SetGameActive(true);
            obstacleSpawner.ResetSpawner();
        }
    }

    /// <summary>
    /// End the game (called when player hits obstacle)
    /// </summary>
    public void GameOver()
    {
        if (isGameOver) return; // Prevent multiple calls

        isGameOver = true;

        // Stop all systems
        if (tileManager != null)
        {
            tileManager.SetGameActive(false);
        }
        if (obstacleSpawner != null)
        {
            obstacleSpawner.SetGameActive(false);
        }

        // Show game over screen
        if (uiManager != null)
        {
            uiManager.ShowGameOver(Mathf.FloorToInt(score));
        }
    }

    /// <summary>
    /// Restart the game (called from UI button)
    /// </summary>
    public void RestartGame()
    {
        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Increase game difficulty
    /// </summary>
    private void IncreaseDifficulty()
    {
        Debug.Log("Difficulty increased!");

        // Increase scroll speed
        if (tileManager != null)
        {
            tileManager.IncreaseSpeed(0.5f);
        }

        // Increase obstacle spawn rate
        if (obstacleSpawner != null)
        {
            obstacleSpawner.IncreaseDifficulty();
        }

        // Optional: increase score multiplier
        scoreMultiplier += 0.1f;
    }

    // Public getters
    public bool IsGameStarted() => isGameStarted;
    public bool IsGameOver() => isGameOver;
    public float GetScore() => score;
}
