using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    public float spawnInterval = 10f;

    private bool canSpawn = false;
    private float timer;

    void Update()
    {
        if (canSpawn)
        {
            timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemies();
            timer = 0f;
        }
        }
    }

    public void StartSpawning()
    {
        canSpawn = true;
    }

    void SpawnEnemies()
    {
        int first = Random.Range(0, spawnPoints.Length);

        int second = first + Random.Range(1, spawnPoints.Length);
        second = second % spawnPoints.Length;

        Instantiate(enemyPrefab, spawnPoints[first].position, Quaternion.identity);
        Instantiate(enemyPrefab, spawnPoints[second].position, Quaternion.identity);
    }
}