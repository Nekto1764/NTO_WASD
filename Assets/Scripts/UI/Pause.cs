using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject pauseCanvas;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 0f;
            pauseCanvas.SetActive(true);
        }
    }

    public void SetCanvasFalse()
    {
        Time.timeScale = 1f;
        pauseCanvas.SetActive(false);
    }
}
