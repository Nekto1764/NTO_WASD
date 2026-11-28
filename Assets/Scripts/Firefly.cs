using UnityEngine;

public class Firefly : MonoBehaviour
{
    [SerializeField] private Vector2 areaMin = new Vector2(-100f, -100f);
    [SerializeField] private Vector2 areaMax = new Vector2(140f, 140f);
    [SerializeField] private Vector2 heightRange = new Vector2(0.3f, 3.5f);
    [SerializeField] private Vector2 speedRange = new Vector2(0.3f, 1.0f);
    [SerializeField] private Vector2 wanderIntervalRange = new Vector2(1.2f, 3.5f);
    [SerializeField] private Vector2 blinkIntervalRange = new Vector2(1.0f, 4.5f);
    [SerializeField] private Vector2 blinkDurationRange = new Vector2(0.3f, 1.0f);
    [SerializeField] private Vector2 fadeDurationRange = new Vector2(0.15f, 0.5f);
    [SerializeField] private Vector2 visibleDurationRange = new Vector2(2f, 7f);
    [SerializeField] private Vector2 hiddenDurationRange = new Vector2(0.8f, 3.5f);
    [SerializeField] private Vector2 brightnessRange = new Vector2(0.35f, 1.4f);
    [SerializeField] private Vector2 lightIntensityRange = new Vector2(0.15f, 1.1f);
    [SerializeField] private Vector2 lightRangeRange = new Vector2(1.5f, 4.5f);

    private Vector3 target;
    private float speed;
    private float wanderTimer;
    private float blinkTimer;
    private float blinkDuration;
    private float fadeDuration;
    private float visibleTimer;
    private float hiddenTimer;
    private bool blinking;
    private bool visible = true;
    private float alpha = 1f;
    private float brightness = 1f;
    private float lightIntensityBase = 0.5f;
    private float lightRangeBase = 2.5f;

    private Renderer[] renderers;
    private Light pointLight;
    private MaterialPropertyBlock mpb;
    private Color baseColor;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        pointLight = GetComponentInChildren<Light>();
        mpb = new MaterialPropertyBlock();
        baseColor = new Color(1f, 0.95f, 0.45f, 1f);
        if (renderers.Length > 0 && renderers[0].sharedMaterial != null)
        {
            var mat = renderers[0].sharedMaterial;
            if (mat.HasProperty(BaseColorId)) baseColor = mat.GetColor(BaseColorId);
            else if (mat.HasProperty(ColorId)) baseColor = mat.GetColor(ColorId);
        }
    }

    private void OnEnable()
    {
        PickNewTarget();
        speed = Random.Range(speedRange.x, speedRange.y);
        brightness = Random.Range(brightnessRange.x, brightnessRange.y);
        lightIntensityBase = Random.Range(lightIntensityRange.x, lightIntensityRange.y) * brightness;
        lightRangeBase = Random.Range(lightRangeRange.x, lightRangeRange.y) * Mathf.Lerp(0.8f, 1.2f, Mathf.InverseLerp(brightnessRange.x, brightnessRange.y, brightness));
        wanderTimer = Random.Range(wanderIntervalRange.x, wanderIntervalRange.y);
        ScheduleBlink();
        visible = true;
        alpha = 1f;
        visibleTimer = Random.Range(visibleDurationRange.x, visibleDurationRange.y);
        ApplyAlpha(1f);
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        wanderTimer -= dt;
        if (wanderTimer <= 0f || Vector3.Distance(transform.position, target) < 0.2f)
        {
            PickNewTarget();
            wanderTimer = Random.Range(wanderIntervalRange.x, wanderIntervalRange.y);
        }

        Vector3 pos = Vector3.MoveTowards(transform.position, target, speed * dt);
        pos.y += Mathf.Sin(Time.time * (1.5f + speed) + GetInstanceID() * 0.1f) * dt * 0.25f;
        pos.y = Mathf.Clamp(pos.y, heightRange.x, heightRange.y);
        transform.position = pos;

        if (visible)
        {
            visibleTimer -= dt;
            if (visibleTimer <= 0f)
            {
                visible = false;
                hiddenTimer = Random.Range(hiddenDurationRange.x, hiddenDurationRange.y);
            }
        }
        else
        {
            hiddenTimer -= dt;
            alpha = Mathf.MoveTowards(alpha, 0f, dt / Mathf.Max(0.01f, fadeDuration));
            ApplyAlpha(alpha);
            if (hiddenTimer <= 0f)
            {
                Vector3 p = RandomPoint();
                transform.position = p;
                PickNewTarget();
                visible = true;
                alpha = 0f;
                visibleTimer = Random.Range(visibleDurationRange.x, visibleDurationRange.y);
                ScheduleBlink();
            }
            return;
        }

        blinkTimer -= dt;
        if (!blinking && blinkTimer <= 0f)
        {
            blinking = true;
            blinkDuration = Random.Range(blinkDurationRange.x, blinkDurationRange.y);
            fadeDuration = Random.Range(fadeDurationRange.x, fadeDurationRange.y);
        }

        float targetAlpha = 1f;
        if (blinking)
        {
            blinkDuration -= dt;
            if (blinkDuration > fadeDuration)
                targetAlpha = Mathf.Lerp(1f, 0.05f, 1f - (blinkDuration - fadeDuration) / Mathf.Max(0.01f, fadeDuration));
            else
                targetAlpha = Mathf.Lerp(0.05f, 1f, 1f - blinkDuration / Mathf.Max(0.01f, fadeDuration));
            if (blinkDuration <= 0f)
            {
                blinking = false;
                targetAlpha = 1f;
                ScheduleBlink();
            }
        }

        alpha = Mathf.MoveTowards(alpha, targetAlpha, dt / Mathf.Max(0.01f, fadeDuration));
        ApplyAlpha(alpha);
    }

    private void ScheduleBlink()
    {
        blinkTimer = Random.Range(blinkIntervalRange.x, blinkIntervalRange.y);
        fadeDuration = Random.Range(fadeDurationRange.x, fadeDurationRange.y);
    }

    private void PickNewTarget()
    {
        target = RandomPoint();
    }

    private Vector3 RandomPoint()
    {
        return new Vector3(
            Random.Range(areaMin.x, areaMax.x),
            Random.Range(heightRange.x, heightRange.y),
            Random.Range(areaMin.y, areaMax.y)
        );
    }

    private void ApplyAlpha(float a)
    {
        float visualA = a * Mathf.Clamp01(brightness);
        Color c = baseColor;
        c.r = Mathf.Clamp01(baseColor.r * (0.7f + 0.6f * brightness));
        c.g = Mathf.Clamp01(baseColor.g * (0.7f + 0.6f * brightness));
        c.b = Mathf.Clamp01(baseColor.b * (0.7f + 0.6f * brightness));
        c.a = visualA;

        if (renderers != null)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (r == null) continue;
                r.GetPropertyBlock(mpb);
                mpb.SetColor(BaseColorId, c);
                mpb.SetColor(ColorId, c);
                r.SetPropertyBlock(mpb);
                r.enabled = visualA > 0.01f;
            }
        }

        if (pointLight != null)
        {
            pointLight.enabled = visualA > 0.02f;
            pointLight.intensity = lightIntensityBase * a;
            pointLight.range = lightRangeBase;
            pointLight.color = new Color(0.85f, 1f, 0.45f, 1f);
        }
    }
}
