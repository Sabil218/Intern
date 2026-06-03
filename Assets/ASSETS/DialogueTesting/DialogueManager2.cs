using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueManager2 : MonoBehaviour
{
    public static DialogueManager2 Instance; // Singleton

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Button choice1Button;
    public Button choice2Button;

    [HideInInspector] public string playerDecision = ""; // "bantu" / "cuek"

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        dialoguePanel.SetActive(false);
    }

    public void ShowDialogue(string text, string c1 = "", string c2 = "",
                              System.Action c1Action = null, System.Action c2Action = null)
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = text;

        // Choice 1
        if (!string.IsNullOrEmpty(c1))
        {
            choice1Button.gameObject.SetActive(true);
            choice1Button.GetComponentInChildren<TextMeshProUGUI>().text = c1;
            choice1Button.onClick.RemoveAllListeners();
            choice1Button.onClick.AddListener(() => {
                c1Action?.Invoke();
                dialoguePanel.SetActive(false);
            });
        }
        else choice1Button.gameObject.SetActive(false);

        // Choice 2
        if (!string.IsNullOrEmpty(c2))
        {
            choice2Button.gameObject.SetActive(true);
            choice2Button.GetComponentInChildren<TextMeshProUGUI>().text = c2;
            choice2Button.onClick.RemoveAllListeners();
            choice2Button.onClick.AddListener(() => {
                c2Action?.Invoke();
                dialoguePanel.SetActive(false);
            });
        }
        else choice2Button.gameObject.SetActive(false);
    }
}
