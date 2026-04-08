using UnityEngine;

public class StartScreen : MonoBehaviour
{
    public GameObject startPanel;

    public void StartGameButton()
    {
        startPanel.SetActive(false);
        Time.timeScale = 1f;

        GameManager.Instance.ResetGame();
    }
}