using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{
    private enum GameState { Menu, Playing, GameOver }
    private GameState currentState;

    [Header("UI Panels")]
    public GameObject menuPanel;       // has only the Start button
    public GameObject gameOverPanel;   // has only the Restart button

    [Header("Buttons")]
    public Button startButton;
    public Button restartButton;

    [Header("Game Settings")]
    public float gameDuration = 10f;   // game ends after this many seconds
    private float timer;

    void Start()
    {
        startButton.onClick.AddListener(StartGame);
        restartButton.onClick.AddListener(RestartGame);

        SetState(GameState.Menu);
    }

    void Update()
    {
        if (currentState != GameState.Playing) return;

        // ---- Your game logic goes here ----
        timer -= Time.deltaTime;

        // End condition (replace with your own, e.g. player dies)
        if (timer <= 0f)
        {
            SetState(GameState.GameOver);
        }
    }

    void SetState(GameState newState)
    {
        currentState = newState;

        menuPanel.SetActive(newState == GameState.Menu);
        gameOverPanel.SetActive(newState == GameState.GameOver);

        // Pause the game when not playing
        Time.timeScale = (newState == GameState.Playing) ? 1f : 0f;
    }

    void StartGame()
    {
        timer = gameDuration;
        SetState(GameState.Playing);
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}