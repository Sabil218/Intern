using UnityEngine;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    [System.Serializable]
    public class PuzzleSlot
    {
        public string pieceID;        // misal "Piece1"
        public Transform slotParent;  // target slot (tempat piece ditempel)
        public GameObject piecePrefab;
    }

    [System.Serializable]
    public class PuzzleSpawnPoint
    {
        public string pieceID;       // ID piece yang cocok
        public Transform spawnPoint; // posisi awal muncul di panel
    }

    [Header("Daftar slot puzzle")]
    public PuzzleSlot[] puzzleSlots;

    [Header("Titik muncul prefab puzzle di panel")]
    public PuzzleSpawnPoint[] spawnPoints;  // <-- Tambahan baru!

    // dipanggil setiap kali panel puzzle dibuka
    public void RefreshPuzzle(List<string> collectedPieces)
    {
        foreach (var spawn in spawnPoints)
        {
            // hanya spawn jika player punya piece-nya
            if (collectedPieces.Contains(spawn.pieceID))
            {
                // cari prefab yang cocok berdasarkan ID
                PuzzleSlot match = System.Array.Find(puzzleSlots, s => s.pieceID == spawn.pieceID);
                if (match != null && spawn.spawnPoint.childCount == 0)
                {
                    // spawn prefab di titik spawn
                    Instantiate(match.piecePrefab, spawn.spawnPoint);
                }
            }
        }
    }
}
