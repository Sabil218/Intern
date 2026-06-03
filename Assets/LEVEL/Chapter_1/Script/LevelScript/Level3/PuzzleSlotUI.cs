using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzleSlotUI : MonoBehaviour, IDropHandler
{
    [Header("Piece ID yang cocok dengan slot ini")]
    public string acceptPieceID;

    [Header("Rotasi yang benar (kelipatan 90°)")]
    [Tooltip("Nilai Z rotasi yang diinginkan agar puzzle pas (misal 0, 90, 180, 270)")]
    public float correctRotationZ = 0f;

    [HideInInspector] public bool isFilled = false;

    [Range(20f, 200f)] public float dropTolerance = 100f;

    public void OnDrop(PointerEventData eventData)
    {
        PuzzlePieceUI piece = eventData.pointerDrag?.GetComponent<PuzzlePieceUI>();
        if (piece == null)
            return;

        if (isFilled)
        {
            piece.ResetToStartPosition();
            return;
        }

        // Cek ID cocok
        if (piece.pieceID != acceptPieceID)
        {
            piece.ResetToStartPosition();
            return;
        }

        // Cek jarak drop
        float distance = Vector2.Distance(piece.transform.position, transform.position);
        if (distance > dropTolerance)
        {
            piece.ResetToStartPosition();
            return;
        }

        // 🌀 Cek apakah rotasi sesuai (kelipatan 90°)
        float pieceRotZ = NormalizeAngle(piece.GetRotationZ());
        float targetRotZ = NormalizeAngle(correctRotationZ);

        if (Mathf.Abs(Mathf.DeltaAngle(pieceRotZ, targetRotZ)) > 5f) // toleransi 5 derajat
        {
            Debug.Log($"❌ Rotasi salah: {pieceRotZ}°, seharusnya {targetRotZ}°");
            piece.ResetToStartPosition();
            return;
        }

        // --- Drop sukses ---
        piece.transform.SetParent(transform, true);
        piece.transform.SetAsLastSibling();
        piece.transform.position = transform.position;

        HotBarManager hotbar = FindObjectOfType<HotBarManager>();
        if (hotbar != null)
            hotbar.RemoveItemByID(piece.pieceID);

        isFilled = true;
        PuzzlePieceUI.placedPieces.Add(piece.pieceID);

        CanvasGroup cg = piece.GetComponent<CanvasGroup>();
        if (cg != null)
            cg.blocksRaycasts = false;

        piece.enabled = false;

        if (PuzzleFrameManager.Instance != null)
            PuzzleFrameManager.Instance.CheckCompletion();
    }

    private float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0) angle += 360f;
        return angle;
    }
}
