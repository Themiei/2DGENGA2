using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryHotbar : MonoBehaviour
{
    [SerializeField] private Hotbar hotbar;

    void Update()
    {
        if (InputSystem.actions["Player/UseItem1"].WasPressedThisFrame()) hotbar.UseSlot(0);
        if (InputSystem.actions["Player/UseItem2"].WasPressedThisFrame()) hotbar.UseSlot(1);
        if (InputSystem.actions["Player/UseItem3"].WasPressedThisFrame()) hotbar.UseSlot(2);
    }
}
