using UnityEngine;

public class StonePuzzleInteract : MonoBehaviour
{
    [Header("Panel")]
    public GameObject puzzlePanel;

    [Header("Camera")]
    public Camera mainCamera;
    public Camera puzzleCamera;

    [Header("Player")]
    public PlayerMove player;

    [Header("Sign (Press E)")]
    public GameObject sign;

    private bool isPlayerNearby = false;
    private bool isPuzzleOpen = false;

    void Start()
    {
        if (sign != null)
            sign.SetActive(false);

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        if (puzzleCamera != null)
            puzzleCamera.enabled = false;
    }

    void Update()
    {
        if (isPlayerNearby && !isPuzzleOpen && Input.GetKeyDown(KeyCode.E))
        {
            OpenPuzzle();
        }
        else if (isPuzzleOpen && Input.GetKeyDown(KeyCode.E))
        {
            ClosePuzzle();
        }
    }

    void OpenPuzzle()
    {
        if (player != null)
            player.FreezePlayer();

        if (puzzlePanel != null)
            puzzlePanel.SetActive(true);

        if (mainCamera != null)
            mainCamera.enabled = false;

        if (puzzleCamera != null)
            puzzleCamera.enabled = true;

        Time.timeScale = 1f;
        isPuzzleOpen = true;

        if (sign != null)
            sign.SetActive(false);
    }

    public void ClosePuzzle()
    {
        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        if (mainCamera != null)
            mainCamera.enabled = true;

        if (puzzleCamera != null)
            puzzleCamera.enabled = false;

        if (player != null)
            player.UnfreezePlayer();

        isPuzzleOpen = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNearby = true;

        if (sign != null)
            sign.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNearby = false;

        if (sign != null)
            sign.SetActive(false);
    }
}