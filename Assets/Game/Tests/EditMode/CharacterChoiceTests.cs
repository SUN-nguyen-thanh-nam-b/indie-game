using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CharacterChoiceTests
    {
        [TestCase("kofi", 0, "kofi")]
        [TestCase("", 3, "tomas")]
        [TestCase(null, 5, "henrik")]
        [TestCase("", 8, "amara")]
        [TestCase("", -1, "henrik")]
        [TestCase("nobody", 3, "linh")]
        public void A_first_visit_is_random_and_a_broken_save_is_the_first(string saved, int roll, string expected)
        {
            Assert.That(CharacterChoice.Resolve(saved, roll), Is.EqualTo(expected));
        }

        [TestCase("linh", 1, "marta")]
        [TestCase("henrik", 1, "linh")]
        [TestCase("linh", -1, "henrik")]
        [TestCase("nobody", 1, "marta")]
        public void Stepping_goes_round(string id, int by, string expected)
        {
            Assert.That(CharacterChoice.Step(id, by), Is.EqualTo(expected));
        }
    }
}
