using UnityEngine;

public class PickUpItem : MonoBehaviour
{
    [Header("Item Data")]
    public string itemName;
    [TextArea] public string description;
    public Sprite itemSprite;

    [Header("Player & Setting")]
    public PlayerMove playerMove;
    public KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    public GameObject interactSign; // tanda "E" khusus item ini

    private bool playerInRange = false;

    private void Start()
    {
        if (playerMove == null)
            playerMove = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerMove>();

        if (interactSign != null)
            interactSign.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && interactSign != null)
        {
            playerInRange = true;
            interactSign.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && interactSign != null)
        {
            playerInRange = false;
            interactSign.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            if (InteractItemCollected.Instance != null)
            {
                InteractItemCollected.Instance.ShowItemDetail(this);
                ItemCollectorManager.Instance.MarkAsInteracted(gameObject);
            }
        }

        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            if (InteractItemCollected.Instance != null)
                InteractItemCollected.Instance.ShowItemDetail(this);
        }
    }

    public void CollectItem()
    {
        InventoryManager.Instance.AddItem(itemSprite);

        if (ItemCollectorManager.Instance != null)
           

        Destroy(gameObject);
    }
}
