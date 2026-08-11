using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<InventorySlot> slots = new List<InventorySlot>();
    [SerializeField] private int maxSlots = 20;
    public List<InventorySlot> Slots => slots;
    public UnityEvent onInventoryChanged; 

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item.stackable)
        {
            var existingSlot = slots.Find(s => s.item == item && s.quantity < item.maxStackSize);
            if (existingSlot != null)
            {
                existingSlot.quantity += amount;
                onInventoryChanged?.Invoke();
                return true;
            }
        }

        if (slots.Count >= maxSlots) return false; 

        slots.Add(new InventorySlot { item = item, quantity = amount });
        onInventoryChanged?.Invoke();
        return true;
    }

    public bool RemoveItem(ItemData item, int amount = 1)
    {
        var slot = slots.Find(s => s.item == item);

        if (slot == null || slot.quantity < amount) 
            return false;

        slot.quantity -= amount;
        if (slot.quantity <= 0) slots.Remove(slot);

        onInventoryChanged?.Invoke();
        return true;
    }

    public void UseItem(ItemData item)
    {
        if (item == null) 
            return;

        var slot = slots.Find(s => s.item == item);

        if (slot == null) 
            return; 

        item.Use(gameObject); 

        if (item.stackable) 
        {
            RemoveItem(item, 1);
        }
        else
        {
            onInventoryChanged?.Invoke(); 
        }
    }

    
}