using UnityEngine;

[CreateAssetMenu(fileName = "EnableHitbox", menuName = "Scriptable Objects/Actions/EnableHitbox")]
public class EnableHitbox : StateAction
{

    public override void Act(StateController controller)
    {
        if (controller.TryGetComponent<HitboxDamager>(out var hb))
        {
            hb.enabled = true;
            hb.isActive = true;
        }
    }
}
