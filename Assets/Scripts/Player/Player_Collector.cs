using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[RequireComponent(typeof(CircleCollider2D))]
public class Player_Collector : MonoBehaviour
{
    Player_Stats player;
    CircleCollider2D detector;
    public float pullSpeed;

    public delegate void OnCoinCollected();
    public OnCoinCollected onCoinCollected;

    float coins;

    private void Start()
    {
        player = GetComponentInParent<Player_Stats>();
        coins = 0;
    }

    public void SetRadius(float radius)
    {
        if(!detector) detector = GetComponent<CircleCollider2D>();
        detector.radius = radius;
    }

    public float GetCoins() { return coins; }
    //Updates coins Display and information
    public float AddCoins(float amount)
    {
        coins += amount;
        onCoinCollected();
        return coins;
    }

    // Saves the collected coins to the save file
    public void SaveCoinsToStash()
    {
        SaveManager.LastLoadedGameData.coins += coins;
        coins = 0;
        SaveManager.Save();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Mengecek apakah game object nya merupakan pickup
        if (collision.TryGetComponent(out PickUp p))
        {
            p.Collect(player, pullSpeed);
        }
    }

} 
