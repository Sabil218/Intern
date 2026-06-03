using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragNode : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector2 initialPos; // posisi awal permanen
    private Vector2 dragOffset;

    [Header("Kunci Arah Gerakan")]
    public bool lockX = false;
    public bool lockY = false;

    [Header("Batas Gerakan (Relatif terhadap posisi awal)")]
    public bool useClamp = true;
    public float limitUp = 200f;
    public float limitDown = 200f;
    public float limitRight = 200f;
    public float limitLeft = 200f;

    private bool initialized = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    void Start()
    {
        // simpan posisi awal permanen cuma sekali
        if (!initialized)
        {
            initialPos = rectTransform.anchoredPosition;
            initialized = true;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // hitung offset supaya drag halus
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            canvas.worldCamera,
            out Vector2 localPoint
        );

        dragOffset = rectTransform.anchoredPosition - localPoint;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            canvas.worldCamera,
            out Vector2 localPoint
        );

        Vector2 newPos = localPoint + dragOffset;

        // 🔒 kunci arah
        if (lockX) newPos.x = rectTransform.anchoredPosition.x;
        if (lockY) newPos.y = rectTransform.anchoredPosition.y;

        // 🔳 clamp terhadap posisi awal pertama kali
        if (useClamp)
        {
            newPos.x = Mathf.Clamp(newPos.x, initialPos.x - limitLeft, initialPos.x + limitRight);
            newPos.y = Mathf.Clamp(newPos.y, initialPos.y - limitDown, initialPos.y + limitUp);
        }

        rectTransform.anchoredPosition = newPos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // optional: efek lepas atau snap
    }
}
