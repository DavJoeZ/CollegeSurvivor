using System.Collections;
using UnityEngine;

public class Breakable_Props : MonoBehaviour
{
    public float health;

    [Header("Damage Feedback")]
    public Color damageColor = new Color(1, 1, 1, 1);  // Apa warna dari damage flashnya
    public float damageFlashDuration = 0.2f;        // Berapa lama durasi flashnya
    Color originalColor;
    SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    public void TakeDamage(float dmg)
    {
        health -= dmg;
        StartCoroutine(DamageFlash());

        if (health <= 0) Die();
    }

    public void Die()
    {
        Drop_Rate_Manager dropper = GetComponent<Drop_Rate_Manager>();
        if (dropper != null)
        {
            dropper.DropItem();
        }
        Destroy(gameObject);
    }

    IEnumerator DamageFlash()
    {
        float timer = 0;
        while (timer < damageFlashDuration)
        {
            spriteRenderer.color = damageColor;
            yield return new WaitForSeconds(0.05f);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.05f);
            timer += 0.1f;
        }
    }
}
