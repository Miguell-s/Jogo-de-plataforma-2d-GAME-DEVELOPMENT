using UnityEngine;

public class CollectibleSystem : MonoBehaviour
{
    public enum CollectibleType
    {
        Coin,
        Health,
        Key
    }
    
    public CollectibleType collectibleType;
    public int points = 100;
    public int healthRestore = 1;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Collect();
        }
    }
    
    void Collect()
    {
        switch (collectibleType)
        {
            case CollectibleType.Coin:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddCollectible();
                }
                break;
            
            case CollectibleType.Health:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.playerLives = Mathf.Min(GameManager.Instance.playerLives + healthRestore, 5);
                    GameManager.Instance.AddScore(points);
                }
                break;
            
            case CollectibleType.Key:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(points);
                }
                break;
        }
        
        Destroy(gameObject);
    }
}
