using UnityEngine;

public class PuzzleManagerUI : MonoBehaviour
{
    public static PuzzleManagerUI instance;

    public CageDragUI cage1;
    public CageDragUI cage2;
    public CageDragUI cage3;

    public CageDragUI.CagePosition correct1;
    public CageDragUI.CagePosition correct2;
    public CageDragUI.CagePosition correct3;

    public GameObject puzzlePanel;

    private bool isSolved = false;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        // ESC untuk keluar puzzle
        if (IsOpen() && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePuzzle();
        }
    }

    public void OpenPuzzle()
    {
        puzzlePanel.SetActive(true);
        FindObjectOfType<PlayerMove>().canMove = false;
    }

    public void ClosePuzzle()
    {
        puzzlePanel.SetActive(false);
        FindObjectOfType<PlayerMove>().canMove = true;
    }

    public bool IsOpen()
    {
        return puzzlePanel.activeSelf;
    }

    public bool IsSolved()
    {
        return isSolved;
    }

    public void CheckPuzzle()
    {
        if (isSolved) return;

        if (cage1.currentPosition == correct1 &&
            cage2.currentPosition == correct2 &&
            cage3.currentPosition == correct3)
        {
            Solve();
        }
    }

    void Solve()
    {
        isSolved = true;
        Debug.Log("Puzzle Selesai!");
    }
}