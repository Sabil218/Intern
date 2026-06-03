using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Slots")]
    public List<InventorySlot> toolBarSlots;   // 7 slot untuk toolbar
    public List<InventorySlot> mainInventorySlots; // slot sisanya di main inventory

    [Header("Prefab")]
    public GameObject inventoryItemPrefab; // prefab UI item di inventory

    private void Awake()
    {
        Instance = this;
    }

    public void AddItem(Sprite itemSprite)
    {
        // 1. Coba masuk ke Toolbar
        foreach (var slot in toolBarSlots)
        {
            if (slot.transform.childCount == 0)
            {
                CreateItemInSlot(itemSprite, slot);
                return;
            }
        }

        // 2. Kalau Toolbar penuh → masuk ke MainInventory
        foreach (var slot in mainInventorySlots)
        {
            if (slot.transform.childCount == 0)
            {
                CreateItemInSlot(itemSprite, slot);
                return;
            }
        }

        // 3. Kalau semua penuh
        Debug.Log("Inventory penuh!");
    }

    private void CreateItemInSlot(Sprite itemSprite, InventorySlot slot)
    {
        GameObject newItem = Instantiate(inventoryItemPrefab, slot.transform);
        InventoryItem inventoryItem = newItem.GetComponent<InventoryItem>();
        inventoryItem.image.sprite = itemSprite;
    }
}
