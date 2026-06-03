using UnityEngine;

public class SwitchZoneTrigger : MonoBehaviour
{
    private bool playerInside = false;
    private LadderSwitcher ladderSwitcher;

    private void Start()
    {
        // Cari LadderSwitcher di scene
        ladderSwitcher = FindObjectOfType<LadderSwitcher>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = true;
            Debug.Log("Player masuk area switch tangga");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = false;
            Debug.Log("Player keluar area switch tangga");
        }
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.S))
        {
            if (ladderSwitcher != null)
            {
                ladderSwitcher.ActivateLadderFromSwitchZone();
                Debug.Log("Tombol S ditekan di area switch — tangga diaktifkan");
            }
        }
    }
}
