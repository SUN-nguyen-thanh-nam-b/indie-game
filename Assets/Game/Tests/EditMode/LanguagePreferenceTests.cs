using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class LanguagePreferenceTests
    {
        [Test]
        public void Saved_english_wins_over_vietnamese_system()
        {
            Assert.AreEqual("en", LanguagePreference.Resolve("en", SystemLanguage.Vietnamese));
        }

        [Test]
        public void Saved_vietnamese_wins_over_english_system()
        {
            Assert.AreEqual("vi", LanguagePreference.Resolve("vi", SystemLanguage.English));
        }

        [Test]
        public void Nothing_saved_on_vietnamese_system_gives_vietnamese()
        {
            Assert.AreEqual("vi", LanguagePreference.Resolve(null, SystemLanguage.Vietnamese));
        }

        [Test]
        public void Nothing_saved_on_other_system_gives_english()
        {
            Assert.AreEqual("en", LanguagePreference.Resolve(null, SystemLanguage.Japanese));
        }

        [Test]
        public void Unknown_saved_code_falls_back_to_system_language()
        {
            Assert.AreEqual("vi", LanguagePreference.Resolve("fr", SystemLanguage.Vietnamese));
        }
    }
}
