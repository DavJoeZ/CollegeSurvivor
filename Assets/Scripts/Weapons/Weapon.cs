using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

/// <summary>
/// Component to be attached to all weapon prefabs. the weapon prefab works together with the WeaponData Scriptable Objects
/// to manage and run the behaviours of all weapon in the game.
/// </summary>

public abstract class Weapon : Item
{
    [System.Serializable]
    public class Stats : LevelData
    {
        [Header("Visuals")]
        public Projectile projectilePrefab; // if attached, a projectile will spawn every time the weapon coolsdown.
        public Laser laserPrefab; // if attached, a laser will be shoot every time the weapon coolsdown.
        public Aura auraPrefab; // if attached, an aura will spawn when the weapon is equiped.
        public Splash splashEffect; // if attached, a splash effect will be released when projectile weapon hit something
        public GameObject lingeringAuraPrefab;
        public ParticleSystem hitEffect, procEffect;
        public Rect spawnVariance;

        [Header("Values")]
        public float lifeSpan; // if 0, it will last forever
        public float damage, damageVariance, area, speed, cooldown, projectileInterval, knockback;
        public int number, piercing, maxInstances;

        public EntityStats.BuffInfo[] appliedBuffs;

        // Allow us to use the + operator to add 2 stats together.
        // VERY IMPORTANT later when we want to increase our weapon stats.
        public static Stats operator +(Stats s1, Stats s2)
        {
            Stats result = new Stats();
            result.name = s2.name ?? s1.name;
            result.description = s2.description ?? s1.description;
            result.projectilePrefab = s2.projectilePrefab ?? s1.projectilePrefab;
            result.laserPrefab = s2.laserPrefab ?? s1.laserPrefab;
            result.auraPrefab = s2.auraPrefab ?? s1.auraPrefab;
            result.hitEffect = s2.hitEffect == null ? s1.hitEffect : s2.hitEffect;
            result.splashEffect = s2.splashEffect == null ? s1.splashEffect : s2.splashEffect;
            result.lingeringAuraPrefab = s2.lingeringAuraPrefab == null ? s1.lingeringAuraPrefab : s2.lingeringAuraPrefab;
            result.procEffect = s2.procEffect == null ? s1.procEffect : s2.procEffect;
            result.spawnVariance = s2.spawnVariance;
            result.lifeSpan = s1.lifeSpan + s2.lifeSpan;
            result.damage = s1.damage + s2.damage;
            result.damageVariance = s1.damageVariance + s2.damageVariance;
            result.area = s1.area + s2.area;
            result.speed = s1.speed + s2.speed;
            result.cooldown = s1.cooldown - s2.cooldown;
            result.number = s1.number + s2.number;
            result.piercing = s1.piercing + s2.piercing;
            result.projectileInterval = s1.projectileInterval + s2.projectileInterval;
            result.knockback = s1.knockback + s2.knockback;
            result.appliedBuffs = s2.appliedBuffs == null || s2.appliedBuffs.Length <= 0 ? s1.appliedBuffs : s2.appliedBuffs;
            return result;
        }

        public float GetDamage()
        {
            return damage + Random.Range(0, damageVariance);
        }
    }

    protected Stats currentStats;

    protected float currentCooldown;

    protected Player_Controller movement;       // Reference to player movement

    protected bool useMouseAim;

    // For dynamically created weapon, call initialise to set everything up.
    public virtual void Initialise(WeaponData data)
    {
        print(name + "Initialised");
        base.Initialise(data);
        this.data = data;
        currentStats = data.baseStats;
        movement = GetComponentInParent<Player_Controller>();
        ActivateCooldown();
    }

    protected virtual void Update()
    {
        currentCooldown -= Time.deltaTime;
        if (currentCooldown <= 0f)      // Once the cooldown becomes 0, attack
        {
            Attack(currentStats.number + owner.Stats.amount);
        }
    }

    public override bool DoLevelUp()
    {
        base.DoLevelUp();
        // Prevent level up if we are already at max level
        if (!CanLevelUp()) 
        {
            Debug.LogWarning($"Cannot level up {name} to level {currentLevel}, max level of {data.maxLevel} already reached");
            return false;
        }

        // Otherwise, add stats of the next level to our weapon
        currentStats += (Stats)data.GetLevelData(++currentLevel);
        return true;
    }

    public override void OnEquip()
    {
        useMouseAim = (data is WeaponData weaponData) && weaponData.useMouseAim;
    }

    // lets check whether this weapon can attack at this current moment
    public virtual bool CanAttack()
    {
        if (Mathf.Approximately(owner.Stats.might,0)) return false;
        return currentCooldown <= 0;
    }

    // Perform an attack with the weapon.
    // Returns true if the attack was successful.
    // This doesn't do anything. We have to override this at the child to add behaviour.
    protected virtual bool Attack(int attackCount = 1)
    {
        if(CanAttack())
        {
            currentCooldown += currentStats.cooldown;
            return true;
        }
        return false;
    }

    // Gets the amount of damage that the weapon is supposed to deal.
    // Factoring in the weapon's stats (including damage variance),
    // As well as the character's Might stats.
    public virtual float GetDamage()
    {
        return currentStats.GetDamage() * owner.Stats.might;
    }

    public virtual float CalculateDamage()
    {
        float baseDamage = GetDamage();
        float critChance = owner.Stats.luck * 0.1f; // 1 luck = 10% crit
        bool isCrit = Random.value < critChance;

        if (isCrit)
        {
            baseDamage *= 2f;
        }

        return baseDamage;
    }

    public virtual float GetArea()
    {
        return currentStats.area * Owner.Stats.area;
    }

    // For retrieving the weapon's stats

    public virtual Stats GetStats()
    {
        return currentStats;
    }

    // Refreshes the cooldown of the weapon
    // if <strict> is true, refreshes only when currentCooldown < 0
    public virtual bool ActivateCooldown(bool strict = false)
    {
        // When <strict> is enabled and the cooldown is not yet finished, do not refresh the cooldown
        if (strict && currentCooldown > 0) return false;

        // Calculate what the cooldown is going to be, factoring in the cooldown reduction stat in the player character
        float actualCooldown = currentStats.cooldown * Owner.Stats.cooldown;

        // Limit the maximum cooldown to the actual cooldown, so we cannot increase the cooldown above the cooldown stat if we
        // accidentally call this function multiple times
        currentCooldown = Mathf.Min(actualCooldown, currentCooldown + actualCooldown);
        return true;
    }

    public void ApplyBuffs(EntityStats e)
    {
        // Apply all assigned buffs to the target
        foreach(EntityStats.BuffInfo b in GetStats().appliedBuffs)
            e.ApplyBuff(b, owner.Actual.duration);
    }
}