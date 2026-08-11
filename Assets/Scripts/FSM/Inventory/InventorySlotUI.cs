using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI quantityText;

    private ItemData currentItem;
    private ItemInfoPanel infoPanel;
    private Hotbar hotbar;

    public ItemData CurrentItem => currentItem;

    public void SetSlot(InventorySlot slot, ItemInfoPanel panel, Hotbar hotbarRef)
    {
        currentItem = slot.item;
        infoPanel = panel;
        hotbar = hotbarRef;
        iconImage.sprite = slot.item.icon;
        iconImage.enabled = true;
        quantityText.text = slot.quantity > 1 ? slot.quantity.ToString() : "";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (currentItem == null) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            infoPanel.ShowInfo(currentItem);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            hotbar.CycleBind(currentItem);
        }
    }
}