using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    [SerializeField] private GameObject gameOverUI; // Assign Game Over Panel
    [SerializeField] private GameObject pauseMenuUI; // Assign Pause Panel
    [SerializeField] private GameObject winMenuUI;   // <-- Assign Win / End Screen Panel

    [Header("Scene Names")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool _isGameOver = false;
    private bool _isPaused = false;
    private bool _hasWon = false; // <-- Tracks win state

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (winMenuUI != null) winMenuUI.SetActive(false); // <-- Hide win screen on start

        ResumeGame();
    }

    private void Update()
    {
        // Toggle pause menu with ESC key (unless already dead or won)
        if (Input.GetKeyDown(KeyCode.Escape) && !_isGameOver && !_hasWon)
        {
            if (_isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        _isPaused = true;

        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        _isPaused = false;

        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void TriggerGameOver()
    {
        if (_isGameOver || _hasWon) return;
        _isGameOver = true;

        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (gameOverUI != null) gameOverUI.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    // --- ADDED: Trigger Win Screen when opening the main door ---
    public void TriggerWin()
    {
        if (_hasWon || _isGameOver) return;
        _hasWon = true;

        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (winMenuUI != null) winMenuUI.SetActive(true); // <-- Show Win Screen

        // Unlock cursor so player can click buttons (like Main Menu / Quit)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Freeze time
        Time.timeScale = 0f;
        Debug.Log("You Win! Door opened successfully.");
    }

    // --- BUTTON ACTIONS ---

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}