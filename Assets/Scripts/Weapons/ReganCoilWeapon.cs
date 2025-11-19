using System.Collections.Generic;
using UnityEngine;


// Damage does not scale with Might stat currently
public class ReganCoilWeapon : ProjectileWeapon
{
    List<EnemyStats> allSelectedEnemies = new List<EnemyStats>();

    protected override bool Attack(int attackCount = 1)
    {
        // If no projectile prefab is assigned, leave a warning message
        if (!currentStats.hitEffect)
        {
            Debug.LogWarning($"Hit Effect prefab has not been set for {name}");
            ActivateCooldown(true);
            return false;
        }

        // if there is no projectile assigned, set the weapon on cooldown
        if (!CanAttack()) return false;

        // If the cooldown is less than 0, this is the first firing of the weapon
        // Refresh the array of the selected enemies
        if (currentCooldown <= 0)
        {
            allSelectedEnemies = new List<EnemyStats>(FindObjectsByType<EnemyStats>(FindObjectsSortMode.None));
            ActivateCooldown();
            currentAttackCount = attackCount;
        }

        // Find an enemy in the map to strike with lightning
        EnemyStats target = PickEnemy();
        if (target)
        {
            DamageArea(target.transform.position, GetArea(), GetDamage());

            Instantiate(currentStats.hitEffect, target.transform.position, Quaternion.identity);
        }

        // If there is a proc effect, play it on the player
        if (currentStats.procEffect)
        {
            Destroy(Instantiate(currentStats.procEffect, owner.transform), 5f);
        }

        // If we have morre than 1 attack count
        if (attackCount > 0)
        {
            currentAttackCount = attackCount - 1;
            currentAttackInterval = ((WeaponData)data).baseStats.projectileInterval;
        }

        return true;
    }

    // Randomly picks an enemy on screen
    EnemyStats PickEnemy()
    {
        EnemyStats target = null;
        while (!target && allSelectedEnemies.Count > 0)
        {
            int idx = Random.Range(0, allSelectedEnemies.Count);
            target = allSelectedEnemies[idx];

            // If the target is already dead, remove it and skip it
            if (!target)
            {
                allSelectedEnemies.RemoveAt(idx);
                continue;
            }

            // Check if the enemy is on screen
            // if the enemy is missing a renderer, it cannot be struck, as we cannot check whether it is on screen or not
            Renderer r = target.GetComponent<Renderer>();
            if (!r || !r.isVisible)
            {
                allSelectedEnemies.Remove(target);
                target = null;
                continue;
            }
        }

        allSelectedEnemies.Remove(target);
        return target;
    }

    // Deals damage in an area
    void DamageArea(Vector2 position, float area, float damage)
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(position, area);
        foreach (Collider2D target in targets)
        {
            EnemyStats es = target.GetComponent<EnemyStats>();
            if (es) 
            {
                es.TakeDamage(damage * owner.Stats.might, transform.position);
                ApplyBuffs(es);
            } 
        }
    }
}
