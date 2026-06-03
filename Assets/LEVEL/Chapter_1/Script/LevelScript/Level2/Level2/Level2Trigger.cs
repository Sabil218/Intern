using UnityEngine;

public class Level2Trigger : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Tag player (default: Player)")]
    public string playerTag = "Player";

    [Tooltip("Tanda interaksi (ikon E atau sejenisnya)")]
    public GameObject interactSign;

    [Tooltip("Objek puzzle yang diaktifkan saat tekan E")]
    public GameObject puzzleObject;

    [Tooltip("Canvas image yang ikut aktif saat puzzle tampil")]
    public GameObject puzzleCanvasImage;

    private bool playerInRange = false;
    private bool puzzleActive = false;

    public PlayerMove player;
    private bool puzzleCleared = false;



    void Start()
    {
        if (interactSign) interactSign.SetActive(false);
        if (puzzleObject) puzzleObject.SetActive(false);
        if (puzzleCanvasImage) puzzleCanvasImage.SetActive(false);
    }

    void Update()
    {
        if (puzzleCleared) return;

        if (!playerInRange) return;

        bool isPuzzleCurrentlyActive = puzzleObject && puzzleObject.activeSelf;

        // tampilkan tanda interaksi kalau puzzle belum aktif
        if (interactSign)
            interactSign.SetActive(!isPuzzleCurrentlyActive);

        // tekan E untuk toggle puzzle
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!puzzleActive)
                ActivatePuzzle();
            else
                DeactivatePuzzle();
        }
    }

    void ActivatePuzzle()
    {

        puzzleActive = true;

        if (player != null)
            player.FreezePlayer(); // 🧊 FREEZE

        if (puzzleObject) puzzleObject.SetActive(true);
        if (puzzleCanvasImage) puzzleCanvasImage.SetActive(true);
        if (interactSign) interactSign.SetActive(false);
    }

    void DeactivatePuzzle()
    {
        puzzleActive = false;

        if (player != null)
            player.UnfreezePlayer(); // 🧊 FREEZE

        if (puzzleObject) puzzleObject.SetActive(false);
        if (puzzleCanvasImage) puzzleCanvasImage.SetActive(false);

        // tampilkan ikon E lagi kalau player masih di area
        if (playerInRange && interactSign)
            interactSign.SetActive(true);
    }

    public void ForceCloseFromPuzzle()
    {
        puzzleActive = false;

        if (player != null)
            player.UnfreezePlayer();

        if (puzzleObject) puzzleObject.SetActive(false);
        if (puzzleCanvasImage) puzzleCanvasImage.SetActive(false);

        if (playerInRange && interactSign)
            interactSign.SetActive(true);
    }

    public void DisablePermanently()
    {
        puzzleCleared = true;

        playerInRange = false;
        puzzleActive = false;

        if (interactSign) interactSign.SetActive(false);
        if (puzzleObject) puzzleObject.SetActive(false);
        if (puzzleCanvasImage) puzzleCanvasImage.SetActive(false);

        // Matikan collider biar gak bisa di-trigger lagi
        GetComponent<Collider2D>().enabled = false;

        // Atau kalau mau brutal:
        // gameObject.SetActive(false);
    }



    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = true;

            if (!puzzleActive && interactSign)
                interactSign.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false;
            if (interactSign) interactSign.SetActive(false);
        }
    }
}
