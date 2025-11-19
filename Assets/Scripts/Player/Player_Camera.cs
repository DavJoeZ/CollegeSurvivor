using UnityEngine;
using UnityEngine.Tilemaps;

public class Player_Camera : MonoBehaviour
{
    #region camera component
    [Header("Camera Attributes")]
    [SerializeField] private Transform player;          // Player
    [SerializeField] private Vector2 offset;            // Posisi offset dari player
    [SerializeField] private float damping = 0.3f;   // Semakin kecil = lebih cepat nyusul

    [Header("Camera Bound")]
    [SerializeField] private Tilemap tilemap;

    private Vector3 velocity = Vector3.zero;            // Kecepatan kamera (internal)
    private Camera cam;

    #endregion

    private void Start()
    {
        cam = Camera.main;
    }
    private void LateUpdate()
    {
        // Menentukan posisi kamera yang dinginkan yaitu player
        Vector3 targetPosition = new Vector3(player.position.x + offset.x,player.position.y + offset.y,transform.position.z);

        // Menambahkan damping agar pergerakan kamera lebih halus
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position,targetPosition,ref velocity,damping);

        // Dapatkan ukuran viewport dalam world units
        float vertExtent = cam.orthographicSize;
        float horizExtent = vertExtent * Screen.width / Screen.height;

        // Ambil bounds dari Tilemap untuk menentukan batas map
        //BoundsInt tilemapBounds = tilemap.cellBounds;
        //float minX = tilemapBounds.min.x;
        //float minY = tilemapBounds.min.y;
        //float maxX = tilemapBounds.max.x;
        //float maxY = tilemapBounds.max.y;

        // Gunakan Clamp agar posisi kamera tidak melewati batas map
        //float clampedX = Mathf.Clamp(smoothedPosition.x, minX + horizExtent, maxX - horizExtent);
        //float clampedy = Mathf.Clamp(smoothedPosition.y, minY + vertExtent, maxY - vertExtent);

        // Set posisi kamera yang sudah dibatasi 
        //transform.position = new Vector3(clampedX, clampedy, transform.position.z);
        transform.position = new Vector3(smoothedPosition.x,smoothedPosition.y, transform.position.z);
    }
}
