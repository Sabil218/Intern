using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Localization;

public class JournalManager : MonoBehaviour
{
    public static JournalManager Instance;
    private List<JournalEntry> entries = new List<JournalEntry>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddEntry(LocalizedString title, LocalizedString content, Sprite image)
    {
        // ✅ Cek duplikat berdasarkan GUID/Key, bukan langsung pakai "=="
        foreach (var e in entries)
        {
            if (e.titleRef.TableReference.Equals(title.TableReference) &&
                e.titleRef.TableEntryReference.Equals(title.TableEntryReference))
            {
                return; // sudah ada, jangan ditambah lagi
            }
        }

        entries.Add(new JournalEntry(title, content, image));
        Debug.Log("Jurnal ditambah: " + title);
    }

    public List<JournalEntry> GetEntries()
    {
        return entries;
    }
}
