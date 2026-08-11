using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemInfoPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    void Start()
    {
        panelRoot.SetActive(false);
    }

    public void ShowInfo(ItemData item)
    {
        panelRoot.SetActive(true);
        iconImage.sprite = item.icon;
        nameText.text = item.itemName;
        descriptionText.text = item.description;
    }

    public void Hide()
    {
        panelRoot.SetActive(false);
    }
}