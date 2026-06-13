using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMenu : MonoBehaviour
{
    [SerializeField] private string restartSceneName = "MainGame";

    public void RestartGame()
    {
        SceneManager.LoadScene(restartSceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
