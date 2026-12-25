using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class HauntRoomsTests
    {
        static readonly GridCell[] StartRooms = { new(0, 0, 0), new(0, 1, 0), new(0, 1, 1) };

        [Test]
        public void Farthest_room_from_the_heroes()
        {
            var rooms = new[] { new GridCell(0, 0, 0), new GridCell(2, 0, 0), new GridCell(-1, 1, 1) };
            var heroes = new[] { new Vector3(1f, 0.1f, -2f), new Vector3(-1f, 0.1f, 2f) };

            Assert.That(HauntRooms.Farthest(rooms, heroes), Is.EqualTo(new GridCell(-1, 1, 1)));
        }

        [Test]
        public void Tie_takes_the_first_room()
        {
            var rooms = new[] { new GridCell(2, 0, 0), new GridCell(-2, 0, 0) };

            Assert.That(HauntRooms.Farthest(rooms, new[] { Vector3.zero }), Is.EqualTo(new GridCell(2, 0, 0)));
        }

        [Test]
        public void No_heroes_measures_from_the_hall()
        {
            var rooms = new[] { new GridCell(0, 0, 0), new GridCell(0, -3, 0), new GridCell(1, 0, 0) };

            Assert.That(HauntRooms.Farthest(rooms, new Vector3[0]), Is.EqualTo(new GridCell(0, -3, 0)));
        }

        [Test]
        public void Apart_room_is_far_from_the_first_and_from_the_heroes()
        {
            var first = new GridCell(3, 0, 0);
            var rooms = new[] { new GridCell(0, 0, 0), first, new GridCell(2, 0, 0), new GridCell(-1, 0, 0), new GridCell(0, 3, 0) };

            Assert.That(HauntRooms.Apart(rooms, first, new[] { Vector3.zero }), Is.EqualTo(new GridCell(0, 3, 0)));
        }

        [Test]
        public void Apart_room_falls_back_to_the_only_one()
        {
            var only = new GridCell(0, 0, 0);

            Assert.That(HauntRooms.Apart(new[] { only }, only, new[] { Vector3.zero }), Is.EqualTo(only));
        }

        [Test]
        public void Seals_prefer_rooms_outside_the_start()
        {
            var others = new[] { new GridCell(1, 0, 0), new GridCell(-1, 0, 0), new GridCell(0, -1, 0), new GridCell(1, 1, 1) };
            var seals = HauntRooms.PickSeals(StartRooms.Concat(others), StartRooms, 3, new System.Random(7));

            Assert.That(seals, Has.Count.EqualTo(3));
            Assert.That(seals, Is.SubsetOf(others));
        }

        [Test]
        public void Seals_fall_back_to_start_rooms()
        {
            var other = new GridCell(2, 0, 0);
            var seals = HauntRooms.PickSeals(StartRooms.Append(other), StartRooms, 3, new System.Random(7));

            Assert.That(seals, Has.Count.EqualTo(3));
            Assert.That(seals, Has.Member(other));
        }

        [Test]
        public void Seals_are_distinct()
        {
            for (var seed = 0; seed < 20; seed++)
            {
                var others = new[] { new GridCell(1, 0, 0), new GridCell(-1, 0, 0), new GridCell(0, -1, 0) };
                var seals = HauntRooms.PickSeals(StartRooms.Concat(others), StartRooms, 3, new System.Random(seed));

                Assert.That(seals, Is.Unique);
                Assert.That(seals, Has.Count.EqualTo(3));
            }
        }

        [Test]
        public void Seals_vary_with_the_seed()
        {
            var others = Enumerable.Range(1, 6).Select(x => new GridCell(x, 0, 0)).ToArray();
            var picks = Enumerable.Range(0, 10)
                .Select(seed => string.Join(",", HauntRooms.PickSeals(others, StartRooms, 3, new System.Random(seed))))
                .Distinct();

            Assert.That(picks.Count(), Is.GreaterThan(1));
        }

        [Test]
        public void Objectives_use_opened_rooms_only_and_fill_from_start_rooms_last()
        {
            var a = new GridCell(1, 0, 0);
            var b = new GridCell(2, 0, 0);
            var hall = new GridCell(0, 0, 0);
            var picked = HauntRooms.PickObjectives(new[] { a, hall, b }, new[] { hall }, 3, b, new System.Random(1));
            Assert.That(picked[0], Is.EqualTo(b));
            Assert.That(picked, Is.EquivalentTo(new[] { a, b, hall }));
            Assert.That(HauntRooms.PickObjectives(new[] { a }, new GridCell[0], 3, null, new System.Random(1)), Has.Count.EqualTo(1));
        }

        [Test]
        public void Start_rooms_come_after_every_other_room()
        {
            var hall = new GridCell(0, 0, 0);
            var picked = HauntRooms.PickObjectives(new[] { hall, new GridCell(1, 0, 0), new GridCell(2, 0, 0) }, new[] { hall }, 2, null, new System.Random(3));
            Assert.That(picked, Has.No.Member(hall));
        }

        [Test]
        public void Preferred_room_not_opened_is_ignored() =>
            Assert.That(HauntRooms.PickObjectives(new[] { new GridCell(1, 0, 0) }, new GridCell[0], 1, new GridCell(5, 0, 0), new System.Random(1)),
                Is.EqualTo(new[] { new GridCell(1, 0, 0) }));

        [Test]
        public void Free_rooms_skip_taken_ones_unless_nothing_is_left()
        {
            var a = new GridCell(1, 0, 0);
            var b = new GridCell(2, 0, 0);
            Assert.That(HauntRooms.Free(new[] { a, b }, new[] { b }), Is.EqualTo(new[] { a }));
            Assert.That(HauntRooms.Free(new[] { b }, new[] { b }), Is.EqualTo(new[] { b }));
        }

        [Test]
        public void Between_prefers_rooms_on_the_way_from_the_boss_to_the_heroes()
        {
            var rooms = new[] { new GridCell(-3, 0, 0), new GridCell(0, 0, 0), new GridCell(1, 0, 0), new GridCell(2, 0, 0), new GridCell(3, 0, 0) };

            Assert.That(HauntRooms.Between(rooms, new GridCell(3, 0, 0), new[] { Vector3.zero }, 2), Is.EquivalentTo(new[] { new GridCell(1, 0, 0), new GridCell(2, 0, 0) }));
        }

        [Test]
        public void Between_leaves_out_the_boss_room_and_the_heroes_room()
        {
            var rooms = new[] { new GridCell(0, 0, 0), new GridCell(1, 0, 0), new GridCell(2, 0, 0) };

            Assert.That(HauntRooms.Between(rooms, new GridCell(2, 0, 0), new[] { Vector3.zero }, 3), Is.EqualTo(new[] { new GridCell(1, 0, 0), new GridCell(1, 0, 0), new GridCell(1, 0, 0) }));
        }

        [Test]
        public void Between_falls_back_to_the_boss_room_when_nothing_else_is_open() =>
            Assert.That(HauntRooms.Between(new[] { new GridCell(0, 0, 0), new GridCell(0, 1, 0) }, new GridCell(0, 1, 0), new[] { Vector3.zero }, 1), Is.EqualTo(new[] { new GridCell(0, 1, 0) }));
    }
}
