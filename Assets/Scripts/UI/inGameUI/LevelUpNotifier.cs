using UnityEngine;

public class LevelUpNotifier : MonoBehaviour
{
    [SerializeField] GameObject levelUpNotificationPrefab;
    [SerializeField] Vector3 offset = new Vector3(0, 1.5f, 0); // posisinya di atas kepala

    public void ShowLevelUpNotification()
    {
        if (levelUpNotificationPrefab != null)
        {
            // Spawn sebagai child agar mengikuti posisi player
            GameObject notif = Instantiate(levelUpNotificationPrefab, transform.position + offset, Quaternion.identity, transform);

            // Trigger animasi jika ada
            Animator animator = notif.GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetTrigger("Play");
            }

            // Auto-destroy setelah 1.5 detik (atau durasi animasi kamu)
            Destroy(notif, 1.5f);
        }
    }
}
