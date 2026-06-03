using System.Collections.Generic;
using UnityEngine;

public class Rope2_UIManual : MonoBehaviour
{
    public RectTransform startPoint;
    public RectTransform endPoint;
    public int segmentCount = 20;
    public float slack = 20f;
    public UILine line; // tambahkan ini di bagian atas Rope2_UIManual
    private List<Vector2> points = new List<Vector2>();

    void Awake()
    {
        line = GetComponent<UILine>();
    }

    void Update()
    {
        if (startPoint == null || endPoint == null) return;
        points.Clear();

        for (int i = 0; i < segmentCount; i++)
        {
            float t = (float)i / (segmentCount - 1);
            Vector2 pos = Vector2.Lerp(startPoint.anchoredPosition, endPoint.anchoredPosition, t);
            float curve = Mathf.Sin(t * Mathf.PI) * slack;
            pos.y -= curve;
            points.Add(pos);
        }

        line.points = new List<Vector2>(points);
        line.SetVerticesDirty();
    }
}
