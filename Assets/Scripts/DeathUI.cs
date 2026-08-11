using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class DeathUI : MonoBehaviour
{
    [SerializeField] GameObject uiObject;
    [SerializeField] Button restartButton;

    private Health boundHealth;
    void Start()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }
    }

    public void Bind(Health playerHealth)
    {
        if (boundHealth != null)
        {
            boundHealth.onDeath.RemoveListener(onDeath);
        }

        boundHealth = playerHealth;

        if (boundHealth != null)
        {
            boundHealth.onDeath.AddListener(onDeath);
        }
    }
    public void onDeath()
    {

        uiObject.SetActive(true);
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        uiObject.SetActive(false);

        if (boundHealth != null)
        {
            boundHealth.health = boundHealth.maxHealth;
            boundHealth.isHitstunned = false;
            boundHealth.gameObject.SetActive(true); 
        }

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }


}
