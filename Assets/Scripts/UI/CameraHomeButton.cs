using UnityEngine;
using UnityEngine.EventSystems;

public class CameraHomeButton : MonoBehaviour, IPointerClickHandler
{
    public RTSCameraController cameraController;
    public Vector3 homePosition = new Vector3(0f, 8f, 230f);

    private void Start()
    {
        if (cameraController == null)
        {
            cameraController = FindFirstObjectByType<RTSCameraController>();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (cameraController == null)
        {
            cameraController = FindFirstObjectByType<RTSCameraController>();
        }

        if (cameraController == null)
        {
            return;
        }

        cameraController.followTransform = null;
        cameraController.newPosition = homePosition;
    }
}
