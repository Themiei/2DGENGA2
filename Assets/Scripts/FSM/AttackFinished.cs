using UnityEngine;

[CreateAssetMenu(fileName = "AttackFinished", menuName = "Scriptable Objects/Decisions/AttackFinished")]
public class AttackFinished : StateDecision
{
    public override bool Decide(StateController controller)
    {
        if (controller.TryGetComponent<CombatController>(out var combat))
        {
            return !combat.IsAttacking;
        }

        return true;
    }
}