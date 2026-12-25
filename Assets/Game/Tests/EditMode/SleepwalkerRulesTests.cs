using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class SleepwalkerRulesTests
    {
        static readonly HauntSnapshot Playing = new(2, false, false);

        static (string, GridCell) Room(string id, int x, int z, int floor = 0) => (id, new GridCell(x, z, floor));

        [Test]
        public void Nursery_to_chapel_when_both_are_open_and_apart()
        {
            var rooms = new List<(string, GridCell)> { Room("hall", 0, 0), Room("chapel", 2, 0), Room("attic", 5, 5), Room("nursery", 0, 1) };
            Assert.That(SleepwalkerRules.PickWay(rooms), Is.EqualTo((new GridCell(0, 1, 0), new GridCell(2, 0, 0))));
        }

        [Test]
        public void Close_nursery_and_chapel_fall_back_to_the_farthest_pair()
        {
            var rooms = new List<(string, GridCell)> { Room("hall", 0, 0), Room("nursery", 1, 0), Room("chapel", 1, 1), Room("attic", 1, 1, 1) };
            Assert.That(SleepwalkerRules.PickWay(rooms), Is.EqualTo((new GridCell(0, 0, 0), new GridCell(1, 1, 1))));
        }

        [TestCase(1.9f, false, false)]
        [TestCase(2.1f, false, true)]
        [TestCase(12f, false, true)]
        [TestCase(12.1f, false, false)]
        [TestCase(5f, true, false)]
        public void Ada_walks_behind_a_leader_who_is_near_and_dark(float distance, bool lit, bool walks) =>
            Assert.That(SleepwalkerRules.Walks(distance, lit), Is.EqualTo(walks));

        [TestCase(false, 10, 0, false)]
        [TestCase(true, 10, 0, true)]
        [TestCase(true, 10, 10.1, false)]
        [TestCase(true, 13.1, 13, true)]
        public void Shades_touch_only_a_led_unguarded_child(bool led, double now, double guardedUntil, bool touchable) =>
            Assert.That(SleepwalkerRules.CanTouch(led, now, guardedUntil), Is.EqualTo(touchable));

        [Test]
        public void Arrival_needs_five_seconds_in_a_row()
        {
            Assert.That(SleepwalkerRules.Arrive(4.5f, 0.25f, true, true), Is.EqualTo(4.75f));
            Assert.That(SleepwalkerRules.Arrive(4.5f, 0.25f, true, false), Is.EqualTo(0f));
            Assert.That(SleepwalkerRules.Arrive(4.5f, 0.25f, false, true), Is.EqualTo(0f));
        }

        [TestCase(5f, 3, HauntWinner.Heroes)]
        [TestCase(4.9f, 3, HauntWinner.Monsters)]
        [TestCase(4.9f, 2, HauntWinner.None)]
        public void Arriving_beats_the_third_touch(float arrived, int touches, HauntWinner winner) =>
            Assert.That(SleepwalkerRules.Evaluate(Playing, arrived, touches), Is.EqualTo(winner));

        [Test]
        public void Nobody_left_loses() =>
            Assert.That(SleepwalkerRules.Evaluate(new HauntSnapshot(0, false, false), 0f, 0), Is.EqualTo(HauntWinner.Monsters));
    }
}
