using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QingLongBurstWeapon : Weapon
{
    private List<EnemyStats> allVisibleEnemies = new List<EnemyStats>();
    private bool hasFired = false;

    protected override bool Attack(int attackCount = 1)
    {
        if (hasFired) return false;
        hasFired = true;

        // If no projectile prefab is assigned, leave a warning message
        if (!currentStats.hitEffect)
        {
            Debug.LogWarning($"Hit Effect prefab has not been set for {name}");
            ActivateCooldown(true);
            return false;
        }

        // if there is no projectile assigned, set the weapon on cooldown
        if (!CanAttack()) return false;

        StartCoroutine(QinglongBurstSequence());
        ActivateCooldown();
        return true;
    }

    private IEnumerator QinglongBurstSequence()
    {
        if (currentStats.hitEffect)
        {
            ParticleSystem fx = Instantiate(currentStats.hitEffect, owner.transform);
            Destroy(fx, 5f);
        }

        if (currentStats.procEffect)
        {
            Destroy(Instantiate(currentStats.procEffect, owner.transform), 5f);
        }

        // Tunggu delay dulu, biar animasi meledak selesai
        yield return new WaitForSeconds(4f); // Ganti sesuai durasi efek

        int enemyCount = 0;
        allVisibleEnemies = new List<EnemyStats>(FindObjectsByType<EnemyStats>(FindObjectsSortMode.None));
        foreach (var enemy in allVisibleEnemies)
        {
            if (!enemy) continue;

            Renderer r = enemy.GetComponent<Renderer>();
            if (!r || !r.isVisible) continue;

            enemy.TakeDamage(enemy.Actual.maxHealth); // Instant kill
            ApplyBuffs(enemy);
            enemyCount++;
        }

        Debug.Log($"Qinglong Burst wiped {enemyCount} enemies from the screen.");
    }
}
