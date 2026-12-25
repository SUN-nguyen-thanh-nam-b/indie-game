using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class EchoInTheWireRulesTests
    {
        [Test]
        public void Last_hero_dies_with_the_third_bell_boss_wins() =>
            Assert.That(EchoInTheWireRules.Evaluate(new HauntSnapshot(0, false, false), 3, true), Is.EqualTo(HauntWinner.Monsters));

        [Test]
        public void Three_bells_or_a_dead_boss_heroes_win() =>
            Assert.That((EchoInTheWireRules.Evaluate(new HauntSnapshot(2, false, false), 3, true), EchoInTheWireRules.Evaluate(new HauntSnapshot(2, false, false), 1, false)),
                Is.EqualTo((HauntWinner.Heroes, HauntWinner.Heroes)));

        [Test]
        public void Two_bells_and_a_living_boss_go_on() =>
            Assert.That(EchoInTheWireRules.Evaluate(new HauntSnapshot(2, false, false), 2, true), Is.EqualTo(HauntWinner.None));
    }
}
