using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class UIDragStone : MonoBehaviour
{
    [Header("Drag Settings")]
    public float followSpeed = 20f;
    public float maxVelocity = 15f;

    private Rigidbody2D rb;
    private Camera cam;

    private bool isDragging = false;
    private Vector3 offset;

    private float originalGravity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
        originalGravity = rb.gravityScale;
    }

    void OnMouseDown()
    {
        isDragging = true;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mouseWorld.x, mouseWorld.y, transform.position.z);

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 targetPos = new Vector2(mouseWorld.x, mouseWorld.y) + (Vector2)offset;

        Vector2 newVelocity = (targetPos - rb.position) * followSpeed;

        newVelocity = Vector2.ClampMagnitude(newVelocity, maxVelocity);

        rb.linearVelocity = newVelocity;
    }

    void OnMouseUp()
    {
        isDragging = false;

        rb.gravityScale = originalGravity;
    }
}