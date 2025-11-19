using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class PlayerInventory : MonoBehaviour
{
    [System.Serializable]
    public class Slot
    {
        public Item item;

        public void Assign(Item assignedItem)
        {
            item = assignedItem;
            if(item is Weapon)
            {
                Weapon w = item as Weapon;
            }
            else
            {
                Passive p = item as Passive;
            }
            Debug.Log($"Assigned {item.name} to player");
        }

        public void Clear()
        {
            item = null;
        }

        public bool IsEmpty() { return  item == null; }
    }

    public List<Slot> weaponSlots = new List<Slot>(6);
    public List<Slot> passiveSlots = new List<Slot>(6);
    public UIInventoryIconsDisplay weaponUI, passiveUI;

    [Header("UI Elements")]
    public List<WeaponData> availableWeapons = new List<WeaponData>();      // List of upgrade options for weapon
    public List<PassiveData> availablePassives = new List<PassiveData>();      // List of upgrade options for passives item

    public UIUpgradeWindow upgradeWindow;

    Player_Stats player;

    void Start()
    {
        player = GetComponent<Player_Stats>();
    }

    // Checks if the inventory has an item of a certain type
    public bool Has(ItemData type) { return Get(type); }

    public Item Get(ItemData type)
    {
        if (type is WeaponData) return Get(type as WeaponData);
        else if (type is PassiveData) return Get(type as PassiveData);
        return null;
    }

    // Find a passive of a certain type in the inventory
    public Passive Get(PassiveData type)
    {
        foreach (Slot s in passiveSlots)
        {
            Passive p = s.item as Passive;
            if (p && p.data == type)
            {
                return p;
            }
        }
        return null;
    }

    // Find a weapon of a certain type in the inventory
    public Weapon Get(WeaponData type)
    {
        foreach (Slot s in weaponSlots)
        {
            Weapon w = s.item as Weapon;
            if (w && w.data == type)
            {
                return w;
            }
        }
        return null;
    }

    // Removes a wepaon of a particular type, as specified by <data>
    public bool Remove(WeaponData data, bool removeUpgradeAvailability = false)
    {
        // Remove this weapon from the upgrade pool
        if (removeUpgradeAvailability) availableWeapons.Remove(data);

        for (int i = 0; i < weaponSlots.Count; i++)
        {
            Weapon w = weaponSlots[i].item as Weapon;
            if(w.data == data)
            {
                weaponSlots[i].Clear();
                w.OnUnequip();
                Destroy(w.gameObject);
                return true;
            }
        }

        return false;
    }
    // Removes a passive item of a particular type, as specified by <data>
    public bool Remove(PassiveData data, bool removeUpgradeAvailability = false)
    {
        // Remove this weapon from the upgrade pool
        if (removeUpgradeAvailability) availablePassives.Remove(data);

        for (int i = 0; i < passiveSlots.Count; i++)
        {
            Passive p = passiveSlots[i].item as Passive;
            if (p.data == data)
            {
                passiveSlots[i].Clear();
                p.OnUnequip();
                Destroy(p.gameObject);
                return true;
            }
        }

        return false;
    }

    // If an ItemData is passed, determine what type it is and call the respective overload
    // We also have an optional boolean to ramove the item from the upgrade list

    public bool Remove(ItemData data, bool removeUpgradeAvailability = false)
    {
        if (data is PassiveData) return Remove(data as PassiveData, removeUpgradeAvailability);
        else if (data is WeaponData) return Remove(data as WeaponData, removeUpgradeAvailability);
        return false;
    }

    // Finds an empty slot and adds a weapon of a certain type, returns the slot number
    // that the item was put in

    public int Add(WeaponData data)
    {
        int slotNum = -1;

        // Try to find an empty slot
        for(int i = 0; i < weaponSlots.Count; i++)
        {
            if (weaponSlots[i].IsEmpty())
            {
                slotNum = i;
                break;
            }
        }

        // If there is no empty slot, exit
        if (slotNum < 0 ) return slotNum;

        // Otherwise create the weapon in the slot.
        // Get the type of the wweapon we want to spawn
        Type weaponType = Type.GetType(data.behaviour);

        if (weaponType != null)
        {
            // Spawn the weapon GameObject
            GameObject go = new GameObject(data.baseStats.name + " Controller");
            Weapon spawnedWeapon = (Weapon)go.AddComponent(weaponType);
            spawnedWeapon.transform.SetParent(transform);       // Set the weapon to be a child of the player
            spawnedWeapon.transform.localPosition = Vector2.zero;
            spawnedWeapon.Initialise(data);
            spawnedWeapon.OnEquip();

            weaponSlots[slotNum].Assign(spawnedWeapon);
            weaponUI.Refresh();

            // Close level up UI if it is on
            if (GameManager.instance != null && GameManager.instance.choosingUpgrade)
            {
                GameManager.instance.EndLevelUp();
            }

            return slotNum;
        }
        else
        {
            Debug.LogWarning($"Invalid weapon type specified for {data.name}");
        }

        return -1;
    }

    // Finds an empty slot and adds a passive item of a certain type, returns the slot number
    // that the item was put in
    public int Add(PassiveData data)
    {
        int slotNum = -1;

        // Try to find an empty slot
        for (int i = 0; i < passiveSlots.Count; i++)
        {
            if (passiveSlots[i].IsEmpty())
            {
                slotNum = i;
                break;
            }
        }

        // If there is no empty slot, exit
        if (slotNum < 0) return slotNum;

        // Otherwise create the passive in the slot.
        // Get the type of the passive we want to spawn
        GameObject go = new GameObject(data.baseStats.name + "Passive");
        Passive p = go.AddComponent<Passive>();
        p.Initialise(data);
        p.transform.SetParent(transform);       // Set the passive item to be a child of the player
        p.transform.localPosition = Vector2.zero;

        passiveSlots[slotNum].Assign(p);
        passiveUI.Refresh();

        // Close level up UI if it is on
        if (GameManager.instance != null && GameManager.instance.choosingUpgrade)
        {
            GameManager.instance.EndLevelUp();
        }
        player.RecalculateStats();

        return slotNum;
    }

    // If we don't know what item is being added, this function will determine that
    public int Add(ItemData data)
    {
        if (data is WeaponData) return Add(data as WeaponData);
        else if (data is PassiveData) return Add(data as PassiveData);
        return -1;
    }

    // Overload so that we can use both itemData or Item to level up an item in inventory
    public bool LevelUp(ItemData data)
    {
        Item item = Get(data);
        if (item) return LevelUp(item);
        return false;
    }

    // Levels up a selected weapon in the player inventory
    public bool LevelUp(Item item)
    {
        // Tries to level up the item
        if (!item.DoLevelUp())
        {
            Debug.LogWarning($"Failed to level up {item.name}");
            return false;
        }

        weaponUI.Refresh();
        passiveUI.Refresh();

        // Close the level up screen afterwards
        if (GameManager.instance != null && GameManager.instance.choosingUpgrade)
        {
            GameManager.instance.EndLevelUp();
        }

        // If it is a passive, recalculate player stats
        if (item is Passive) player.RecalculateStats();
        return true;
    }

    // Check a list of slots to see if there are any slots left
    int GetSlotsLeft(List<Slot> slots)
    {
        int count = 0;
        foreach (Slot slot in slots)
        {
            if (slot.IsEmpty()) count++;
        }
        return count;
    }

    // Determines what upgrade options should appear
    void ApplyUpgradeOptions()
    {
        // <availableUpgrades> is an empty list that will be filtered from <allUpgrades>,
        // Which is the list of all upgrades in PlayerInventory
        // Not all upgrades can be applied. as some may have already been maxed out, or the player may not have enough inventory slots
        List<ItemData> availableUpgrades = new List<ItemData>();
        List<ItemData> allUpgrades = new List<ItemData>(availableWeapons);
        allUpgrades.AddRange(availablePassives);

        // We need to know how many weapon / passives slots are left
        int weaponSlotsLeft = GetSlotsLeft(weaponSlots);
        int passiveSlotsLeft = GetSlotsLeft(passiveSlots);

        // Filters through the available weapons and passives and add those that can possibly be an option
        foreach (ItemData data in allUpgrades)
        {
            // if a weapon of this type exists, allow for the upgrade if the level of the weapon is not already maxed out
            Item obj = Get(data);
            if (obj)
            {
                if (obj.currentLevel < data.maxLevel) availableUpgrades.Add(data);
            }
            else
            {
                // if we don't have this item in the invetory yet, check if we still have enough slots to take new items
                if (data is WeaponData && weaponSlotsLeft > 0) availableUpgrades.Add(data);
                else if (data is PassiveData && passiveSlotsLeft > 0) availableUpgrades.Add(data);
            }
        }

        // Show the UI Upgrade window if we still have available upgrades left
        int availableUpgradeCount = availableUpgrades.Count;
        if (availableUpgradeCount > 0)
        {
            bool getExtraItem = 1f - 1f / player.Stats.luck > UnityEngine.Random.value;
            if (getExtraItem || availableUpgradeCount < 4) upgradeWindow.SetUpgrades(this, availableUpgrades, 4);
            else upgradeWindow.SetUpgrades(this, availableUpgrades, 3, "Increase your Luck stat for a chance to get 4 items!");
        }
        else if (GameManager.instance != null && GameManager.instance.choosingUpgrade)
        {
            GameManager.instance.EndLevelUp();
        }
    }



    public void RemoveAndApplyUpgrades()
    {
        ApplyUpgradeOptions();
    }
}
