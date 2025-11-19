using UnityEngine;

[CreateAssetMenu(fileName = "MobEventData", menuName = "College Survivor/Event Data/Mob")]
public class MobEventData : EventData
{
    [Header("Mob Data")]
    [Range(0f, 360f)] public float possibleAngles = 360f;
    [Min(0)] public float spawnRadius = 2f, spawnDistances = 20f;

    public override bool Activate(Player_Stats player = null)
    {
        // Only activate this if player is present
        if (player)
        {
            // Otherwsise, we spawn a mob outside of the screen and move it towards the player
            float randomAngle = Random.Range(0,possibleAngles) * Mathf.Deg2Rad;
            foreach (GameObject o in GetSpawns())
            {
                Instantiate(o, player.transform.position + new Vector3(
                    (spawnDistances + Random.Range(-spawnRadius, spawnRadius)) * Mathf.Cos(randomAngle),
                    (spawnDistances + Random.Range(-spawnRadius, spawnRadius)) * Mathf.Sin(randomAngle)
                    ), Quaternion.identity);
            }
        }

        return false;
    }
}
