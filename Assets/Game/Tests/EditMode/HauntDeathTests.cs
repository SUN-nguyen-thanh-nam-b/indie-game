using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HauntDeathTests
    {
        static TraitSheet WithMight(int level, int debt) =>
            new(new TraitValue(level, debt), new TraitValue(4, 0), new TraitValue(4, 0), new TraitValue(4, 0));

        [Test]
        public void Dropping_to_minimum_kills()
        {
            Assert.That(HauntDeath.Kills(WithMight(2, 0), WithMight(1, 0)), Is.True);
        }

        [Test]
        public void Losing_while_at_minimum_kills()
        {
            Assert.That(HauntDeath.Kills(WithMight(1, 0), WithMight(1, 1)), Is.True);
        }

        [Test]
        public void Staying_above_minimum_is_safe()
        {
            Assert.That(HauntDeath.Kills(WithMight(4, 0), WithMight(3, 0)), Is.False);
        }

        [Test]
        public void Gaining_at_minimum_is_safe()
        {
            var before = TraitSheet.Default.Apply(Trait.Sanity, -3);
            var after = before.Apply(Trait.Sanity, 1);

            Assert.That(HauntDeath.Kills(before, after), Is.False);
        }

        [Test]
        public void Unchanged_sheet_at_minimum_is_safe()
        {
            Assert.That(HauntDeath.Kills(WithMight(1, 0), WithMight(1, 0)), Is.False);
        }

        [Test]
        public void Loss_on_another_trait_while_one_sits_at_minimum_is_safe()
        {
            var before = WithMight(1, 0);
            var after = before.Apply(Trait.Speed, -1);

            Assert.That(HauntDeath.Kills(before, after), Is.False);
        }
    }
}
