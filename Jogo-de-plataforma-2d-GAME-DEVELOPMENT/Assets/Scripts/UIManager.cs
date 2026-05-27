using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    [Header("HUD Elements")]
    public Text livesText;
    public Text scoreText;
    public Text collectiblesText;
    public Text timeText;
    
    [Header("Menus")]
    public GameObject mainMenu;
    public GameObject pauseMenu;
    public GameObject gameOverScreen;
    public GameObject victoryScreen;
    public GameObject hud;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        ShowMainMenu();
    }
    
    public void UpdateUI(int lives, int score, int collectibles, float time)
    {
        if (livesText != null)
            livesText.text = "Vidas: " + lives;
        
        if (scoreText != null)
            scoreText.text = "Pontuação: " + score;
        
        if (collectiblesText != null)
            collectiblesText.text = "Coletáveis: " + collectibles;
        
        if (timeText != null)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            timeText.text = string.Format("Tempo: {0:00}:{1:00}", minutes, seconds);
        }
    }
    
    public void ShowMainMenu()
    {
        if (mainMenu != null) mainMenu.SetActive(true);
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (victoryScreen != null) victoryScreen.SetActive(false);
        if (hud != null) hud.SetActive(false);
    }
    
    public void TogglePauseMenu(bool isPaused)
    {
        if (pauseMenu != null)
            pauseMenu.SetActive(isPaused);
    }
    
    public void ShowGameOverScreen()
    {
        if (gameOverScreen != null) gameOverScreen.SetActive(true);
        if (hud != null) hud.SetActive(false);
    }
    
    public void ShowVictoryScreen()
    {
        if (victoryScreen != null) victoryScreen.SetActive(true);
        if (hud != null) hud.SetActive(false);
    }
    
    public void StartGame()
    {
        if (mainMenu != null) mainMenu.SetActive(false);
        if (hud != null) hud.SetActive(true);
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }
    }
    
    public void OnStartButtonClicked()
    {
        PlayButtonSound();
        StartGame();
    }
    
    public void OnResumeButtonClicked()
    {
        PlayButtonSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TogglePause();
        }
    }
    
    public void OnRestartButtonClicked()
    {
        PlayButtonSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartLevel();
        }
    }
    
    public void OnQuitButtonClicked()
    {
        PlayButtonSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
    }
    
    void PlayButtonSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonSound();
        }
    }
}
