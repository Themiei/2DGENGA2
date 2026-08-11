using UnityEngine;

[CreateAssetMenu(fileName = "SpeedIncrease", menuName = "Inventory/ConsumableData/SpeedIncrease")]
public class speedIncrease : ConsumableData
{
    public override void Use(GameObject user)
    {
        PlayerController p = user.GetComponent<PlayerController>();

        if(p != null)
        {
            p.dashSpeed += 3;
        }

        return;
    }
    
}
