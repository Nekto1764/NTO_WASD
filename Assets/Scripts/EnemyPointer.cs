using UnityEngine;

[ExecuteAlways]
public class EnemyPointer : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    Camera camera;

    private void Start()
    {
        camera = Camera.main;
    }

    private void Update()
    {
        Vector3 fromPlayerToEnemy = transform.position - playerTransform.position;
        Ray ray = new Ray(playerTransform.position, fromPlayerToEnemy);
        // Debug.DrawRay(playerTransform.position, fromPlayerToEnemy);
    }
}
