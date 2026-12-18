using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class JoinCodeTests
    {
        [Test]
        public void Trims_and_uppercases()
        {
            Assert.IsTrue(JoinCode.TryNormalize(" ab12cd ", out var code));
            Assert.AreEqual("AB12CD", code);
        }

        [Test]
        public void Removes_inner_spaces()
        {
            Assert.IsTrue(JoinCode.TryNormalize("ab 12 cd", out var code));
            Assert.AreEqual("AB12CD", code);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        public void Rejects_empty_input(string raw)
        {
            Assert.IsFalse(JoinCode.TryNormalize(raw, out _));
        }
    }
}
