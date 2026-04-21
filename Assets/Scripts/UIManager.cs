using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject endGamePanel;
    public PlayerMovement playerMovement;
    void Start()
    {
        GameController.Init();
        endGamePanel.SetActive(false);
    }

    void Update()
    {
        if (GameController.gameOver && !endGamePanel.activeSelf)
        {
            endGamePanel.SetActive(true);
            playerMovement.canMove = false;
            
        }
    }
}
