using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using Unity.VisualScripting.Antlr3.Runtime.Misc;

public class Player_Stats : EntityStats
{
    CharacterData characterData;
    public CharacterData.Stats baseStats;
    [SerializeField] CharacterData.Stats actualStats;

    public CharacterData.Stats Stats
    {
        get { return actualStats; }
        set { actualStats = value; }
    }

    public CharacterData.Stats Actual
    {
        get { return actualStats; }
    }

    [SerializeField] HealthBar healthBar;

    float regenTimer = 0f;
    
    #region Current Stats Properties
    public float CurrentHealth
    {
        get { return health; }
        set
        {
            if (health != value)
            {
                health = value;
                healthBar.SetHealth(CurrentHealth);
                UpdateHealthBarUnder();
            }
        }
    }

    

    #endregion

    // Experience and Level of the player
    [Header("Experience/Level")]
    public int experience = 0;
    public int level = 1;
    public int experienceCap;

    [Header("Set UI Setting")]
    [SerializeField] XpBar xpBar;
    [SerializeField] LevelUpNotifier levelUpNotifier;
    [SerializeField] Image healthBarUnder;

    // Class untuk mendefine jarak level dan mengatur kenaikan experience cap untuk jarak level itu
    [System.Serializable]
    public class LevelRange
    {
        public int startLevel;
        public int endLevel;
        public int experienceCapIncrease;
    }

    // I-Frames
    [Header("I-Frames")]
    public float invincibilityDuration;
    float invincibilityTimer;
    bool isInvincible;

    public List<LevelRange> levelRanges;

    Player_Collector collector;
    PlayerInventory inventory;

    PlayerAnimator playerAnimator;

    void Awake()
    {
        characterData = Character_Selector.GetData();
        inventory = GetComponent<PlayerInventory>();
        collector = GetComponentInChildren<Player_Collector>();

        // Assign variabelnya
        baseStats = actualStats = characterData.stats;
        collector.SetRadius(actualStats.magnet);
        health = actualStats.maxHealth;

        playerAnimator = GetComponentInChildren<PlayerAnimator>();
        if (characterData.controller)
        {
            playerAnimator.SetAnimatorController(characterData.controller);
        }
    }

    protected override void Start()
    {
        base.Start();
        // Spawn Starting weapon nya
        inventory.Add(characterData.StartingWeapon);

        // Assaign Skill karakter
        SkillHandler skillHandler = GetComponent<SkillHandler>();
        if (skillHandler && characterData.Skill != null)
        {
            skillHandler.skillData = characterData.Skill;
        }

        // initialize experience cap-nya menjadi experience cap yang pertama
        experienceCap = levelRanges[0].experienceCapIncrease;
        healthBar.SetMaxHealth(CurrentHealth);
        xpBar.SetXP(experience, experienceCap, level);
        xpBar.SetMaxXP(experienceCap, experience, level);
        xpBar.SetLevel(level, experience, experienceCap);

        GameManager.instance.AssignChosenCharacterUI(characterData);
        UpdateHealthBarUnder();
    }

    public void RefreshAllWeapons()
    {
        Weapon[] weapons = GetComponentsInChildren<Weapon>();
        foreach (Weapon w in weapons)
        {
            if (w is AuraWeapon auraWeapon && auraWeapon.currentAura != null)
            {
                float area = auraWeapon.GetArea();
                auraWeapon.currentAura.transform.localScale = new Vector3(area, area, area);
            }
        }
    }

    public override void RecalculateStats()
    {
        actualStats = baseStats;
        foreach (PlayerInventory.Slot s  in inventory.passiveSlots)
        {
            Passive p = s.item as Passive;
            if (p)
            {
                actualStats += p.Getboosts();
            }
        }

        CharacterData.Stats multiplier = new CharacterData.Stats
        {
            maxHealth = 1f, recovery = 1f, armor = 1f, moveSpeed = 1f, might = 1f,
            area = 1f, speed = 1f, duration = 1f, amount = 1, cooldown = 1f,
            luck = 1f, growth = 1f, greed = 1f, curse = 1f, magnet = 1f, revival = 1
        };

        foreach (Buff b in activeBuffs)
        {
            BuffData.Stats bd = b.GetData();
            switch (bd.modifierType)
            {
                case BuffData.ModifierType.additive:
                    actualStats += bd.playerModifier;
                    break;
                case BuffData.ModifierType.multiplicative:
                    multiplier *= bd.playerModifier;
                    break;
            }
        }
        actualStats *= multiplier;

        collector.SetRadius(actualStats.magnet);

        RefreshAllWeapons();
        // Jika maxHealth berubah, update health dan UI-nya
        if (healthBar != null)
        {
            // Pastikan current health tidak lebih besar dari max health baru
            if (CurrentHealth > actualStats.maxHealth)
            {
                CurrentHealth = actualStats.maxHealth;
            }

            healthBar.SetMaxHealth(actualStats.maxHealth);
            healthBar.SetHealth(CurrentHealth);
            UpdateHealthBarUnder();
        }
    }

    public void IncreaseExperience(int amount)
    {
        experience += amount;
        xpBar.SetXP(experience, experienceCap, level);

        LevelUpChecker();
    }

    public void LevelUpChecker()
    {
        if(experience >= experienceCap)
        {
            level++;
            experience -= experienceCap;

            int experienceCapIncrease = 0;
            foreach(LevelRange range in levelRanges)
            {
                if (level >= range.startLevel && level <= range.endLevel)
                {
                    experienceCapIncrease = range.experienceCapIncrease;
                    break;
                }
            }
            experienceCap += experienceCapIncrease;

            xpBar.SetXP(experience,experienceCap,level);
            xpBar.SetMaxXP(experienceCap,experience,level);
            xpBar.SetLevel(level,experience,experienceCap);

            levelUpNotifier?.ShowLevelUpNotification();

            GameManager.instance.StartLevelUp();

            if (experience >= experienceCap)
            {
                LevelUpChecker();
            }
        }
    }

    public override void TakeDamage(float damage)
    {
        if (!isInvincible)
        {
            // Perhatikan armornya sebelum memberikan damage
            damage -= actualStats.armor;

            if (damage > 0)
            {
                CurrentHealth -= damage;
                AudioManager.Instance.PlaySFX("PlayerHit");
                playerAnimator.FlashOnDamage();
                Debug.Log($"Player Take {damage} damage");

                if (CurrentHealth <= 0)
                {
                    Die();
                }
            }

            invincibilityTimer = invincibilityDuration;
            isInvincible = true;
        }
        
    }

    void UpdateHealthBarUnder()
    {
        healthBarUnder.fillAmount = CurrentHealth / actualStats.maxHealth;
        if(healthBarUnder.fillAmount >= 1)
        {
            healthBarUnder.gameObject.SetActive(false);
        }
        else
        {
            healthBarUnder.gameObject.SetActive(true);
        }
    }

    protected override void Update()
    {
        base.Update();
        if(invincibilityTimer > 0)
        {
            invincibilityTimer -= Time.deltaTime;
        }
        // Jika invincibility timernya 0, set flag invincibility nya menjadi false
        else if (isInvincible)
        {
            isInvincible = false;
        }

        if(regenTimer > 0)
        {
            regenTimer -= Time.deltaTime;
        }
        else if (regenTimer <= 0)
        {
            HealHealth(Stats.recovery);
            regenTimer = 1;
        }

    }

    public override void Die()
    {
        if (!GameManager.instance.isGameOver)
        {
            GameManager.instance.AssignLevelReachedUI(level); 
            GameManager.instance.GameOver();
        }
    }

    public override void HealHealth(float amount)
    {
        // Hanya heal player jika health player di bawah max health
        if (CurrentHealth < actualStats.maxHealth)
        {
            CurrentHealth += amount;

            // Memastikan health player tidak melebihi max health
            if (CurrentHealth > actualStats.maxHealth)
            {
                CurrentHealth = actualStats.maxHealth;
            }
        }
    }

    //public void Recover()
    //{
    //    if (CurrentHealth < actualStats.maxHealth)
    //    {
    //        CurrentHealth += Stats.recovery * Time.deltaTime;

    //        if (CurrentHealth > actualStats.maxHealth)
    //        {
    //            CurrentHealth = actualStats.maxHealth;
    //        }
    //    }
    //}
}
