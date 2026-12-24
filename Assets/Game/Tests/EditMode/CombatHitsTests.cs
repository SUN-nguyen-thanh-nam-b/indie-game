using Game.Core;
using Game.Player;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CombatHitsTests
    {
        sealed class Fake : IDamageable
        {
            readonly int defence;

            public Fake(int defence) => this.defence = defence;

            public bool Alive = true;
            public int Calls;
            public int Taken;
            public AttackKind Kind = (AttackKind)(-1);

            public CombatSide Side => CombatSide.Traitor;
            public bool IsAlive => Alive;
            public int DefenceLevel(AttackKind kind) => defence;

            public void TakeHitServer(int damage, AttackKind kind)
            {
                Calls++;
                Taken += damage;
                Kind = kind;
            }
        }

        [TestCase(3)]
        [TestCase(5)]
        [TestCase(17)]
        public void Hit_applies_damage_once_and_miss_applies_none(int seed)
        {
            var target = new Fake(defence: 0);
            var damage = CombatHits.Resolve(target, 8, AttackKind.Physical, new System.Random(seed));
            Assert.That(damage, Is.InRange(0, CombatContest.MaxDamage));
            Assert.That(target.Calls, Is.EqualTo(damage > 0 ? 1 : 0));
            Assert.That(target.Taken, Is.EqualTo(damage));
            if (damage > 0)
            {
                Assert.That(target.Kind, Is.EqualTo(AttackKind.Physical));
            }
        }

        [Test]
        public void Damage_matches_the_contest_against_the_defence_level()
        {
            var target = new Fake(defence: 3);
            var expected = CombatContest.Resolve(6, 3, new System.Random(9));
            Assert.That(CombatHits.Resolve(target, 6, AttackKind.Psychic, new System.Random(9)), Is.EqualTo(expected));
        }

        [Test]
        public void A_miss_applies_nothing()
        {
            var target = new Fake(defence: 0);
            CombatHits.Apply(target, 0, AttackKind.Physical);
            Assert.That(target.Calls, Is.EqualTo(0));
            Assert.That(target.Taken, Is.EqualTo(0));
        }

        [Test]
        public void A_hit_applies_its_damage_once()
        {
            var target = new Fake(defence: 0);
            CombatHits.Apply(target, 2, AttackKind.Psychic);
            Assert.That(target.Calls, Is.EqualTo(1));
            Assert.That(target.Taken, Is.EqualTo(2));
            Assert.That(target.Kind, Is.EqualTo(AttackKind.Psychic));
        }

        [Test]
        public void Dead_target_is_not_hit()
        {
            var target = new Fake(defence: 0) { Alive = false };
            Assert.That(CombatHits.Resolve(target, 8, AttackKind.Physical, new System.Random(1)), Is.EqualTo(0));
            Assert.That(target.Calls, Is.EqualTo(0));
        }
    }
}
