using UnityEngine;

[CreateAssetMenu(fileName = "JumpIncrease", menuName = "Inventory/ConsumableData/JumpIncrease")]
public class jumpIncrease : ConsumableData
{
    public override void Use(GameObject user)
    {
        PlayerController p = user.GetComponent<PlayerController>();

        if (p != null)
        {
            p.jumpForce += 5;
        }

        return;
    }

}
