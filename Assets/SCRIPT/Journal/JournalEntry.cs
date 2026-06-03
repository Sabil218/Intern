using UnityEngine;
using UnityEngine.Localization;

[System.Serializable]
public class JournalEntry : MonoBehaviour
{
    public LocalizedString titleRef;
    public LocalizedString contentRef;
    public Sprite image;

    public JournalEntry(LocalizedString title, LocalizedString content, Sprite image)
    {
        this.titleRef = title;
        this.contentRef = content;
        this.image = image;
    }
}
