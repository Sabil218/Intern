using UnityEngine;

public class PuzzleTrigger : MonoBehaviour
{
    public GameObject interactUI;
    public GameObject puzzlePanel;

    private bool playerInRange = false;

    void Start()
    {
        interactUI.SetActive(false);
        puzzlePanel.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            puzzlePanel.SetActive(true);
            interactUI.SetActive(false);

            FindObjectOfType<PlayerMove>().canMove = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            interactUI.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            interactUI.SetActive(false);
        }
    }
}