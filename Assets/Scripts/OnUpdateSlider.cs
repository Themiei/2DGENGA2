using UnityEngine;
using UnityEngine.UI;

public class OnUpdateSlider : MonoBehaviour
{
    [SerializeField] private Slider slider;

    private Health hp;

    public void Bind(Health playerHealth)
    {
        hp = playerHealth;
        if (hp != null)
        {
            slider.maxValue = hp.maxHealth;
            slider.value = hp.health;
        }
    }

    void Update()
    {
        if (hp == null) return;
        slider.value = hp.health;
    }
}
