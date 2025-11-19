using UnityEngine;

/// <summary>
/// Replacement for the PassiveScriptableObject class. The idea is we want to store all 
/// passive item level data ini one single object, instead of having multiple objects to store
/// a single passive item, which is what we should have had to do if we continued using PassiveScriptableObject
/// </summary>

[CreateAssetMenu(fileName = "PassiveData", menuName = "College Survivor/Passive Item Data")]
public class PassiveData : ItemData
{
    public Passive.Modifier baseStats;
    public Passive.Modifier[] growth;

    public override Item.LevelData GetLevelData(int level)
    {
         if (level <= 1) return baseStats;

        // Pick the stats from the next level
        if (level - 2 < growth.Length)
        {
            return growth[level - 2];
        }

        // return an empty value and a warning
        Debug.LogWarning($"Passive doesn't have its level up stats configured for level {level}");
        return new Passive.Modifier(); 
    }
}
