using UnityEngine;

[CreateAssetMenu(fileName = "ChargeAction", menuName = "Scriptable Objects/Actions/ChargeAction")]
public class ChargeAction : StateAction
{
    public string targetTag = "Player";
    public float chargeSpeed = 6f;

    public override void Act(StateController controller)
    {
        var target = GameObject.FindGameObjectWithTag(targetTag);
        if (target == null) return;

        float dir = Mathf.Sign(target.transform.position.x - controller.transform.position.x);
        controller.patrolDirection = (int)dir;

        if (controller.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = new Vector2(dir * chargeSpeed, rb.linearVelocity.y);
        }
    }
}
