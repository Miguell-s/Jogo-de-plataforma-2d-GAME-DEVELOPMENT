using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;
    public float wallClimbSpeed = 3f;
    public float wallSlideSpeed = 2f;
    public Vector2 wallJumpForce = new Vector2(8f, 10f);
    
    [Header("Settings")]
    public bool enableDoubleJump = true;
    public bool enableWallJump = true;
    public bool enableWallClimb = true;
    
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    
    [Header("Wall Check")]
    public Transform wallCheck;
    public float wallCheckDistance = 0.5f;
    public LayerMask wallLayer;
    
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    
    private float horizontalInput;
    private float verticalInput;
    private bool isGrounded;
    private bool isTouchingWall;
    private bool isWallSliding;
    private bool isWallClimbing;
    private bool canDoubleJump;
    private int extraJumps;
    private bool isFacingRight = true;
    private bool isDead = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        extraJumps = enableDoubleJump ? 1 : 0;
    }
    
    void Update()
    {
        if (isDead) return;
        
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        
        CheckGround();
        CheckWall();
        
        HandleJump();
        HandleWallSlide();
        HandleWallClimb();
        
        UpdateAnimator();
        FlipSprite();
    }
    
    void FixedUpdate()
    {
        if (isDead) return;
        
        HandleMovement();
    }
    
    void HandleMovement()
    {
        if (isWallClimbing) return;
        
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        rb.velocity = new Vector2(horizontalInput * currentSpeed, rb.velocity.y);
    }
    
    void HandleJump()
    {
        if (isGrounded)
        {
            canDoubleJump = true;
            extraJumps = enableDoubleJump ? 1 : 0;
        }
        
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                PlayJumpSound();
            }
            else if (isWallSliding && enableWallJump)
            {
                WallJump();
            }
            else if (canDoubleJump && extraJumps > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                extraJumps--;
                PlayJumpSound();
            }
        }
    }
    
    void WallJump()
    {
        rb.velocity = new Vector2(-horizontalInput * wallJumpForce.x, wallJumpForce.y);
        isFacingRight = !isFacingRight;
        PlayJumpSound();
    }
    
    void HandleWallSlide()
    {
        if (isTouchingWall && !isGrounded && horizontalInput != 0)
        {
            isWallSliding = true;
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -wallSlideSpeed, float.MaxValue));
        }
        else
        {
            isWallSliding = false;
        }
    }
    
    void HandleWallClimb()
    {
        if (!enableWallClimb) return;
        
        if (isTouchingWall && verticalInput != 0)
        {
            isWallClimbing = true;
            rb.velocity = new Vector2(rb.velocity.x, verticalInput * wallClimbSpeed);
            rb.gravityScale = 0;
        }
        else
        {
            isWallClimbing = false;
            rb.gravityScale = 3f;
        }
    }
    
    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    
    void CheckWall()
    {
        isTouchingWall = Physics2D.Raycast(wallCheck.position, Vector2.right * (isFacingRight ? 1 : -1), wallCheckDistance, wallLayer);
    }
    
    void FlipSprite()
    {
        if (horizontalInput > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (horizontalInput < 0 && isFacingRight)
        {
            Flip();
        }
    }
    
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    
    void UpdateAnimator()
    {
        anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsJumping", !isGrounded && rb.velocity.y > 0);
        anim.SetBool("IsFalling", !isGrounded && rb.velocity.y < 0);
        anim.SetBool("IsWallSliding", isWallSliding);
        anim.SetBool("IsWallClimbing", isWallClimbing);
        anim.SetBool("IsDead", isDead);
    }
    
    void PlayJumpSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayJumpSound();
        }
    }
    
    public void TakeDamage()
    {
        if (isDead) return;
        
        isDead = true;
        anim.SetTrigger("TakeDamage");
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDamageSound();
        }
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayerDeath();
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        
        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + Vector3.right * (isFacingRight ? 1 : -1) * wallCheckDistance);
        }
    }
}
