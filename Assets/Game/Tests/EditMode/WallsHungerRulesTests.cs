using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class WallsHungerRulesTests
    {
        static HauntSnapshot Heroes(int living) => new(living, false, false);

        [Test]
        public void Boss_dead_means_heroes_win() =>
            Assert.That(WallsHungerRules.Evaluate(Heroes(2), bossAlive: false), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void All_heroes_dead_means_monsters_win() =>
            Assert.That(WallsHungerRules.Evaluate(Heroes(0), bossAlive: true), Is.EqualTo(HauntWinner.Monsters));

        [Test]
        public void Boss_and_last_hero_dying_together_favours_heroes() =>
            Assert.That(WallsHungerRules.Evaluate(Heroes(0), bossAlive: false), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Game_goes_on_otherwise() =>
            Assert.That(WallsHungerRules.Evaluate(Heroes(1), bossAlive: true), Is.EqualTo(HauntWinner.None));

        [Test]
        public void Traitor_state_does_not_matter_in_the_boss_haunt() =>
            Assert.That(WallsHungerRules.Evaluate(new HauntSnapshot(2, false, true), bossAlive: true), Is.EqualTo(HauntWinner.None));
    }
}
