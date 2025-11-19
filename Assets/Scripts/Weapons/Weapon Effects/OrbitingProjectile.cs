using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

/// <summary>
/// Sebuah projectile yang mengorbit player, lalu kembali sebelum dihancurkan.
/// </summary>
public class OrbitingProjectile : Projectile
{
    private Transform center;
    private float angle;
    private float radius;
    private float orbitSpeed;
    private float timer;
    private float lifespan;
    private bool returning;
    private bool spawning = true;
    private float spawnDuration = 0.3f;
    private float spawnTimer = 0f;
    private Vector3 targetOrbitPosition;
    private Vector3 targetScale;
    private float scaleTimer;
    private float scaleDuration = 0.3f; // waktu untuk scaling animasi (boleh kamu atur)

    protected override void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Weapon.Stats stats = weapon.GetStats();
        piercing = stats.piercing;
    }

    public void Initialise(Weapon weapon, Transform center, float initialAngle, float lifespan)
    {
        this.weapon = weapon;
        this.owner = weapon.Owner;
        this.center = center;
        this.angle = initialAngle;
        this.lifespan = lifespan;
        this.timer = 0f;
        transform.localScale = Vector3.zero; // mulai dari kecil
        targetScale = Vector3.one; // target skala
        scaleTimer = 0f;
        spawnTimer = 0f;
        spawning = true;

        // Radius mengikuti area stat
        this.radius = weapon.GetArea();

        // Kecepatan rotasi mengikuti stat speed
        this.orbitSpeed = weapon.GetStats().speed * 90f;

        // Hitung posisi orbit tujuan
        float rad = angle * Mathf.Deg2Rad;
        targetOrbitPosition = center.position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * radius;

        // Mulai dari posisi player
        transform.position = center.position;
        spawning = true;
        spawnTimer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (spawning)
        {
            spawnTimer += Time.deltaTime;
            float t = Mathf.Clamp01(spawnTimer / spawnDuration);

            // Update posisi orbit agar mengikuti player
            float rad = angle * Mathf.Deg2Rad;
            Vector3 dynamicTarget = center.position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * radius;
            transform.position = Vector3.Lerp(center.position, dynamicTarget, t);

            // Scaling animasi (muncul)
            scaleTimer += Time.deltaTime;
            float s = Mathf.Clamp01(scaleTimer / scaleDuration);
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, s);

            if (t >= 1f && s >= 1f)
            {
                spawning = false;
            }

            return;
        }

        if (!returning)
        {
            angle += orbitSpeed * Time.deltaTime;
            float rad = angle * Mathf.Deg2Rad;
            transform.position = center.position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * radius;

            if (timer >= lifespan)
            {
                returning = true;
                timer = 0f;
            }
        }
        else
        {
            MoveTowards(center.position);
        }
    }

    public bool ShouldReturnToPlayer() => returning;

    public void MoveTowards(Vector3 target)
    {
        float returnSpeed = weapon.GetStats().speed * 5f;
        transform.position = Vector3.MoveTowards(transform.position, target, returnSpeed * Time.deltaTime);

        // Animasi scaling kecil saat kembali
        float returnProgress = Vector3.Distance(transform.position, target);
        float scaleFactor = Mathf.Clamp01(returnProgress / radius); // mengecil saat mendekat
        transform.localScale = Vector3.one * scaleFactor;

        if (returnProgress <= 0.05f)
        {
            Destroy(gameObject);
        }
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);
    }
    // Override OnTriggerEnter2D jika kamu ingin behavior collision tetap seperti projectile biasa
}
