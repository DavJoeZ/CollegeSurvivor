using UnityEngine;

/// <summary>
/// A GameObject that is spawned as an effect of a weapon firing, e.g. projectiles, aura, pulses.
/// </summary>

public abstract class WeaponEffects : MonoBehaviour
{

    [HideInInspector] public Player_Stats owner;
    [HideInInspector] public Weapon weapon;

    public Player_Stats Owner { get { return owner; } }

    public float GetDamage()
    {
        return weapon.CalculateDamage();
    }
}
