using UnityEngine;

public class RaycastLaserWeapon : Weapon
{
    
    public float maxDistance = 20f;
    private Laser activeLaser;

    protected override void Update()
    {
        base.Update();

        // Spawn Laser kalau belum ada
        if (!activeLaser && currentStats.laserPrefab)
        {
            activeLaser = Instantiate(currentStats.laserPrefab,new Vector3(owner.transform.position.x, owner.transform.position.y + 1, owner.transform.position.z), Quaternion.identity, transform);
            activeLaser.weapon = this;
            activeLaser.owner = owner;
        }

        // Update arah laser terus-menerus ke arah mouse
        if (activeLaser)
        {
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 fireDirection = (mouseWorld - owner.transform.position).normalized;
            activeLaser.Fire(fireDirection, maxDistance);
        }
    }

    public override void OnUnequip()
    {
        if (activeLaser)
        {
            Destroy(activeLaser.gameObject);
            activeLaser = null;
        }
    }
}
