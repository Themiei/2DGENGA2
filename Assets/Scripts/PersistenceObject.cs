using UnityEngine;

public class PersistenceObject : MonoBehaviour
{
    private static PersistenceObject instance;

    void Awake()
    {
        Debug.Log($"PersistenceObject.Awake on {gameObject.name}, instance null? {instance == null}");
        if (instance != null && instance != this)
        {
            Debug.Log("Duplicate detected, destroying this one");
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log($"{gameObject.name} marked DontDestroyOnLoad");
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
