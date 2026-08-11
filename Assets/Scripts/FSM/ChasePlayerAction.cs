using Pathfinding;
using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "ChasePlayerAction", menuName = "Scriptable Objects/Actions/ChasePlayerAction")]
public class ChasePlayerAction : StateAction
{
    public string targetTag = "Player";

    public override void Act(StateController controller)
    {
        if (controller.TryGetComponent<AIPath>(out var aiPath))
        {
            var target = GameObject.FindGameObjectWithTag(targetTag);
            if (target != null)
            {
                Vector3 offsetTarget = target.transform.position + Vector3.up * 1f;
                aiPath.destination = offsetTarget;
            }
        }
    }
}