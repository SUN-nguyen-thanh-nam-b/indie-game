using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class TwinRulesTests
    {
        static Vector3 At(float x) => new(x, 0f, 0f);

        [Test]
        public void Each_twin_has_half_a_boss_of_health()
        {
            var stats = TwinRules.Stats(4, false);
            Assert.That((stats.Health, stats.Dice, stats.Speed, stats.Reach), Is.EqualTo((12, 5, 3f, 1.8f)));
        }

        [Test]
        public void Together_they_throw_seven_dice() => Assert.That(TwinRules.Stats(4, true).Dice, Is.EqualTo(7));

        [Test]
        public void They_join_under_six_metres() =>
            Assert.That((TwinRules.Together(false, true, At(0), At(5.9f)), TwinRules.Together(false, true, At(0), At(6.1f))), Is.EqualTo((true, false)));

        [Test]
        public void They_stay_joined_until_seven_metres() =>
            Assert.That((TwinRules.Together(true, true, At(0), At(6.5f)), TwinRules.Together(true, true, At(0), At(7.1f))), Is.EqualTo((true, false)));

        [Test]
        public void A_fallen_twin_lends_no_strength() => Assert.That(TwinRules.Together(true, false, At(0), At(1)), Is.False);

        [TestCase(12, 6)]
        [TestCase(9, 5)]
        [TestCase(1, 1)]
        public void Rises_with_half_health_rounded_up(int max, int risen) => Assert.That(TwinRules.RisenHealth(max), Is.EqualTo(risen));

        [Test]
        public void One_down_is_not_a_win() =>
            Assert.That((TwinRules.Evaluate(new HauntSnapshot(2, false, false), false, true), TwinRules.Evaluate(new HauntSnapshot(2, false, false), true, false)),
                Is.EqualTo((HauntWinner.None, HauntWinner.None)));

        [Test]
        public void Both_down_wins_even_as_the_last_hero_falls() =>
            Assert.That(TwinRules.Evaluate(new HauntSnapshot(0, false, false), false, false), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Nobody_left_loses() => Assert.That(TwinRules.Evaluate(new HauntSnapshot(0, false, false), false, true), Is.EqualTo(HauntWinner.Monsters));
    }
}
