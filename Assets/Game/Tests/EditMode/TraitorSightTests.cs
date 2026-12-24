using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class TraitorSightTests
    {
        [Test]
        public void Only_the_living_traitor_of_the_lullaby_sees_cradles()
        {
            Assert.That(TraitorSight.ShowsCradles(true, true, "nannys_lullaby"), Is.True);
            Assert.That(TraitorSight.ShowsCradles(false, true, "nannys_lullaby"), Is.False);
            Assert.That(TraitorSight.ShowsCradles(true, false, "nannys_lullaby"), Is.False);
            Assert.That(TraitorSight.ShowsCradles(true, true, "midnight_rite"), Is.False);
        }
    }
}
