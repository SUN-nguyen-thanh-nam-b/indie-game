using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class LastWayOutRulesTests
    {
        static readonly GridCell Hall = new(0, 0, 0);

        [TestCase(5, 3)]
        [TestCase(4, 2)]
        [TestCase(1, 1)]
        public void One_shade_for_every_two_living(int living, int shades) => Assert.That(LastWayOutRules.ShadeCap(living), Is.EqualTo(shades));

        [Test]
        public void Door_takes_five_seconds()
        {
            Assert.That(LastWayOutRules.Advance(0f, 4.9f, true), Is.LessThan(1f));
            Assert.That(LastWayOutRules.Advance(0.5f, 2.5f, true), Is.EqualTo(1f));
        }

        [Test]
        public void Stepping_away_starts_over() => Assert.That(LastWayOutRules.Advance(0.9f, 0.1f, false), Is.Zero);

        [Test]
        public void An_unlocked_door_waits() => Assert.That(LastWayOutRules.Advance(1f, 0.1f, false), Is.EqualTo(1f));

        [Test]
        public void Key_lies_far_from_the_heroes() =>
            Assert.That(LastWayOutRules.KeyRoom(new[] { Hall, new GridCell(1, 0, 0), new GridCell(2, 0, 0) }, Hall, new[] { Vector3.zero }), Is.EqualTo(new GridCell(2, 0, 0)));

        [Test]
        public void Key_never_lies_in_the_hall()
        {
            var next = new GridCell(1, 0, 0);
            Assert.That(LastWayOutRules.KeyRoom(new[] { Hall, next }, Hall, new[] { HouseGrid.ToWorld(next) }), Is.EqualTo(next));
        }

        [Test]
        public void Open_door_wins_even_as_the_last_hero_falls() =>
            Assert.That(LastWayOutRules.Evaluate(new HauntSnapshot(0, false, false), true), Is.EqualTo(HauntWinner.Heroes));

        [Test]
        public void Shut_door_and_nobody_left_loses() =>
            Assert.That((LastWayOutRules.Evaluate(new HauntSnapshot(0, false, false), false), LastWayOutRules.Evaluate(new HauntSnapshot(1, false, false), false)),
                Is.EqualTo((HauntWinner.Monsters, HauntWinner.None)));
    }
}
