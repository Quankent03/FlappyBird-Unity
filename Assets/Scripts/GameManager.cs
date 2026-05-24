using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public bool isGameOver = false;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public GameObject gameOverCanvas;

    [Header("Audio")]
    public AudioSource pointAudioSource;

    private void Awake()
    {
        // Setup Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Time.timeScale = 1f; // Ensure time is running when game starts
        UpdateScoreText();
        gameOverCanvas.SetActive(false);
    }

    public void AddScore()
    {
        if (isGameOver) return;

        score++;
        UpdateScoreText();
        
        // Play point sound
        if (pointAudioSource != null)
        {
            pointAudioSource.Play();
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        gameOverCanvas.SetActive(true);
        Time.timeScale = 0f; // Pause the game
    }

    public void RestartGame()
    {
        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
