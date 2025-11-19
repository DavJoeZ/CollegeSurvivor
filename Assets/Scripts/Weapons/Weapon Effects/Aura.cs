using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// An aura is a damage-over-time effect that applies to a specific area in timed intervals
/// it is used to give the functionality of garlic, and it can also be used to spawn other effects as well
/// </summary>

public class Aura : WeaponEffects
{
    Dictionary<EnemyStats, float> affectedTargets = new Dictionary<EnemyStats, float>();
    List<EnemyStats> targetsToUneffect = new List<EnemyStats>();
    public bool isLingeringAura = false;

    void Update()
    {
        Dictionary<EnemyStats, float> affectedTargsCopy = new Dictionary<EnemyStats, float>(affectedTargets);

        // Loop through every target affected by the aura, and reduce the cooldown of the aura for it
        // If the cooldown reaches 0, deal damage to it
        foreach (KeyValuePair<EnemyStats, float> pair in affectedTargsCopy)
        {
            EnemyStats enemy = pair.Key;

            // Cek apakah enemy sudah dihancurkan (null di Unity berarti destroyed)
            if (enemy == null)
            {
                affectedTargets.Remove(enemy);
                targetsToUneffect.Remove(enemy);
                continue;
            }

            affectedTargets[enemy] -= Time.deltaTime;
            if (affectedTargets[enemy] <= 0f)
            {
                if (targetsToUneffect.Contains(enemy))
                {
                    affectedTargets.Remove(enemy);
                    targetsToUneffect.Remove(enemy);
                }
                else
                {
                    Weapon.Stats stats = weapon.GetStats();
                    affectedTargets[enemy] = stats.cooldown * Owner.Stats.cooldown;

                    float damage = GetDamage();
                    if (isLingeringAura)
                    {
                        damage *= 1f / 3f;
                    }
                    enemy.TakeDamage(damage, transform.position, stats.knockback);

                    if (stats.appliedBuffs != null)
                        weapon.ApplyBuffs(enemy);

                    if (stats.hitEffect)
                    {
                        Destroy(Instantiate(stats.hitEffect, enemy.transform.position, Quaternion.identity), 5f);
                    }
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out EnemyStats es))
        {
            // if the target is not yet affected by this aura, add it to our list of affected targets
            if (!affectedTargets.ContainsKey(es))
            {
                // Always starts with an interval of 0, so that it will get damaged in the next Update() Tick
                affectedTargets.Add(es, 0);
            }
            else
            {
                if (targetsToUneffect.Contains(es))
                {
                    targetsToUneffect.Remove(es);
                }
            }
        }

    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out EnemyStats es))
        {
            // Do not directly remove the target upon leaving,
            // because we still have to track their cooldowns
            if (affectedTargets.ContainsKey(es))
            {
                targetsToUneffect.Add(es);
            }
        }
    }
}
