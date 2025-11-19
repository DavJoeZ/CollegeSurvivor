//using UnityEngine;

//public class SkillBuff : MonoBehaviour
//{
//    float timer;
//    Player_Stats target;

//    public float speedMultiplier = 1.5f;
//    public float damageMultiplier = 1.25f;

//    public void Activate(Player_Stats target, float duration)
//    {
//        this.target = target;
//        this.timer = duration;

//        // Terapkan buff
//        target.Stats.moveSpeed *= speedMultiplier;
//        target.Stats.might *= damageMultiplier;
//    }

//    void Update()
//    {
//        if (target == null) return;

//        timer -= Time.deltaTime;
//        if (timer <= 0)
//        {
//            // Hapus buff
//            target.RecalculateStats(); // agar balik ke stats normal
//            Destroy(gameObject);
//        }
//    }
//}
