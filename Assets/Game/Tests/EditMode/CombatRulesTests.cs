using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CombatRulesTests
    {
        [TestCase(CombatSide.Hero, CombatSide.Traitor)]
        [TestCase(CombatSide.Traitor, CombatSide.Hero)]
        [TestCase(CombatSide.Hero, CombatSide.Monster)]
        [TestCase(CombatSide.Monster, CombatSide.Hero)]
        public void Heroes_and_their_enemies_are_hostile(CombatSide attacker, CombatSide target)
        {
            Assert.That(CombatRules.AreHostile(attacker, target), Is.True);
        }

        [TestCase(CombatSide.Hero, CombatSide.Hero)]
        [TestCase(CombatSide.Traitor, CombatSide.Monster)]
        [TestCase(CombatSide.Monster, CombatSide.Traitor)]
        [TestCase(CombatSide.Monster, CombatSide.Monster)]
        public void Same_side_and_allies_are_not_hostile(CombatSide attacker, CombatSide target)
        {
            Assert.That(CombatRules.AreHostile(attacker, target), Is.False);
        }
    }
}
