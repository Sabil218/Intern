using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteractItemCollected : MonoBehaviour
{
    public static InteractItemCollected Instance;

    [Header("UI Panel")]
    public GameObject panelDetail;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descText;
    public Image itemImage;
    public Button closeButton;

    private PickUpItem currentItem;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        panelDetail.SetActive(false);
        closeButton.onClick.AddListener(CloseItemDetail);
    }

    public void ShowItemDetail(PickUpItem item)
    {
        currentItem = item;
        panelDetail.SetActive(true);

        titleText.text = item.itemName;
        descText.text = item.description;
        itemImage.sprite = item.itemSprite;

        if (item.playerMove != null)
            item.playerMove.canMove = false;

        // sembunyikan tanda "E" milik item ini saat panel terbuka
        if (item.interactSign != null)
            item.interactSign.SetActive(false);
    }

    public void CloseItemDetail()
    {
        panelDetail.SetActive(false);

        if (currentItem != null)
        {
            if (currentItem.playerMove != null)
                currentItem.playerMove.canMove = true;

            currentItem.CollectItem();
            currentItem = null;
        }
    }
}
