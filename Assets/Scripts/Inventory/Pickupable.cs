using UnityEngine;
using UnityEngine.Events;

public class Pickupable : MonoBehaviour
{
    [SerializeField] private ItemData item;
    [SerializeField] private int quantity = 1;
    [SerializeField] private LayerMask playerLayer;
    public UnityEvent itemPickedUp;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & playerLayer.value) == 0) return;

        var inventory = other.GetComponent<Inventory>();
        if (inventory == null) return;

        if (inventory.AddItem(item, quantity))
        {
            itemPickedUp.Invoke();
            Destroy(gameObject);
        }
    }
}