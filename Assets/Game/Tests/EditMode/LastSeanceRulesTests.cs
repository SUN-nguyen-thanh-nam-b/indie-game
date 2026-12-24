using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class LastSeanceRulesTests
    {
        [Test]
        public void Black_candle_adds_two_knowledge_for_reading() =>
            Assert.That((LastSeanceRules.ReadingKnowledge(3, true), LastSeanceRules.ReadingKnowledge(3, false)), Is.EqualTo((5, 3)));

        [TestCase(3, 2)]
        [TestCase(5, 4)]
        [TestCase(1, 0)]
        public void Shades_are_players_minus_one(int players, int shades) =>
            Assert.That(LastSeanceRules.ShadeCount(players), Is.EqualTo(shades));

        [Test]
        public void Third_candle_and_last_death_same_tick_heroes_win() =>
            Assert.That(LastSeanceRules.Evaluate(new HauntSnapshot(0, false, false), 3), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void No_one_left_monsters_win() =>
            Assert.That(LastSeanceRules.Evaluate(new HauntSnapshot(0, false, false), 2), Is.EqualTo(HauntWinner.Monsters));

        [Test]
        public void Living_heroes_without_three_candles_go_on() =>
            Assert.That(LastSeanceRules.Evaluate(new HauntSnapshot(2, false, false), 2), Is.EqualTo(HauntWinner.None));

        [Test]
        public void Relight_takes_ninety_seconds() => Assert.That(LastSeanceRules.RelightSeconds, Is.EqualTo(90));
    }
}
