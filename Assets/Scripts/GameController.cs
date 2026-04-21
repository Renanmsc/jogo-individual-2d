using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;

    public int score = 0;

    public int coletados = 0;
    public int total = 2;

    public TreasureSpawner spawner;

    public static bool gameOver = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        spawner.SpawnTreasures();
        gameOver = false;
        Time.timeScale = 1f;
    }

    public static void Init()
    {
        gameOver = false;
    }

    public static void Collect()
    {
        instance.InternalCollect();
    }

    void InternalCollect()
    {
        score += 50;
        coletados++;

        Debug.Log("Score: " + score);

        if (coletados >= total)
        {
            coletados = 0;
            spawner.SpawnTreasures();
        }
    }

    public static void GameOver()
    {
        gameOver = true;
        Time.timeScale = 0f; 
    }
}