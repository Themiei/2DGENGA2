using UnityEngine;

[CreateAssetMenu(fileName = "IncreaseMaxHP", menuName = "Inventory/ConsumableData/IncreaseMaxHP")]
public class IncreaseMaxHP : ConsumableData
{

    public override void Use(GameObject user)
    {
        Health hp = user.GetComponent<Health>();
        if (hp == null)
            return;

        hp.maxHealth += (int)strength;
    }
}
