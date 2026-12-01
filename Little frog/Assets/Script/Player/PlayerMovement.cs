using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    //[SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float walkSpeed = 1.5f;
    [SerializeField] private float runSpeed = 6f;
    
    
    private Vector2 moveInput;
    private Vector2 lastMoveDirection = Vector2.down;

    // DASH VARIABLES
    [SerializeField] private float dashSpeed = 10f;
    [SerializeField] private float dashDuration = 0.15f;

    private Vector2 dashDirection;
    private float dashTimer;

    [SerializeField] private float dashCooldown = 0.5f;
    private float dashCooldownTimer = 0f;

    // HEALTH BAR
    public int maxHealth = 100;
    public int currentHealth;

    public HealthBar healthBar;

    //ATTACK
    public PlayerAttack playerattack;
   
    public Transform Attackarea;


    //KNOCKBACK
    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float knockbackDuration = 0.25f;

    private float knockbackTimer;
    private Vector2 knockbackDirection;
    private bool applyKnockback;

    enum PlayerState { IDLE, WALK, RUNNING, DASH, ATTACK, KNOCKBACK}



    private PlayerState currentState  = PlayerState.IDLE;
    private bool isSprinting = false;

    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);

    }


    private void Update()
    {
    
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        

        switch (currentState)
        {
            case PlayerState.IDLE:
                Idle();
                break;

            case PlayerState.WALK:
                Walk();
                break;

            case PlayerState.RUNNING:
                Running();
                break;

            case PlayerState.DASH:
                Dash();
                break;
            case PlayerState.KNOCKBACK:
                Knockback();
                break;
            
                

        }
    }



    public void UDieFuckingIdiot(int damage, Vector2 enemyPosition)
    {

        currentHealth -= damage;

        spriteRenderer.color = Color.red;


        knockbackDirection =
       ((Vector2)transform.position - enemyPosition).normalized;

        knockbackTimer = knockbackDuration;
        applyKnockback = true;

        playerattack?.DisableAttackHitbox();

        currentState = PlayerState.KNOCKBACK;
    }

    

    void Idle()
    {
        Debug.Log("Idle");
        if (moveInput == Vector2.zero)
        {
            animator.SetBool("isWalking", false);
        }
        else
        {
            animator.SetBool("isWalking", true);
            currentState = PlayerState.WALK;
        }
    }


    void Walk()
    {
        Debug.Log("Walk");
        if (moveInput != Vector2.zero && isSprinting == false)
        {
            animator.SetFloat("InputX", moveInput.x);
            animator.SetFloat("InputY", moveInput.y);
        }
        else if (moveInput != Vector2.zero && isSprinting == true)
        {
            animator.SetBool("isWalking", true);
            currentState = PlayerState.RUNNING;
        }
        else
        {
            animator.SetBool("isWalking", false);
            currentState = PlayerState.IDLE;
        }
    }

    void Running()
    {
        Debug.Log("Running");
        if (moveInput != Vector2.zero && isSprinting == true)
        {
            
            animator.SetFloat("InputX", moveInput.x);
            animator.SetFloat("InputY", moveInput.y);
        }
        else if (moveInput != Vector2.zero && isSprinting == false)
        {
            animator.SetBool("isWalking", true);
            currentState = PlayerState.WALK;
        }
        else
        {
            animator.SetBool("isWalking", false);
            currentState = PlayerState.IDLE;
        }
    }

    void Dash()
    {
        if (currentState == PlayerState.ATTACK) return;

        dashTimer -= Time.deltaTime;
        rb.linearVelocity = dashDirection * dashSpeed;

        if (dashTimer <= 0f)
        {
            Physics2D.IgnoreLayerCollision(3, 6, false);
            if (moveInput == Vector2.zero)
            {
                currentState = PlayerState.IDLE;
            }
            else
            {
                currentState = PlayerState.WALK;
            }
        }

    }


 



    void Knockback()
    {
        knockbackTimer -= Time.deltaTime;

        if (knockbackTimer <= 0f)
        {
            rb.linearVelocity = Vector2.zero;


            spriteRenderer.color = Color.white;


            if (moveInput == Vector2.zero)
                currentState = PlayerState.IDLE;
            else if (isSprinting)
                currentState = PlayerState.RUNNING;
            else
                currentState = PlayerState.WALK;

            animator.SetBool("isWalking", moveInput != Vector2.zero);
        }
    }




    void FixedUpdate()
    {
        if (currentState == PlayerState.DASH) return;

        if (currentState == PlayerState.ATTACK)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (currentState == PlayerState.KNOCKBACK)
        {
            if (applyKnockback)
            {
                rb.linearVelocity = Vector2.zero;

                rb.AddForce(
                    knockbackDirection * knockbackForce,
                    ForceMode2D.Impulse
                );

                applyKnockback = false;
            }

            return;

        }


            switch (currentState)
        {
            case PlayerState.IDLE:
                rb.linearVelocity = Vector2.zero;
                break;

            case PlayerState.WALK:
                rb.linearVelocity = moveInput * walkSpeed;
                Vector3 vector3 = Vector3.left * lastMoveDirection.x + Vector3.down * lastMoveDirection.y;
                Attackarea.rotation = Quaternion.LookRotation(Vector3.forward, vector3);
                break;

            case PlayerState.RUNNING:
                rb.linearVelocity = moveInput * runSpeed;
                break;

        }
        
    }


    private void UpdateAttackDirection()
    {
        if (moveInput == Vector2.zero)
            return;

        lastMoveDirection = moveInput.normalized;

        Vector3 vector3 =
            Vector3.left * lastMoveDirection.x +
            Vector3.down * lastMoveDirection.y;

        Attackarea.rotation =
            Quaternion.LookRotation(
                Vector3.forward,
                vector3
            );
    }



    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        

        if (currentState == PlayerState.ATTACK)
            return;

        UpdateAttackDirection();

        if (context.canceled)
        {
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);

        }
        
       
     

    }

   public void Sprint(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isSprinting = true;
        }

        if (context.canceled)
        {
            isSprinting = false;
        }
    }


    public void Dash(InputAction.CallbackContext context)
    {
        if (!context.started) return;

        if (currentState == PlayerState.KNOCKBACK) return;

        if (dashCooldownTimer > 0f) return;

        if (moveInput != Vector2.zero)
        {
            dashDirection = moveInput.normalized;
        }
        else
        {
            dashDirection= new Vector2(
                animator.GetFloat("LastInputX"),
                animator.GetFloat("LastInputY")
            ).normalized;
        }


        if (dashDirection == Vector2.zero)
        {
            dashDirection = Vector2.right;
        }

        currentState = PlayerState.DASH;
        Physics2D.IgnoreLayerCollision(3, 6, true);
        dashTimer = dashDuration;


        dashCooldownTimer = dashCooldown;

    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (!context.started) return;

        if (currentState == PlayerState.KNOCKBACK ||
            currentState == PlayerState.DASH ||
            currentState == PlayerState.ATTACK)
            return;

        if (playerattack == null)
        {
            Debug.LogError("Chưa gán PlayerAttack!");
            return;
        }

        currentState = PlayerState.ATTACK;

        rb.linearVelocity = Vector2.zero;

        // Chuẩn bị nhát chém mới
        playerattack.PrepareAttack();

        // Khóa hướng animation theo hướng nhìn hiện tại
        animator.SetFloat("InputX", lastMoveDirection.x);
        animator.SetFloat("InputY", lastMoveDirection.y);

        animator.SetFloat("LastInputX", lastMoveDirection.x);
        animator.SetFloat("LastInputY", lastMoveDirection.y);

        animator.SetBool("isWalking", false);

        // Kích hoạt Attack Animation
        animator.SetTrigger("Attack");
    }


    // Bắt đầu khung gây sát thương
    public void AE_EnableAttackHitbox()
    {
        if (currentState != PlayerState.ATTACK)
            return;

        playerattack?.EnableAttackHitbox();
    }

    // Kết thúc khung gây sát thương
    public void AE_DisableAttackHitbox()
    {
        playerattack?.DisableAttackHitbox();
    }

    // Kết thúc toàn bộ animation
    public void AE_FinishAttack()
    {
        playerattack?.DisableAttackHitbox();

        if (currentState != PlayerState.ATTACK)
            return;

        if (moveInput == Vector2.zero)
        {
            currentState = PlayerState.IDLE;
        }
        else if (isSprinting)
        {
            currentState = PlayerState.RUNNING;
        }
        else
        {
            currentState = PlayerState.WALK;
        }

        animator.SetBool("isWalking", moveInput != Vector2.zero);
    }

}
