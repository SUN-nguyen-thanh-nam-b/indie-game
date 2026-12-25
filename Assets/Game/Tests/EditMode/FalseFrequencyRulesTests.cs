using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class FalseFrequencyRulesTests
    {
        [Test]
        public void Need_is_fixed_at_start() => Assert.That((FalseFrequencyRules.Need(5), FalseFrequencyRules.Need(2)), Is.EqualTo((3, 2)));

        [Test]
        public void Levers_are_checked_before_the_last_fall() =>
            Assert.That(FalseFrequencyRules.Evaluate(new HauntSnapshot(0, true, true), 2, 2), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void No_living_hero_traitor_wins() =>
            Assert.That(FalseFrequencyRules.Evaluate(new HauntSnapshot(0, true, true), 1, 2), Is.EqualTo(HauntWinner.Traitor));

        [Test]
        public void Traitor_gone_heroes_win() =>
            Assert.That(FalseFrequencyRules.Evaluate(new HauntSnapshot(2, false, false), 0, 2), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Too_few_levers_down_goes_on() =>
            Assert.That(FalseFrequencyRules.Evaluate(new HauntSnapshot(2, true, true), 1, 2), Is.EqualTo(HauntWinner.None));
    }
}
