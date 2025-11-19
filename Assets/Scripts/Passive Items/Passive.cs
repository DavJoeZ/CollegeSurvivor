using UnityEngine;

/// <summary>
/// A class that takes a PassiveData and is used to increament player's stats when received
/// </summary>

public class Passive : Item
{
    [SerializeField] CharacterData.Stats currentBoosts;

    [System.Serializable]
    public class Modifier : LevelData
    {
        public CharacterData.Stats boosts;
    }

    // For dynamically created passives, call initialise to set everything up
    public virtual void Initialise(PassiveData data)
    {
        base.Initialise(data);
        this.data = data;
        currentBoosts = data.baseStats.boosts;
    }

    public virtual CharacterData.Stats Getboosts()
    {
        return currentBoosts;
    }

    // Levels up the weapon by 1, and calculates the corresponding stats
    public override bool DoLevelUp()
    {
        base.DoLevelUp();

        // Prevent level up if we are already at max level
        if(!CanLevelUp())
        {
            Debug.LogWarning($"Cannot level up {name} to level {currentLevel}, max level of {data.maxLevel} already reached");
            return false;
        }

        // Otherwise, add stats of the next level to our passive item
        currentBoosts += ((Modifier)data.GetLevelData(currentLevel++)).boosts;
        return true;
    }
}
