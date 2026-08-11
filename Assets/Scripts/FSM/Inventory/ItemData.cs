using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public string description;
    public bool stackable = true;
    public int maxStackSize = 99;

    public virtual void Use(GameObject user) { }
}