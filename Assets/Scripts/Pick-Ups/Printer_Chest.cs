using System.Collections.Generic;
using UnityEngine;

public class Printer_Chest : MonoBehaviour
{
    //public UIPrinterReward rewardUI; // Assign lewat inspector
    //public Sprite itemIcon;
    //public string itemName;
    //public string itemDescription;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerInventory p = collision.GetComponent<PlayerInventory>();
        if (p)
        {
            bool randomBool = Random.Range(0, 2) == 0;

            OpenPrinter(p, randomBool);

            Destroy(gameObject);
        }
    }

    public void OpenPrinter(PlayerInventory inventory, bool isHigherTier)
    {
        // 1. Coba Evolusi (Prioritas utama)
        foreach (PlayerInventory.Slot s in inventory.weaponSlots)
        {
            Weapon w = s.item as Weapon;
            if (w == null || w.data.evolutionData == null) continue;

            foreach (ItemData.Evolution e in w.data.evolutionData)
            {
                if (e.condition == ItemData.Evolution.Condition.treasureChest)
                {
                    if (w.AttemptEvolution(e, 0))
                    {
                        Debug.Log($"Item berevolusi dari chest! {w.data.name}");
                        return;
                    }
                }
            }
        }

        // 2. Buat list semua item yang bisa level up
        List<Item> levelableItems = new List<Item>();
        foreach (var s in inventory.weaponSlots)
        {
            if (s.item != null && s.item.CanLevelUp())
                levelableItems.Add(s.item);
        }
        foreach (var s in inventory.passiveSlots)
        {
            if (s.item != null && s.item.CanLevelUp())
                levelableItems.Add(s.item);
        }

        // 3. Buat list semua item baru yang belum dimiliki
        List<ItemData> newItemCandidates = new List<ItemData>();

        // Cek kandidat senjata
        foreach (WeaponData wd in inventory.availableWeapons)
        {
            if (!inventory.Has(wd))
                newItemCandidates.Add(wd);
        }

        // Cek kandidat pasif
        foreach (PassiveData pd in inventory.availablePassives)
        {
            if (!inventory.Has(pd))
                newItemCandidates.Add(pd);
        }

        // 4. Random roll untuk menentukan: level up (75%) atau dapat item baru (25%)
        float chance = Random.value;

        if (chance <= 0.75f && levelableItems.Count > 0)
        {
            // 75%: Level up item yang ada
            Item toLevelUp = levelableItems[Random.Range(0, levelableItems.Count)];
            inventory.LevelUp(toLevelUp);
            Debug.Log($"Level up {toLevelUp.name} dari chest!");
            return;
        }
        else if (newItemCandidates.Count > 0)
        {
            // 25% atau fallback: Dapat item baru
            ItemData randomItem = newItemCandidates[Random.Range(0, newItemCandidates.Count)];
            inventory.Add(randomItem);
            Debug.Log($"Dapat item baru {randomItem.name} dari chest!");
            return;
        }
        else if (levelableItems.Count > 0)
        {
            // Fallback terakhir: tetap level up
            Item toLevelUp = levelableItems[Random.Range(0, levelableItems.Count)];
            inventory.LevelUp(toLevelUp);
            Debug.Log($"Level up fallback {toLevelUp.name} dari chest!");
            return;
        }

        //rewardUI.ShowReward(itemIcon, itemName, itemDescription);
        // Jika semua gagal (tidak ada item bisa naik level, tidak ada item baru)
        Debug.Log("Tidak ada upgrade yang bisa diberikan dari chest.");
    }
}
