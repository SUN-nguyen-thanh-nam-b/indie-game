using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HauntOutcomeTests
    {
        const string Boss = HauntScenarios.WallsHunger;
        const string Rite = HauntScenarios.MidnightRite;

        static HauntWinner Evaluate(string scenario, int heroes, bool traitorAlive = true, bool bossAlive = true, int seals = 0) =>
            HauntOutcome.Evaluate(scenario, heroes, traitorAlive, bossAlive, seals);

        [Test]
        public void Boss_dead_means_heroes_win()
        {
            Assert.That(Evaluate(Boss, 2, bossAlive: false), Is.EqualTo(HauntWinner.Heroes));
        }

        [Test]
        public void All_heroes_dead_means_monsters_win()
        {
            Assert.That(Evaluate(Boss, 0), Is.EqualTo(HauntWinner.Monsters));
        }

        [Test]
        public void Traitor_dead_means_heroes_win()
        {
            Assert.That(Evaluate(Rite, 2, traitorAlive: false), Is.EqualTo(HauntWinner.Heroes));
        }

        [Test]
        public void Three_seals_mean_heroes_win()
        {
            Assert.That(Evaluate(Rite, 1, seals: 3), Is.EqualTo(HauntWinner.Heroes));
        }

        [Test]
        public void All_heroes_dead_means_traitor_wins()
        {
            Assert.That(Evaluate(Rite, 0), Is.EqualTo(HauntWinner.Traitor));
        }

        [Test]
        public void Traitor_gone_means_heroes_win()
        {
            Assert.That(Evaluate(Rite, 2, traitorAlive: false, seals: 1), Is.EqualTo(HauntWinner.Heroes));
        }

        [Test]
        public void Simultaneous_end_favours_heroes()
        {
            Assert.That(Evaluate(Boss, 0, bossAlive: false), Is.EqualTo(HauntWinner.Heroes));
            Assert.That(Evaluate(Rite, 0, traitorAlive: false), Is.EqualTo(HauntWinner.Heroes));
            Assert.That(Evaluate(Rite, 0, seals: 3), Is.EqualTo(HauntWinner.Heroes));
        }

        [Test]
        public void Game_goes_on_otherwise()
        {
            Assert.That(Evaluate(Boss, 1), Is.EqualTo(HauntWinner.None));
            Assert.That(Evaluate(Rite, 2, seals: 2), Is.EqualTo(HauntWinner.None));
        }

        [Test]
        public void Boss_state_does_not_matter_in_the_traitor_haunt()
        {
            Assert.That(Evaluate(Rite, 2, bossAlive: false), Is.EqualTo(HauntWinner.None));
        }

        [Test]
        public void Traitor_and_seals_do_not_matter_in_the_boss_haunt()
        {
            Assert.That(Evaluate(Boss, 2, traitorAlive: false, seals: 3), Is.EqualTo(HauntWinner.None));
        }
    }
}
