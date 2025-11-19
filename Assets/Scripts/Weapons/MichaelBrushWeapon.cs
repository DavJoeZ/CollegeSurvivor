using UnityEngine;

public class MichaelBrushWeapon : ProjectileWeapon
{
    int currentSpawnCount;

    protected override bool Attack(int attackCount = 1)
    {
        if (!currentStats.projectilePrefab)
        {
            Debug.LogWarning($"Projectile prefab has not been set for {name}");
            ActivateCooldown(true);
            return false;
        }

        if (!CanAttack()) return false;

        // Reset count jika ini serangan pertama dalam satu siklus cooldown
        if (currentCooldown <= 0)
        {
            currentSpawnCount = 0;
        }

        Vector2 direction;

        // 🔍 Cek apakah menggunakan mouse aim atau last moved direction
        if (((WeaponData)data).useMouseAim)
        {
            // Arah ke mouse
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            direction = (mouseWorldPos - (Vector2)owner.transform.position).normalized;
        }
        else
        {
            // Arah sesuai pergerakan terakhir
            direction = movement.LastMovedVector.normalized;

            // Kalau idle atau belum ada arah, default ke kanan
            if (direction == Vector2.zero)
                direction = Vector2.right;
        }

        // Hitung spawn offset dengan variasi
        Vector2 spawnOffset = direction * Random.Range(currentStats.spawnVariance.xMin, currentStats.spawnVariance.xMax);

        // Spawn efek proc jika ada
        if (currentStats.procEffect)
        {
            Destroy(Instantiate(currentStats.procEffect, owner.transform), 5f);
        }

        // Spawn proyektil
        Projectile prefab = Instantiate(
            currentStats.projectilePrefab,
            owner.transform.position + (Vector3)spawnOffset,
            Quaternion.identity
        );
        prefab.owner = owner;
        prefab.weapon = this;

        AudioManager.Instance.PlaySFX("Slash");

        // Rotasi proyektil menghadap arah tembak
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        prefab.transform.rotation = Quaternion.Euler(0, 0, angle);

        Vector3 scale = prefab.transform.localScale;

        // Flip Y untuk serangan ke-2, ke-4, dst
        scale.y = (currentSpawnCount % 2 != 0) ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        prefab.transform.localScale = scale;

        ActivateCooldown(true);
        attackCount--;
        currentSpawnCount++;

        if (attackCount > 0)
        {
            currentAttackCount = attackCount;
            currentAttackInterval = ((WeaponData)data).baseStats.projectileInterval;
        }

        return true;
    }
}
