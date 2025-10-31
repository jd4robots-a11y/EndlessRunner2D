using UnityEngine;
using UnityEngine.UI;
using TMPro; // Using TextMeshPro for better text rendering

/// <summary>
/// Manages all UI elements: start screen, gameplay HUD, and game over screen.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Gameplay UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    [Header("Game Over UI")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI gameOverHighScoreText;

    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button restartButton;

    private int currentHighScore = 0;

    private void Start()
    {
        // Load high score from PlayerPrefs
        currentHighScore = PlayerPrefs.GetInt("HighScore", 0);

        // Setup button listeners
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClicked);
        }
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartButtonClicked);
        }

        // Initialize UI
        ShowStartScreen();
    }

    /// <summary>
    /// Show the start screen
    /// </summary>
    public void ShowStartScreen()
    {
        SetPanelActive(startPanel, true);
        SetPanelActive(gameplayPanel, false);
        SetPanelActive(gameOverPanel, false);

        // Display high score on start screen
        if (highScoreText != null)
        {
            highScoreText.text = $"High Score: {currentHighScore}";
        }
    }

    /// <summary>
    /// Show gameplay HUD
    /// </summary>
    public void ShowGameplay()
    {
        SetPanelActive(startPanel, false);
        SetPanelActive(gameplayPanel, true);
        SetPanelActive(gameOverPanel, false);

        // Initialize score display
        UpdateScore(0);
    }

    /// <summary>
    /// Show game over screen
    /// </summary>
    public void ShowGameOver(int finalScore)
    {
        SetPanelActive(startPanel, false);
        SetPanelActive(gameplayPanel, false);
        SetPanelActive(gameOverPanel, true);

        // Update final score
        if (finalScoreText != null)
        {
            finalScoreText.text = $"Score: {finalScore}";
        }

        // Check and update high score
        if (finalScore > currentHighScore)
        {
            currentHighScore = finalScore;
            PlayerPrefs.SetInt("HighScore", currentHighScore);
            PlayerPrefs.Save();

            if (gameOverHighScoreText != null)
            {
                gameOverHighScoreText.text = $"New High Score: {currentHighScore}!";
            }
        }
        else
        {
            if (gameOverHighScoreText != null)
            {
                gameOverHighScoreText.text = $"High Score: {currentHighScore}";
            }
        }
    }

    /// <summary>
    /// Update the score display during gameplay
    /// </summary>
    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }

    private void OnStartButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }

    private void OnRestartButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }

    private void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
    }
}
