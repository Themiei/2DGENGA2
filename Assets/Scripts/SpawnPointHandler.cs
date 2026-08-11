using Unity.Cinemachine;
using UnityEngine;

public class SpawnPointHandler : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private CinemachineCamera virtualCamera;

    [Header("UI (drag the scene's own UI instances in)")]
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private DeathUI deathUI;
    [SerializeField] private OnUpdateSlider slider;

    void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) return;

        if (spawnPoint != null)
        {
            playerObj.transform.position = spawnPoint.position;
        }

        if (virtualCamera != null)
        {
            virtualCamera.Follow = playerObj.transform;
        }

        var inventory = playerObj.GetComponent<Inventory>();
        var hotbar = playerObj.GetComponent<Hotbar>();
        var health = playerObj.GetComponent<Health>();

        if (inventoryUI != null && inventory != null)
        {
            inventoryUI.Bind(inventory, hotbar);
        }

        if (deathUI != null && health != null)
        {
            deathUI.Bind(health);
        }

        if (slider != null && health != null)
        {
            slider.Bind(health);
        }

        
    }
}
