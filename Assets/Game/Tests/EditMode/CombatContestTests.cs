using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CombatContestTests
    {
        [TestCase(5, 3, 2)]
        [TestCase(9, 3, 2)]
        [TestCase(4, 3, 1)]
        [TestCase(3, 3, 0)]
        [TestCase(2, 4, 0)]
        public void Damage_is_the_difference_capped_at_two(int attack, int defend, int damage)
        {
            Assert.That(CombatContest.DamageFor(attack, defend), Is.EqualTo(damage));
        }

        [TestCase(0, 1)]
        [TestCase(-2, 1)]
        [TestCase(5, 5)]
        public void At_least_one_die(int level, int dice)
        {
            Assert.That(CombatContest.DiceFor(level), Is.EqualTo(dice));
        }

        [Test]
        public void Physical_rolls_might_psychic_rolls_sanity()
        {
            Assert.That(CombatContest.RollTrait(AttackKind.Physical), Is.EqualTo(Trait.Might));
            Assert.That(CombatContest.RollTrait(AttackKind.Psychic), Is.EqualTo(Trait.Sanity));
        }

        [TestCase(7)]
        [TestCase(11)]
        [TestCase(23)]
        public void Resolve_rolls_attacker_then_defender(int seed)
        {
            var expected = new System.Random(seed);
            var attack = Dice.Roll(4, expected).Sum();
            var defend = Dice.Roll(1, expected).Sum();

            Assert.That(CombatContest.Resolve(4, 0, new System.Random(seed)), Is.EqualTo(CombatContest.DamageFor(attack, defend)));
        }

        [Test]
        public void Resolve_hits_sometimes_and_misses_sometimes()
        {
            var random = new System.Random(42);
            var results = Enumerable.Range(0, 200).Select(_ => CombatContest.Resolve(4, 4, random)).ToList();

            Assert.That(results, Has.Some.EqualTo(0));
            Assert.That(results, Has.Some.GreaterThan(0));
            Assert.That(results, Has.All.InRange(0, CombatContest.MaxDamage));
        }
    }
}
