using UnityEngine;
using Cinemachine;

public class FreeMoveZone : MonoBehaviour
{
    [Header("🎥 Camera Settings")]
    public CinemachineVirtualCamera mainVCam;
    public float targetZoom = 2.5f;
    public float zoomSpeed = 2f;

    private float defaultZoom;
    private Transform defaultFollowTarget;
    private bool isZoomingIn = false;

    private void Start()
    {
        if (mainVCam != null)
        {
            defaultZoom = mainVCam.m_Lens.OrthographicSize;
            defaultFollowTarget = mainVCam.Follow;
        }
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            PlayerMove player = collision.GetComponent<PlayerMove>();
            if (player != null)
            {
                Debug.Log("Masuk FreeMoveZone");
                player.isInFreeMoveZone = true;
                player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                player.GetComponent<Rigidbody2D>().gravityScale = 0;

                // Kamera tetap follow player tapi ubah zoom
                if (mainVCam != null)
                {
                    mainVCam.Follow = player.transform;
                    StopAllCoroutines();
                    StartCoroutine(SmoothZoom(mainVCam, targetZoom));
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMove player = collision.GetComponent<PlayerMove>();
            if (player != null)
            {
                Debug.Log("Keluar FreeMoveZone");
                player.isInFreeMoveZone = false;

                // Reset zoom ke default
                if (mainVCam != null)
                {
                    StopAllCoroutines();
                    StartCoroutine(SmoothZoom(mainVCam, defaultZoom));
                    mainVCam.Follow = defaultFollowTarget;
                }

                // ❌ TIDAK ADA ForceDeactivate lagi
                // Aman, climbing tidak akan mati
            }
        }
    }


    private System.Collections.IEnumerator SmoothZoom(CinemachineVirtualCamera cam, float targetSize)
    {
        float startSize = cam.m_Lens.OrthographicSize;
        float t = 0f;

        while (Mathf.Abs(cam.m_Lens.OrthographicSize - targetSize) > 0.01f)
        {
            t += Time.deltaTime * zoomSpeed;
            cam.m_Lens.OrthographicSize = Mathf.Lerp(startSize, targetSize, t);
            yield return null;
        }

        cam.m_Lens.OrthographicSize = targetSize;
    }
}
