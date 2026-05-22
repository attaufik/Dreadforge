using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI subtitleText;

    void Start()
    {
        Time.timeScale = 1f;
        GameManager.golemKillCount = 0;

        if (titleText    != null) titleText.text    = "DREADFORGE";
        if (subtitleText != null) subtitleText.text = "Terror Tempered in Steel";
    }

    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Quit()
    {
        Application.Quit();
    }
}