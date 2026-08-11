using Pathfinding;
using UnityEngine;

[CreateAssetMenu(fileName = "FlyToPointAction", menuName = "Scriptable Objects/Actions/FlyToPointAction")]
public class FlyToPointAction : StateAction
{
    public float pointRadius = 5f;

    public override void Act(StateController controller)
    {
        if (!controller.TryGetComponent<AIPath>(out var aiPath)) return;

        if (aiPath.reachedDestination || controller.currentPatrolTarget == Vector3.zero)
        {
            Vector3 randomPoint = GetRandomPointAround(controller.spawnPosition, pointRadius);
            controller.currentPatrolTarget = randomPoint;
            aiPath.destination = randomPoint;
            aiPath.SearchPath();
        }
    }

    private Vector3 GetRandomPointAround(Vector3 origin, float radius)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * radius;
            Vector3 candidate = origin + new Vector3(randomOffset.x, randomOffset.y, 0);
            var nearest = AstarPath.active.GetNearest(candidate);
            if (nearest.node != null && nearest.node.Walkable)
            {
                return (Vector3)nearest.position;
            }
        }
        return origin;
    }
}