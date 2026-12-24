using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class LullabyRulesTests
    {
        [Test]
        public void Traitor_death_same_tick_as_third_cradle_heroes_win() =>
            Assert.That(LullabyRules.Evaluate(new HauntSnapshot(2, false, true), 3), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Three_asleep_traitor_wins() =>
            Assert.That(LullabyRules.Evaluate(new HauntSnapshot(2, true, true), 3), Is.EqualTo(HauntWinner.Traitor));

        [Test]
        public void Traitor_gone_heroes_win() =>
            Assert.That(LullabyRules.Evaluate(new HauntSnapshot(2, false, false), 0), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void No_heroes_left_traitor_wins() =>
            Assert.That(LullabyRules.Evaluate(new HauntSnapshot(0, true, true), 1), Is.EqualTo(HauntWinner.Traitor));

        [Test]
        public void Two_asleep_goes_on() =>
            Assert.That(LullabyRules.Evaluate(new HauntSnapshot(2, true, true), 2), Is.EqualTo(HauntWinner.None));

        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(4, 2)]
        [TestCase(1, 1)]
        public void Shades_are_half_the_heroes_rounded_up(int heroes, int shades) =>
            Assert.That(LullabyRules.ShadeCount(heroes), Is.EqualTo(shades));
    }
}
