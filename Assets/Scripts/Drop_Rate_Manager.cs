using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Drop_Rate_Manager : MonoBehaviour
{
    [System.Serializable]
    public class Drops
    {
        public string name;
        public GameObject itemPrefab;
        public float dropRate;
    }

    public List<Drops> drops;

    public void DropItem()
    {
        if (!gameObject.scene.isLoaded)         // Mengehntikan spawning error yang mencul ketika menghentikan play mode
        {
            return;
        }

        foreach (Drops drop in drops)
        {
            float roll = UnityEngine.Random.Range(0f, 100f);
            if (roll <= drop.dropRate)
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = transform.position + (Vector3)offset;
                Instantiate(drop.itemPrefab, spawnPos, Quaternion.identity);
            }
        }
    }
}
