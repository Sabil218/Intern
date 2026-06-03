using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;

public class ItemInfoPanel : MonoBehaviour
{
    [Header("UI References")]
    public Image iconImage;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;

    [Header("Managers")]
    public HotBarManager hotbar;
    public LevelTransition levelTransition; // ⭐ penting

    private ItemPickup currentItem;

    private LocalizedString.ChangeHandler titleUpdateHandler;
    private LocalizedString.ChangeHandler descriptionUpdateHandler;

    public PlayerMove player; // drag Player ke sini di Inspector


    void Start()
    {
        gameObject.SetActive(false);
    }

    public void ShowInfo(ItemPickup item)
    {
        currentItem = item;
        iconImage.sprite = item.itemIcon;

        if (player != null)
            player.FreezePlayer();  

        // TITLE LOCALIZED
        if (item.itemTitle != null)
        {
            if (titleUpdateHandler != null)
                item.itemTitle.StringChanged -= titleUpdateHandler;

            titleUpdateHandler = (value) => titleText.text = value;
            item.itemTitle.StringChanged += titleUpdateHandler;

            titleText.text = item.itemTitle.GetLocalizedString();
        }

        // DESCRIPTION LOCALIZED
        if (item.itemDescription != null)
        {
            if (descriptionUpdateHandler != null)
                item.itemDescription.StringChanged -= descriptionUpdateHandler;

            descriptionUpdateHandler = (value) => descriptionText.text = value;
            item.itemDescription.StringChanged += descriptionUpdateHandler;

            descriptionText.text = item.itemDescription.GetLocalizedString();
        }

        gameObject.SetActive(true);
    }

    public void ClosePanel()
    {
        bool wasSpecial = false;

        if (currentItem != null)
        {
            wasSpecial = currentItem.isSpecialItem;

            hotbar.AddItem(currentItem);

            if (titleUpdateHandler != null)
                currentItem.itemTitle.StringChanged -= titleUpdateHandler;
            if (descriptionUpdateHandler != null)
                currentItem.itemDescription.StringChanged -= descriptionUpdateHandler;

            Destroy(currentItem.gameObject);
            currentItem = null;
        }

        gameObject.SetActive(false);

        if (player != null)
            player.UnfreezePlayer();
        // ⭐ ONLY special item triggers reverse transition
        if (wasSpecial)
        {
            levelTransition.StartReverseTransition();
        }
    }

    void Update()
    {
        if (gameObject.activeSelf && (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)))
        {
            ClosePanel();
        }
    }
}
