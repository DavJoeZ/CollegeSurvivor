using TMPro;
using UnityEngine;

/// <summary>
/// Component that is attached to GameObjects to make it display the player's coins
/// </summary>

public class UICoinsDisplay : MonoBehaviour
{
    TextMeshProUGUI displayTarget;
    public Player_Collector collector;

    void Start()
    {
        displayTarget = GetComponentInChildren<TextMeshProUGUI>();
        UpdateDisplay();
        if (collector != null) collector.onCoinCollected += UpdateDisplay;
    }

    public void UpdateDisplay()
    {
        // If collector is assigned, we will display the number of coins the collector has
        if (collector != null)
        {
            displayTarget.text = Mathf.RoundToInt(collector.GetCoins()).ToString();
        }
        else
        {
            // If not, we will get the current number of coins that are saved
            float coins = SaveManager.LastLoadedGameData.coins;
            displayTarget.text = Mathf.RoundToInt(coins).ToString();
        }
    }
}
