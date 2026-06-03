using UnityEngine;

public class PuzzleFrameInteract : MonoBehaviour
{
    [Header("Panel Puzzle")]
    public GameObject puzzlePanel;
    private bool isPlayerNearby = false;
    private bool isPuzzleOpen = false;

    [Header("Tanda Interaksi (misal 'Press E')")]
    public GameObject sign;


    private PointClickControllerPointClick pointClick;
    public PlayerMove player;


    private void Start()
    {
        if (sign != null)
            sign.SetActive(false);

       
        pointClick = FindObjectOfType<PointClickControllerPointClick>();
    }

    void Update()
    {

        if (isPlayerNearby && !isPuzzleOpen && (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)))
        {
            OpenPanel();
        }

        else if (isPuzzleOpen && (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.E)))
        {

            if (PuzzleFrameManager.Instance != null && PuzzleFrameManager.Instance.IsTransitionActive)
                return;

            ClosePanel();
        }
    }


    public void OpenPanel()
    {
        if(player != null)
            player.FreezePlayer();

        if (puzzlePanel == null) return;

        puzzlePanel.SetActive(true);
        Time.timeScale = 0f;
        isPuzzleOpen = true;

        if (pointClick != null)
            pointClick.enabled = false;

        PuzzleFrameManager.Instance.ResetReturnFlag();

        var puzzleManager = puzzlePanel.GetComponent<PuzzleManager>();
        if (puzzleManager != null)
        {
            var hotbar = FindObjectOfType<HotBarManager>();
            if (hotbar != null)
                puzzleManager.RefreshPuzzle(hotbar.collectedPuzzleIDs);
        }
    }

    public void ClosePanel()
    {
        if (PuzzleFrameManager.Instance != null && PuzzleFrameManager.Instance.IsTransitionActive)
            return;

        if (puzzlePanel == null) return;

        puzzlePanel.SetActive(false);
        Time.timeScale = 1f;
        isPuzzleOpen = false;

        if (pointClick != null)
            pointClick.enabled = true;

        if (player != null)
            player.UnfreezePlayer();
    }

    public void ForceFinishPuzzle()
    {
        isPuzzleOpen = false;

        if (pointClick != null)
            pointClick.enabled = true;

        if (player != null)
            player.UnfreezePlayer();
    }



    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            if (sign != null)
                sign.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            if (sign != null)
                sign.SetActive(false);
        }
    }
}
