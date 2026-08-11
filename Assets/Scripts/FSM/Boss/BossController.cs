using UnityEngine;
using Pathfinding;
using Unity.Cinemachine;

public class BossController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private CombatController combat;
    private Health health;
    private AIPath aiPath;
    private AIDestinationSetter destSetter;

    public enum BossState { Idle, Attack, AttackStrike, Rest, ThrowBomb, TeleportBack, BombLand, Sing, Death }
    private BossState currentState = BossState.Idle;
    private float stateTimer;

    private Vector3 homePosition;
    private int moveIndex = 0;

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform homeAnchor;

    [Header("Attacks")]
    [SerializeField] private AttackData meleeAttack;
    [SerializeField] private AttackData bombAttack;
    [SerializeField] private AttackData singAttack;

    [Header("Tuning")]
    [SerializeField] private float meleeRange = 1.5f;
    [SerializeField] private float restDuration = 5f;
    [SerializeField] private float jumpDuration = 0.8f;
    [SerializeField] private float jumpHeight = 3f;
    [SerializeField] private float maxChaseDistance = 6f;
    [SerializeField] private CinemachineImpulseSource source;

    private Vector3 jumpStart, jumpTarget;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        combat = GetComponent<CombatController>();
        health = GetComponent<Health>();
        aiPath = GetComponent<AIPath>();
        destSetter = GetComponent<AIDestinationSetter>();

        homePosition = homeAnchor != null ? homeAnchor.position : transform.position;

        if (player == null)
        {
            var found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }

        
        if (health != null && health.onDeath != null)
        {
            health.onDeath.AddListener(HandleDeath);
        }
    }

    void Update()
    {
        if (currentState == BossState.Death) return; 

        stateTimer += Time.deltaTime;

        if (currentState == BossState.Death) return;

        stateTimer += Time.deltaTime;

        if (player != null)
        {
            bool facingLeft = player.position.x < transform.position.x;
            var sr = GetComponent<SpriteRenderer>(); 
            if (sr != null) sr.flipX = facingLeft;
        }

        switch (currentState)
        {
            case BossState.Idle:
                ChangeState(BossState.Attack);
                break;

            case BossState.Attack:
                if (player == null) { ChangeState(BossState.Rest); break; }

                destSetter.target = player;
                aiPath.canMove = true;

                float distToPlayer = Vector3.Distance(transform.position, player.position);
                float distFromHome = Vector3.Distance(transform.position, homePosition);

                if (distToPlayer <= meleeRange)
                {
                    ChangeState(BossState.AttackStrike);
                }
                else if (distFromHome >= maxChaseDistance)
                {
                    
                    ChangeState(BossState.Rest);
                }
                break;

            case BossState.AttackStrike:
                aiPath.canMove = false;
                rb.linearVelocity = Vector2.zero;
                if (!combat.IsAttacking) ChangeState(BossState.Rest);
                break;

            case BossState.Rest:
                destSetter.target = homeAnchor;
                if (!aiPath.reachedDestination)
                {
                    aiPath.canMove = true;
                }
                else
                {
                    aiPath.canMove = false;
                    rb.linearVelocity = Vector2.zero;
                }

                if (stateTimer >= restDuration)
                {
                    moveIndex = (moveIndex + 1) % 3;
                    BossState next = moveIndex == 0 ? BossState.Attack : moveIndex == 1 ? BossState.ThrowBomb : BossState.Sing;
                    ChangeState(next);
                }
                break;

            case BossState.ThrowBomb:
                float t = jumpDuration > 0f ? Mathf.Clamp01(stateTimer / jumpDuration) : 1f;
                Vector3 flat = Vector3.Lerp(jumpStart, jumpTarget, t);
                transform.position = flat + Vector3.up * Mathf.Sin(t * Mathf.PI) * jumpHeight;

                if (t >= 1f) ChangeState(BossState.BombLand);
                break;

            case BossState.BombLand:
                if (!combat.IsAttacking && stateTimer >= 1) 
                    ChangeState(BossState.TeleportBack);
                break;

            case BossState.TeleportBack:
                transform.position = homePosition; 
                ChangeState(BossState.Rest);
                break;

            case BossState.Sing:
                if (!combat.IsAttacking) ChangeState(BossState.Rest);
                break;
        }
    }

    void ChangeState(BossState newState)
    {
        currentState = newState;
        stateTimer = 0f;

        switch (newState)
        {
            case BossState.AttackStrike:
                combat.StartAttack(meleeAttack);
                break;

            case BossState.ThrowBomb:
                source.GenerateImpulse();
                aiPath.canMove = false;
                jumpStart = transform.position;
                Vector3 landX = player != null ? player.position : homePosition;
                jumpTarget = new Vector3(landX.x, homePosition.y, 0f);
                break;

            case BossState.BombLand:
                combat.StartAttack(bombAttack); 
                break;

            case BossState.TeleportBack:
                
                break;

            case BossState.Sing:
                aiPath.canMove = false;
                combat.StartAttack(singAttack);
                break;

            case BossState.Rest:
                
                break;
        }
    }

    void HandleDeath()
    {
        currentState = BossState.Death;
        aiPath.canMove = false;
        rb.linearVelocity = Vector2.zero;
        combat.enabled = false;
        gameObject.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 home = homeAnchor != null ? homeAnchor.position : (Application.isPlaying ? homePosition : transform.position);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(home, 0.3f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(home, maxChaseDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
    }
}