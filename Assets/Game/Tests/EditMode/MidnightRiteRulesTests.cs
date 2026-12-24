using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class MidnightRiteRulesTests
    {
        static HauntWinner Evaluate(int heroes, bool traitorAlive = true, bool traitorPresent = true, int seals = 0) =>
            MidnightRiteRules.Evaluate(new HauntSnapshot(heroes, traitorAlive, traitorPresent), seals);

        [Test]
        public void Traitor_dead_means_heroes_win() => Assert.That(Evaluate(2, traitorAlive: false), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Three_seals_mean_heroes_win() => Assert.That(Evaluate(1, seals: 3), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void All_heroes_dead_means_traitor_wins() => Assert.That(Evaluate(0), Is.EqualTo(HauntWinner.Traitor));

        [Test]
        public void Traitor_gone_means_heroes_win() =>
            Assert.That(Evaluate(2, traitorAlive: false, traitorPresent: false, seals: 1), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Simultaneous_end_favours_heroes()
        {
            Assert.That(Evaluate(0, traitorAlive: false), Is.EqualTo(HauntWinner.Heroes));
            Assert.That(Evaluate(0, seals: 3), Is.EqualTo(HauntWinner.Heroes));
        }

        [Test]
        public void Game_goes_on_otherwise() => Assert.That(Evaluate(2, seals: 2), Is.EqualTo(HauntWinner.None));
    }
}
