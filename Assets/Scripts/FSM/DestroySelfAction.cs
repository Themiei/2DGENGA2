using UnityEngine;
[CreateAssetMenu(fileName = "DestroyObject", menuName = "Scriptable Objects/Actions/DestroyObject")]
public class DestroyObject : StateAction
{
    public float delay = 0;
    public override void Act(StateController controller)
    {
        Destroy(controller.gameObject, delay);
    }
}
