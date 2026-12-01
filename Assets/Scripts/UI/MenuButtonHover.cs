using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public TMP_Text label;
    public float moveOffset = 12f;
    public float speed = 12f;
    public float normalAlpha = 0.8f;
    public float hoverAlpha = 1f;
    public float hoverScale = 1.04f;

    private Vector3 startPos;
    private Vector3 startScale;
    private Vector3 wantedPos;
    private Vector3 wantedScale;
    private float wantedAlpha;
    private bool isHovered;

    private void Awake()
    {
        if (label == null)
        {
            label = GetComponentInChildren<TMP_Text>();
        }

        startPos = transform.localPosition;
        startScale = transform.localScale;
        wantedPos = startPos;
        wantedScale = startScale;
        wantedAlpha = normalAlpha;

        SetStateInstant();
    }

    private void Update()
    {
        float t = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);

        transform.localPosition = Vector3.Lerp(transform.localPosition, wantedPos, t);
        transform.localScale = Vector3.Lerp(transform.localScale, wantedScale, t);

        if (label == null)
        {
            return;
        }

        Color color = label.color;
        color.a = Mathf.Lerp(color.a, wantedAlpha, t);
        label.color = color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        wantedPos = startPos + new Vector3(moveOffset, 0f, 0f);
        wantedScale = startScale * hoverScale;
        wantedAlpha = hoverAlpha;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        wantedPos = startPos;
        wantedScale = startScale;
        wantedAlpha = normalAlpha;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        wantedScale = startScale * (hoverScale * 0.98f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isHovered)
        {
            wantedScale = startScale * hoverScale;
        }
        else
        {
            wantedScale = startScale;
        }
    }

    private void SetStateInstant()
    {
        transform.localPosition = wantedPos;
        transform.localScale = wantedScale;

        if (label == null)
        {
            return;
        }

        Color color = label.color;
        color.a = wantedAlpha;
        label.color = color;
    }
}
