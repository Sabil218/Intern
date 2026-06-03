using UnityEngine;

public class NPC2 : MonoBehaviour
{
    [TextArea] public string bantuDialogue = "Kudengar kamu membantu NPC1 ya?";
    [TextArea] public string cuekDialogue = "Kamu kok cuek banget ke NPC1?";
    [TextArea] public string defaultDialogue = "Halo, kamu sudah ketemu NPC1 belum?";

    public void Talk()
    {
        if (DialogueManager2.Instance.playerDecision == "bantu")
        {
            DialogueManager2.Instance.ShowDialogue(bantuDialogue);
        }
        else if (DialogueManager2.Instance.playerDecision == "cuek")
        {
            DialogueManager2.Instance.ShowDialogue(cuekDialogue);
        }
        else
        {
            DialogueManager2.Instance.ShowDialogue(defaultDialogue);
        }
    }
}
