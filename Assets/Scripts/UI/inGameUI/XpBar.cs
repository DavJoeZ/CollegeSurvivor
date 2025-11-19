using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class XpBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] TextMeshProUGUI levelText;

    // Atur XP maksimum saat ini (biasanya saat level up)
    public void SetMaxXP(float maxExp, float exp, int level)
    {
        slider.maxValue = maxExp;
        slider.value = 0; // XP dimulai dari nol saat naik level
        levelText.text = $"LV : {level}     {exp} / {maxExp}";
    }

    // Update nilai XP saat ini
    public void SetXP(float exp, float maxExp, int level)
    {
        slider.value = exp;
        levelText.text = $"LV : {level}     {exp} / {maxExp}";
    }

    public void SetLevel(int level, float exp, float maxExp) 
    {
        levelText.text = $"LV : {level}     {exp} / {maxExp}";
    }
}
