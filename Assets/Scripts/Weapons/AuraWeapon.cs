using UnityEngine;

public class AuraWeapon : Weapon
{
    public Aura currentAura;

    public override void OnEquip()
    {
        // Destroy the old aura safely if it exists
        if (currentAura != null)
        {
            Destroy(currentAura.gameObject);
            currentAura = null;
        }

        // Try to replace the aura the weapon has with a new one
        if (currentStats.auraPrefab)
        {
            //if (currentAura) Destroy(currentAura);
            currentAura = Instantiate(currentStats.auraPrefab, transform);
            currentAura.weapon = this;
            currentAura.owner = owner;
            //currentAura.transform.localScale = new Vector3(currentStats.area, currentStats.area, currentStats.area);
            float area = GetArea();
            currentAura.transform.localScale = new Vector3(area, area, area);
        }
    }

    public override void OnUnequip()
    {
        if (currentAura) Destroy(currentAura);
    }

    public override bool DoLevelUp()
    {
        if (!base.DoLevelUp()) return false;

        OnEquip();      // Ensure that the aura is refreshed if a different aura is assigned for a higher level

        // If there is an aura attached to this weapon, we update the aura
        if (currentAura)
        {
            currentAura.transform.localScale = new Vector3(currentStats.area, currentStats.area, currentStats.area);
        }
        return true;
    }
}
