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

        [Test]
        public void Traitor_sees_heroes_only_for_five_seconds_after_a_chime()
        {
            Assert.That(TraitorSight.ShowsHeroes(true, true, "count_in_the_dark", now: 102, revealUntil: 105), Is.True);
            Assert.That(TraitorSight.ShowsHeroes(true, true, "count_in_the_dark", now: 106, revealUntil: 105), Is.False);
            Assert.That(TraitorSight.ShowsHeroes(false, true, "count_in_the_dark", 102, 105), Is.False);
            Assert.That(TraitorSight.ShowsHeroes(true, true, "nannys_lullaby", 102, 105), Is.False);
        }

        [Test]
        public void Traitor_always_sees_lit_beams_in_the_count() =>
            Assert.That((TraitorSight.ShowsBeams(true, true, "count_in_the_dark"), TraitorSight.ShowsBeams(true, true, "nannys_lullaby")), Is.EqualTo((true, false)));

        [Test]
        public void Waiting_traitor_sees_nothing()
        {
            Assert.That(TraitorSight.ShowsBeams(true, false, "count_in_the_dark"), Is.False);
            Assert.That(TraitorSight.ShowsHeroes(true, false, "count_in_the_dark", 102, 105), Is.False);
        }
    }
}
