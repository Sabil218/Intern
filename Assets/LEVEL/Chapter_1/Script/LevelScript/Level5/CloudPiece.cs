using UnityEngine;

public class CloudPiece : MonoBehaviour
{
    [Header("Target Silhouette (Transform)")]
    public Transform targetSlot;       // Siluet tujuan

    [Header("Settings")]
    public float snapDistance = 0.5f;  // Jarak untuk nge-snap
    public float driftSpeed = 0.8f;    // Kecepatan drift kalau salah
    public bool isPlaced = false;      // Sudah benar atau belum

    private Vector3 offset;
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void OnMouseDown()
    {
        if (isPlaced) return;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;

        offset = transform.position - mouseWorld;
    }

    private void OnMouseDrag()
    {
        if (isPlaced) return;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;

        transform.position = mouseWorld + offset;
    }

    private void OnMouseUp()
    {
        if (isPlaced) return;

        float dist = Vector2.Distance(transform.position, targetSlot.position);

        // SNAP jika benar
        if (dist <= snapDistance)
        {
            transform.position = targetSlot.position;
            isPlaced = true;

            // 🔥 MATIKAN VISUAL SLOT, tapi object tetap aktif
            SpriteRenderer sr = targetSlot.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = false;
        }

    }

    private System.Collections.IEnumerator DriftAway()
    {
        Vector3 driftDirection = new Vector3(Random.Range(-1f, 1f), 1f, 0).normalized;

        float timer = 1f;
        while (timer > 0)
        {
            transform.position += driftDirection * driftSpeed * Time.deltaTime;
            timer -= Time.deltaTime;
            yield return null;
        }
    }
}
