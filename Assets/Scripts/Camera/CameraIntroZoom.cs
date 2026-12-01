using System.Collections;
using UnityEngine;

public class CameraIntroZoom : MonoBehaviour
{
    public float targetSize = 7f;
    public float duration = 2f;

    private void Start()
    {
        Camera cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }

        if (cam == null || !cam.orthographic)
        {
            return;
        }

        StartCoroutine(ZoomRoutine(cam));
    }

    private IEnumerator ZoomRoutine(Camera cam)
    {
        RTSCameraController cameraController = FindFirstObjectByType<RTSCameraController>();
        if (cameraController != null)
        {
            cameraController.enabled = false;
        }

        float startSize = cam.orthographicSize;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);
            float smoothT = t * t * (3f - 2f * t);
            cam.orthographicSize = Mathf.Lerp(startSize, targetSize, smoothT);
            yield return null;
        }

        cam.orthographicSize = targetSize;

        if (cameraController != null)
        {
            cameraController.SetZoomTarget(targetSize);
            cameraController.enabled = true;
        }
    }
}
