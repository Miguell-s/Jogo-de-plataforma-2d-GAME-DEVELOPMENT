using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public Transform leftPoint;
    public Transform rightPoint;
    public float moveSpeed = 2f;
    public float waitTime = 1f;
    
    [Header("Damage Settings")]
    public int damage = 1;
    public float knockbackForce = 5f;
    
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    
    private bool movingRight = true;
    private bool isWaiting = false;
    private float waitCounter;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        
        if (leftPoint != null) leftPoint.parent = null;
        if (rightPoint != null) rightPoint.parent = null;
        
        waitCounter = waitTime;
    }
    
    void Update()
    {
        if (isWaiting)
        {
            waitCounter -= Time.deltaTime;
            if (waitCounter <= 0)
            {
                isWaiting = false;
                movingRight = !movingRight;
                FlipSprite();
            }
        }
        else
        {
            Patrol();
        }
        
        UpdateAnimator();
    }
    
    void Patrol()
    {
        if (movingRight)
        {
            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
            if (transform.position.x >= rightPoint.position.x)
            {
                isWaiting = true;
                waitCounter = waitTime;
            }
        }
        else
        {
            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
            if (transform.position.x <= leftPoint.position.x)
            {
                isWaiting = true;
                waitCounter = waitTime;
            }
        }
    }
    
    void FlipSprite()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    
    void UpdateAnimator()
    {
        anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
    }
    
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerController player = other.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                Vector2 knockbackDirection = (other.transform.position - transform.position).normalized;
                Rigidbody2D playerRb = other.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
                }
                
                player.TakeDamage();
            }
        }
    }
}
