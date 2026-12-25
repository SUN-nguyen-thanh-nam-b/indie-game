using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class KeeperRulesTests
    {
        static readonly Vector3 Boss = new(10f, 0f, 10f);

        [Test]
        public void Living_keeper_close_by_shields_the_master() => Assert.That(KeeperRules.Shields(true, Boss + Vector3.right * 6f, Boss), Is.True);

        [Test]
        public void Dead_keeper_shields_nobody() => Assert.That(KeeperRules.Shields(false, Boss, Boss), Is.False);

        [Test]
        public void Keeper_lured_away_shields_nobody() => Assert.That(KeeperRules.Shields(true, Boss + Vector3.right * 6.1f, Boss), Is.False);

        [Test]
        public void Keeper_on_the_floor_above_shields_nobody() =>
            Assert.That(KeeperRules.Shields(true, Boss + Vector3.up * HouseGrid.FloorHeight, Boss), Is.False);

        [Test]
        public void Master_down_wins_even_as_the_last_hero_falls() =>
            Assert.That(KeeperRules.Evaluate(new HauntSnapshot(0, true, true), false), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Keeper_down_decides_nothing() => Assert.That(KeeperRules.Evaluate(new HauntSnapshot(2, false, true), true), Is.EqualTo(HauntWinner.None));

        [Test]
        public void Nobody_left_the_keeper_wins_even_while_waiting_to_return() =>
            Assert.That(KeeperRules.Evaluate(new HauntSnapshot(0, false, true), true), Is.EqualTo(HauntWinner.Traitor));
    }
}
