using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class ItemInteract : MonoBehaviour
{
    [Header("UI")]
    public GameObject promptUI;      // "Tekan E untuk membaca"
    public CanvasGroup textPanel;    // Panel teks (pakai CanvasGroup)
    public TextMeshProUGUI displayText;

    [Header("Localized Text")]
    public LocalizedString localizedTextToShow; // ✅ Localized string
    private string cachedText;

    [Header("Typing Settings")]
    public float typingSpeed = 0.05f;

    private bool playerInRange = false;
    private bool isTextOpen = false;
    private Coroutine typingCoroutine;

    [Header("Hide Object")]
    public CanvasGroup hotbarUI;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;

    void Start()
    {
        promptUI.SetActive(false);
        textPanel.alpha = 0;
        textPanel.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!playerInRange) return;

        // 🔹 Tekan E atau klik kiri
        if ((Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)) && !isTextOpen)
        {
            ShowText();
        }
       
    }

    void ShowText()
    {
        isTextOpen = true;

        // Hotbar fade out
        StartCoroutine(FadeCanvas(hotbarUI, 1, 0));

        ItemCollectorManager.Instance.MarkAsInteracted(gameObject);

        // Text panel fade in
        textPanel.gameObject.SetActive(true);
        StartCoroutine(FadeCanvas(textPanel, 0, 1));

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        // ✅ LOCALIZE: ambil teks terjemahan dulu sebelum dipakai
        var op = localizedTextToShow.GetLocalizedStringAsync();
        op.Completed += (result) =>
        {
            cachedText = result.Result;
            typingCoroutine = StartCoroutine(TypeText(cachedText));
        };
    }

    public void CloseText()
    {
        if (!isTextOpen) return;

        isTextOpen = false;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        // Text panel fade out
        StartCoroutine(FadeCanvas(textPanel, 1, 0, () =>
        {
            textPanel.gameObject.SetActive(false);
            displayText.text = "";
        }));

        // Hotbar fade in
        hotbarUI.gameObject.SetActive(true);
        StartCoroutine(FadeCanvas(hotbarUI, 0, 1));
    }

    IEnumerator TypeText(string text)
    {
        displayText.text = "";
        foreach (char c in text)
        {
            displayText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    IEnumerator FadeCanvas(CanvasGroup cg, float from, float to, System.Action onComplete = null)
    {
        float t = 0;
        cg.alpha = from;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }

        cg.alpha = to;
        onComplete?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            promptUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            promptUI.SetActive(false);
            CloseText();
        }
    }
}
