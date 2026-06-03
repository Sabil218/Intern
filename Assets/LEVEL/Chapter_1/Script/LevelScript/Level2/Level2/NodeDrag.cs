using UnityEngine;

public class NodeDrag : MonoBehaviour
{
    private Camera cam;
    private Vector3 offset;

    [Header("Area Batas (World Coordinates)")]
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = -3f;
    public float maxY = 3f;

    void Start()
    {
        cam = Camera.main;
    }

    void OnMouseDown()
    {
        offset = transform.position - GetMousePos();
    }

    void OnMouseDrag()
    {
        Vector3 targetPos = GetMousePos() + offset;

        // 🔒 Batasi posisi agar tidak keluar area
        targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
        targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

        transform.position = targetPos;
    }

    Vector3 GetMousePos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f; // sesuaikan dengan jarak kamera ke objek
        return cam.ScreenToWorldPoint(mousePos);
    }

    // Debug area batas di Scene View (biar kelihatan)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, 0f);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 0f);
        Gizmos.DrawWireCube(center, size);
    }
}
