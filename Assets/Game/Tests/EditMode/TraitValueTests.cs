using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class TraitValueTests
    {
        [Test]
        public void Losing_within_range_lowers_level()
        {
            Assert.That(new TraitValue(4, 0).Apply(-2), Is.EqualTo(new TraitValue(2, 0)));
        }

        [Test]
        public void Losing_past_minimum_records_debt()
        {
            Assert.That(new TraitValue(2, 0).Apply(-3), Is.EqualTo(new TraitValue(1, 2)));
        }

        [Test]
        public void Losing_at_minimum_adds_to_debt()
        {
            Assert.That(new TraitValue(1, 2).Apply(-1), Is.EqualTo(new TraitValue(1, 3)));
        }

        [Test]
        public void Gaining_pays_debt_first()
        {
            Assert.That(new TraitValue(1, 2).Apply(3), Is.EqualTo(new TraitValue(2, 0)));
        }

        [Test]
        public void Gaining_less_than_debt_only_reduces_debt()
        {
            Assert.That(new TraitValue(1, 3).Apply(2), Is.EqualTo(new TraitValue(1, 1)));
        }

        [Test]
        public void Gaining_stops_at_maximum()
        {
            Assert.That(new TraitValue(7, 0).Apply(3), Is.EqualTo(new TraitValue(8, 0)));
        }

        [Test]
        public void Zero_changes_nothing()
        {
            Assert.That(new TraitValue(1, 2).Apply(0), Is.EqualTo(new TraitValue(1, 2)));
        }

        [Test]
        public void Range_is_one_to_eight_starting_at_four()
        {
            Assert.That((TraitValue.Min, TraitValue.Max, TraitValue.Start), Is.EqualTo((1, 8, 4)));
        }
    }
}
