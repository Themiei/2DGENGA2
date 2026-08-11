using UnityEngine;
public class CanvasPersistence : MonoBehaviour
{
    private static CanvasPersistence instance;
    void Awake()
    {
        if (instance != null && instance != this) 
        { Destroy(gameObject); 
            return; 
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    void OnDestroy() 
    { 
        if (instance == this) 
            instance = null; 
    }
}