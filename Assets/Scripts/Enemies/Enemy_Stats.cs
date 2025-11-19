using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent (typeof(SpriteRenderer))]

public class EnemyStats : EntityStats
{
    [System.Serializable]
    public struct Resistances
    {
        [Range(-1f, 1f)] public float stun, kill, debuff;

        // To allow us to multiply the resistances
        public static Resistances operator *(Resistances r, float factor)
        {
            r.stun = Mathf.Min(1, r.stun * factor);
            r.kill = Mathf.Min(1, r.kill * factor);
            r.debuff = Mathf.Min(1, r.debuff * factor);
            return r;
        }

        public static Resistances operator +(Resistances r, Resistances r2)
        {
            r.stun += r2.stun;
            r.kill = r2.kill;
            r.debuff = r2.debuff;
            return r;
        }

        // Allows us to multiply resistances by one another, for multiplicative buffs
        public static Resistances operator *(Resistances r1, Resistances r2)
        {
            r1.stun = Mathf.Min(1, r1.stun * r2.stun);
            r1.kill = Mathf.Min(1, r1.kill * r2.kill);
            r1.debuff = Mathf.Min(1, r1.debuff * r2.debuff);
            return r1;
        }
    }

    [System.Serializable]
    public struct Stats
    {
        public float maxHealth, moveSpeed, damage;
        public float knockbackMultiplier;
        public Resistances resistances;

        [System.Flags]
        public enum Boostable { health = 1, moveSpeed = 2, damage = 4, knockbackMultiplier = 8, resistences = 16 };
        public Boostable curseBoosts, levelboosts;

        private static Stats Boost(Stats s1, float factor, Boostable boostable)
        {
            if ((boostable & Boostable.health) != 0) s1.maxHealth *= factor; 
            if ((boostable & Boostable.moveSpeed) != 0) s1.moveSpeed *= factor; 
            if ((boostable & Boostable.damage) != 0) s1.damage *= factor;
            if ((boostable & Boostable.knockbackMultiplier) != 0) s1.knockbackMultiplier /= factor;
            if ((boostable & Boostable.resistences) != 0) s1.resistances *= factor;
            return s1;
        }

        // Use the multiply operator for curse
        public static Stats operator *(Stats s1, float factor) { return Boost(s1, factor, s1.curseBoosts); }

        // Use the XOR operator for level boosted stats
        public static Stats operator ^(Stats s1, float factor) { return Boost(s1, factor, s1.levelboosts); }

        // Use the add operator to add stats to the enemy
        public static Stats operator +(Stats s1, Stats s2)
        {
            s1.maxHealth += s2.maxHealth;
            s1.moveSpeed += s2.moveSpeed;
            s1.damage += s2.damage;
            s1.knockbackMultiplier += s2.knockbackMultiplier;
            s1.resistances += s2.resistances;
            return s1;
        }

        // Use the multiply operator to scale stats
        // Used by the buff / debuff system
        public static Stats operator *(Stats s1, Stats s2)
        {
            s1.maxHealth *= s2.maxHealth;
            s1.moveSpeed *= s2.moveSpeed;
            s1.damage *= s2.damage;
            s1.knockbackMultiplier *= s2.knockbackMultiplier;
            s1.resistances *= s2.resistances;
            return s1;
        }
    }

    public Stats baseStats = new Stats { maxHealth = 10, moveSpeed = 1, damage = 3, knockbackMultiplier = 1 };
    Stats actualStats;
    public Stats Actual
    {
        get { return actualStats; }
    }

    public BuffInfo[] attackEffects;

    //private GUIStyle healthStyle;

    [Header("Damage Feedback")]
    public Color damageColor = new Color(1,1,1,1);  // Apa warna dari damage flashnya
    public float damageFlashDuration = 0.2f;        // Berapa lama durasi flashnya
    public float deathFadeTime = 0.6f;              // Berapa lama waktu yang dibutuhkan musuh untuk fade ketika mati
    EnemyFollow movement;
    public bool isBoss = false;

    public static int count;
    private void Awake()
    {
        count++;
    }

    protected override void Start()
    {
        base.Start();
        RecalculateStats();
        health = actualStats.maxHealth;

        movement = GetComponent<EnemyFollow>();
    }

    public override bool ApplyBuff(BuffData data, int variant = 0, float durationMultiplier = 1)
    {
        // If the debuff is a stun, we check for stun resistance
        // Roll a number and if it succeeds, we ignore the stun
        if ((data.type & BuffData.Type.stun) > 0)
            if (Random.value <= Actual.resistances.stun) return false;

        // If the debuff is a debuff, we check for debuff desistance
        if ((data.type & BuffData.Type.debuff) > 0)
            if (Random.value <= Actual.resistances.debuff) return false;

        return base.ApplyBuff(data, variant, durationMultiplier);
    }

    // Calculates the actual stats of the enemy based on variety of factors
    public override void RecalculateStats()
    {

        // Calculate curse boosts
        float curse = GameManager.GetCumulativeCurse(),
              level = GameManager.GetCumulativeLevels();
        if (level >= 4)
        {
            actualStats = baseStats * (level / 4);
        }
        else
        {
            actualStats = baseStats;
        }

        // Create a variable to store all the cumulative multiplier values
        Stats multiplier = new Stats
        {
            maxHealth = 1f, moveSpeed = 1f, damage = 1f, knockbackMultiplier = 1,
            resistances = new Resistances { stun = 1f, debuff = 1f, kill = 1f }
        };

        foreach (Buff b in activeBuffs)
        {
            BuffData.Stats bd = b.GetData();
            switch (bd.modifierType)
            {
                case BuffData.ModifierType.additive:
                    actualStats += bd.enemyModifier;
                    break;
                case BuffData.ModifierType.multiplicative:
                    multiplier *= bd.enemyModifier;
                    break;
            }
        }

        // Apply the multipliers last
        actualStats *= multiplier;
    }

    // Fungsi untuk menerima damage
    public override void TakeDamage(float damage)
    {
        // If damage is exactly equal to maximum health, we assume it is an insta-kill and check for the kill resistance to see if
        // we can dodge this damage
        if (damage == actualStats.maxHealth)
        {
            // Roll untuk resistance kill
            if (Random.value < actualStats.resistances.kill)
            {
                // Musuh berhasil resist, hanya terkena 30% damage
                float resistedDamage = actualStats.maxHealth * 0.3f;
                StartCoroutine(DamageFlash());
                health -= resistedDamage;
                GameManager.GenerateFloatingText(Mathf.FloorToInt(resistedDamage).ToString(), transform);
                return; 
            }
            else
            {
                // Musuh gagal resist, kena kill
                health = 0;
                Die();
                return;
            }
        }

        if (damage > 0)
        {
            StartCoroutine(DamageFlash());
            health -= damage;
            GameManager.GenerateFloatingText(Mathf.FloorToInt(damage).ToString(), transform);
        }

        if (health <= 0)
        {
            Die();
        }
    }

    // Fungsi ini selalu meminta setidaknya 2 value yaitu value damage dan juga darimana damage itu datang
    // yang dibagikan sebagai <sourcePosition>. <sourcePosition> ini penting karena ini digunakan untuk 
    // mengkalkulasikan arah dari knockbacknya
    public void TakeDamage(float damage, Vector2 sourcePosition, float knockbackForce = 5f, float knockbackDuration = 0.2f)
    {
        TakeDamage(damage);

        if (knockbackForce > 0)
        {
            Vector2 dir = (Vector2)transform.position - sourcePosition;
            movement.Knockback(dir.normalized * knockbackForce, knockbackDuration);
        }
    }

    public override void HealHealth(float amount)
    {
        if (health < actualStats.maxHealth)
        {
            health += amount;
            if (health > actualStats.maxHealth)
            {
                health = actualStats.maxHealth;
            }
        }
    }

    // Ini adalah fungsi coroutine yang membuat musuh berkedip ketika terkena damage
    IEnumerator DamageFlash()
    {
        yield return null;
        AudioManager.Instance.PlaySFX("EnemyDamaged");
        float timer = 0;
        while (timer < damageFlashDuration)
        {
            if (sprite != null)
                ApplyTint(damageColor);
            yield return new WaitForSeconds(0.05f);
            if (sprite != null)
                RemoveTint(damageColor);
            yield return new WaitForSeconds(0.05f);
            timer += 0.1f;
        }
    }

    // Fungsi ketika musuh mati
    public override void Die()
    {
        StartCoroutine(KillFade());
        Debug.Log($"{gameObject.name} has been defeated!");
        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Mathf.Approximately(Actual.damage, 0)) return;

        // Check for whether there is a playerStats object we can damage
        if (collision.TryGetComponent(out Player_Stats p))
        {
            p.TakeDamage(Actual.damage);
            foreach (BuffInfo b in attackEffects)
                p.ApplyBuff(b);
        }
    }

    IEnumerator KillFade()
    {
        // 1. Drop Item Baru Setelah Fade
        Drop_Rate_Manager dropper = GetComponent<Drop_Rate_Manager>();
        if (dropper != null)
        {
            dropper.DropItem();
        }

        // 2. Nonaktifkan collider
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        // 3. Nonaktifkan movement
        if (movement != null)
        {
            movement.enabled = false;
            animator.speed = 0;
        }

        // 4. Fade Out
        WaitForEndOfFrame w = new WaitForEndOfFrame();
        float t = 0, origAlpha = sprite.color.a;

        while (t < deathFadeTime)
        {
            yield return w;
            t += Time.deltaTime;

            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, (1 - t / deathFadeTime) * origAlpha);
        }

        // 5. Hancurkan gameObject
        if (isBoss)
        {
            FindAnyObjectByType<Player_Stats>().SendMessage("Die");
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;

        count--;
    }
}
