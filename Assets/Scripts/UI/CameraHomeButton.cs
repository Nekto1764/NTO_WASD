using UnityEngine;
using UnityEngine.UI;

public class CameraHomeButton : MonoBehaviour
{
    public RTSCameraController cameraController;
    public Vector3 homePosition = new Vector3(0f, 8f, 230f);
    public float homeZoom = 7f;

    private void Awake()
    {
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveListener(GoHome);
            button.onClick.AddListener(GoHome);
        }
    }

    private void Start()
    {
        if (cameraController == null)
        {
            cameraController = FindFirstObjectByType<RTSCameraController>();
        }
    }

    public void GoHome()
    {
        if (cameraController == null)
        {
            cameraController = FindFirstObjectByType<RTSCameraController>();
        }

        if (cameraController == null)
        {
            return;
        }

        cameraController.MoveToHome(homePosition, homeZoom);
    }
}
