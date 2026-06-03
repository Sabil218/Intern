using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Ink.Runtime;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI displayNameText;

    [Header("Choices")]
    [SerializeField] private Transform choicesContainer;
    [SerializeField] private GameObject choiceButtonPrefab;

    private Story currentStory;

    public bool dialogueIsPlaying { get; private set; }

    private static DialogueManager instance;

    private const string SPEAKER_TAG = "speaker";

    void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one DialogueManager in scene");
        }

        instance = this;
    }

    public static DialogueManager GetInstance()
    {
        return instance;
    }

    void Start()
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (!dialogueIsPlaying) return;

        if (currentStory.currentChoices.Count == 0)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ContinueStory();
            }
        }
    }

    public void EnterDialogueMode(TextAsset inkJSON)
    {
        currentStory = new Story(inkJSON.text);

        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);

        ContinueStory();
    }

    IEnumerator ExitDialogueMode()
    {
        yield return new WaitForSeconds(0.2f);

        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        dialogueText.text = "";
    }

    void ContinueStory()
    {
        if (currentStory.canContinue)
        {
            string nextLine = currentStory.Continue();

            HandleTags(currentStory.currentTags);

            dialogueText.text = nextLine;

            DisplayChoices();
        }
        else
        {
            StartCoroutine(ExitDialogueMode());
        }
    }

    void HandleTags(List<string> currentTags)
    {
        foreach (string tag in currentTags)
        {
            string[] splitTag = tag.Split(':');

            if (splitTag.Length != 2) continue;

            string tagKey = splitTag[0].Trim();
            string tagValue = splitTag[1].Trim();

            if (tagKey == SPEAKER_TAG)
            {
                displayNameText.text = tagValue;
            }
        }
    }

    void DisplayChoices()
    {
        // hapus choice lama
        foreach (Transform child in choicesContainer)
        {
            Destroy(child.gameObject);
        }

        List<Choice> currentChoices = currentStory.currentChoices;

        for (int i = 0; i < currentChoices.Count; i++)
        {
            Choice choice = currentChoices[i];

            GameObject button = Instantiate(choiceButtonPrefab, choicesContainer);

            TextMeshProUGUI choiceText = button.GetComponentInChildren<TextMeshProUGUI>();
            choiceText.text = choice.text;

            int choiceIndex = i;

            button.GetComponent<Button>().onClick.AddListener(() =>
            {
                MakeChoice(choiceIndex);
            });
        }
    }

    public void MakeChoice(int choiceIndex)
    {
        string playerLine = currentStory.currentChoices[choiceIndex].text;

        displayNameText.text = "Player";
        dialogueText.text = playerLine;

        currentStory.ChooseChoiceIndex(choiceIndex);

        Invoke(nameof(ContinueStory), 0.15f);
    }
}