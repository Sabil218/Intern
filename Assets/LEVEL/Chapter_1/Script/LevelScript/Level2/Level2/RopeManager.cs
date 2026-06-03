using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RopeManager : MonoBehaviour
{
    [Header("Ropes to Check")]
    public List<Rope2> ropes = new List<Rope2>();

    [Header("Obstacle Triggers (optional)")]
    public List<Collider2D> obstacles = new List<Collider2D>();


    [Header("UI Status Images")]
    public Image statusImage;
    public Color colorIdle = Color.gray;
    public Color colorTangled = Color.red;
    public Color colorUntangled = Color.green;

    private bool isUntangled = false;
    private Color currentColor;

    void Start()
    {
        if (statusImage)
        {
            currentColor = colorIdle;
            statusImage.color = currentColor;
        }
    }

    void Update()
    {
        if (ropes.Count == 0) return;

        bool tangled = false;

        // Cek masing-masing rope terhadap dirinya sendiri
        foreach (var rope in ropes)
        {
            if (rope == null) continue;

            if (IsRopeTangled(rope))
            {
                tangled = true;
                break;
            }

            // Cek kalau tali kena obstacle
            if (IsRopeTouchingObstacle(rope))
            {
                tangled = true;
                break;
            }
        }

        // Cek antar rope (cross check)
        if (!tangled)
        {
            for (int i = 0; i < ropes.Count; i++)
            {
                for (int j = i + 1; j < ropes.Count; j++)
                {
                    if (AreRopesIntersecting(ropes[i], ropes[j]))
                    {
                        tangled = true;
                        break;
                    }
                }
                if (tangled) break;
            }
        }

        Color targetColor = tangled ? colorTangled : colorUntangled;
        if (statusImage && targetColor != currentColor)
        {
            statusImage.color = targetColor;
            currentColor = targetColor;
        }

        isUntangled = !tangled;
    }


    bool AreRopesIntersecting(Rope2 ropeA, Rope2 ropeB)
    {
        var ptsA = ropeA.GetMeshPoints();
        var ptsB = ropeB.GetMeshPoints();

        if (ptsA == null || ptsB == null || ptsA.Length < 2 || ptsB.Length < 2)
            return false;

        Vector2[] a2D = new Vector2[ptsA.Length];
        Vector2[] b2D = new Vector2[ptsB.Length];

        for (int i = 0; i < ptsA.Length; i++)
            a2D[i] = new Vector2(ptsA[i].x, ptsA[i].y);

        for (int i = 0; i < ptsB.Length; i++)
            b2D[i] = new Vector2(ptsB[i].x, ptsB[i].y);

        for (int i = 0; i < a2D.Length - 1; i++)
        {
            for (int j = 0; j < b2D.Length - 1; j++)
            {
                if (LinesIntersect2D(a2D[i], a2D[i + 1], b2D[j], b2D[j + 1]))
                    return true;
            }
        }

        return false;
    }

    bool IsRopeTouchingObstacle(Rope2 rope)
    {
        if (obstacles == null || obstacles.Count == 0) return false;

        var pts = rope.GetMeshPoints();
        if (pts == null || pts.Length < 2) return false;

        // Ambil semua titik sebagai segmen
        for (int i = 0; i < pts.Length - 1; i++)
        {
            Vector2 start = pts[i];
            Vector2 end = pts[i + 1];
            Vector2 dir = (end - start).normalized;
            float dist = Vector2.Distance(start, end);

            // Raycast dari tiap segmen
            var hits = Physics2D.RaycastAll(start, dir, dist);
            foreach (var hit in hits)
            {
                if (hit.collider != null && obstacles.Contains(hit.collider))
                {
                    return true; // kena obstacle
                }
            }
        }

        return false;
    }




    bool IsRopeTangled(Rope2 rope)
    {
        var pts = rope.GetMeshPoints();
        if (pts == null || pts.Length < 4)
            return false;

        // Konversi ke posisi dunia 2D (x,y)
        Vector2[] pts2D = new Vector2[pts.Length];
        for (int i = 0; i < pts.Length; i++)
            pts2D[i] = new Vector2(pts[i].x, pts[i].y);

        // cek apakah ada dua segmen saling memotong
        for (int i = 0; i < pts2D.Length - 1; i++)
        {
            for (int j = i + 2; j < pts2D.Length - 1; j++)
            {
                // skip segmen yang nyambung langsung atau ujung ke ujung
                if (i == 0 && j == pts2D.Length - 2) continue;

                if (LinesIntersect2D(pts2D[i], pts2D[i + 1], pts2D[j], pts2D[j + 1]))
                    return true;
            }
        }

        return false;
    }

    bool LinesIntersect2D(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2)
    {
        // rumus general intersection
        float d = (a2.x - a1.x) * (b2.y - b1.y) - (a2.y - a1.y) * (b2.x - b1.x);
        if (Mathf.Abs(d) < 0.0001f) return false;

        float u = ((b1.x - a1.x) * (b2.y - b1.y) - (b1.y - a1.y) * (b2.x - a1.x)) / d;
        float v = ((b1.x - a1.x) * (a2.y - a1.y) - (b1.y - a1.y) * (a2.x - a1.x)) / d;

        // hanya valid kalau titik potong di dalam kedua segmen
        return (u > 0f && u < 1f && v > 0f && v < 1f);
    }

    public bool IsSolved()
    {
        return isUntangled;
    }
}