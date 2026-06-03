using UnityEngine;

public class Clouds : MonoBehaviour
{
    [Header("Parallax Settings")]
    public float parallaxFactor = 0.5f;

    [Header("Cloud Float Settings")]
    public float floatStrength = 1.0f;   // speed sinus
    public float floatDistance = 0.5f;   // amplitude

    [Header("Cloud Move Settings")]
    public float moveSpeed = 2.0f;

    [Header("Cloud Loop Settings")]
    public float loopX;            // titik X tempat awan di-teleport kembali (kanan)
    public float destroyX;         // titik X batas kiri tempat awan hilang sebelum di-loop
    public Transform spawnPoint;   // titik respawn/loop (biasanya paling kanan)

    private Vector3 startPosition;
    private ParallaxCamera cam;

    private void Awake()
    {
        if (Camera.main != null)
            cam = Camera.main.GetComponent<ParallaxCamera>();
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void OnEnable()
    {
        if (cam == null && Camera.main != null)
            cam = Camera.main.GetComponent<ParallaxCamera>();

        if (cam != null)
            cam.onCameraTranslate += Move;
    }

    private void OnDisable()
    {
        if (cam != null)
            cam.onCameraTranslate -= Move;
    }

    private void Update()
    {
        // === Floating motion (naik-turun) ===
        float newY = startPosition.y + Mathf.Sin(Time.time * floatStrength) * floatDistance;

        // === Horizontal movement ke kiri ===
        Vector3 pos = transform.position;
        pos.y = newY;
        pos += Vector3.left * moveSpeed * Time.deltaTime;
        transform.position = pos;

        // === Loop balik ke kanan ===
        if (transform.position.x < destroyX)
        {
            // Teleport ke kanan (loop)
            float newX = spawnPoint != null ? spawnPoint.position.x : loopX;
            transform.position = new Vector3(newX, pos.y, pos.z);
        }
    }

    // Parallax movement dari kamera
    public void Move(float delta)
    {
        Vector3 newPos = transform.localPosition;
        newPos.x -= delta * parallaxFactor;
        transform.localPosition = newPos;
    }
}
