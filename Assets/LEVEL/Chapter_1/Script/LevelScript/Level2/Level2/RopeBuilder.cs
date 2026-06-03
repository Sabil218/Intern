using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RopePhysics : MonoBehaviour
{
    public List<Transform> nodes = new List<Transform>(); // ini tetep kepake sama RopeManager
    private LineRenderer line;

    [Header("Physics Settings")]
    public float segmentLength = 0.5f;
    public int constraintIterations = 20;
    public Vector2 gravity = new Vector2(0f, -9.8f);

    // data buat verlet
    private Dictionary<Transform, Vector2> prevPos = new Dictionary<Transform, Vector2>();

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        foreach (var n in nodes)
        {
            prevPos[n] = n.position; // simpan posisi lama
        }
    }

    void Update()
    {
        SimulatePhysics();
        DrawRope();
    }

    private void SimulatePhysics()
    {
        // Verlet integration
        foreach (var n in nodes)
        {
            if (n == nodes[0]) continue; // node pertama fixed (anchor)

            Vector2 current = n.position;
            Vector2 old = prevPos[n];

            Vector2 velocity = current - old;
            old = current;
            current += velocity;
            current += gravity * Time.deltaTime * Time.deltaTime;

            prevPos[n] = old;
            n.position = current;
        }

        // Apply constraints biar jarak antar node tetep segmenLength
        for (int k = 0; k < constraintIterations; k++)
        {
            for (int i = 0; i < nodes.Count - 1; i++)
            {
                Transform a = nodes[i];
                Transform b = nodes[i + 1];

                float dist = Vector2.Distance(a.position, b.position);
                float error = dist - segmentLength;
                Vector2 dir = (b.position - a.position).normalized;

                if (i == 0)
                {
                    // anchor di node pertama → geser node b aja
                    b.position -= (Vector3)(dir * error);
                }
                else
                {
                    a.position += (Vector3)(dir * error * 0.5f);
                    b.position -= (Vector3)(dir * error * 0.5f);
                }
            }
        }
    }

    private void DrawRope()
    {
        if (line == null || nodes.Count == 0) return;

        line.positionCount = nodes.Count;
        for (int i = 0; i < nodes.Count; i++)
        {
            line.SetPosition(i, nodes[i].position);
        }
    }
}
