using Pathfinding;
using UnityEngine;

[CreateAssetMenu(fileName = "RangedAttackAction", menuName = "Scriptable Objects/Actions/RangedAttackAction")]
public class RangedAttackAction : StateAction
{
    public AttackData attack;
    public override void Act(StateController controller)
    {
        
        if (controller.TryGetComponent<AIPath>(out var aiPath))
        {
            aiPath.canMove = false;
            aiPath.enabled = false;
        }

        if (controller.TryGetComponent<AIDestinationSetter>(out var destSetter))
        {
            destSetter.target = null; 
        }

        if (controller.TryGetComponent<CombatController>(out var combat))
        {
            
            combat.StartAttack(attack);
        }
    }
}