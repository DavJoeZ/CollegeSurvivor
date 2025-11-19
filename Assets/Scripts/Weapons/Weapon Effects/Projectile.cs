using UnityEngine;

/// <summary>
/// Component that you attach to all projectile prefabs. All spawned projectiles will fly in the direction
/// they are facing and deal damage when they hit an object
/// </summary>
[RequireComponent (typeof(Rigidbody2D))]
public class Projectile : WeaponEffects
{
    public enum DamageSource { projectile, owner };
    public DamageSource damageSource = DamageSource.projectile;
    public bool hasAutoAim = false;
    public Vector3 rotationSpeed = new Vector3(0, 0, 0);

    protected Rigidbody2D rb;
    protected int piercing;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Weapon.Stats stats = weapon.GetStats();
        if(rb.bodyType == RigidbodyType2D.Dynamic)
        {
            rb.angularVelocity = rotationSpeed.z;
            rb.linearVelocity = transform.right * stats.speed * weapon.Owner.Stats.speed;
        }

        // Prevent the area from being 0, as it hides the projectile.
        //float area = stats.area == 0 ? 1 : stats.area;
        float area = weapon.GetArea();
        if (area <= 0) area = 1;
        transform.localScale = new Vector3(
            area * Mathf.Sign(transform.localScale.x),
            area * Mathf.Sign(transform.localScale.y),
            1
        );

        // Set how much piercing this object has
        piercing = stats.piercing;

        // Destroy the projectile after its lifespan expires
        if ( stats.lifeSpan > 0) Destroy(gameObject, stats.lifeSpan);

        // If the projectile is auto-aiming, automatically find a suitable target
        if (hasAutoAim) AcquireAutoAimFacing();
    }

    // If the projectile is homing, it will automatically find a suitable target to move towards
    public virtual void AcquireAutoAimFacing()
    {
        float aimAngle; // we need to determine where to aim

        // Find all enemy on the screen
        EnemyStats[] targets = FindObjectsByType<EnemyStats>(FindObjectsSortMode.None);

        // Select random enemy (if there is at least 1)
        // Otherwise pick a random angle
        if (targets.Length > 0)
        {
            EnemyStats selectedTarget = targets[Random.Range(0, targets.Length)];
            Vector2 difference = selectedTarget.transform.position - transform.position;
            aimAngle = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
        }
        else
        {
            aimAngle = Random.Range(0f, 360f);
        }

        // Point the projectile towards where we aiming at
        transform.rotation = Quaternion.Euler(0, 0, aimAngle);
    }


    protected virtual void FixedUpdate()
    {
        // Only drive movement ourselves if this is kinematic
        if (rb.bodyType == RigidbodyType2D.Kinematic)
        {
            Weapon.Stats stats = weapon.GetStats();
            transform.position += transform.right * stats.speed * weapon.Owner.Stats.speed * Time.fixedDeltaTime;
            rb.MovePosition(transform.position);
            transform.Rotate(rotationSpeed * Time.fixedDeltaTime);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        EnemyStats enemyStats = other.GetComponent<EnemyStats>();
        Breakable_Props breakableProps = other.GetComponent<Breakable_Props>();

        // Only collide with enemies or breakable stuff
        if (enemyStats)
        {
            // if there is an owner, and the damage source is set to owner,
            // we will calculate knockback using the owner instead of the projectile
            Vector3 source = damageSource == DamageSource.owner && owner ? owner.transform.position : transform.position;

            // Get the weapon's stats
            Weapon.Stats stats = weapon.GetStats();

            // Deals damage
            enemyStats.TakeDamage(GetDamage(), source, stats.knockback);

            weapon.ApplyBuffs(enemyStats);      // Apply all assigned buffs to the target

            // Reduce the piercing value, and destroy the projectile if it runs out of piercing
            piercing--;
            if (stats.hitEffect)
            {
                Destroy(Instantiate(stats.hitEffect, transform.position, Quaternion.identity), 5f);
            }

            if (stats.splashEffect)
            {
                Splash splash = Instantiate(
                    stats.splashEffect,
                    transform.position,
                    Quaternion.identity
                );
                splash.weapon = this.weapon;
                splash.owner = this.owner;
                splash.Trigger();
            }

            if (stats.lingeringAuraPrefab)
            {
                GameObject aura = Instantiate(stats.lingeringAuraPrefab, transform.position, Quaternion.identity);
                Aura auraComp = aura.GetComponent<Aura>();
                auraComp.weapon = this.weapon;
                auraComp.owner = this.owner;
                float auraArea = weapon.GetArea() * 3f;
                auraComp.transform.localScale = new Vector3(auraArea, auraArea, auraArea);

                Destroy(aura, stats.lifeSpan); // Durasi aura, bisa kamu buat configurable lewat `WeaponStats`
            }


        }

        else if (breakableProps)
        {
            breakableProps.TakeDamage(GetDamage());
            piercing--;

            Weapon.Stats stats = weapon.GetStats();
            if (stats.hitEffect)
            {
                Destroy(Instantiate(stats.hitEffect, transform.position, Quaternion.identity), 5f);
            }
        }

        // Destroy the object if it has ran out of pierce
        if (piercing <= 0 ) Destroy(gameObject);
    }
}
