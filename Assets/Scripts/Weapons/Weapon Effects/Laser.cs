using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class Laser : WeaponEffects
{
    private LineRenderer lr;
    private float damageInterval = 0.4f; // Waktu antar damage

    // Menyimpan musuh yang sudah kena laser dan waktu damage terakhir
    private Dictionary<EnemyStats, float> damageCooldowns = new Dictionary<EnemyStats, float>();

    public void Fire(Vector2 direction, float distance)
    {
        if (!lr) lr = GetComponent<LineRenderer>();

        Vector3 start = new Vector3(owner.transform.position.x, owner.transform.position.y + 1, owner.transform.position.z);
        Vector3 end = start + (Vector3)(direction.normalized * distance);

        // Update LineRenderer
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        // Hit detection
        RaycastHit2D[] hits = Physics2D.RaycastAll(start, direction, distance);
        foreach (var hit in hits)
        {
            if (!hit.collider) continue;

            // Damage enemy
            EnemyStats enemy = hit.collider.GetComponent<EnemyStats>();
            if (enemy)
            {
                if (!damageCooldowns.ContainsKey(enemy))
                    damageCooldowns[enemy] = 0f;

                damageCooldowns[enemy] -= Time.deltaTime;

                if (damageCooldowns[enemy] <= 0f)
                {
                    enemy.TakeDamage(GetDamage(), start, weapon.GetStats().knockback);
                    weapon.ApplyBuffs(enemy);
                    damageCooldowns[enemy] = damageInterval;

                    // Optional effect
                    if (weapon.GetStats().hitEffect)
                        Destroy(Instantiate(weapon.GetStats().hitEffect, hit.point, Quaternion.identity), 3f);
                }
            }

            // Damage props (langsung, tidak pakai interval)
            Breakable_Props prop = hit.collider.GetComponent<Breakable_Props>();
            if (prop)
            {
                prop.TakeDamage(GetDamage());

                if (weapon.GetStats().hitEffect)
                    Destroy(Instantiate(weapon.GetStats().hitEffect, hit.point, Quaternion.identity), 3f);
            }
        }
    }

    private void Update()
    {
        // Reset cooldown dictionary untuk musuh yang sudah tidak kena laser
        List<EnemyStats> toRemove = new List<EnemyStats>();
        foreach (var kvp in damageCooldowns)
        {
            if (kvp.Key == null || kvp.Key.gameObject == null)
            {
                toRemove.Add(kvp.Key);
            }
        }
        foreach (var enemy in toRemove)
        {
            damageCooldowns.Remove(enemy);
        }
    }

    private void OnEnable()
    {
        if (!lr) lr = GetComponent<LineRenderer>();
        lr.enabled = true;
    }

    private void OnDisable()
    {
        if (!lr) lr = GetComponent<LineRenderer>();
        lr.enabled = false;
    }
}
