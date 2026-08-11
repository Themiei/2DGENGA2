using UnityEngine;

[CreateAssetMenu(fileName = "HealHP", menuName = "Inventory/ConsumableData/HealHP")]
public class HealHP : ConsumableData
{

    public override void Use(GameObject user)
    {
        Health hp = user.GetComponent<Health>();
        if (hp == null || hp.health >= hp.maxHealth)
            return;

        hp.takeDamage(-(int)strength);
    }
}
