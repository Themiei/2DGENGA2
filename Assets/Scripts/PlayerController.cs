using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private CombatController combat;
    private Health hp;
    private bool isGrounded = false;

    public float moveSpeed = 5f;
    public float dashSpeed;
    public float jumpForce = 5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float acceleration;
    [SerializeField] private GameObject groundChecker;
    [SerializeField] private float airDashTime = 0.2f;

    private bool toJump;
    public Vector2 groundCheckSize = new Vector2(2.0f, 2.0f);
    private CharacterState currentState = CharacterState.Idle;
    private float stateTimer;
    private bool canAirDash;
    private bool dashPressedThisFrame = false;
    private bool isDashing;
    private bool isCrouching;
    private Vector2 moveInput;
    public float hitStunDuration;
    
    public enum CharacterState
    {
        Idle,
        Move,
        Jump,
        Fall,
        Dash,
        AirDash,
        Crouch,
        Hitstun,
        Attack
    }

    void Awake()
    {

        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        combat = GetComponent<CombatController>();
        hp = GetComponent<Health>();
    }

    void Update()
    {
        bool jumpTriggered = InputSystem.actions["Player/Jump"].WasPressedThisFrame();
        if (jumpTriggered)
        {
            toJump = true;
        }
        if (InputSystem.actions["Player/Sprint"].WasPressedThisFrame())
        {
            dashPressedThisFrame = true;
        }
        
    }

    void FixedUpdate()
    {
    
        Collider2D collider = Physics2D.OverlapBox(groundChecker.transform.position, groundCheckSize, 0f, groundLayer);
        isGrounded = (collider != null);
        animator.SetBool("IsGrounded", isGrounded);

        moveInput = InputSystem.actions["Player/Move"].ReadValue<Vector2>();
        isDashing = InputSystem.actions["Player/Sprint"].IsPressed();
        isCrouching = InputSystem.actions["Player/Crouch"].IsPressed();

        Vector2 playerScreenPos = Camera.main.WorldToScreenPoint(transform.position);
        spriteRenderer.flipX = Mouse.current.position.ReadValue().x < playerScreenPos.x;

        

        UpdateState();

        toJump = false;
        dashPressedThisFrame = false;
    }

    private void EnterState(CharacterState state)
    {
        switch (state)
        {
            case CharacterState.Idle:
                animator.SetBool("IsMoving", false); break;

            case CharacterState.Move:
                animator.SetBool("IsMoving", true); break;

            case CharacterState.Jump:
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                animator.SetBool("IsJumping", true);
                canAirDash = true;
                break;

            case CharacterState.Fall:
                animator.SetBool("IsFalling", true); break;

            case CharacterState.Dash:
                animator.SetBool("IsDashing", true); break;

            case CharacterState.AirDash:
                float facingDir = spriteRenderer.flipX ? -1f : 1f;
                rb.linearVelocity = new Vector2(facingDir * dashSpeed, 0f);
                animator.SetBool("IsDashing", true);
                canAirDash = false;
                break;

            case CharacterState.Crouch:
                animator.SetBool("IsCrouching", true); break;

            case CharacterState.Hitstun:
                animator.SetBool("IsHitstun", true); break;
        }
    }

    private void ChangeState(CharacterState newState)
    {
        if (currentState == newState) return;

        ExitState(currentState);
        currentState = newState;
        stateTimer = 0f;
        EnterState(newState);
    }

    private void ExitState(CharacterState state)
    {
        switch (state)
        {
            case CharacterState.Jump:
                animator.SetBool("IsJumping", false); break;

            case CharacterState.Fall:
                animator.SetBool("IsFalling", false); break;

            case CharacterState.Dash:
            case CharacterState.AirDash:
                animator.SetBool("IsDashing", false); break;

            case CharacterState.Crouch:
                animator.SetBool("IsCrouching", false); break;

            case CharacterState.Hitstun:
                hp.isHitstunned = false;
                animator.SetBool("IsHitstun", false); 
                break;
        }
    }

    private void UpdateState()
    {
        stateTimer += Time.fixedDeltaTime;

        switch (currentState)
        {
            case CharacterState.Idle:
            case CharacterState.Move:

                if (combat.TryStartBufferedAttack())
                {
                    ChangeState(CharacterState.Attack);
                    return;
                }

                HandleGroundMovement();
                if (!isGrounded)
                {
                    ChangeState(CharacterState.Fall); return;
                }

                if (toJump)
                {
                    toJump = false;
                    ChangeState(CharacterState.Jump);
                    return;
                }

                if (isDashing && moveInput.magnitude != 0)
                {
                    ChangeState(CharacterState.Dash);
                    return;
                }

                if (isCrouching)
                {
                    ChangeState(CharacterState.Crouch);
                    return;
                }

                ChangeState(moveInput.magnitude > 0.01f ? CharacterState.Move : CharacterState.Idle);
                break;

            case CharacterState.Jump:
            case CharacterState.Fall:

                HandleAirMovement();
                if (rb.linearVelocity.y < 0 && currentState == CharacterState.Jump)
                {
                    ChangeState(CharacterState.Fall);
                    return;
                }

                if (dashPressedThisFrame && canAirDash)
                {
                    ChangeState(CharacterState.AirDash);
                    return;
                }
                if (isGrounded)
                {
                    ChangeState(moveInput.magnitude > 0.01f ? CharacterState.Move : CharacterState.Idle);
                    return;
                }
                break;

            case CharacterState.Dash:
                rb.linearVelocity = new Vector2(moveInput.normalized.x * dashSpeed, rb.linearVelocity.y);
                if (!isDashing)
                {
                    ChangeState(CharacterState.Idle);
                    return;
                }
                break;

            case CharacterState.AirDash:
                if (stateTimer > airDashTime)
                {
                    ChangeState(CharacterState.Fall);
                    return;
                }
                break;

            case CharacterState.Crouch:
                if (!isCrouching) { ChangeState(CharacterState.Idle); return; }
                break;

            case CharacterState.Hitstun:
                if (stateTimer > hitStunDuration) { ChangeState(CharacterState.Idle); return; }
                break;

            case CharacterState.Attack:
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                if (!combat.IsAttacking)
                {
                    ChangeState(CharacterState.Idle);
                    return;
                }
                break;
        }
    }

    void HandleGroundMovement()
    {
        float targetX = moveInput.normalized.x * moveSpeed;
        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetX, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
    }

    void HandleAirMovement()
    {
        float targetX = moveInput.normalized.x * moveSpeed;
        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetX, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
    }

    public void takenDamage()
    {
        hp.isHitstunned = true;
        ChangeState(CharacterState.Hitstun);
    }
}

