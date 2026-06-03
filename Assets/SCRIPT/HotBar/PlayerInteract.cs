using UnityEngine;
using System.Collections;

public class PlayerInteract : MonoBehaviour
{
    public ItemInfoPanel infoPanel;   // drag panel info
    private ItemPickup nearbyItem;

    [Header("Warning Panel")]
    public GameObject hotbarFullPanel;


    void Start()
    {
        if (hotbarFullPanel != null)
            hotbarFullPanel.SetActive(false);
    }


    void Update()
    {
        if (nearbyItem != null && (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)))
        {
            //Cek HOTBAR FULL
            if (infoPanel.hotbar.IsFull())
            {
                StartCoroutine(ShowHotbarFullWarning());
                return;
            }

            // Kalau tidak full, tampilkan info panel
            ItemCollectorManager.Instance.MarkAsInteracted(nearbyItem.gameObject);
            infoPanel.ShowInfo(nearbyItem);
            nearbyItem.ShowSign(false);
        }


    }

    private IEnumerator ShowHotbarFullWarning()
    {
        hotbarFullPanel.SetActive(true);
        yield return new WaitForSeconds(2f);
        hotbarFullPanel.SetActive(false);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<ItemPickup>(out ItemPickup item))
        {
            nearbyItem = item;
            item.ShowSign(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<ItemPickup>(out ItemPickup item))
        {
            if (nearbyItem == item)
            {
                item.ShowSign(false);
                nearbyItem = null;
            }
        }
    }


}
