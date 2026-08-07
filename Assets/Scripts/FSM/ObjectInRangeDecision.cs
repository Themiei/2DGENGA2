using UnityEngine;
[CreateAssetMenu(fileName = "ObjectInRange", menuName = "Scriptable Objects/Decision/ObjectInRange")]
public class PlayerInRange : StateDecision
{
    public float range = 0;
    public string targetTag = " ";
    public override bool Decide(StateController controller)
    {
        var targetInScene =
        GameObject.FindGameObjectWithTag(targetTag);
        bool inRange = Vector3.Distance(controller.transform.position,
        targetInScene.transform.position) <= range;
        return inRange;
    }
}
