using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPickUp : PickUp
{
    Player_Collector collector;
    public int coins = 1;

    protected override void OnDestroy()
    {
        base.OnDestroy();
        // Retrieve the PlayerCollector component from the player who picked up this object
        // Add coins to their total
        if (target != null)
        {
            collector = target.GetComponentInChildren<Player_Collector>();
            if (collector != null ) collector.AddCoins(coins);
        }
    }
}
