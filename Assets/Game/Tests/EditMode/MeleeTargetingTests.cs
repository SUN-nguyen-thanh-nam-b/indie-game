using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class MeleeTargetingTests
    {
        sealed class Fighter : IDamageable
        {
            public Fighter(CombatSide side, bool alive = true)
            {
                Side = side;
                IsAlive = alive;
            }

            public CombatSide Side { get; }
            public bool IsAlive { get; }
            public int DefenceLevel(AttackKind kind) => 1;
            public void TakeHitServer(int damage, AttackKind kind) { }
        }

        [Test]
        public void Picks_the_nearest_hostile()
        {
            var hero = new Fighter(CombatSide.Hero);
            var far = new Fighter(CombatSide.Traitor);
            var near = new Fighter(CombatSide.Monster);

            Assert.That(MeleeTargeting.Pick(hero, new[] { (far, 1.5f), ((IDamageable)near, 0.5f) }), Is.SameAs(near));
        }

        [Test]
        public void Skips_self_allies_and_ghosts()
        {
            var hero = new Fighter(CombatSide.Hero);
            var ally = new Fighter(CombatSide.Hero);
            var deadTraitor = new Fighter(CombatSide.Traitor, alive: false);
            var traitor = new Fighter(CombatSide.Traitor);
            var candidates = new (IDamageable, float)[] { (hero, 0f), (ally, 0.3f), (deadTraitor, 0.4f), (traitor, 1f) };

            Assert.That(MeleeTargeting.Pick(hero, candidates), Is.SameAs(traitor));
        }

        [Test]
        public void Nothing_to_hit_returns_null()
        {
            var hero = new Fighter(CombatSide.Hero);
            var candidates = new (IDamageable, float)[] { (hero, 0f), (new Fighter(CombatSide.Hero), 0.5f) };

            Assert.That(MeleeTargeting.Pick(hero, candidates), Is.Null);
            Assert.That(MeleeTargeting.Pick(hero, new (IDamageable, float)[0]), Is.Null);
        }

        [Test]
        public void Traitor_hits_heroes_but_not_monsters()
        {
            var traitor = new Fighter(CombatSide.Traitor);
            var monster = new Fighter(CombatSide.Monster);
            var hero = new Fighter(CombatSide.Hero);
            var candidates = new (IDamageable, float)[] { (monster, 0.2f), (hero, 1.2f) };

            Assert.That(MeleeTargeting.Pick(traitor, candidates), Is.SameAs(hero));
        }
    }
}
