using UnityEngine;
using UnityEngine.EventSystems;

public class UICorkPull : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    private UIBottleDrag bottle;

    public float removeDistance = 100f;

    private RectTransform rectTransform;

    private Vector2 startPos;

    private bool removed = false;

    void Start()
    {
        rectTransform =
            GetComponent<RectTransform>();

        startPos =
            rectTransform.anchoredPosition;

        bottle =
            GetComponentInParent<UIBottleDrag>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {

    }

    public void OnDrag(PointerEventData eventData)
    {
        if (removed) return;

        Vector2 newPosition =
            rectTransform.anchoredPosition;

        newPosition.y += eventData.delta.y;

        if (newPosition.y < startPos.y)
        {
            newPosition.y = startPos.y;
        }

        rectTransform.anchoredPosition =
            newPosition;

        float distance =
            rectTransform.anchoredPosition.y
            - startPos.y;

        if (distance >= removeDistance)
        {
            RemoveCork();
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (removed) return;

        rectTransform.anchoredPosition =
            startPos;
    }

    void RemoveCork()
    {
        removed = true;

        bottle.RemoveBottleCork();

        gameObject.SetActive(false);
    }
}