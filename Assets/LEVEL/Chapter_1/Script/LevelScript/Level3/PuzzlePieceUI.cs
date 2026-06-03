using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class PuzzlePieceUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas parentCanvas;
    private Vector3 startPosition;
    private Transform parentAfterDrag;

    public string pieceID;

    // daftar global potongan yang sudah ditempatkan
    public static HashSet<string> placedPieces = new HashSet<string>();
    private bool isRotating = false; // ⏳ supaya ga bisa spam klik
    public float rotateDuration = 0.25f; // durasi animasi rotasi

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>(true);

        // 🎲 Set rotasi awal random (0°, 90°, 180°, 270°)
        int randomRotation = Random.Range(0, 4) * 90;
        rectTransform.localRotation = Quaternion.Euler(0, 0, randomRotation);

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (placedPieces.Contains(pieceID) || isRotating) return;

        startPosition = rectTransform.position;
        parentAfterDrag = transform.parent;
        canvasGroup.blocksRaycasts = false;

        if (parentCanvas != null)
            transform.SetParent(parentCanvas.transform, true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (placedPieces.Contains(pieceID)) return;
        rectTransform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (placedPieces.Contains(pieceID) || isRotating) return;

        canvasGroup.blocksRaycasts = true;
        ResetToStartPosition();
    }

    public void ResetToStartPosition()
    {
        rectTransform.position = startPosition;
        transform.SetParent(parentAfterDrag, true);
    }

    // 🌀 Klik untuk rotasi 90° searah jarum jam
    public void OnPointerClick(PointerEventData eventData)
    {
        if (placedPieces.Contains(pieceID) || isRotating) return;

        StartCoroutine(SmoothRotate(-90f)); // negatif biar searah jarum jam
    }

    private IEnumerator SmoothRotate(float angle)
    {
        isRotating = true;

        Quaternion startRot = rectTransform.localRotation;
        Quaternion endRot = startRot * Quaternion.Euler(0, 0, angle);

        float t = 0f;
        while (t < rotateDuration)
        {
            t += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(t / rotateDuration);
            rectTransform.localRotation = Quaternion.Slerp(startRot, endRot, progress);
            yield return null;
        }

        rectTransform.localRotation = endRot;
        isRotating = false;
    }

    public float GetRotationZ()
    {
        return rectTransform.localEulerAngles.z;
    }

}
