using UnityEngine;

[CreateAssetMenu(fileName = "DisableHitbox", menuName = "Scriptable Objects/Actions/DisableHitbox")]
public class DisableHitbox : StateAction
{
    
    public override void Act(StateController controller)
    {
        if (controller.TryGetComponent<HitboxDamager>(out var hb))
        {
            hb.enabled = false;
            hb.isActive = false;
        }
    }
}
