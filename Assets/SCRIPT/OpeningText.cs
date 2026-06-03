using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Localization;

public class OpeningText : MonoBehaviour
{
    [Header("Text Settings")]
    public TextMeshProUGUI textUI;
    public float textStartDelay = 2f;
    public float textFadeInDuration = 2f;
    public float textDisplayTime = 3f;
    public float textFadeOutDuration = 2f;

    [Header("Typing Animation")]
    public LocalizedString localizedText;
    public float typingSpeed = 0.05f;

    [Header("Image Settings")]
    public Image imageUI;
    public float imageStartDelay = 0f;
    public float imageFadeInDuration = 2f;
    public float imageDisplayTime = 3f;
    public float imageFadeOutDuration = 2f;

    [Header("References")]
    public CameraPan cameraPan;

    private string currentText;
    private Coroutine activeTextRoutine;

    void OnEnable()
    {
        localizedText.StringChanged += OnStringChanged;
    }

    void OnDisable()
    {
        localizedText.StringChanged -= OnStringChanged;
    }

    void Start()
    {
        if (textUI != null) activeTextRoutine = StartCoroutine(FadeText());
        if (imageUI != null) StartCoroutine(FadeImage());
    }

    void OnStringChanged(string value)
    {
        currentText = value;

        if (textUI != null)
        {
            // kalau sedang ngetik teks, biarkan coroutine jalan
            // cukup ubah isi teks yang sedang tampil secara langsung
            textUI.text = value;
        }
    }


    IEnumerator FadeText()
    {
        var op = localizedText.GetLocalizedStringAsync();
        yield return op;
        currentText = op.Result ?? "";

        Color c = textUI.color;
        c.a = 0f;
        textUI.color = c;

        yield return new WaitForSeconds(textStartDelay);

        // Fade in
        for (float t = 0; t <= textFadeInDuration; t += Time.deltaTime)
        {
            c.a = Mathf.Clamp01(t / textFadeInDuration);
            textUI.color = c;
            yield return null;
        }
        c.a = 1f;
        textUI.color = c;

        // Ketik teks
        yield return StartCoroutine(TypeText(currentText));

        if (cameraPan != null)
            cameraPan.StartPan();

        yield return new WaitForSeconds(textDisplayTime);

        // Fade out
        for (float t = 0; t <= textFadeOutDuration; t += Time.deltaTime)
        {
            c.a = Mathf.Clamp01(1f - (t / textFadeOutDuration));
            textUI.color = c;
            yield return null;
        }
        c.a = 0f;
        textUI.color = c;
    }

    IEnumerator TypeText(string text)
    {
        textUI.text = "";
        foreach (char c in text)
        {
            textUI.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    IEnumerator FadeImage()
    {
        Color c = imageUI.color;
        c.a = 0f;
        imageUI.color = c;

        yield return new WaitForSeconds(imageStartDelay);

        // Fade in
        for (float t = 0; t <= imageFadeInDuration; t += Time.deltaTime)
        {
            c.a = Mathf.Clamp01(t / imageFadeInDuration);
            imageUI.color = c;
            yield return null;
        }
        c.a = 1f;
        imageUI.color = c;

        yield return new WaitForSeconds(imageDisplayTime);

        // Fade out
        for (float t = 0; t <= imageFadeOutDuration; t += Time.deltaTime)
        {
            c.a = Mathf.Clamp01(1f - (t / imageFadeOutDuration));
            imageUI.color = c;
            yield return null;
        }
        c.a = 0f;
        imageUI.color = c;
    }

    private bool isSkipped = false;

    public void SkipOpening()
    {
        if (isSkipped) return; // cegah double skip
        isSkipped = true;

        StopAllCoroutines(); // stop semua animasi fade & typing

        // Sembunyikan teks dan gambar langsung
        if (textUI != null)
        {
            Color c = textUI.color;
            c.a = 0f;
            textUI.color = c;
        }

        if (imageUI != null)
        {
            Color c = imageUI.color;
            c.a = 0f;
            imageUI.color = c;
        }

        // Langsung loncat ke akhir camera pan
        if (cameraPan != null)
            cameraPan.SkipToEnd();

        Debug.Log("Opening skipped — semua UI disembunyikan & langsung ke akhir camera pan.");
    }



}
