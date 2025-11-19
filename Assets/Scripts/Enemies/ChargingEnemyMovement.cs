using UnityEngine;

public class ChargingEnemyMovement : EnemyFollow
{
    Vector2 chargeDirection;

    // We calculate the direction where the enemy charges towards first
    protected override void Start()
    {
        base.Start();
        chargeDirection = (player.transform.position - transform.position).normalized;
    }

    // Instead of moving towards player, we just move towards the diraction we are charging towards
    public override void Move()
    {
        SpriteDirectionChecker();
        transform.position += (Vector3)chargeDirection * stats.Actual.moveSpeed * Time.deltaTime;
    }

    protected override void SpriteDirectionChecker()
    {
        if (chargeDirection.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }
}
