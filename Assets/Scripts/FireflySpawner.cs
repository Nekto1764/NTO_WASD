using UnityEngine;

public class FireflySpawner : MonoBehaviour
{
    [SerializeField] private GameObject fireflyPrefab;
    [SerializeField] private int count = 900;
    [SerializeField] private Vector2 areaMin = new Vector2(-100f, -100f);
    [SerializeField] private Vector2 areaMax = new Vector2(140f, 140f);
    [SerializeField] private Vector2 heightRange = new Vector2(0.3f, 4.5f);
    [SerializeField] private Vector2 sizeRange = new Vector2(0.06f, 0.16f);
    [SerializeField] private bool spawnOnStart = true;

    private void Start()
    {
        if (spawnOnStart)
        {
            Spawn();
        }
    }

    [ContextMenu("Spawn")]
    public void Spawn()
    {
        if (fireflyPrefab == null) return;

        Clear();

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(heightRange.x, heightRange.y),
                Random.Range(areaMin.y, areaMax.y)
            );

            GameObject firefly = Instantiate(fireflyPrefab, pos, Quaternion.identity, transform);
            float size = Random.Range(sizeRange.x, sizeRange.y);
            firefly.transform.localScale = Vector3.one * size;
        }
    }

    [ContextMenu("Clear")]
    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                DestroyImmediate(child);
                continue;
            }
#endif
            Destroy(child);
        }
    }
}
