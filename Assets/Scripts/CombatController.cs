using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class CombatController : MonoBehaviour
{
    [SerializeField] private List<AttackData> attackList = new List<AttackData>();
    [SerializeField] private BoxCollider2D hitboxCollider;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer; // for facing-based hitbox flip

    private AttackData currentAttack;
    private AttackData bufferedAttack;

    public bool IsAttacking { get; private set; }
    public AttackData CurrentAttack { get { return currentAttack; } }

    void Awake()
    {
        if (animator == null) animator = GetComponentInParent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInParent<SpriteRenderer>();
    }

    void Update()
    {
        if (InputSystem.actions["Player/Attack"].WasPressedThisFrame())
        {
            bufferedAttack = GetNextComboAttack();
        }
    }

    public bool TryStartBufferedAttack()
    {
        if (bufferedAttack == null) return false;
        StartAttack(bufferedAttack);
        return true;
    }

    private AttackData GetNextComboAttack()
    {
        if (!IsAttacking || currentAttack == null)
        {
            return attackList.Count > 0 ? attackList[0] : null;
        }

        if (currentAttack.cancelInto != null && currentAttack.cancelInto.Length > 0)
        {
            return currentAttack.cancelInto[0];
        }

        return null;
    }

    private void StartAttack(AttackData attack)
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

    void OnDrawGizmos()
    {
        if (hitboxCollider == null) return;

        Gizmos.color = hitboxCollider.enabled ? Color.red : new Color(1f, 0f, 0f, 0.2f);
        Vector3 pos = hitboxCollider.transform.position + (Vector3)hitboxCollider.offset;
        Gizmos.DrawWireCube(pos, hitboxCollider.size);
    }
}
