using UnityEngine;

public class TreasureSpawner : MonoBehaviour
{
    public GameObject treasurePrefab;

    public Vector2 minArea;
    public Vector2 maxArea;

    public int amount = 2;

    public void SpawnTreasures()
    {
        for (int i = 0; i < amount; i++)
        {
            Vector2 pos = new Vector2(
                Random.Range(minArea.x, maxArea.x),
                Random.Range(minArea.y, maxArea.y)
            );

            Instantiate(treasurePrefab, pos, Quaternion.identity);
        }
    }
}