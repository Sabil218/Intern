using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;

public class KerangPuzzle : MonoBehaviour
{
    [Header("UI References")]
    public GameObject promptUI;
    public GameObject panelPuzzle;
    public CanvasGroup panelCanvasGroup;
    public Button closeButton;

    [Header("Camera References")]
    public CinemachineVirtualCamera playerVCam;
    public CinemachineVirtualCamera kerangVCam;

    [Header("Kerang Settings")]
    public Transform kerangTarget;
    public SpriteRenderer kerangRenderer; // kerang tertutup (asli)
    [Header("Opened Kerang Object")]
    public GameObject openedKerangObject; // 🔥 drag prefab / object kerang terbuka
    [Header("Kerang Scale Settings")]
    public Vector3 closedKerangScale = new Vector3(0.1498862f, 0.1498862f, 1f);
    public Vector3 openedKerangScale = new Vector3(0.1498862f, 0.1498862f, 1f);

    [Header("Cutscene Timing")]
    public float fadeDuration = 0.6f;
    public float waitBeforeKerang = 0.5f;
    public float kerangViewTime = 2f;
    public float kerangOpenDelay = 1f;
    public float backToPlayerDelay = 1f;

    [Header("Kepiting Settings")]
    public GameObject kepitingObject;
    public Vector3 kepitingSpawnOffset;
    public float kepitingSpawnDelay = 0.2f;

    private bool playerInRange = false;
    private bool isKerangOpened = false; // 🔥 tambah flag untuk disable interaksi
    private PlayerMove playerMovement;

    public System.Action OnPuzzleClosed;

    void Start()
    {
        if (promptUI != null) promptUI.SetActive(false);
        if (panelPuzzle != null) panelPuzzle.SetActive(false);
        if (openedKerangObject != null) openedKerangObject.SetActive(false); // 🔥 pastikan tertutup di awal

        if (closeButton != null)
            closeButton.onClick.AddListener(() => ClosePuzzleSmooth(fadeDuration));

        if (playerVCam != null) playerVCam.Priority = 10;
        if (kerangVCam != null) kerangVCam.Priority = 0;
    }

    void Update()
    {
        if (!playerInRange) return;

        //kalau panel aktif, maka tombol E Menutup
        if (panelPuzzle.activeSelf)
        {
            
            if (Input.GetKeyDown(KeyCode.E))
            {
                ClosePuzzleSmooth(fadeDuration);
            }
            return;
        }

        if(!isKerangOpened && Input.GetKeyDown(KeyCode.E))
        {
            ShowPuzzle();
        }
        
    }

    void ShowPuzzle()
    {
        if (panelPuzzle != null)
            panelPuzzle.SetActive(true);

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
            StartCoroutine(FadeInCoroutine(fadeDuration));
        }

        if (promptUI != null)
            promptUI.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = false;
    }

    private IEnumerator FadeInCoroutine(float duration)
    {
        float time = 0f;
        float startAlpha = panelCanvasGroup.alpha;

        while (time < duration)
        {
            time += Time.deltaTime;
            panelCanvasGroup.alpha = Mathf.Lerp(startAlpha, 1f, time / duration);
            yield return null;
        }

        panelCanvasGroup.alpha = 1f;
    }

    public void EnablePlayer()
    {
        if (playerMovement != null)
            playerMovement.enabled = true;
    }

    public void DisablePlayer()
    {
        if (playerMovement != null)
            playerMovement.enabled = false;
    }

    public void ClosePuzzleSmooth(float fadeDuration = 0.6f)
    {
        if (panelPuzzle != null && panelCanvasGroup != null)
            StartCoroutine(FadeOutCoroutine(fadeDuration));
    }

    private IEnumerator FadeOutCoroutine(float duration)
    {
        float startAlpha = panelCanvasGroup.alpha;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            panelCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, time / duration);
            yield return null;
        }

        panelCanvasGroup.alpha = 0f;
        panelPuzzle.SetActive(false);
        EnablePlayer();

        OnPuzzleClosed?.Invoke();
    }

    public void ClosePuzzle()
    {
        if (panelCanvasGroup != null)
            panelCanvasGroup.alpha = 0f;

        if (panelPuzzle != null)
            panelPuzzle.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;
    }

    public void PlayKerangSequence()
    {
        StartCoroutine(KerangCutsceneRoutine());
    }

    private IEnumerator KerangCutsceneRoutine()
{
    yield return new WaitForSeconds(waitBeforeKerang);

    // 🎥 Pindah ke kamera kerang
    if (kerangVCam != null) kerangVCam.Priority = 20;
    if (playerVCam != null) playerVCam.Priority = 0;

        // 🔥 Player fade OUT (hilang) + freeze
        if (playerMovement != null)
        {
            playerMovement.GetComponent<PlayerMove>().FreezePlayer();
            playerMovement.GetComponent<PlayerMove>().Fade(1f, 0f, 1f); // fade out
        }


        yield return new WaitForSeconds(kerangOpenDelay);

    // 🔽 ANIMASI: kerang lama mengecil (tapi tetap aktif)
    if (kerangRenderer != null)
        yield return StartCoroutine(ScaleDown(kerangRenderer.transform, 0.4f));

    // 🐚 Biarkan kerang lama tetap aktif tapi scale = 0
    if (kerangRenderer != null)
        kerangRenderer.transform.localScale = Vector3.zero;

    // 🔥 Tampilkan kerang terbuka
    if (openedKerangObject != null)
        openedKerangObject.SetActive(true);

    // 🔼 ANIMASI: kerang terbuka membesar
    if (openedKerangObject != null)
        yield return StartCoroutine(ScaleUp(openedKerangObject.transform, 0.4f));

    // 🦀 Spawn kepiting setelah kerang terbuka
    yield return new WaitForSeconds(kepitingSpawnDelay);
    if (kepitingObject != null)
    {
        kepitingObject.transform.position = openedKerangObject.transform.position + kepitingSpawnOffset;
        kepitingObject.SetActive(true);

        Kepiting kepitingScript = kepitingObject.GetComponent<Kepiting>();
        if (kepitingScript != null)
            kepitingScript.MoveLeft();

        Debug.Log("🦀 Kepiting keluar dari kerang dan mulai jalan!");
    }

    yield return new WaitForSeconds(kerangViewTime);
    yield return new WaitForSeconds(backToPlayerDelay);

    // 🎥 Balik ke kamera player
    if (playerVCam != null) playerVCam.Priority = 20;
    if (kerangVCam != null) kerangVCam.Priority = 0;

        if (playerMovement != null)
        {
            playerMovement.GetComponent<PlayerMove>().Fade(0f, 1f, 1f);
            playerMovement.GetComponent<PlayerMove>().UnfreezePlayer();
        }


        // 🚫 Disable interaksi
        isKerangOpened = true;

    // Sembunyikan prompt biar gak bisa di-E lagi
    if (promptUI != null)
        promptUI.SetActive(false);

        LevelProgressManager.Instance.MarkLevelComplete(1);

    }


    private IEnumerator ScaleDown(Transform target, float duration)
    {
        Vector3 startScale = closedKerangScale;
        Vector3 endScale = Vector3.zero;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            target.localScale = Vector3.Lerp(startScale, endScale, time / duration);
            yield return null;
        }

        target.localScale = endScale;
    }

    private IEnumerator ScaleUp(Transform target, float duration)
    {
        Vector3 startScale = Vector3.zero;
        Vector3 endScale = openedKerangScale;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            target.localScale = Vector3.Lerp(startScale, endScale, time / duration);
            yield return null;
        }

        target.localScale = endScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isKerangOpened) return; // 🔥 tidak bisa interaksi lagi

        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptUI != null)
                promptUI.SetActive(true);

            playerMovement = other.GetComponent<PlayerMove>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptUI != null)
                promptUI.SetActive(false);

            if (panelPuzzle != null)
                panelPuzzle.SetActive(false);

            if (playerMovement != null)
                playerMovement.enabled = true;
        }
    }
}
