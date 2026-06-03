using UnityEngine;
using UnityEngine.EventSystems;

public class UIBottleDrag : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("Bottle Size")]
    public BottleSize bottleSize;

    [Header("Snap")]
    public float snapDistance = 150f;

    [Header("Cork")]
    public bool needsCork = false;

    [HideInInspector]
    public bool corkRemoved = false;

    public GameObject corkObject;

    private RectTransform rectTransform;

    private Canvas canvas;

    private Vector2 startPos;

    private UISlot currentSlot;

    void Start()
    {
        rectTransform =
            GetComponent<RectTransform>();

        canvas =
            GetComponentInParent<Canvas>();

        startPos =
            rectTransform.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // kosongkan slot lama
        if (currentSlot != null)
        {
            currentSlot.occupied = false;
            currentSlot = null;
        }

        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // kalau cork belum dilepas
        if (needsCork && !corkRemoved)
        {
            ReturnToStart();
            return;
        }

        UISlot nearestSlot =
            FindNearestSlot();

        if (nearestSlot != null)
        {
            // slot sudah dipakai
            if (nearestSlot.occupied)
            {
                ReturnToStart();
                return;
            }

            // ukuran tidak cocok
            if (!nearestSlot.CanAccept(bottleSize))
            {
                ReturnToStart();
                return;
            }

            SnapBottle(nearestSlot);
        }
        else
        {
            ReturnToStart();
        }

        UIPuzzleManager.instance.CheckPuzzle();
    }

    UISlot FindNearestSlot()
    {
        UISlot[] allSlots =
            FindObjectsOfType<UISlot>();

        UISlot nearest = null;

        float closestDistance =
            snapDistance;

        foreach (UISlot slot in allSlots)
        {
            float distance =
                Vector2.Distance(
                    rectTransform.position,
                    slot.transform.position
                );

            if (distance <= closestDistance)
            {
                closestDistance =
                    distance;

                nearest = slot;
            }
        }

        return nearest;
    }

    void SnapBottle(UISlot slot)
    {
        rectTransform.position =
            slot.transform.position;

        currentSlot = slot;

        slot.occupied = true;
    }

    void ReturnToStart()
    {
        rectTransform.anchoredPosition =
            startPos;
    }

    public bool IsLocked()
    {
        return currentSlot != null;
    }

    public void RemoveBottleCork()
    {
        needsCork = false;

        corkRemoved = true;
    }
}