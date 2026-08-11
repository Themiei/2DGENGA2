using UnityEngine;

[CreateAssetMenu(fileName = "HitWall", menuName = "Scriptable Objects/Decisions/HitWall")]
public class HitWall : StateDecision
{
    public override bool Decide(StateController controller)
    {

        var wallSensor = controller.GetComponentInChildren<WallDetector>();
        return wallSensor != null && wallSensor.isTouchingWall;
    }
}