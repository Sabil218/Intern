using UnityEngine;
using System;

[RequireComponent(typeof(LineRenderer))]
public class Rope2 : MonoBehaviour
{
    public event Action OnPointsChanged;

    [Header("Rope Points (urutan dari ujung ke ujung)")]
    public Transform startPoint;
    public Transform endPoint;

    [Header("Segment Settings")]
    public int segmentCount = 20; // jumlah titik rope
    public float slack = 0.2f;    // seberapa kendur talinya

    private LineRenderer lineRenderer;
    private Vector3[] ropePoints;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;

        lineRenderer.startWidth = 0.13f;
        lineRenderer.endWidth = 0.13f;

        ropePoints = new Vector3[segmentCount];
    }

    void Update()
    {
        UpdateRopeShape();
    }

    void UpdateRopeShape()
    {
        if (startPoint == null || endPoint == null)
            return;

        if (ropePoints.Length != segmentCount)
            ropePoints = new Vector3[segmentCount];

        for (int i = 0; i < segmentCount; i++)
        {
            float t = (float)i / (segmentCount - 1);
            Vector3 pos = Vector3.Lerp(startPoint.position, endPoint.position, t);

            // sedikit melengkung biar realistis
            float curve = Mathf.Sin(t * Mathf.PI) * slack;
            pos.y -= curve;

            ropePoints[i] = pos;
        }

        lineRenderer.positionCount = segmentCount;
        lineRenderer.SetPositions(ropePoints);

        OnPointsChanged?.Invoke();
    }

    public Vector3[] GetMeshPoints()
    {
        return ropePoints;
    }

    public void SetColor(Color color)
    {
        if (lineRenderer != null)
        {
            lineRenderer.startColor = color;
            lineRenderer.endColor = color;
        }
    }


}