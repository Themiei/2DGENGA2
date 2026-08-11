using UnityEngine;

[CreateAssetMenu(fileName = "AtEdge", menuName = "Scriptable Objects/Decisions/AtEdge")]
public class AtEdge : StateDecision
{
    public override bool Decide(StateController controller)
    {
        var edgeSensor = controller.GetComponentInChildren<EdgeDetector>();
        return edgeSensor != null && !edgeSensor.isTouchingGround;
    }
}