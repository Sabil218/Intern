using UnityEngine;

public class CameraBoundary : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    private Vector2 minBounds;
    private Vector2 maxBounds;
    private float camHalfWidth;
    private float camHalfHeight;

    void Start()
    {
        Camera cam = Camera.main;
        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;

        // Ambil bounds dari BoxCollider2D
        //BoxCollider2D bounds = GameObject.Find("CameraBounds").GetComponent<BoxCollider2D>();
        //minBounds = bounds.bounds.min;
        //maxBounds = bounds.bounds.max;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        // Hitung clamp dengan ukuran kamera
        float clampedX = Mathf.Clamp(desiredPosition.x, minBounds.x + camHalfWidth, maxBounds.x - camHalfWidth);
        float clampedY = Mathf.Clamp(desiredPosition.y, minBounds.y + camHalfHeight, maxBounds.y - camHalfHeight);

        Vector3 clampedPosition = new Vector3(clampedX, clampedY, desiredPosition.z);

        transform.position = Vector3.Lerp(transform.position, clampedPosition, smoothSpeed);
    }
}
