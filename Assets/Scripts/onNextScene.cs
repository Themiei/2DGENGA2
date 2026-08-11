using UnityEngine;
using UnityEngine.SceneManagement;


public class NextSceneTrigger : MonoBehaviour
{

    [SerializeField] private string sceneName;

    void OnTriggerEnter2D(Collider2D col)
    {
        SceneManager.LoadScene(sceneName);
    }

}