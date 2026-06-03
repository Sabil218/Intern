using UnityEngine;

public class MenuParallax : MonoBehaviour
{
    public float offsetMultiplier = 1f;
    public float smoothTime = .3f;

    private Vector2 startPosition;
    private Vector3 velocity;
    private bool useGyro = false;
    private Gyroscope gyro;

    private void Start()
    {
        startPosition = transform.position;

        // Cek apakah perangkat mendukung gyroscope
        if (SystemInfo.supportsGyroscope)
        {
            gyro = Input.gyro;
            gyro.enabled = true;
            useGyro = true;
        }
    }

    private void Update()
    {
        Vector2 offset = Vector2.zero;

        if (useGyro)
        {
            // Gunakan rotasi dari gyro (hanya sumbu X dan Y)
            offset = new Vector2(gyro.rotationRateUnbiased.y, -gyro.rotationRateUnbiased.x);
        }
        else
        {
            // Jika tidak ada gyro, gunakan mouse seperti sebelumnya
            offset = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        }

        // Terapkan efek parallax dengan SmoothDamp
        transform.position = Vector3.SmoothDamp(transform.position, startPosition + (offset * offsetMultiplier), ref velocity, smoothTime);
    }
}
