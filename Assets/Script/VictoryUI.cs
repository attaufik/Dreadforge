using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoryUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI titleText;

    private Canvas canvas;

    void Start()
    {
        titleText.text = "VICTORY!";
        scoreText.text = "Golem Defeated: " + GameManager.golemKillCount;

        // Set posisi Canvas di depan player
        canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 forward = cam.transform.forward;
                forward.y = 0;
                forward.Normalize();

                canvas.transform.position = cam.transform.position + forward * 3f;
                canvas.transform.rotation = Quaternion.LookRotation(forward);
            }
        }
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