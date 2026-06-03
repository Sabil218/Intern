using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class HoldToSkip : MonoBehaviour
{
    public KeyCode skipKey = KeyCode.F;
    public float holdDuration = 2f;

    public TextMeshProUGUI skipText;
    public Image progressBar;
    public CameraPan cameraPan;

    [Header("Fade Settings")]
    public CanvasGroup skipCanvasGroup;   // Taruh CanvasGroup sini
    public float fadeDuration = 1f;

    private float holdTimer = 0f;
    private bool hasSkipped = false;

    void Update()
    {
        if (hasSkipped) return;

        // Tekan & tahan tombol skip
        if (Input.GetKey(skipKey))
        {
            holdTimer += Time.deltaTime;
            if (progressBar != null)
                progressBar.fillAmount = holdTimer / holdDuration;

            if (holdTimer >= holdDuration)
                SkipStory();
        }
        else if (Input.GetKeyUp(skipKey))
        {
            holdTimer = 0f;
            if (progressBar != null)
                progressBar.fillAmount = 0f;
        }

        // Tekan E untuk langsung skip
        if (Input.GetKeyDown(KeyCode.E))
            SkipStory();
    }

    public void SkipStory()
    {
        hasSkipped = true;

        if (cameraPan != null)
            cameraPan.SkipToEnd();

        StartCoroutine(FadeAndDisable());
    }

    //  Dipanggil dari CameraPan kalau story selesai TANPA skip
    public IEnumerator FadeAndDisable()
    {
        if (skipCanvasGroup == null)
        {
            gameObject.SetActive(false);
            yield break;
        }

        float startAlpha = skipCanvasGroup.alpha;
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            skipCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t / fadeDuration);
            yield return null;
        }

        skipCanvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}
