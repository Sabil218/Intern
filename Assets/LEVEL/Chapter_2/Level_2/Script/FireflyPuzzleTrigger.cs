using UnityEngine;

public class FireflyPuzzleTrigger : MonoBehaviour
{
    public GameObject signObject;
    public FireflyPuzzleManager puzzleManager;

    private bool playerInside;

    void Start()
    {
        signObject.SetActive(false);
    }

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            if (puzzleManager.puzzlePanel.activeSelf)
            {
                puzzleManager.ClosePuzzle();
            }
            else
            {
                puzzleManager.OpenPuzzle();
            }

            signObject.SetActive(false);
        }


    }



    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            signObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            signObject.SetActive(false);
        }
    }


}
