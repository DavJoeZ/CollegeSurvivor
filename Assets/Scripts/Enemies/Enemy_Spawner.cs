using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Obsolete("Replaced by spawn manager")]
public class Enemy_Spawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string waveName;
        public List<EnemyGroup> enemyGroups;    // List group musuh yang akan di spawn di wave ini
        public int waveQuota;                   // Total jumlah musuh yang akan di spawn di wave ini
        public float spawnInterval;             // Interval spawning musuh-nya
        public int spawnCount;                  // Jumlah musuh yang sudah terspawn di wave ini
    }

    [System.Serializable]
    public class EnemyGroup
    {
        public string enemyName;
        public int enemyCount;                  // Jumlah musuh ini yang akan di spawn di wave ini
        public int spawnCount;                  // Jumlah musuh tipe ini yang sudah terspawn di wave ini
        public GameObject enemyPrefabs;         // prefab musuh yang digunakan
    }

    public List<Wave> waves;        // List semua wave yang ada di dalam game
    public int currentWaveCount;

    [Header("Spawnner Attributes")]
    float spawnTimer;                           // Timer untuk menentukan kapan untuk mengspawn musuh selanjutnya
    public int enemiesAlive;                    // Jumlah musuh yang hidup di dalam map
    public int maxEnemiesAllowed;               // Jumlah maximal musuh yang diperbolehkan ada di dalam map secra sekaligus
    public bool maxEnemiesReached = false;      // flag untuk menandai apakah jumlah musuh maximum sudah tercapai
    public float waveInterval;                  // Interval antara setiap wave
    bool isWaveActive = false;

    [Header("Spawn Positions")]
    public List<Transform> relativeSpawnPoints; // List untuk menampung semua relative spawn point musuh

    Transform player;

    void Start()
    {
        player = FindAnyObjectByType<Player_Stats>().transform;
        CalculateWaveQuota();
    }

    void Update()
    {
        if (currentWaveCount < waves.Count && waves[currentWaveCount].spawnCount == 0 && !isWaveActive)      // Cek apakah wave-nya sudah selesai dan wave selanjutnya harus dimulai
        {
            StartCoroutine(BeginNextWave());
        }

        spawnTimer += Time.deltaTime;

        // Cek apakah sudah waktunya untuk mengspawn musuh selanjutnya
        if(spawnTimer >= waves[currentWaveCount].spawnInterval)
        {
            spawnTimer = 0f;
            SpawnEnemies();
        }
    }

    IEnumerator BeginNextWave()
    {
        isWaveActive = true;

        yield return new WaitForSeconds(waveInterval);

        if (currentWaveCount < waves.Count - 1)
        {
            isWaveActive = false;
            currentWaveCount++;
            CalculateWaveQuota();
        }
    }

    void CalculateWaveQuota()
    {
        int currentWaveQuota = 0;
        foreach(var enemyGroup in waves[currentWaveCount].enemyGroups)
        {
            currentWaveQuota += enemyGroup.enemyCount;
        }

        waves[currentWaveCount].waveQuota = currentWaveQuota;
        Debug.LogWarning($"This is the number of wave quota for this wave {currentWaveQuota}");
    }

    /// <summary>
    /// Method ini akan berhenti meng-spawn musuh jika jumlah musuh di map sudah mencapai maximum
    /// Method ini hanya akan meng-spawn musuh di wave tersebut sampai waktunya untuk meng-spawn musuh di wave selanjutnya
    /// </summary>
    void SpawnEnemies()
    {
        // Cek apakah jumlah minimum musuh telah di spawn
        if (waves[currentWaveCount].spawnCount < waves[currentWaveCount].waveQuota && !maxEnemiesReached)
        {
            // Spawn setiap tipe musuh sampai quota nya terpenuhi
            foreach (var enemyGroup in waves[currentWaveCount].enemyGroups)
            {
                // Cek apakah jumlah minimum musuh dengan tipe ini telah di spawn
                if (enemyGroup.spawnCount < enemyGroup.enemyCount)
                {
                    // Spawn musuh di lokasi random dekat dengan posisi player
                    Instantiate(enemyGroup.enemyPrefabs, player.position + relativeSpawnPoints[Random.Range(0,relativeSpawnPoints.Count)].position, Quaternion.identity);

                    enemyGroup.spawnCount++;
                    waves[currentWaveCount].spawnCount++;
                    enemiesAlive++;

                    // Membatasi jumlah musuh yang bisa dispawn
                    if (enemiesAlive >= maxEnemiesAllowed)
                    {
                        maxEnemiesReached = true;
                        return;
                    }
                }
            }
        }
    }

    // Panggil fungsi ini ketika musuh mati
    public void OnEnemyKilled()
    {
        // Mengurangi jumlah musuh yang hidup ketika musuh mati
        enemiesAlive--;

        // Reset flag maxEnemiesReached jika jumlah musuh yang hidup berada di bawah jumlah maximum
        if (enemiesAlive < maxEnemiesAllowed)
        {
            maxEnemiesReached = false;
        }
    }
}
