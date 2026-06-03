using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextAutoTranslate : MonoBehaviour
{
    string initialText;
    Text text;
    TextMeshPro textMeshPro;
    void Start()
    {
        text = GetComponent<Text>();
        textMeshPro = GetComponent<TextMeshPro>();
        if ((text == null && textMeshPro ==null)|| LanguageManager.Instance == null) return;
        if (text != null )
            initialText = text.text;
        else initialText = textMeshPro.text;
        LanguageManager.Instance.onLanguageChanged.AddListener(UpdateText);
        UpdateText();
    }
    public void SetText(string newText) {
        initialText = newText;
        UpdateText();
    }
    void UpdateText() {
        if (initialText == String.Empty) return;
        text.text = LanguageManager.Instance.GetTranslation(initialText, gameObject);
    }
}
