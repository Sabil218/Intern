using UnityEngine;
using Cinemachine;
using System.Collections;
using TMPro;
using UnityEngine.Localization;                 // ✅ Localization
using UnityEngine.Localization.Settings;

public class CameraPan : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineVirtualCamera vcamFollow;   // Kamera player
    public CinemachineVirtualCamera vcamPan;      // Kamera cinematic pan
    public CinemachineVirtualCamera vcamMonolog;  // Kamera monolog/dialog

    [Header("Positions")]
    public Transform startPos;
    public Transform endPos;
    public float panDuration = 5f;

    [Header("Delays")]
    public float delayBeforeText = 1f; // delay sebelum teks mulai muncul
    public float delayMonolog = 2f;    // delay setelah teks selesai

    [Header("UI")]
    public CanvasGroup toolbarUI;
    public CanvasGroup pauseMenu;
    public float fadeDuration = 1f;

    [Header("Dialog")]
    public LocalizedString localizedDialogue;   // ✅ pakai Localization
    private string cachedDialogue;              // hasil translate
    public TextMeshProUGUI dialogTMP;
    public float typingSpeed = 0.05f;           // kecepatan mengetik per karakter
    public CanvasGroup dialogGroup;

    [Header("Fade Out Reference")]
    public GameObject fadeOutObject;
    public bool autoHandleFreeze = true;

    [Header("Player Reference")]
    public PlayerMove playerMove;

    [Header("Skip UI")]
    public HoldToSkip holdToSkip;
    public OpeningText openingText;


    private bool isSkipped = false;


    void Awake()
    {
        vcamFollow.Priority = 0;
        vcamPan.Priority = 20;
        vcamMonolog.Priority = 0;

        vcamPan.Follow = null;
        vcamPan.transform.position = startPos.position;
        vcamPan.transform.rotation = startPos.rotation;

        if (toolbarUI != null) toolbarUI.alpha = 0;
        if (pauseMenu != null) pauseMenu.alpha = 0;

        if (dialogTMP != null) dialogTMP.text = "";

        if (dialogGroup != null) dialogGroup.alpha = 0; // ✅ awalnya invisible


    }

    public void StartPan()
    {
        StartCoroutine(PanAndSwitch());
    }

    IEnumerator PanAndSwitch()
    {
        // 🔒 Freeze player di awal
        if (playerMove != null)
            playerMove.canMove = false;



        Vector3 initialPos = startPos.position;
        Quaternion initialRot = startPos.rotation;

        // Gerakan pan
        for (float t = 0; t < panDuration; t += Time.deltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, t / panDuration);

            Vector3 targetPos = Vector3.Lerp(initialPos, endPos.position, progress);
            targetPos.z = startPos.position.z; // Z tetap

            vcamPan.transform.position = targetPos;
            vcamPan.transform.rotation = Quaternion.Lerp(initialRot, endPos.rotation, progress);

            yield return null;
        }

        // Pastikan posisi akhir bener
        Vector3 finalPos = endPos.position;
        finalPos.z = startPos.position.z;
        vcamPan.transform.position = finalPos;
        vcamPan.transform.rotation = endPos.rotation;

        // Kamera monolog
        vcamMonolog.Priority = 20;
        vcamPan.Priority = 0;

        // Tunggu blend
        yield return new WaitForSeconds(1f);

        // Delay sebelum mulai teks
        yield return new WaitForSeconds(delayBeforeText);

        // Ambil teks dari Localization
        var op = localizedDialogue.GetLocalizedStringAsync();
        yield return op;
        cachedDialogue = op.Result;
        if (string.IsNullOrEmpty(cachedDialogue))
            cachedDialogue = "";

        // Fade in dialog & ketik teks
        if (dialogGroup != null)
            yield return StartCoroutine(FadeCanvasGroup(dialogGroup, 0f, 1f, fadeDuration));
        yield return StartCoroutine(TypeDialog(cachedDialogue));

        // Tahan kamera beberapa detik setelah monolog
        yield return new WaitForSeconds(delayMonolog);

        // Kembali ke kamera player
        vcamFollow.Priority = 20;
        vcamMonolog.Priority = 0;

        yield return new WaitForSeconds(1f);

        // Fade out dialog dulu
        if (dialogGroup != null)
            yield return StartCoroutine(FadeCanvasGroup(dialogGroup, 1f, 0f, fadeDuration));

        // 🔓 Semua UI sudah terlihat → player bisa bergerak
        if (!isSkipped && playerMove != null)
            playerMove.canMove = true;

        // 🔥 Tutup HoldToSkip UI dengan fade out
        if (holdToSkip != null)
            yield return holdToSkip.FadeAndDisable();

        // Fade in toolbar & pause menu
        if (toolbarUI != null)
            yield return StartCoroutine(FadeCanvasGroup(toolbarUI, 0f, 1f, fadeDuration));
        if (pauseMenu != null)
            yield return StartCoroutine(FadeCanvasGroup(pauseMenu, 0f, 1f, fadeDuration));

      

        Debug.Log("CameraPan selesai tanpa skip.");


        // 🔓 Semua UI sudah terlihat → player bisa bergerak
        if (!isSkipped && playerMove != null)
            playerMove.canMove = true;
        Debug.Log("CameraPan selesai tanpa skip.");
    }

    public void SkipToEnd()
    {
        // Beri tanda supaya coroutine tahu kalau udah di-skip
        isSkipped = true;

        // Stop semua coroutine yang sedang jalan
        StopAllCoroutines();

        // Set kamera langsung ke follow
        vcamFollow.Priority = 20;
        vcamPan.Priority = 0;
        vcamMonolog.Priority = 0;

        // Tampilkan semua UI langsung
        if (toolbarUI != null)
            toolbarUI.alpha = 1f;
        if (pauseMenu != null)
            pauseMenu.alpha = 1f;

        // Sembunyikan dialog (kalau ada)
        if (dialogGroup != null)
            dialogGroup.alpha = 0f;

        // 🔕 Tutup Opening Text kalau masih aktif
        if (openingText != null)
            openingText.SkipOpening();


        // Unfreeze player
        if (playerMove != null)
            playerMove.canMove = true;

        Debug.Log("Story skipped — langsung ke bagian akhir CameraPan.");
    }


    IEnumerator TypeDialog(string text)
    {
        if (dialogTMP == null) yield break;

        dialogTMP.text = "";

        foreach (char c in text)
        {
            dialogTMP.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float start, float end, float duration)
    {
        cg.alpha = start;
        cg.gameObject.SetActive(true);

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            cg.alpha = Mathf.Lerp(start, end, t / duration);
            yield return null;
        }

        cg.alpha = end;
    }
}
