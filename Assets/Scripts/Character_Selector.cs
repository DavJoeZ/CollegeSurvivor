using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class Character_Selector : MonoBehaviour
{
    public CharacterData defaultCharacter;
    public static CharacterData selected;
    public UIStatsDisplay statsUI;

    [Header("Description Box")]
    public TextMeshProUGUI characterName;
    public TextMeshProUGUI WeaponName;
    public TextMeshProUGUI weaponDesc;
    public TextMeshProUGUI skillName;
    public TextMeshProUGUI skillDesc;
    public Image selectedCharacterIcon;
    public Image selectedCharacterWeapon;
    public Image selectedCharacterSkill;


    private void Start()
    {
        if (defaultCharacter) Select(defaultCharacter);
    }
    public static CharacterData[] GetAllCharacterDataAssets()
    {
        List<CharacterData> characters = new List<CharacterData>();
#if UNITY_EDITOR
        string[] allAssetPaths = AssetDatabase.GetAllAssetPaths();
        foreach (string assetPath in allAssetPaths)
        {
            if (assetPath.EndsWith(".asset"))
            {
                CharacterData characterData = AssetDatabase.LoadAssetAtPath<CharacterData>(assetPath);
                if (characterData != null)
                {
                    characters.Add(characterData);
                }
            }
        }
#else
        Debug.LogWarning("This function cannot be called on builds");
#endif
        return characters.ToArray();
    }

    public static CharacterData GetData()
    {
        if (selected)
            return selected;
        else
        {
            // Randomly pick a character if we are playing from the editor

            // Pick a random character if we have found any characters
            CharacterData[] characters = GetAllCharacterDataAssets();
            if (characters.Length > 0) return characters[Random.Range(0, characters.Length)];

        }
        return null;
    }

    public void Select(CharacterData character)
    {
        selected = statsUI.character = character;
        statsUI.UpdateStatFields();
        AudioManager.Instance.PlaySFX("ButtonClick");

        characterName.text = character.Name;
        WeaponName.text = character.StartingWeapon.baseStats.name;
        weaponDesc.text = character.StartingWeapon.baseStats.description;
        skillName.text = character.Skill.name;
        skillDesc.text = character.Skill.description;
        selectedCharacterIcon.sprite = character.Icon;
        selectedCharacterWeapon.sprite = character.StartingWeapon.icon;
        selectedCharacterSkill.sprite = character.Skill.icon;
    }


}
