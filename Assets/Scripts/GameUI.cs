using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    public TextMeshProUGUI tempoText;
    public TextMeshProUGUI scoreText;

    public float tempo;

    void Update()
    {
        if (!GameController.gameOver)
        {
            tempo += Time.deltaTime;
        }

        tempoText.text = "Tempo: " + tempo.ToString("F1");
        scoreText.text = "Score: " + GameController.instance.score;
    }
}