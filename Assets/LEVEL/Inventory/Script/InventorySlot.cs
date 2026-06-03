using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        InventoryItem inventoryItem = eventData.pointerDrag.GetComponent<InventoryItem>();
        if (inventoryItem == null) return;

        // Kalau slot kosong, pasang langsung
        if (transform.childCount == 0)
        {
            inventoryItem.transform.SetParent(transform);
            inventoryItem.parentAfterDrag = transform;
            inventoryItem.transform.localPosition = Vector3.zero; // reset posisi
        }
        else
        {
            // Kalau slot penuh, cari slot lain (opsional) atau rollback
            inventoryItem.transform.SetParent(inventoryItem.parentAfterDrag);
            inventoryItem.transform.localPosition = Vector3.zero;
        }
    }
}
