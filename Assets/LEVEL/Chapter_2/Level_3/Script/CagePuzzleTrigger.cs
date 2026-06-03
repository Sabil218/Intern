using UnityEngine;

public class CagePuzzleTrigger : MonoBehaviour
{
    public GameObject signObject;
    public PuzzleManagerUI puzzleManager;

    private bool playerInside;

    void Start()
    {
        if (signObject != null)
            signObject.SetActive(false);
    }

    void Update()
    {
        // E cuma buat buka
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            if (puzzleManager != null && !puzzleManager.IsOpen())
            {
                puzzleManager.OpenPuzzle();
            }

            if (signObject != null)
                signObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;

            if (signObject != null)
                signObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;

            if (signObject != null)
                signObject.SetActive(false);
        }
    }
}