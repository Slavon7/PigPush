using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocaleSelector : MonoBehaviour
{
    private bool active = false;

    private void Start()
    {
        // Загружаем сохраненный язык при старте
        int savedLocaleID = PlayerPrefs.GetInt("SelectedLocaleID", 0); // 0 — локаль по умолчанию
        ChangeLocale(savedLocaleID);
    }

    public void ChangeLocale(int localeID)
    {
        if (active)
        {
            return;
        }

        // Сохраняем ID выбранной локали
        PlayerPrefs.SetInt("SelectedLocaleID", localeID);
        PlayerPrefs.Save();

        StartCoroutine(SetLocale(localeID));
    }

    IEnumerator SetLocale(int _localeID)
    {
        active = true;
        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[_localeID];
        active = false;
    }
}