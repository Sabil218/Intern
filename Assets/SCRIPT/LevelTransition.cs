using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LevelTransition : MonoBehaviour
{
    [Header("Fade Settings")]
    public CanvasGroup fadePanel;
    public float fadeInDuration = 1f;
    public float holdDuration = 0.5f;
    public float fadeOutDuration = 1f;

    [Header("Player Switch")]
    public GameObject playerOld;
    public GameObject playerNew;

    [Header("Cinemachine Cameras")]
    public GameObject vcamOld;
    public GameObject vcamNew;

    private bool triggerNow = false;
    private bool isTransitioning = false;

    [Header("Reverse Mode")]
    public bool reverse = false;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("MASUK TRIGGER: " + gameObject.name);
            triggerNow = true;
            reverse = false;
            Debug.Log("TRIGGER ENTER BY: " + other.name);
        }
    }


    void Update()
    {
        if (triggerNow && !isTransitioning)
        {
            StartCoroutine(DoTransition());
        }
    }

    IEnumerator DoTransition()
    {
        isTransitioning = true;

        // HIDUPKAN DULU
        fadePanel.gameObject.SetActive(true);
        fadePanel.alpha = 0f;

        // Fade IN
        yield return StartCoroutine(Fade(0f, 1f, fadeInDuration));

        // Switch Player & Camera
        if (!reverse)
        {
            playerOld.SetActive(false);
            playerNew.SetActive(true);

            var oldCam = vcamOld.GetComponent<Cinemachine.CinemachineVirtualCamera>();
            var newCam = vcamNew.GetComponent<Cinemachine.CinemachineVirtualCamera>();

            oldCam.Priority = 1;
            newCam.Priority = 20;
        }
        else
        {
            playerOld.SetActive(true);
            playerNew.SetActive(false);

            var oldCam = vcamOld.GetComponent<Cinemachine.CinemachineVirtualCamera>();
            var newCam = vcamNew.GetComponent<Cinemachine.CinemachineVirtualCamera>();

            oldCam.Priority = 20;
            newCam.Priority = 1;
        }

        yield return new WaitForSeconds(holdDuration);

        // Fade OUT
        yield return StartCoroutine(Fade(1f, 0f, fadeOutDuration));

        fadePanel.gameObject.SetActive(false); // BALIK FALSE
        isTransitioning = false;
        triggerNow = false;
    }




    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            fadePanel.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
    }

    // Dipanggil dari ItemInfoPanel ketika panel ditutup
    public void StartReverseTransition()
    {
        if (!isTransitioning)
        {
            reverse = true;
            triggerNow = true;
        }
    }
}