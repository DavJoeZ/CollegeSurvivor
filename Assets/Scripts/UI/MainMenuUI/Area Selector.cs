using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class AreaSelector : MonoBehaviour
{
    private int currentIndex = 0;
    public AreaSelection defaultSelection;
    public static AreaSelection currentSelection;
    public List<AreaSelection> AreaCount = new List<AreaSelection>();

    [Header("UI Element")]
    public TextMeshProUGUI areaName;
    public Image areaIcon;
    public Image backgroundIcon;
    void Start()
    {
        displayCurrentArea();
    }

    public void selectNext()
    {
        currentIndex = (currentIndex + 1) % AreaCount.Count;
        displayCurrentArea();
        AudioManager.Instance.PlaySFX("ButtonClick");
    }

    public void selectPrevious()
    {
        currentIndex = (currentIndex - 1) % AreaCount.Count;
        displayCurrentArea();
        AudioManager.Instance.PlaySFX("ButtonClick");
    }

    void displayCurrentArea()
    {
        defaultSelection = currentSelection = AreaCount[currentIndex];
        areaName.text = currentSelection.StageName;
        areaIcon.sprite = currentSelection.StageIcon;
        backgroundIcon.sprite = currentSelection.StageIcon;
    }
}
