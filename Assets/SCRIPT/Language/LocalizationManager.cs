using UnityEngine;
using System.Collections.Generic;
using System.IO;

[System.Serializable]
public class LanguageData
{
    public LocalizationItem[] id;
    public LocalizationItem[] en;
}

[System.Serializable]
public class LocalizationItem
{
    public string key;
    public string value;
}

public static class LocalizationManager
{
    private static Dictionary<string, string> currentLanguageData;
    private static LanguageData allData;
    public static string CurrentLanguage { get; private set; } = "id";

    public static void Load(string languageCode = "id")
    {
        string path = Path.Combine(Application.streamingAssetsPath, "localization.json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            allData = JsonUtility.FromJson<LanguageData>(json);

            if (languageCode == "en")
                currentLanguageData = ConvertArrayToDict(allData.en);
            else
                currentLanguageData = ConvertArrayToDict(allData.id);

            CurrentLanguage = languageCode;
            Debug.Log($"Localization loaded: {languageCode} ({currentLanguageData.Count} entries)");
        }
        else
        {
            Debug.LogError("Localization file not found at: " + path);
        }
    }

    private static Dictionary<string, string> ConvertArrayToDict(LocalizationItem[] items)
    {
        var dict = new Dictionary<string, string>();
        if (items != null)
        {
            foreach (var item in items)
            {
                if (!dict.ContainsKey(item.key))
                    dict[item.key] = item.value;
            }
        }
        return dict;
    }

    public static string Get(string key)
    {
        if (currentLanguageData != null && currentLanguageData.ContainsKey(key))
            return currentLanguageData[key];
        return $"[MISSING:{key}]";
    }

    public static string Translate(string rawText)
    {
        if (rawText.StartsWith("loc_"))
        {
            string key = rawText.Substring(4); // hapus prefix "loc_"
            return Get(key);
        }
        return rawText;
    }
}
