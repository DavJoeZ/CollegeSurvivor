using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;

public class SkillHandler : MonoBehaviour
{
    Coroutine colorLoop;

    public SkillData skillData;
    public float cooldownTimer;
    public float activeTime;
    public float currentCooldown;

    [SerializeField] Image skillCooldownUI;

    public enum SkillState { ready, active, cooldown }

    public SkillState state;

    Player_Stats player;

    private void Start()
    {
        player = GetComponent<Player_Stats>();
        cooldownTimer = skillData.cooldown;
        state = SkillState.cooldown;
    }

    void Update()
    {
        switch(state)
        {
            case SkillState.ready:
                if (colorLoop == null)
                    colorLoop = StartCoroutine(CycleReadyColor());

                if (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButton(1))
                {
                    activeTime = skillData.duration;
                    TryActivateSkill();
                    StopCoroutine(colorLoop);
                    colorLoop = null;
                    state = SkillState.active;
                }
                break;
            case SkillState.active:
                if (activeTime > 0)
                {
                    activeTime -= Time.deltaTime;
                    skillCooldownUI.color = new Color(0, 0.8f, 1, 1);
                    skillCooldownUI.fillAmount = activeTime / skillData.duration;
                }
                else
                {
                    state = SkillState.cooldown;
                    currentCooldown = 0;
                }
                    break;
            case SkillState.cooldown:
                if (currentCooldown <= cooldownTimer)
                {
                    currentCooldown += Time.deltaTime;
                    skillCooldownUI.color = new Color(1, 1, 0, 1);
                    skillCooldownUI.fillAmount = currentCooldown / cooldownTimer;
                    
                }

                else
                {
                    Debug.Log("Skill is ready to activate");
                    state = SkillState.ready;
                }
                break;
        }   
    }

    IEnumerator CycleReadyColor()
    {
        Color[] colors = new Color[]
        {
        Color.cyan,
        Color.green,
        Color.magenta,
        new Color(1f, 0.5f, 0f), // orange
        Color.red,
        new Color(0.5f, 0.8f, 1f) // soft sky blue
        };

        int index = 0;
        while (state == SkillState.ready)
        {
            skillCooldownUI.color = colors[index];
            index = (index + 1) % colors.Length;
            yield return new WaitForSeconds(0.3f);
        }
    }

    public void TryActivateSkill()
    {
        if (currentCooldown < cooldownTimer) return;

        if (skillData.procEffect)
        {
            Destroy(Instantiate(skillData.procEffect,player.transform),5f);
        }
        switch (skillData.skillType)
        {
            case SkillData.SkillType.Projectile:
                SpawnSkill();
                break;
            case SkillData.SkillType.Buff:
                BuffPlayer();
                break;
        }
        Debug.Log("Activating player's skill");
        currentCooldown = 0;
    }

    void SpawnSkill()
    {
        Type weaponType = Type.GetType(skillData.skillPrefab.behaviour);

        if (weaponType != null)
        {
            // Spawn the weapon GameObject
            GameObject go = new GameObject(skillData.skillPrefab.baseStats.name + " Controller");
            Weapon spawnedWeapon = (Weapon)go.AddComponent(weaponType);
            spawnedWeapon.transform.SetParent(transform);       // Set the weapon to be a child of the player
            spawnedWeapon.transform.localPosition = Vector2.zero;
            spawnedWeapon.Initialise(skillData.skillPrefab);
            spawnedWeapon.OnEquip();

            Destroy(go, skillData.duration);
        }
        else
        {
            Debug.LogWarning($"Invalid weapon type specified for {skillData.skillPrefab.name}");
        }
    }

    void BuffPlayer()
    {
        player.ApplyBuff(skillData.buffToApply);
    }
}
