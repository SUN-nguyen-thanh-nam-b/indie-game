using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class LivingTests
    {
        sealed class FakeFighter : MonoBehaviour, IDamageable
        {
            public bool Alive = true;
            public CombatSide Side => CombatSide.Hero;
            public bool IsAlive => Alive;
            public int DefenceLevel(AttackKind kind) => 1;
            public void TakeHitServer(int damage, AttackKind kind) { }
        }

        GameObject actor;

        [SetUp]
        public void SetUp() => actor = new GameObject("actor");

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(actor);

        [Test]
        public void Living_fighter_can_act()
        {
            actor.AddComponent<FakeFighter>();
            Assert.That(Living.Is(actor.transform), Is.True);
        }

        [Test]
        public void Ghost_cannot_act()
        {
            actor.AddComponent<FakeFighter>().Alive = false;
            Assert.That(Living.Is(actor.transform), Is.False);
        }

        [Test]
        public void Actor_without_a_life_counts_as_living()
        {
            Assert.That(Living.Is(actor.transform), Is.True);
        }
    }
}
