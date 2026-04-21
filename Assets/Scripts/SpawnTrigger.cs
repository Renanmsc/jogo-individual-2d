using UnityEngine;

public class SpawnTrigger : MonoBehaviour
{
    public EnemySpawner spawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawner.StartSpawning();
        }
    }
}