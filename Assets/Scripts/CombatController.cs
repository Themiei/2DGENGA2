using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;


public class CombatController : MonoBehaviour
{
    [SerializeField] private List<AttackData> attackList = new List<AttackData>();
    [SerializeField] private BoxCollider2D hitboxCollider;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float historyWindow = 0.5f;
    [SerializeField] private bool isPlayerControlled = true;

    private AttackData currentAttack;
    private AttackData bufferedAttack;
    private Vector2 moveInput;
    private List<InputHistoryEntry> inputHistory = new List<InputHistoryEntry>();
    private InputDirection lastDirection = InputDirection.Neutral;

    public enum InputDirection { 
        Neutral, 
        Up, 
        Down, 
        Forward, 
        Back, 
        UpForward, 
        UpBack, 
        DownForward, 
        DownBack 
    }
    public bool IsAttacking { get; private set; }
    public AttackData CurrentAttack { get { return currentAttack; } }

    void Awake()
    {
        if (animator == null) animator = GetComponentInParent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInParent<SpriteRenderer>();
    }

    void Update()
    {
        if (!isPlayerControlled) return;

        InputDirection current = GetCurrentDirection();
        if (current != lastDirection)
        {
            inputHistory.Add(new InputHistoryEntry { direction = current, timestamp = Time.time });
            lastDirection = current;
        }
        inputHistory.RemoveAll(entry => Time.time - entry.timestamp > historyWindow);

        if (InputSystem.actions["Player/Attack"].WasPressedThisFrame())
        {
            bufferedAttack = GetNextComboAttack();
        }
        moveInput = InputSystem.actions["Player/Move"].ReadValue<Vector2>();
    }

    public bool TryStartBufferedAttack()
    {
        if (bufferedAttack == null) return false;
        StartAttack(bufferedAttack);
        return true;
    }

    private AttackData GetNextComboAttack()
    {
        var motionMatch = attackList.Where(a => a.motionInputs != null && a.motionInputs.sequence.Length > 0).OrderByDescending(a => a.motionInputs.sequence.Length) .FirstOrDefault(a => HistoryMatchesSequence(a.motionInputs));

        if (motionMatch != null)
        {
            return motionMatch;
        }

        
        if (!IsAttacking || currentAttack == null)
        {
            return attackList.Count > 0 ? attackList.FirstOrDefault(a => a.motionInputs == null || a.motionInputs.sequence.Length == 0) : null;
        }
        if (currentAttack.cancelInto != null && currentAttack.cancelInto.Length > 0)
        {
            return currentAttack.cancelInto[0];
        }

        return null;
    }

    public void StartAttack(AttackData attack)
    {
        
        currentAttack = attack;
        bufferedAttack = null;
        IsAttacking = true;
        animator.Play(attack.clip.name);
    }


    public void OnHitboxOn()
    {
        if (currentAttack == null || hitboxCollider == null) return;

        float facingDir = spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f;
        hitboxCollider.offset = new Vector2(currentAttack.offset.x * facingDir, currentAttack.offset.y);
        hitboxCollider.size = currentAttack.size;
        hitboxCollider.enabled = true;
        hitboxCollider.GetComponent<HitboxDamager>().damage = currentAttack.damage;
    }

    public void OnHitboxOff()
    {
        if (hitboxCollider == null) return;
        hitboxCollider.enabled = false;
    }

    public void OnAttackRecoveryEnd()
    {
        if (bufferedAttack != null && currentAttack != null &&
            currentAttack.cancelInto != null && currentAttack.cancelInto.Contains(bufferedAttack))
        {
            StartAttack(bufferedAttack);
        }
        else
        {
            bufferedAttack = null;
            currentAttack = null;
            IsAttacking = false;
        }
    }

    public void OnSpawnProjectile()
    {

        if (currentAttack is ProjectileAttackData projectileAttack)
        {
            
            StartCoroutine(SpawnPattern(projectileAttack));
        }

    }

    public void OnThrowBomb()
    {
        if (currentAttack is BombAttackData bombAttack)
        {
            float facingDir = spriteRenderer.flipX ? -1f : 1f;
            Vector3 spawnPos = transform.position + new Vector3(bombAttack.spawnOffset.x * facingDir, bombAttack.spawnOffset.y, 0);
            GameObject bombObj = Instantiate(bombAttack.bombPrefab, spawnPos, Quaternion.identity);
            Vector2 vel = new Vector2(bombAttack.launchVelocity.x * facingDir, bombAttack.launchVelocity.y);
            bombObj.GetComponent<Bomb>().Init(vel);
        }
    }

    private IEnumerator SpawnPattern(ProjectileAttackData attack)
    {
        
        float facingDir = spriteRenderer.flipX ? -1f : 1f;
        float baseAngle = facingDir > 0 ? 0f : 180f;

        int i = 0;
        foreach (var point in attack.spawnPattern)
        {
            
            if (point.delaySeconds > 0)
            {
                yield return new WaitForSeconds(point.delaySeconds);
            }

            float finalAngle = baseAngle + (point.angleOffset * facingDir);
            Vector2 dir = new Vector2(Mathf.Cos(finalAngle * Mathf.Deg2Rad), Mathf.Sin(finalAngle * Mathf.Deg2Rad));
            Vector3 spawnPos = transform.position + new Vector3(point.offset.x * facingDir, point.offset.y, 0);
            GameObject proj = Instantiate(attack.projectilePrefab, spawnPos, Quaternion.identity);
            

            if (proj != null)
            {
                var p = proj.GetComponent<Projectile>();
                p?.Init(dir, attack.damage);
            }
            i++;
        }



    }
    

    InputDirection GetCurrentDirection()
    {
        float facingDir = spriteRenderer.flipX ? -1f : 1f;
        float relativeX = moveInput.x * facingDir; 

        bool up = moveInput.y > 0.5f;
        bool down = moveInput.y < -0.5f;
        bool fwd = relativeX > 0.5f;
        bool back = relativeX < -0.5f;

        if (up && fwd) return InputDirection.UpForward;
        if (up && back) return InputDirection.UpBack;
        if (down && fwd) return InputDirection.DownForward;
        if (down && back) return InputDirection.DownBack;
        if (up) return InputDirection.Up;
        if (down) return InputDirection.Down;
        if (fwd) return InputDirection.Forward;
        if (back) return InputDirection.Back;
        return InputDirection.Neutral;
    }

    private bool HistoryMatchesSequence(MotionInputData sequence)
    {
        if (inputHistory.Count < sequence.sequence.Length) 
            return false;

        
        int startIndex = inputHistory.Count - sequence.sequence.Length;

        for (int i = 0; i < sequence.sequence.Length; i++)
        {
            if (inputHistory[startIndex + i].direction != sequence.sequence[i]) 
                return false;
        }

        return true;
    }

    void OnDrawGizmos()
    {
        if (hitboxCollider == null) return;

        Gizmos.color = hitboxCollider.enabled ? Color.red : new Color(1f, 0f, 0f, 0.2f);
        Vector3 pos = hitboxCollider.transform.position + (Vector3)hitboxCollider.offset;
        Gizmos.DrawWireCube(pos, hitboxCollider.size);
    }
}
