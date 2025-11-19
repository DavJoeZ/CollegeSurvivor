using System.Collections.Generic;
using UnityEngine;

public class OrbitingWeapon : Weapon
{
    private List<OrbitingProjectile> activeOrbs = new List<OrbitingProjectile>();

    protected override void Update()
    {
        base.Update();

        // Update semua orb yang aktif
        for (int i = activeOrbs.Count - 1; i >= 0; i--)
        {
            OrbitingProjectile orb = activeOrbs[i];

            if (orb == null)
            {
                activeOrbs.RemoveAt(i);
                continue;
            }

            // Kalau waktunya kembali ke player
            if (orb.ShouldReturnToPlayer())
            {
                orb.MoveTowards(owner.transform.position);

                // Jika sudah sangat dekat, hapus orb
                if (Vector2.Distance(orb.transform.position, owner.transform.position) < 0.01f)
                {
                    Destroy(orb.gameObject);
                    activeOrbs.RemoveAt(i);
                }
            }
        }
    }

    protected override bool Attack(int attackCount = 1)
    {
        if (!CanAttack()) return false;

        if (SpawnOrbs())
        {
            ActivateCooldown(true); // Reset cooldown setelah menyerang
            return true;
        }

        return false;
    }

    private bool SpawnOrbs()
    {
        Weapon.Stats stats = GetStats();
        int count = stats.number + owner.Stats.amount;
        float angleStep = 360f / count;

        Projectile prefab = stats.projectilePrefab;

        if (!CanAttack()) return false;

        Debug.Log($"[OrbitingWeapon] Spawning {count} orbs from prefab {prefab.name}");

        if (!prefab)
        {
            Debug.LogWarning($"No projectile prefab assigned to {name}");
            return false;
        }

        for (int i = 0; i < count; i++)
        {
            float angle = angleStep * i;

            // Pastikan prefab adalah OrbitingProjectile
            GameObject orbObj = Instantiate(prefab.gameObject, owner.transform.position, Quaternion.identity);
            OrbitingProjectile orb = orbObj.GetComponent<OrbitingProjectile>();

            if (!orb)
            {
                Debug.LogError($"Prefab {prefab.name} does not have OrbitingProjectile component attached.");
                continue;
            }

            orb.Initialise(this, owner.transform, angle, stats.lifeSpan);
            activeOrbs.Add(orb);
        }
        return true;
    }
}
