using UnityEngine;
public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPackPrefab;
    public float spawnTime = 5f;      // seconds between each health pack

    // the area health packs can appear in
    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4f;
    public float maxY = 4f;

    private float timer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Updates Once Per Frame.
    void Update()
    {
        SpawnHealthPack();
    }
    void SpawnHealthPack()
    {
        timer += Time.deltaTime;
        if (timer >= spawnTime)
        {
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            Vector2 randomPosition = new Vector2(randomX, randomY);
            Instantiate(healthPackPrefab, randomPosition, Quaternion.identity);
            timer = 0f;
        }
    }
}
