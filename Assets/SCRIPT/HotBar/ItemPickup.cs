using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[System.Serializable]
public class ItemPickup : MonoBehaviour
{
    [Header("Item Data")]
    public string itemID;

    public LocalizedString itemTitle;       // ✅ ini aman di Inspector
    public LocalizedString itemDescription; // ✅ dropdown Table + Entry
    public Sprite itemIcon;

    [Header("Optional Sign")]
    public GameObject pressESign;

    public bool isSpecialItem = false; // hanya item tertentu yang bikin balik

    void Start()
    {
        if (pressESign != null)
            pressESign.SetActive(false);
    }

    public void ShowSign(bool show)
    {
        if (pressESign != null)
            pressESign.SetActive(show);
    }
}
