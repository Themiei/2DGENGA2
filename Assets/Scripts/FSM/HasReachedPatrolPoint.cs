using Pathfinding;
using UnityEngine;

[CreateAssetMenu(fileName = "HasReachedPatrolTarget", menuName = "Scriptable Objects/Decisions/HasReachedPatrolTarget")]
public class HasReachedPatrolTarget : StateDecision
{
    public override bool Decide(StateController controller)
    {
        if (controller.TryGetComponent<AIPath>(out var aiPath))
        {
            return aiPath.reachedDestination;
        }
        return false;
    }
}