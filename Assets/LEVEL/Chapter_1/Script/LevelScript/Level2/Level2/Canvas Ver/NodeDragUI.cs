using UnityEngine;
using UnityEngine.EventSystems;

public class NodeDragUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;

    [Header("Area Batas (UI / Canvas)")]
    public RectTransform dragArea; // area batas (misal panel)

    [Header("Arah Gerak")]
    public bool lockX = false;
    public bool lockY = false;

    private Vector2 offset;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragArea, eventData.position, eventData.pressEventCamera, out offset);
        offset = rectTransform.anchoredPosition - offset;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragArea == null) return;

        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragArea, eventData.position, eventData.pressEventCamera, out localPoint))
            return;

        // hitung posisi target
        Vector2 targetPos = localPoint + offset;

        // hitung batas kanan/kiri/atas/bawah
        Vector2 halfSize = dragArea.rect.size / 2f;
        Vector2 nodeHalf = rectTransform.rect.size / 2f;

        targetPos.x = Mathf.Clamp(targetPos.x, -halfSize.x + nodeHalf.x, halfSize.x - nodeHalf.x);
        targetPos.y = Mathf.Clamp(targetPos.y, -halfSize.y + nodeHalf.y, halfSize.y - nodeHalf.y);

        // 🔒 kunci arah sesuai keinginan
        if (lockX) targetPos.x = rectTransform.anchoredPosition.x;
        if (lockY) targetPos.y = rectTransform.anchoredPosition.y;

        rectTransform.anchoredPosition = targetPos;
    }

    public void OnEndDrag(PointerEventData eventData) { }
}
