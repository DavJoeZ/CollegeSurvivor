using UnityEngine;

public class LaserWeapon : ProjectileWeapon
{
    protected override float GetSpawnAngle()
    {
        // Ambil arah dari posisi player ke posisi kursor di dunia
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mouseWorld - owner.transform.position);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        return angle;
    }

    protected override Vector2 GetSpawnOffset(float spawnAngle = 0)
    {
        // Spawn tepat di tengah player
        return Vector2.zero;
    }

    protected override bool Attack(int attackCount = 1)
    {
        if (!currentStats.projectilePrefab)
        {
            Debug.LogWarning($"Projectile prefab belum di-set untuk {name}");
            ActivateCooldown(true);
            return false;
        }

        if (!CanAttack()) return false;

        float angle = GetSpawnAngle();

        // Efek saat menyerang
        if (currentStats.procEffect)
        {
            Destroy(Instantiate(currentStats.procEffect, owner.transform), 5f);
        }

        // Spawn laser
        Projectile laser = Instantiate(
            currentStats.projectilePrefab,
            owner.transform.position + (Vector3)GetSpawnOffset(angle),
            Quaternion.Euler(0, 0, angle)
        );

        laser.weapon = this;
        laser.owner = owner;

        ActivateCooldown(true);

        // Untuk multi-laser per serangan (jika ada)
        if (attackCount > 1)
        {
            currentAttackCount = attackCount - 1;
            currentAttackInterval = ((WeaponData)data).baseStats.projectileInterval;
        }

        return true;
    }
}
