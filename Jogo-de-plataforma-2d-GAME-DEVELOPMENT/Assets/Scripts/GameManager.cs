using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Game Settings")]
    public int playerLives = 3;
    public int score = 0;
    public int collectibles = 0;
    public float levelTime = 0f;
    
    [Header("Checkpoints")]
    public Vector3 currentCheckpoint;
    public bool hasCheckpoint = false;
    
    private bool isPaused = false;
    private bool isGameOver = false;
    private bool isVictory = false;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        ResetGame();
    }
    
    void Update()
    {
        if (!isGameOver && !isVictory)
        {
            levelTime += Time.deltaTime;
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateUI(playerLives, score, collectibles, levelTime);
        }
    }
    
    public void TogglePause()
    {
        if (isGameOver || isVictory) return;
        
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.TogglePauseMenu(isPaused);
        }
    }
    
    public void AddScore(int points)
    {
        score += points;
    }
    
    public void AddCollectible()
    {
        collectibles++;
        AddScore(100);
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCollectSound();
        }
    }
    
    public void SetCheckpoint(Vector3 checkpointPos)
    {
        currentCheckpoint = checkpointPos;
        hasCheckpoint = true;
    }
    
    public void PlayerDeath()
    {
        playerLives--;
        
        if (playerLives <= 0)
        {
            GameOver();
        }
        else
        {
            RespawnPlayer();
        }
    }
    
    void RespawnPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if (hasCheckpoint)
            {
                player.transform.position = currentCheckpoint;
            }
            else
            {
                player.transform.position = Vector3.zero;
            }
            
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.enabled = true;
            }
        }
    }
    
    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOverScreen();
        }
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDeathSound();
        }
    }
    
    public void Victory()
    {
        isVictory = true;
        Time.timeScale = 0f;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowVictoryScreen();
        }
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayVictorySound();
        }
    }
    
    public void ResetGame()
    {
        playerLives = 3;
        score = 0;
        collectibles = 0;
        levelTime = 0f;
        isGameOver = false;
        isVictory = false;
        isPaused = false;
        hasCheckpoint = false;
        Time.timeScale = 1f;
    }
    
    public void LoadScene(string sceneName)
    {
        ResetGame();
        SceneManager.LoadScene(sceneName);
    }
    
    public void RestartLevel()
    {
        ResetGame();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
}
