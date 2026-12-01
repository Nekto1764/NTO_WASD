using UnityEngine;
using UnityEngine.EventSystems;

public class CameraHomeButton : MonoBehaviour, IPointerClickHandler
{
    public RTSCameraController cameraController;
    public Vector3 homePosition;
    public bool useCurrentCameraPositionOnStart = true;

    private void Start()
    {
        if (cameraController == null)
        {
            cameraController = FindFirstObjectByType<RTSCameraController>();
        }

        if (useCurrentCameraPositionOnStart && cameraController != null)
        {
            homePosition = cameraController.transform.position;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        MoveHome();
    }

    public void MoveHome()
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
        cameraController.MoveTo(homePosition);
    }
}
