using UnityEngine;

public class NPC1 : MonoBehaviour
{
    [TextArea] public string dialogueLine; // pertanyaan NPC1
    public string choice1Text = "Iya, aku bantu.";
    public string choice2Text = "Nggak, males ah.";

    public void Talk()
    {
        DialogueManager2.Instance.ShowDialogue(
            dialogueLine,
            choice1Text,
            choice2Text,
            () => { DialogueManager2.Instance.playerDecision = "bantu"; },
            () => { DialogueManager2.Instance.playerDecision = "cuek"; }
        );
    }
}
