using System.Collections;
using UnityEngine;

public class EnemySpawning : MonoBehaviour
{
    // Enemy reference add in more enemies here to spawn varieties 
    [SerializeField] private GameObject enemyPrefab;

    // The number of seconds until a new enemy spawns
    [SerializeField] private float enemySpawnRate = 3.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Starting the infinite spawning with the spawn rate and enemy type
        StartCoroutine(SpawnEnemy(enemySpawnRate, enemyPrefab));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Two params are the spawn rate and enemy prefab being spawned
    private IEnumerator SpawnEnemy(float spawnRate, GameObject enemyType)
    {
        yield return new WaitForSeconds(spawnRate);
        // Spawning new enemy at a random range, keeping rotation or quaternion.identity the same because thats complicated
        GameObject newEnemy = Instantiate(enemyType, new Vector3(Random.Range(-5.0f, 5.0f), Random.Range(-5.0f, 5.0f), 0), Quaternion.identity);
        // Just making spawning infinite for now, can make a counter later
        StartCoroutine(SpawnEnemy(spawnRate, enemyType));
        Debug.Log("SpawnedEnemy!!");
    }
}
