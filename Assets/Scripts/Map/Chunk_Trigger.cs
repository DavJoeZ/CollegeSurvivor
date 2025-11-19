using UnityEngine;

public class Chunk_Trigger : MonoBehaviour
{
    Map_Controller mapController;
    public GameObject targetMap;
    

    void Start()
    {
        mapController = FindAnyObjectByType<Map_Controller>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            mapController.currentChunk = targetMap;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(mapController.currentChunk == targetMap)
            {
                mapController.currentChunk = null;
            }
        }
    }
}
