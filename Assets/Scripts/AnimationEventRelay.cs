using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    [SerializeField] private CombatController combat;
    public void OnHitboxOn() => combat.OnHitboxOn();
    public void OnHitboxOff() => combat.OnHitboxOff();
    public void OnAttackRecoveryEnd() => combat.OnAttackRecoveryEnd();
    public void OnSpawnProjectile() => combat.OnSpawnProjectile();
}