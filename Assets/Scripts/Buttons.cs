using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject creditsPanel;

    public void PlayGame()
    {
        SceneManager.LoadScene("MainGame");
    }

    public void OpenCredits() => creditsPanel.SetActive(true);
    public void CloseCredits() => creditsPanel.SetActive(false);

    public void QuitGame()
    {
        Application.Quit();
    }
}
