using UnityEngine;

public class SwitchZoneTriggerPointClick : MonoBehaviour
{
    private bool playerInside = false;
    private LadderSwitcherPointClick ladderSwitcher;

    private void Start()
    {
        // Cari komponen LadderSwitcherPointClick di scene
        ladderSwitcher = FindObjectOfType<LadderSwitcherPointClick>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            playerInside = false;
    }

    private void Update()
    {
        if (playerInside && Input.GetMouseButtonDown(1))
            ladderSwitcher?.ActivateLadderFromSwitchZone();
    }
}
