using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeStartLevel : MonoBehaviour
{
    [SerializeField] private Image fadeImage;   // drag UI Image hitam
    [SerializeField] private float fadeDuration = 1f;

    private void OnEnable()
    {
        if (fadeImage == null) fadeImage = GetComponent<Image>();
        StartCoroutine(FadeOutAndDisable());
    }

    private IEnumerator FadeOutAndDisable()
    {
        Color c = fadeImage.color;
        c.a = 1f; // mulai full
        fadeImage.color = c;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        // pastiin bener-bener 0
        c.a = 0f;
        fadeImage.color = c;

        // matiin gameObject biar ga ganggu
        gameObject.SetActive(false);
    }
}
