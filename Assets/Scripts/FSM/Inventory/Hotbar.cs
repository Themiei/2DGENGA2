using UnityEngine;
using UnityEngine.Events;

public class Hotbar : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    public ItemData[] hotbarSlots = new ItemData[3]; 

    public UnityEvent onHotbarChanged; 

    public void AssignToSlot(int slotIndex, ItemData item)
    {
        if (slotIndex < 0 || slotIndex >= hotbarSlots.Length) return;
        hotbarSlots[slotIndex] = item;
        onHotbarChanged?.Invoke();
    }

    public void ClearSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= hotbarSlots.Length) return;
        hotbarSlots[slotIndex] = null;
        onHotbarChanged?.Invoke();
    }

    public void UseSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= hotbarSlots.Length) return;
        var item = hotbarSlots[slotIndex];
        if (item == null) return;

        inventory.UseItem(item);

        
        bool stillHasItem = inventory.Slots.Exists(s => s.item == item);
        if (!stillHasItem)
        {
            ClearSlot(slotIndex);
        }
    }

    
    private ItemData lastRightClickedItem;
    private int nextBindSlot = 0;

    public void CycleBind(ItemData item)
    {
        if (item == null) return;
        AssignToSlot(nextBindSlot, item);
        nextBindSlot = (nextBindSlot + 1) % hotbarSlots.Length;
    }
}
