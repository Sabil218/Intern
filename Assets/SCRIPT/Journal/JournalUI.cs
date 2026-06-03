using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class JournalUI : MonoBehaviour
{
    public GameObject journalPanel;
    public Transform contentParent;
    public GameObject entryPrefab;

    private bool isOpen = false;

    void Start()
    {
        journalPanel.SetActive(false);
    }

    void Update()
    {
        if (EventSystem.current.currentSelectedGameObject != null &&
            EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() != null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            ToggleJournal();
        }
    }

    void ToggleJournal()
    {
        isOpen = !isOpen;
        journalPanel.SetActive(isOpen);

        if (isOpen)
            PopulateJournal();
        else
            ClearJournal();
    }

    void PopulateJournal()
    {
        ClearJournal();

        var entries = JournalManager.Instance.GetEntries();
        foreach (var entry in entries)
        {
            GameObject newEntry = Instantiate(entryPrefab, contentParent);

            Image entryImage = newEntry.transform.Find("Image").GetComponent<Image>();
            TMP_Text titleText = newEntry.transform.Find("TitleText").GetComponent<TMP_Text>();
            TMP_Text contentText = newEntry.transform.Find("ContentText").GetComponent<TMP_Text>();

            entryImage.sprite = entry.image;

            // ✅ Binding realtime: akan update otomatis ketika locale diganti
            entry.titleRef.StringChanged += (val) => titleText.text = val;
            entry.contentRef.StringChanged += (val) => contentText.text = val;

            // Update pertama kali
            titleText.text = entry.titleRef.GetLocalizedString();
            contentText.text = entry.contentRef.GetLocalizedString();
        }
    }

    void ClearJournal()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }
    }
}
