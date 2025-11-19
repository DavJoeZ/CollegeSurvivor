using Unity.VisualScripting;
using UnityEngine;

public class Splash : WeaponEffects
{
    public float baseRadius = 1.2f;
    public float duration = 0.5f; // Optional visual duration

    public void Trigger()
    {
        float actualRadius = baseRadius * weapon.GetArea();
        Weapon.Stats stats = weapon.GetStats();
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, actualRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out EnemyStats enemy))
            {
                // Berikan damage dan knockback
                enemy.TakeDamage(GetDamage() * 0.5f, transform.position, stats.knockback);
                weapon.ApplyBuffs(enemy); // Aplikasikan buff jika ada
            }
            else if (hit.TryGetComponent(out Breakable_Props prop))
            {
                prop.TakeDamage(GetDamage());
            }
        }

        // Tambahkan VFX jika ada
        if (weapon.GetStats().hitEffect)
        {
            Destroy(Instantiate(weapon.GetStats().hitEffect, transform.position, Quaternion.identity), 3f);
        }

        // Hancurkan efek setelah waktu tertentu
        Destroy(gameObject, duration);
    }
}
