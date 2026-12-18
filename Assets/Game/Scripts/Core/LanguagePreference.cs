using UnityEngine;

namespace Game.Core
{
    public static class LanguagePreference
    {
        public const string Vietnamese = "vi";
        public const string English = "en";
        public const string PlayerPrefsKey = "language";

        public static string Resolve(string savedCode, SystemLanguage systemLanguage)
        {
            if (savedCode == Vietnamese || savedCode == English)
            {
                return savedCode;
            }

            return systemLanguage == SystemLanguage.Vietnamese ? Vietnamese : English;
        }
    }
}
