using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool isActivated = false;
    private Animator anim;
    
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") && !isActivated)
        {
            ActivateCheckpoint();
        }
    }
    
    void ActivateCheckpoint()
    {
        isActivated = true;
        
        if (anim != null)
        {
            anim.SetTrigger("Activate");
        }
        
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.ActivateCheckpoint(gameObject);
        }
    }
}
