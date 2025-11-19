using UnityEngine;

[CreateAssetMenu(fileName = "SkillData", menuName = "College Survivor/Skills")]
public class SkillData : ScriptableObject
{
    public string skillName;
    public Sprite icon;
    public string description;
    public float cooldown;
    public SkillType skillType;
    public ParticleSystem procEffect;

    public BuffData buffToApply;  
    public int buffVariant = 0;   

    [Header("Prefab that's used for the skill (Only if the skill shoots something)")]
    public WeaponData skillPrefab;

    [Header("Duration of the skill")]
    public float duration;

    public enum SkillType
    {
        Projectile,
        Buff
    }

    public virtual void Activate()
    {

    }
}
