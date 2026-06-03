using UnityEngine;

public class NPCInteract : MonoBehaviour
{
    public GameObject interactSign; // tanda E
    private bool playerInRange = false;
    public MonoBehaviour npcScript; // taruh NPC1.cs / NPC2.cs ke sini lewat Inspector

    private void Start()
    {
        interactSign.SetActive(false);
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            npcScript.Invoke("Talk", 0f); // pasti jalan karena ada reference jelas
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            interactSign.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            interactSign.SetActive(false);
        }
    }
}
