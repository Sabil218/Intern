using UnityEngine;

public class PuzzleStackController : MonoBehaviour
{
    [Header("UI")]
    public GameObject puzzlePanel;
    public GameObject pressESign;

    private bool inRange = false;
    private bool isOpen = false;

    void Start()
    {
        if (pressESign != null)
            pressESign.SetActive(false);

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);
    }

    void Update()
    {
        // buka
        if (inRange && !isOpen && Input.GetKeyDown(KeyCode.E))
        {
            OpenPuzzle();
        }
        // tutup
        else if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePuzzle();
        }
    }

    void OpenPuzzle()
    {
        puzzlePanel.SetActive(true);
        Time.timeScale = 0f;
        isOpen = true;

        if (pressESign != null)
            pressESign.SetActive(false);
    }

    public void ClosePuzzle()
    {
        puzzlePanel.SetActive(false);
        Time.timeScale = 1f;
        isOpen = false;

        if (inRange && pressESign != null)
            pressESign.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        inRange = true;
        if (pressESign != null)
            pressESign.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        inRange = false;
        if (pressESign != null)
            pressESign.SetActive(false);
    }
}