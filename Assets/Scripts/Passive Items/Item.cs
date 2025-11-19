using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

/// <summary>
/// Base class for both passive and the weapon classes. It is primarily intended to handle weapon evolution,
/// as want both weapons and passive to be evolveable
/// </summary>

public abstract class Item : MonoBehaviour
{
    public int currentLevel = 1, maxLevel = 1;
    [HideInInspector] public ItemData data;
    protected ItemData.Evolution[] evolutionsData;
    protected PlayerInventory inventory;
    protected Player_Stats owner;

    public Player_Stats Owner {  get { return owner; } }

    [System.Serializable]
    public class LevelData
    {
        public string name, description;
    }

    public virtual void Initialise(ItemData data)
    {
        maxLevel = data.maxLevel;

        // Store the evolution data as we have to track whether
        // all the catalysts are in the inventory so we can evolve
        evolutionsData = data.evolutionData;

        // We have to find a better way to reference the player inventory in future,
        // as this is inefficient
        inventory = FindAnyObjectByType<PlayerInventory>();
        owner = FindAnyObjectByType<Player_Stats>();
    }

    // Call this function to get all the evolutions that the weapon can currently evolve to
    public virtual ItemData.Evolution[] CanEvolve()
    {
        List<ItemData.Evolution> possibleEvolutions = new List<ItemData.Evolution>();

        // Check each listed evolution and whether it is in the inventory
        foreach (ItemData.Evolution e in evolutionsData)
        {
            if (CanEvolve(e)) possibleEvolutions.Add(e);
        }

        return possibleEvolutions.ToArray();
    }

    // Checks if a specific evolution is possible
    public virtual bool CanEvolve(ItemData.Evolution evolution, int levelUpAmount = 1)
    {
        // Cannot evolve if the item hasn't reached the level to evolve
        if (evolution.evolutionLevel > currentLevel + levelUpAmount)
        {
            Debug.LogWarning($"Evolution failed. Current level {currentLevel}, evolution level {evolution.evolutionLevel}");
            return false;
        }

        // Checks to see if all the catalysts are in the inventory
        foreach (ItemData.Evolution.Config c in evolution.catalysts)
        {
            Item item = inventory.Get(c.itemType);
            if (!item || item.currentLevel < c.level)
            {
                Debug.LogWarning($"Evolution failed. Missing {c.itemType.name}");
                return false;
            }
        }

        return true;
    }

    // AttemptEvolution will spawn a new weapon for the character, and remove all the weapons that are supposed to be consume
    public virtual bool AttemptEvolution(ItemData.Evolution evolutionData, int LevelUpAmount = 1)
    {
        if(!CanEvolve(evolutionData, LevelUpAmount))
        {
            return false;
        }

        // Should we consume passives / weapons?
        bool consumePassives = (evolutionData.consumes & ItemData.Evolution.Consumption.passives) > 0;
        bool consumeWeapons = (evolutionData.consumes & ItemData.Evolution.Consumption.weapons) > 0;

        // Loop through all the catalysts and check if we should consume them
        foreach (ItemData.Evolution.Config c in evolutionData.catalysts)
        {
            if (c.itemType is PassiveData && consumePassives) inventory.Remove(c.itemType, true);
            if (c.itemType is WeaponData && consumeWeapons) inventory.Remove(c.itemType, true);
        }

        // Should we consume ourselves as well?
        if (this is Passive && consumePassives) inventory.Remove((this as Passive).data, true);
        else if (this is Weapon && consumeWeapons) inventory.Remove((this as Weapon).data, true);

        // add the new weapon onto our inventory
        inventory.Add(evolutionData.outcome.itemType);

        return true;
    }

    public virtual bool CanLevelUp()
    {
        return currentLevel < maxLevel;
    }

    // Whenever an item levels up, attempt to make it evolve
    public virtual bool DoLevelUp()
    {
        if (evolutionsData == null) return true;

        // Tries to evolve into every listed evolution of this weapon,
        // if the weapon's evolution condition is leveling up
        foreach (ItemData.Evolution e in evolutionsData)
        {
            if (e.condition == ItemData.Evolution.Condition.auto)
            {
                AttemptEvolution(e);
            }
        }
        return true;
    }

    // What effects you receive on equipping an item
    public virtual void OnEquip() { }

    // What effects are removed on unequpping an item
    public virtual void OnUnequip() { }
}


