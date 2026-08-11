using UnityEngine;

[CreateAssetMenu(fileName = "FlipPatrolDirectionAction", menuName = "Scriptable Objects/Actions/FlipPatrolDirectionAction")]
public class FlipPatrolDirectionAction : StateAction
{
    public override void Act(StateController controller)
    {
        controller.patrolDirection *= -1;
    }
}