using System;
using Game.Core;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Game.UI
{
    public static class LanguageController
    {
        public static string CurrentCode => LocalizationSettings.SelectedLocale?.Identifier.Code;

        public static void SetLanguage(string code)
        {
            if (!Apply(code))
            {
                return;
            }

            PlayerPrefs.SetString(LanguagePreference.PlayerPrefsKey, code);
            PlayerPrefs.Save();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static async void ApplySavedLanguage()
        {
            try
            {
                await LocalizationSettings.InitializationOperation.Task;
                var saved = PlayerPrefs.GetString(LanguagePreference.PlayerPrefsKey, null);
                Apply(LanguagePreference.Resolve(saved, Application.systemLanguage));
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        static bool Apply(string code)
        {
            var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
            if (locale == null)
            {
                Debug.LogWarning($"Locale '{code}' is not configured.");
                return false;
            }

            LocalizationSettings.SelectedLocale = locale;
            return true;
        }
    }
}
