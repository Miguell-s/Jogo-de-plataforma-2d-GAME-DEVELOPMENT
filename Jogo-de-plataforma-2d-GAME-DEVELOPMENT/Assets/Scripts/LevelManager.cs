using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    
    [Header("Checkpoint")]
    public GameObject checkpointPrefab;
    
    [Header("Level End")]
    public Transform levelEnd;
    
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
    
    void Update()
    {
        CheckLevelEnd();
    }
    
    void CheckLevelEnd()
    {
        if (levelEnd == null) return;
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float distance = Vector2.Distance(player.transform.position, levelEnd.position);
            if (distance < 1f)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.Victory();
                }
            }
        }
    }
    
    public void ActivateCheckpoint(GameObject checkpoint)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetCheckpoint(checkpoint.transform.position);
        }
    }
}
