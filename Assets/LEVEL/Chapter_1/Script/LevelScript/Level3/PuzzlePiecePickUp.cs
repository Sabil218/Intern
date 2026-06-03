using UnityEngine;

public class PuzzlePiecePickUp : MonoBehaviour
{
    [Header("ID Potongan Puzzle")]
    public string pieceID; // contoh: "Puzzle1" atau "Puzzle2"

    [Header("Efek / Suara (opsional)")]
    public AudioClip pickupSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // ambil HotBarManager
            var hotbar = FindObjectOfType<HotBarManager>();
            if (hotbar != null && !hotbar.collectedPuzzleIDs.Contains(pieceID))
            {
                hotbar.collectedPuzzleIDs.Add(pieceID);
                Debug.Log($"Puzzle piece '{pieceID}' collected!");

                // mainkan SFX kalau ada
                if (pickupSound != null)
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);

                // hancurkan item di dunia
                Destroy(gameObject);
            }
        }
    }
}
