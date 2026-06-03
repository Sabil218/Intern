using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class FadeIn : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 2f;
    public float startDelay = 0f;

    public Action onFadeComplete; // 🔔 event untuk notifikasi selesai fade

    void Start()
    {
        StartCoroutine(FadeFromBlack());
    }

    IEnumerator FadeFromBlack()
    {
        // Tunggu delay
        if (startDelay > 0)
            yield return new WaitForSeconds(startDelay);

        Color c = fadeImage.color;
        for (float t = fadeDuration; t >= 0; t -= Time.deltaTime)
        {
            c.a = t / fadeDuration;
            fadeImage.color = c;
            yield return null;
        }

        fadeImage.gameObject.SetActive(false);

        // 🔔 Kasih tahu listener kalau fade selesai
        onFadeComplete?.Invoke();
    }
}
