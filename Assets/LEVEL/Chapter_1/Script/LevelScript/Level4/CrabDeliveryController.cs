using UnityEngine;
using System.Collections;

public class CrabDeliveryController : MonoBehaviour
{
    public Transform startPoint;   // posisi kepiting sembunyi
    public Transform exitPoint;    // tempat dia keluar lubang
    public Transform farPoint;     // target x + 5
    public GameObject itemPrefab;
    public float moveSpeed = 2f;
    public GameObject CrabDelivery;
    public GameObject Liontin;

    [Header("Delays")]
    public float delayBeforeScale = 0.3f;
    public float delayAfterScale = 0.3f;
    private bool hasStarted = false;

    public CrabHoleCameraFocus cameraFocus;  // atau manager kamera kamu




    private void Start()
    {
        // sembunyikan di awal
        transform.position = startPoint.position;
        gameObject.SetActive(false);

        // tunggu event dari CrabManager
        CrabManager.Instance.OnAllCrabsEntered += BeginSequence;

        if (CrabDelivery != null)
        {
            CrabDelivery.SetActive(false);
            CrabDelivery.transform.localScale = Vector3.zero;
        }
    }

    void BeginSequence()
    {
        if (hasStarted) return; // cegah double-trigger
        hasStarted = true;

        gameObject.SetActive(true);
        StartCoroutine(DeliverySequence());
    }


    IEnumerator DeliverySequence()
    {
        CrabDelivery.SetActive(true);

        // Delay sebelum scale-in
        yield return new WaitForSeconds(delayBeforeScale);

        // SCALE IN sekali saja
        yield return StartCoroutine(ScaleIn(CrabDelivery.transform, 0.3f, 0.25f));

        // Delay setelah scale-in
        yield return new WaitForSeconds(delayAfterScale);

        // 1. Keluar dari lubang (start → exit)
        yield return MoveTo(exitPoint.position);

        // 2. Jalan ke depan (exit → far)
        yield return MoveTo(farPoint.position);

        // 3. Drop item
        Instantiate(itemPrefab, transform.position, Quaternion.identity);
        Liontin.SetActive(false);
        yield return new WaitForSeconds(0.3f);

        // 4. Balik ke lubang (far → exit)
        yield return MoveTo(exitPoint.position);

        // 5. Scale-out sebelum menghilang
        yield return StartCoroutine(ScaleOut(CrabDelivery.transform, 0.25f));

        // 6. Hapus object CrabDelivery
        Destroy(CrabDelivery);

        // 7. Kamera kembali ke kamera utama
        if (cameraFocus != null)
        {
            cameraFocus.ReturnToMainCamera();
        }
    }




    IEnumerator ScaleIn(Transform obj, float targetScale, float duration)
    {
        obj.localScale = Vector3.zero;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;

            // Lerp scale
            obj.localScale = Vector3.Lerp(Vector3.zero, new Vector3(targetScale, targetScale, targetScale), t);

            yield return null;
        }

        obj.localScale = new Vector3(targetScale, targetScale, targetScale);
    }

    IEnumerator ScaleOut(Transform obj, float duration)
    {
        Vector3 startScale = obj.localScale;
        Vector3 endScale = Vector3.zero;

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;

            obj.localScale = Vector3.Lerp(startScale, endScale, t);

            yield return null;
        }

        obj.localScale = Vector3.zero;
    }


    IEnumerator MoveTo(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }
    }
    public void BeginSequenceFromCamera()
    {
        BeginSequence(); // panggil sequence utama
    }

}
