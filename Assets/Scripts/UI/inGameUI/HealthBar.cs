using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    #region Slider Settings
    [SerializeField] Slider slider;
    [SerializeField] TextMeshProUGUI hpText;

    public void SetMaxHealth(float health)
    {
        slider.maxValue = health;
        slider.value = health;
        hpText.text = $"{slider.value} / {slider.maxValue}";
        
    }
    public void SetHealth(float health)
    {
        slider.value = health;
        hpText.text = $"{slider.value} / {slider.maxValue}";
    }

    #endregion
}
