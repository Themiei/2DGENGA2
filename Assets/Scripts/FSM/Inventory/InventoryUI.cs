using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Transform slotContainer;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private ItemInfoPanel infoPanel;
    [SerializeField] private HotbarSlotUI[] hotbarSlotUIs;

    private Inventory inventory;
    private Hotbar hotbar;
    private GameObject info;

    void Awake()
    {
        info = infoPanel.gameObject;
    }

    public void Bind(Inventory playerInventory, Hotbar playerHotbar)
    {
        if (inventory != null)
        {
            inventory.onInventoryChanged.RemoveListener(Refresh);
        }

        inventory = playerInventory;
        hotbar = playerHotbar;

        foreach (var hotbarSlot in hotbarSlotUIs)
        {
            hotbarSlot.Bind(hotbar);
        }

        if (inventory != null)
        {
            inventory.onInventoryChanged.AddListener(Refresh);
            Refresh();
        }
    }

    void Update()
    {
        if (InputSystem.actions["Player/ToggleInventory"].WasPressedThisFrame())
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
            info.SetActive(!info.activeSelf);
        }
    }

    void Refresh()
    {
        if (inventory == null) return; // guard, in case Refresh ever fires before Bind somehow

        foreach (Transform child in slotContainer) Destroy(child.gameObject);

        foreach (var slot in inventory.Slots)
        {
            var uiSlot = Instantiate(slotPrefab, slotContainer);
            uiSlot.GetComponent<InventorySlotUI>().SetSlot(slot, infoPanel, hotbar);
        }
    }
}