using UnityEngine;
[CreateAssetMenu(fileName = "CheckHealthDecision", menuName = "Scriptable Objects/Decisions/CheckHealth")]
public class CheckHealth : StateDecision
{
    public float healthToCheck;
    public override bool Decide(StateController
    controller)
    {
        if (controller.TryGetComponent<Health>(out var damageable))
        {
            return damageable.health <= healthToCheck;
        }
        return false;
    }
}
