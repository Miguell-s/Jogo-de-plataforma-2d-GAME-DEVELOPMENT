using UnityEngine;

public class SkeletonKnight : MonoBehaviour
{
    [Header("Patrol Settings")]
    public Transform leftPatrolPoint;
    public Transform rightPatrolPoint;
    public float moveSpeed = 1.5f;
    public float waitTimeAtPoints = 1.5f;
    
    [Header("Combat Settings")]
    public int damage = 1;
    public float knockbackStrength = 7f;
    public float attackRange = 1.2f;
    public float attackCooldown = 2f;
    
    [Header("Health Settings")]
    public int maxHealth = 3;
    private int currentHealth;
    
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    
    private bool isMovingRight = true;
    private bool isWaiting = false;
    private float waitCounter;
    private float lastAttackTime;
    private Transform player;
    private bool isDead = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        
        if (leftPatrolPoint != null) leftPatrolPoint.parent = null;
        if (rightPatrolPoint != null) rightPatrolPoint.parent = null;
        
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        waitCounter = waitTimeAtPoints;
    }
    
    void Update()
    {
        if (isDead) return;
        
        if (player != null && Vector2.Distance(transform.position, player.position) < attackRange)
        {
            TryAttack();
        }
        else
        {
            Patrol();
        }
        
        UpdateAnimator();
    }
    
    void Patrol()
    {
        if (isWaiting)
        {
            waitCounter -= Time.deltaTime;
            if (waitCounter <= 0)
            {
                isWaiting = false;
                isMovingRight = !isMovingRight;
                FlipSprite();
            }
        }
        else
        {
            if (isMovingRight)
            {
                rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
                if (transform.position.x >= rightPatrolPoint.position.x)
                {
                    isWaiting = true;
                    waitCounter = waitTimeAtPoints;
                }
            }
            else
            {
                rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
                if (transform.position.x <= leftPatrolPoint.position.x)
                {
                    isWaiting = true;
                    waitCounter = waitTimeAtPoints;
                }
            }
        }
    }
    
    void TryAttack()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }
    
    void Attack()
    {
        anim.SetTrigger("Attack");
        
        if (player != null)
        {
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                Vector2 knockbackDirection = (player.position - transform.position).normalized;
                Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.AddForce(knockbackDirection * knockbackStrength, ForceMode2D.Impulse);
                }
                
                playerController.TakeDamage();
            }
        }
    }
    
    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;
        
        currentHealth -= damageAmount;
        anim.SetTrigger("TakeDamage");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        isDead = true;
        anim.SetBool("IsDead", true);
        rb.velocity = Vector2.zero;
        
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }
        
        Destroy(gameObject, 2f);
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
        anim.SetBool("IsDead", isDead);
    }
}
