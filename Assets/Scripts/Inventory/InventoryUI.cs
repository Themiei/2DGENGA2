using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private GameObject slotPrefab;

    void Start()
    {
        inventory.onInventoryChanged.AddListener(Refresh);
        Refresh();
    }

    void Refresh()
    {
        foreach (Transform child in slotContainer) Destroy(child.gameObject);

        foreach (var slot in inventory.Slots)
        {
            var uiSlot = Instantiate(slotPrefab, slotContainer);
            uiSlot.GetComponentInChildren<Image>().sprite = slot.item.icon;
            uiSlot.GetComponentInChildren<TextMeshProUGUI>().text = slot.quantity.ToString();
        }
    }
}