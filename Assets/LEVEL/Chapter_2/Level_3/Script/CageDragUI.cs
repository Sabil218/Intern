using UnityEngine;
using UnityEngine.EventSystems;

public class CageDragUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public enum CagePosition { Low, Mid, High }
    public CagePosition currentPosition;

    public RectTransform rect;

    public float lowY;
    public float midY;
    public float highY;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void Start()
    {
        SetInitialPosition();
    }

    void SetInitialPosition()
    {
        float y = rect.anchoredPosition.y;

        float distLow = Mathf.Abs(y - lowY);
        float distMid = Mathf.Abs(y - midY);
        float distHigh = Mathf.Abs(y - highY);

        if (distLow <= distMid && distLow <= distHigh)
            currentPosition = CagePosition.Low;
        else if (distMid <= distHigh)
            currentPosition = CagePosition.Mid;
        else
            currentPosition = CagePosition.High;

        Debug.Log(gameObject.name + " Start Position: " + currentPosition);
    }

    public void OnBeginDrag(PointerEventData eventData) { }

    public void OnDrag(PointerEventData eventData)
    {
        if (PuzzleManagerUI.instance != null && PuzzleManagerUI.instance.IsSolved())
            return;

        Vector2 pos = rect.anchoredPosition;
        pos.y += eventData.delta.y;

        pos.y = Mathf.Clamp(pos.y, lowY - 50f, highY + 50f);

        rect.anchoredPosition = pos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        SnapToClosest();

        if (PuzzleManagerUI.instance != null)
            PuzzleManagerUI.instance.CheckPuzzle();
    }

    void SnapToClosest()
    {
        float y = rect.anchoredPosition.y;

        float distLow = Mathf.Abs(y - lowY);
        float distMid = Mathf.Abs(y - midY);
        float distHigh = Mathf.Abs(y - highY);

        if (distLow <= distMid && distLow <= distHigh)
        {
            SetY(lowY);
            currentPosition = CagePosition.Low;
        }
        else if (distMid <= distHigh)
        {
            SetY(midY);
            currentPosition = CagePosition.Mid;
        }
        else
        {
            SetY(highY);
            currentPosition = CagePosition.High;
        }

        Debug.Log(gameObject.name + " Current Position: " + currentPosition);
    }

    void SetY(float y)
    {
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
    }
}