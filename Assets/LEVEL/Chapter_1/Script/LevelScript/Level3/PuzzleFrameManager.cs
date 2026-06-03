using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Cinemachine;

public class PuzzleFrameManager : MonoBehaviour
{
    public static PuzzleFrameManager Instance;

    [Header("📜 Panel Puzzle")]
    public GameObject puzzlePanel;

    [Header("✨ Efek Glow")]
    public Image[] glowImages;
    public float fadeDuration = 0.8f;
    public float delayBetweenGlows = 1f;
    public float glowDelayAfterAll = 2f;

    [Header("🎥 Cinemachine Virtual Cameras")]
    public CinemachineVirtualCamera vcamPuzzle;
    public CinemachineVirtualCamera vcamMemory;

    [Header("🌑 Fade Settings")]
    public Image screenFade;
    public float screenFadeInDuration = 0.8f;
    public float screenFadeOutDuration = 0.8f;
    public float returnDelay = 3f;
    public float fadeDelay = 1f;

    [Header("🧍 Player")]
    public PlayerMove player;

    [Header("⛵ Boat Visual")]
    public SpriteRenderer boatRenderer;
    public Sprite brokenBoatSprite;
    public Sprite fixedBoatSprite;

    private bool isTransitionActive = false;
    public bool IsTransitionActive => isTransitionActive;

    private bool hasReturned = false;
    private PointClickControllerPointClick pointClickController;

    void Awake()
    {
        Instance = this;

        // ⛵ Set boat awal rusak
        if (boatRenderer != null && brokenBoatSprite != null)
            boatRenderer.sprite = brokenBoatSprite;

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        foreach (var img in glowImages)
        {
            if (img != null)
                img.gameObject.SetActive(false);
        }

        if (screenFade != null)
            screenFade.gameObject.SetActive(false);

        // Pastikan ada CanvasGroup
        if (screenFade != null)
        {
            CanvasGroup cg = screenFade.GetComponent<CanvasGroup>();

            if (cg == null)
                cg = screenFade.gameObject.AddComponent<CanvasGroup>();

            cg.alpha = 0f;
        }

        if (vcamPuzzle != null)
            vcamPuzzle.Priority = 10;

        if (vcamMemory != null)
            vcamMemory.Priority = 0;
    }

    void Start()
    {
        pointClickController = FindObjectOfType<PointClickControllerPointClick>();
    }

    public void OpenPuzzle()
    {
        if (puzzlePanel != null)
        {
            puzzlePanel.SetActive(true);
            Time.timeScale = 0f;
        }

        if (pointClickController != null)
            pointClickController.enabled = false;
    }

    public void ClosePuzzle()
    {
        if (puzzlePanel != null)
        {
            puzzlePanel.SetActive(false);
            Time.timeScale = 1f;
        }

        if (pointClickController != null)
            pointClickController.enabled = true;
    }

    public void CheckCompletion()
    {
        PuzzleSlotUI[] slots = puzzlePanel.GetComponentsInChildren<PuzzleSlotUI>();

        foreach (var slot in slots)
        {
            if (!slot.isFilled)
                return;
        }

        Debug.Log("🧩 Puzzle complete! Playing transition...");
        StartCoroutine(PlayGlowEffect());
    }

    private IEnumerator PlayGlowEffect()
    {
        isTransitionActive = true;

        if (pointClickController != null)
            pointClickController.enabled = false;

        foreach (var img in glowImages)
        {
            if (img == null)
                continue;

            img.gameObject.SetActive(true);

            CanvasGroup cg =
                img.GetComponent<CanvasGroup>() ??
                img.gameObject.AddComponent<CanvasGroup>();

            cg.alpha = 0f;

            float t = 0f;

            while (t < fadeDuration)
            {
                cg.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            cg.alpha = 1f;

            yield return new WaitForSecondsRealtime(delayBetweenGlows);
        }

        yield return new WaitForSecondsRealtime(glowDelayAfterAll);

        yield return StartCoroutine(
            FadeWithDelay(
                screenFadeInDuration,
                fadeDelay,
                screenFadeOutDuration,
                () =>
                {
                    if (puzzlePanel != null)
                    {
                        Debug.Log("🧩 Menutup panel puzzle...");
                        puzzlePanel.SetActive(false);
                        Time.timeScale = 1f;
                    }

                    Debug.Log("🎥 Switching to MEMORY camera...");

                    if (vcamPuzzle != null)
                        vcamPuzzle.Priority = 0;

                    if (vcamMemory != null)
                        vcamMemory.Priority = 100;
                }
            )
        );

        Debug.Log("✅ Camera switched to MEMORY.");

        StartCoroutine(ReturnToPuzzleCameraAfter(returnDelay));
    }

    private IEnumerator ReturnToPuzzleCameraAfter(float delay)
    {
        if (hasReturned)
            yield break;

        hasReturned = true;

        yield return new WaitForSecondsRealtime(delay);

        yield return StartCoroutine(
            FadeWithDelay(
                screenFadeInDuration,
                fadeDelay,
                screenFadeOutDuration,
                () =>
                {
                    Debug.Log("🔁 Returning to PUZZLE camera...");

                    if (vcamPuzzle != null)
                        vcamPuzzle.Priority = 20;

                    if (vcamMemory != null)
                        vcamMemory.Priority = 0;

                    // ⛵ Ganti boat jadi utuh
                    if (boatRenderer != null && fixedBoatSprite != null)
                    {
                        boatRenderer.sprite = fixedBoatSprite;
                    }

                    // 🔓 Unfreeze player
                    if (player != null)
                        player.UnfreezePlayer();

                    // 🔥 Reset interaksi puzzle
                    PuzzleFrameInteract interact =
                        FindObjectOfType<PuzzleFrameInteract>();

                    if (interact != null)
                        interact.ForceFinishPuzzle();

                    isTransitionActive = false;
                }
            )
        );

        Debug.Log("✅ Returned to PUZZLE camera.");

        if (pointClickController != null)
            pointClickController.enabled = true;

        if (player != null)
            player.UnfreezePlayer();

        isTransitionActive = false;
    }

    public IEnumerator FadeWithDelay(
        float fadeInDuration,
        float holdDuration,
        float fadeOutDuration,
        System.Action onMiddle = null
    )
    {
        if (screenFade == null)
            yield break;

        screenFade.gameObject.SetActive(true);

        yield return StartCoroutine(FadeToBlack(fadeInDuration));

        onMiddle?.Invoke();

        yield return new WaitForSecondsRealtime(holdDuration);

        yield return StartCoroutine(FadeFromBlack(fadeOutDuration));

        screenFade.gameObject.SetActive(false);
    }

    private IEnumerator FadeToBlack(float duration)
    {
        if (screenFade == null)
            yield break;

        CanvasGroup cg = screenFade.GetComponent<CanvasGroup>();

        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;

            cg.alpha = Mathf.Lerp(0f, 1f, t / duration);

            yield return null;
        }

        cg.alpha = 1f;
    }

    private IEnumerator FadeFromBlack(float duration)
    {
        if (screenFade == null)
            yield break;

        CanvasGroup cg = screenFade.GetComponent<CanvasGroup>();

        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;

            cg.alpha = Mathf.Lerp(1f, 0f, t / duration);

            yield return null;
        }

        cg.alpha = 0f;

        if (LevelProgressManager.Instance != null)
            LevelProgressManager.Instance.MarkLevelComplete(3);
    }

    public void ResetReturnFlag()
    {
        hasReturned = false;
    }
}