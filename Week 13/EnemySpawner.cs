using UnityEngine;
public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnTime = 3f;      // Intervals of enemy spawn rates
    public bool isSpawning = true;    // Safe Zone Eliminates Enemy Spawners.
    // Areas Enemies will spawn in.
    public float minX = 2f;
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
        SpawnEnemy();
    }
    void SpawnEnemy()
    {
        if (isSpawning == true)
        {
            timer += Time.deltaTime;
            if (timer >= spawnTime)
            {
                float randomX = Random.Range(minX, maxX);
                float randomY = Random.Range(minY, maxY);
                Vector2 randomPosition = new Vector2(randomX, randomY);
                Instantiate(enemyPrefab, randomPosition, Quaternion.identity);
                timer = 0f;
            }
        }
    }
}
