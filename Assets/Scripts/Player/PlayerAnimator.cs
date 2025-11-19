using System.Collections;
using UnityEngine;

public class PlayerAnimator : Sortable
{
    Animator animator;
    Player_Controller playerMovement;
    SpriteRenderer spriteRenderer;
    Player_Stats player;

    [Header("Damage Feedback")]
    public Color damageColor = new Color(1, 0, 0, 1);  // Apa warna dari damage flashnya
    public float damageFlashDuration = 0.2f;        // Berapa lama durasi flashnya
    Color originalColor;


    protected override void Start()
    {
        base.Start();
        animator = GetComponent<Animator>();
        playerMovement = FindAnyObjectByType<Player_Controller>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = FindAnyObjectByType<Player_Stats>();
        originalColor = spriteRenderer.color;
    }

    
    void Update()
    {
        if(playerMovement.GetMoveDirection().x != 0 || playerMovement.GetMoveDirection().y != 0)
        {
            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving",false);
        }

        SpriteDirectionChecker();
    }

    void SpriteDirectionChecker()
    {
        if(playerMovement.LastHorizontalVector < 0)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }

    public void FlashOnDamage()
    {
        StartCoroutine(DamageFlash());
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

    public void SetAnimatorController(RuntimeAnimatorController controller)
    {
        if(!animator) animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = controller;
    }
}
