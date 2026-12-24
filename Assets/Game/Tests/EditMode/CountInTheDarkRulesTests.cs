using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CountInTheDarkRulesTests
    {
        [Test]
        public void Last_chime_same_tick_as_last_death_heroes_win() =>
            Assert.That(CountInTheDarkRules.Evaluate(new HauntSnapshot(0, true, true), 6), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Dead_traitor_is_not_a_hero_win() =>
            Assert.That(CountInTheDarkRules.Evaluate(new HauntSnapshot(2, false, true), 3), Is.EqualTo(HauntWinner.None));

        [Test]
        public void Traitor_gone_while_waiting_means_heroes_win() =>
            Assert.That(CountInTheDarkRules.Evaluate(new HauntSnapshot(2, false, false), 3), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void No_one_left_before_the_last_chime_traitor_wins() =>
            Assert.That(CountInTheDarkRules.Evaluate(new HauntSnapshot(0, true, true), 5), Is.EqualTo(HauntWinner.Traitor));

        [Test]
        public void No_one_left_while_the_traitor_waits_traitor_still_wins() =>
            Assert.That(CountInTheDarkRules.Evaluate(new HauntSnapshot(0, false, true), 2), Is.EqualTo(HauntWinner.Traitor));
    }
}
