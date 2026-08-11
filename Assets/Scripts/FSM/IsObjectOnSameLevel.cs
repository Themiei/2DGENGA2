using UnityEngine;

[CreateAssetMenu(fileName = "PlayerOnSameLevelAndClear", menuName = "Scriptable Objects/Decisions/PlayerOnSameLevelAndClear")]
public class PlayerOnSameLevelAndClear : StateDecision
{
    public string targetTag = "Player";
    public float horizontalRange = 8f;
    public float verticalTolerance = 0.5f;

    public override bool Decide(StateController controller)
    {
        var wallSensor = controller.GetComponentInChildren<WallDetector>();
        if (wallSensor != null && wallSensor.isTouchingWall) return false; 

        var target = GameObject.FindGameObjectWithTag(targetTag);
        if (target == null) return false;

        float verticalDiff = Mathf.Abs(target.transform.position.y - controller.transform.position.y);
        float horizontalDiff = Mathf.Abs(target.transform.position.x - controller.transform.position.x);

        return verticalDiff <= verticalTolerance && horizontalDiff <= horizontalRange;
    }
}