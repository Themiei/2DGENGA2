using UnityEngine;

[CreateAssetMenu(fileName = "PatrolWalkAction", menuName = "Scriptable Objects/Actions/PatrolWalkAction")]
public class PatrolWalkAction : StateAction
{
    public float speed = 1.5f;

    public override void Act(StateController controller)
    {
        if (controller.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = new Vector2(controller.patrolDirection * speed, rb.linearVelocity.y);
        }
    }
}