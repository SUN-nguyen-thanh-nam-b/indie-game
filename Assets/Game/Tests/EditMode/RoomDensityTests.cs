using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomDensityTests
    {
        const int MinPropsPerRoom = 32;
        const int FinalPropsPerRoom = 70;
        const float LargeArea = 6f;
        const float WindowHeight = 0.9f;
        const float WallReach = 0.1f;
        static readonly string[] Windows = { "fake_window", "boarded_window" };

        static IEnumerable<string> RoomIds() =>
            AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset").AllRooms.Select(room => room.Id);

        [Test]
        public void Rooms_meet_prop_density()
        {
            var sparse = RoomIds().Where(id => RoomDressing.RealItemCount(id) < MinPropsPerRoom)
                .Select(id => $"{id}={RoomDressing.RealItemCount(id)}").ToList();
            Assert.That(sparse, Is.Empty);
        }

        [Test]
        public void Sample_rooms_reach_final_density()
        {
            foreach (var id in new[] { "parlor", "nursery" })
            {
                Assert.That(RoomDressing.RealItemCount(id), Is.GreaterThanOrEqualTo(FinalPropsPerRoom), id);
                Assert.That(RoomDressing.Unplaced(id), Is.Empty, id);
            }
        }

        [Test]
        public void Every_area_is_furnished()
        {
            var bare = new List<string>();
            foreach (var id in RoomIds())
            {
                var plan = RoomPlans.For(id);
                foreach (var area in plan.Areas)
                {
                    var usable = RoomPlanWalls.Usable(plan, area.Id);
                    var needed = usable.width * usable.height >= LargeArea ? 3 : 1;
                    var count = RoomDressing.For(id).Count(prop => usable.Contains(prop.Position));
                    if (count < needed)
                    {
                        bare.Add($"{id}:{area.Id}={count}");
                    }
                }
            }

            Assert.That(bare, Is.Empty);
        }

        [Test]
        public void Every_requested_prop_finds_a_place()
        {
            var lost = RoomIds().SelectMany(id => RoomDressing.Unplaced(id).Select(prop => $"{id}:{prop}")).ToList();
            Assert.That(lost, Is.Empty, string.Join("; ", lost));
        }

        [Test]
        public void Clutter_has_no_collider()
        {
            var solid = RoomIds().SelectMany(id => RoomDressing.For(id)
                .Where(prop => PropSizes.IsClutter(prop.Prop) && prop.Solid).Select(prop => $"{id}:{prop.Prop}")).ToList();
            Assert.That(solid, Is.Empty);
        }

        [Test]
        public void Windows_hang_on_outer_walls()
        {
            var windows = RoomIds().SelectMany(id => RoomDressing.For(id).Where(prop => Windows.Contains(prop.Prop))
                .Select(prop => (id, prop))).ToList();
            Assert.That(windows.Count, Is.GreaterThanOrEqualTo(15));
            foreach (var (id, window) in windows)
            {
                var reach = Mathf.Max(Mathf.Abs(window.Position.x) + window.Footprint.x / 2f, Mathf.Abs(window.Position.y) + window.Footprint.y / 2f);
                Assert.That(window.Solid, Is.False, id);
                Assert.That(window.Elevation, Is.EqualTo(WindowHeight).Within(1e-4f), id);
                Assert.That(reach, Is.GreaterThan(RoomClearance.InnerHalf - WallReach), $"{id}:{window.Position}");
            }
        }
    }
}
