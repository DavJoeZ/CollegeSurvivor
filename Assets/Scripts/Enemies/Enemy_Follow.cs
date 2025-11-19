using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class EnemyFollow : Sortable
{
    Animator animator;
    [HideInInspector]
    public SpriteRenderer spriteRenderer;
    protected EnemyStats stats;
    protected Transform player;
    protected Rigidbody2D rb;       // for checking if enemy has a rigidbody
    [HideInInspector]
    public float LastHorizontalVector;

    protected Vector2 knockbackVelocity;
    protected float knockbackDuration;

    public enum OutOfFrameAction { none, respawnAtEdge, depsawn }
    public OutOfFrameAction outOfFrameAction = OutOfFrameAction.respawnAtEdge;

    [System.Flags]
    public enum KnockbackVariance { duration = 1, velocity = 2 }
    public KnockbackVariance knockbackVariance = KnockbackVariance.velocity;

    protected bool spawnedOutOfFrame = false;

    protected override void Start()
    {
        base.Start();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        spawnedOutOfFrame = !SpawnManager.IsWithinBoundaries(transform);
        stats = GetComponent<EnemyStats>();
        
        // Picks a random player on the screen, instead of always picking the 1st player
        Player_Controller[] allPlayers = FindObjectsByType<Player_Controller>(FindObjectsSortMode.None);
        player = allPlayers[Random.Range(0, allPlayers.Length)].transform;
    }

    protected virtual void Update()
    {
        if (player != null)
        {
            if (knockbackDuration > 0)
            {
                transform.position += (Vector3)knockbackVelocity * Time.deltaTime;
                knockbackDuration -= Time.deltaTime;
            }
            else
            {
                Move();
                HandleOutOfFrameAction();
            }
        }
    }

    protected virtual void SpriteDirectionChecker()
    {
        if (LastHorizontalVector < 0)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }

    // If the enemy falls outside of frame, handle it
    protected virtual void HandleOutOfFrameAction()
    {
        // Handle the enemy when it is out of frame
        if (!SpawnManager.IsWithinBoundaries(transform))
        {
            switch (outOfFrameAction)
            {
                case OutOfFrameAction.none: default:
                    break;
                case OutOfFrameAction.respawnAtEdge:
                    // If the enemy is outside the camera frame, teleport it back to the edge of the frame
                    transform.position = SpawnManager.GeneratePosition();
                    break;
                case OutOfFrameAction.depsawn:
                    // don't destroy if it is spawn outside of frame
                    if (!spawnedOutOfFrame)
                    {
                        Destroy(gameObject);
                    }
                    break;
            }
        } else spawnedOutOfFrame = false;
    }

    public virtual void Knockback(Vector2 velocity, float duration)
    {
        if(knockbackDuration > 0 ) return;

        // Ignore knockback if the knockback type is set to none
        if (knockbackVariance == 0) return;

        // Only change the factor if the multiplier is not 0 or 1
        float pow = 1;
        bool reduceVelocity = (knockbackVariance & KnockbackVariance.velocity) > 0,
             reduceDuration = (knockbackVariance & KnockbackVariance.duration) > 0;

        if (reduceVelocity && reduceDuration) pow = 0.5f;

        // Check which knockback values to affect
        knockbackVelocity = velocity * (reduceVelocity ? Mathf.Pow(stats.Actual.knockbackMultiplier, pow) : 1);
        knockbackDuration = duration * (reduceDuration ? Mathf.Pow(stats.Actual.knockbackMultiplier, pow) : 1);
    }

    public virtual void Move()
    {
        Vector2 direction = (player.position - transform.position).normalized;

        LastHorizontalVector = direction.x;
        SpriteDirectionChecker();

        // If there is a rigidbody, use it to move instead of moving the position directly
        // This optimises performance
        if (rb)
        {
            rb.MovePosition(Vector2.MoveTowards(
                rb.position,
                player.transform.position,
                stats.Actual.moveSpeed * Time.deltaTime)
            );
        }
        else
        {
            // Constantly move the enemy towards the player
            transform.position = Vector2.MoveTowards(
                transform.position, 
                player.transform.position, 
                stats.Actual.moveSpeed * Time.deltaTime
            );
        }
    }
}
