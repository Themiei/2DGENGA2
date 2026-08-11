using UnityEngine;
using UnityEngine.UI;

public class HotbarSlotUI : MonoBehaviour
{
    [SerializeField] private int slotIndex;
    [SerializeField] private Image iconImage;

    private Hotbar hotbar;

    public void Bind(Hotbar playerHotbar)
    {
        if (hotbar != null)
        {
            hotbar.onHotbarChanged.RemoveListener(Refresh);
        }

        hotbar = playerHotbar;

        if (hotbar != null)
        {
            hotbar.onHotbarChanged.AddListener(Refresh);
            Refresh();
        }
    }

    void Refresh()
    {
        if (hotbar == null) return; 

        var item = hotbar.hotbarSlots[slotIndex];
        iconImage.enabled = item != null;
        if (item != null)
        {
            iconImage.sprite = item.icon;
        }
    }
}