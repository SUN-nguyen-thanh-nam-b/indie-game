using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HauntSnapshotTests
    {
        [Test]
        public void Snapshot_tells_a_dead_traitor_from_a_gone_one()
        {
            var dead = HauntSnapshot.From(new[] { (true, CombatSide.Hero, false), (false, CombatSide.Traitor, true) }, traitorConnected: true);
            var gone = HauntSnapshot.From(new[] { (true, CombatSide.Hero, false) }, traitorConnected: false);
            Assert.That((dead.TraitorAlive, dead.TraitorPresent, dead.LivingHeroes), Is.EqualTo((false, true, 1)));
            Assert.That((gone.TraitorAlive, gone.TraitorPresent), Is.EqualTo((false, false)));
        }

        [Test]
        public void Dead_heroes_are_not_counted()
        {
            var snapshot = HauntSnapshot.From(new[] { (true, CombatSide.Hero, false), (false, CombatSide.Hero, false), (true, CombatSide.Traitor, true) }, true);
            Assert.That((snapshot.LivingHeroes, snapshot.TraitorAlive), Is.EqualTo((1, true)));
        }
    }
}
