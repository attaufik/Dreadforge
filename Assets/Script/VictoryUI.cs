using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoryUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI titleText;

    void Start()
    {
        titleText.text = "VICTORY!";
        scoreText.text = "Golem Defeated: " + GameManager.golemKillCount;
    }

    public void GoToMainMenu()
{
    SceneManager.LoadScene("MainMenuScene");
}

    public void PlayAgain()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Quit()
    {
        Application.Quit();
    }
}