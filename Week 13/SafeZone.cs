using UnityEngine;
public class SafeZone : MonoBehaviour
{
    public EnemySpawner enemySpawner;
    public GameObject safeRoomText;   // the "Safe Room" title
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Updates Once Per Frame.
    void Update()
    {
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // if Player enter SafeZone Stop Enemy Spawns Instantly
        {
            enemySpawner.isSpawning = false; // Variable To Stop Enemy Spawns
            safeRoomText.SetActive(true);    // show "Safe Room"
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // if Player leaves the SafeZone
        {
            safeRoomText.SetActive(false);   // Hide the safe room.
        }
    }
}
