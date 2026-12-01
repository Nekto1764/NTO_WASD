using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public int menuScene;
    public int gameScene;

    public void ToMenu()
    {
        Time.timeScale = 1f;
        LoadScene(menuScene);
    }

    public void ToGame()
    {
        Time.timeScale = 1f;
        LoadScene(gameScene);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    private void LoadScene(int sceneIndex)
    {
        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeToScene(sceneIndex);
            return;
        }

        SceneManager.LoadScene(sceneIndex);
    }
}
