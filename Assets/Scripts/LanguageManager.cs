using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageManager : MonoBehaviour
{
    private const string LangPrefKey = "selected_language";

    private void Start()
    {
        string savedLang = PlayerPrefs.GetString(LangPrefKey, "");
        if (!string.IsNullOrEmpty(savedLang))
        {
            StartCoroutine(SetLocaleCoroutine(savedLang));
        }
    }

    public void SetKazakh()  => StartCoroutine(SetLocaleCoroutine("kk"));
    public void SetRussian() => StartCoroutine(SetLocaleCoroutine("ru"));
    public void SetEnglish() => StartCoroutine(SetLocaleCoroutine("en"));

    private IEnumerator SetLocaleCoroutine(string code)
    {
        yield return LocalizationSettings.InitializationOperation;
        ApplyLocale(code);
    }

    private void ApplyLocale(string code)
    {
        var locales = LocalizationSettings.AvailableLocales.Locales;
        var locale = LocalizationSettings.AvailableLocales.GetLocale(code);

        if (locale == null)
        {
            foreach (var l in locales)
            {
                if (l.Identifier.Code.StartsWith(code, System.StringComparison.OrdinalIgnoreCase))
                {
                    locale = l;
                    break;
                }
            }
        }

        if (locale == null)
        {
            Debug.LogWarning($"[LanguageManager] Locale '{code}' not found in AvailableLocales.");
            return;
        }

        LocalizationSettings.SelectedLocale = locale;
        PlayerPrefs.SetString(LangPrefKey, code);
        PlayerPrefs.Save();
        Debug.Log($"[LanguageManager] Language switched to: {locale.Identifier.Code}");
    }
}