using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public static int golemKillCount = 0;

    private bool gameEnded = false;

    void Awake()
    {
        instance = this;
        golemKillCount = 0;
        Time.timeScale = 1f; // pastikan game tidak freeze dari session sebelumnya
    }

    public void AddGolemKill()
    {
        golemKillCount++;
        Debug.Log("Golem killed: " + golemKillCount);
    }

    public void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("DEFEAT - Loading scene...");
        Time.timeScale = 1f;
        SceneManager.LoadScene("DefeatScene");
    }

    public void Victory()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("VICTORY - Loading scene...");
        Time.timeScale = 1f;
        SceneManager.LoadScene("VictoryScene");
    }
}