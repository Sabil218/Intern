using System.Collections;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class Languages : MonoBehaviour
{
    [System.Serializable]
    public struct LanguageButton
    {
        public Button button;
        public Locale locale;
    }

    public LanguageButton[] languageButtons;

    IEnumerator Start()
    {
        // Wait for localization initialize
        yield return LocalizationSettings.InitializationOperation;

        // Load saved language
        LoadSaveLanguage();

        foreach (var langBtn in languageButtons)
        {
            Locale locale = langBtn.locale; // fix closure bug
            langBtn.button.onClick.AddListener(() => ChangeLanguage(locale));
        }
    }

    void LoadSaveLanguage()
    {
        // Try to load saved language
        string savedLangCode = PlayerPrefs.GetString("SelectedLanguage", "");

        if (!string.IsNullOrEmpty(savedLangCode))
        {
            Locale savedLocale = LocalizationSettings.AvailableLocales.GetLocale(
                new LocaleIdentifier(savedLangCode)
            );
            if (savedLocale != null)
            {
                LocalizationSettings.SelectedLocale = savedLocale;
                Debug.Log("Loaded Saved Language: " + savedLangCode);
                return;
            }
        }

        // 2. Use Device Language
        Locale deviceLocale = LocalizationSettings.AvailableLocales.GetLocale(
            Application.systemLanguage
        );
        if (deviceLocale != null)
        {
            LocalizationSettings.SelectedLocale = deviceLocale;
            Debug.Log("Using device Language: " + Application.systemLanguage);
        }
        else
        {
            // 3. First available locale
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[0];
            Debug.LogWarning("Using default language");
        }
    }

    void ChangeLanguage(Locale targetLocale)
    {
        LocalizationSettings.SelectedLocale = targetLocale;
        PlayerPrefs.SetString("SelectedLanguage", targetLocale.Identifier.Code);
        PlayerPrefs.Save();
        Debug.Log("Language Saved: " + targetLocale.Identifier.Code);

       
    }

}
