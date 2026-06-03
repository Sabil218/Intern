using System.Collections;
using UnityEngine;
using TMPro;

public class TextTypingAnimation : MonoBehaviour
{
    public TextMeshProUGUI textUI;
    public float typingSpeed = 0.05f;

    private string fullText;

    void OnEnable()
    {
        // Ambil teks asli dari TMP
        if (textUI == null)
            textUI = GetComponent<TextMeshProUGUI>();

        fullText = textUI.text;
        StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        textUI.text = "";
        foreach (char c in fullText)
        {
            textUI.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
