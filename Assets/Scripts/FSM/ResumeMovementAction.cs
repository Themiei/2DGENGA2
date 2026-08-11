using Pathfinding;
using UnityEngine;

[CreateAssetMenu(fileName = "ResumeMovementAction", menuName = "Scriptable Objects/Actions/ResumeMovementAction")]
public class ResumeMovementAction : StateAction
{
    public override void Act(StateController controller)
    {
        if (controller.TryGetComponent<AIPath>(out var aiPath))
        {
            aiPath.canMove = true;
            aiPath.enabled = true;
        }
    }
}