using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HotBarManager : MonoBehaviour
{
    [System.Serializable]
    public class HotbarSlot
    {
        public Image iconImage;   // gambar item
        public Image slotBg;      // background slot
        public GameObject sign;   // efek tambahan (misalnya tanda panah / highlight object)
    }

    public HotbarSlot[] slots;
    private int selectedIndex = 0; // mulai dari slot pertama

    [Header("Slot Colors")]
    public Color normalColor = Color.gray;
    public Color selectedColor = Color.blue;



    void Start()
    {
        // reset semua
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].iconImage != null)
                slots[i].iconImage.enabled = false;

            if (slots[i].slotBg != null)
                slots[i].slotBg.color = normalColor;

            if (slots[i].sign != null)
                slots[i].sign.SetActive(false);
        }

        // pilih slot awal
        SelectSlot(selectedIndex);
    }

    void Update()
    {
        // navigasi kiri
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            selectedIndex--;
            if (selectedIndex < 0) selectedIndex = slots.Length - 1; // looping
            SelectSlot(selectedIndex);
        }

        // navigasi kanan
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            selectedIndex++;
            if (selectedIndex >= slots.Length) selectedIndex = 0; // looping
            SelectSlot(selectedIndex);
        }
    }

    public List<string> collectedPuzzleIDs = new List<string>();

    public void AddItem(ItemPickup item)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].iconImage.enabled) // lebih aman
            {
                slots[i].iconImage.sprite = item.itemIcon;
                slots[i].iconImage.enabled = true;

                Debug.Log($"[HOTBAR] Slot {i} dapat item: {item.itemID}, sprite: {(item.itemIcon != null ? item.itemIcon.name : "NULL")}");
                Debug.Log($"[HOTBAR] Slot {i} iconImage sekarang: {slots[i].iconImage.sprite}");

                break;
            }
        }

        if (!string.IsNullOrEmpty(item.itemID))
            collectedPuzzleIDs.Add(item.itemID);
    }

    public void RemoveItemByID(string itemID)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            var icon = slots[i].iconImage;
            if (icon != null && icon.enabled && collectedPuzzleIDs.Count > i)
            {
                // Cek apakah ID di posisi ini cocok
                if (collectedPuzzleIDs[i] == itemID)
                {
                    icon.enabled = false;
                    icon.sprite = null;
                    collectedPuzzleIDs[i] = null; // tandai sudah kosong

                    Debug.Log($"[HOTBAR] Item {itemID} dihapus dari slot {i}");
                    return;
                }
            }
        }
    }


    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slots.Length) return;

        // reset semua
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].slotBg != null)
                slots[i].slotBg.color = normalColor;

            if (slots[i].sign != null)
                slots[i].sign.SetActive(false);
        }

        // aktifkan slot yg dipilih
        if (slots[index].slotBg != null)
            slots[index].slotBg.color = selectedColor;

        if (slots[index].sign != null)
            slots[index].sign.SetActive(true);

        Debug.Log("Selected slot: " + index);
    }

    public bool IsFull()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].iconImage.enabled)
                return false; // masih ada slot kosong
        }
        return true; // semua slot sudah terisi
    }

}
