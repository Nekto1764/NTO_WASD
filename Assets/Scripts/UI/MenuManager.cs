using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public int menuScene;
    public int gameScene;

    public void ToMenu()
    {
        LoadScene(menuScene);
    }

    public void ToGame()
    {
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
