using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomMessTests
    {
        const float WallReach = 0.3f;
        const float Epsilon = 1e-3f;
        const DoorMask AllDoors = DoorMask.North | DoorMask.East | DoorMask.South | DoorMask.West;
        static readonly string[] Toppled = { "chair_toppled", "stool_toppled" };

        static IEnumerable<string> RoomIds() =>
            UnityEditor.AssetDatabase.LoadAssetAtPath<Game.House.RoomCatalog>("Assets/Game/House/RoomCatalog.asset").AllRooms.Select(room => room.Id);

        static List<PropPlacement> Mess(string roomId) => RoomDressing.For(roomId).Where(prop => RoomMess.Pieces.Contains(prop.Prop)).ToList();

        static Rect? AreaOf(RoomPlan plan, Vector2 position) =>
            plan.Areas.Select(area => RoomPlanWalls.Usable(plan, area.Id)).Where(usable => usable.Contains(position)).Cast<Rect?>().FirstOrDefault();

        [Test]
        public void Pieces_are_the_sixteen_mess_props()
        {
            Assert.That(RoomMess.Pieces, Is.EquivalentTo(MessPropsTests.Clutter.Concat(MessPropsTests.Solid)));
            Assert.That(RoomMess.SackAndDirt, Is.EquivalentTo(new[]
                { "sack_full", "sack_slumped", "sack_stack", "sack_torn", "dirt_pile", "sand_pile", "coal_spill" }));
        }

        [TestCase(4f, 4f, Aging.Light, 4)]
        [TestCase(4f, 4f, Aging.Heavy, 6)]
        [TestCase(1f, 1f, Aging.Light, 1)]
        [TestCase(1.5f, 10f, Aging.Heavy, 1)]
        [TestCase(1.6f, 10f, Aging.Light, 4)]
        public void Piece_count_follows_floor_area(float width, float depth, Aging aging, int expected)
        {
            Assert.That(RoomMess.Count(new Rect(0f, 0f, width, depth), aging), Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Mess_follows_room_aging(string roomId)
        {
            var least = RoomAging.For(roomId) == Aging.Heavy ? 30 : 20;
            Assert.That(Mess(roomId).Count, Is.GreaterThanOrEqualTo(least));
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Sacks_and_dirt_stay_in_storage(string roomId)
        {
            var plan = RoomPlans.For(roomId);
            var stores = plan.Areas.Where(area => RoomMess.StorageAreas.Contains(area.Id)).Select(area => RoomPlanWalls.Usable(plan, area.Id)).ToList();
            var stray = Mess(roomId).Where(prop => RoomMess.SackAndDirt.Contains(prop.Prop) && !stores.Any(store => store.Contains(prop.Position)))
                .Select(prop => $"{prop.Prop}@{prop.Position}").ToList();
            Assert.That(stray, Is.Empty);
        }

        [TestCase("kitchen")]
        [TestCase("pantry")]
        public void Storage_rooms_hold_sacks_and_dirt(string roomId)
        {
            var names = Mess(roomId).Select(prop => prop.Prop).ToList();
            Assert.That(names.Any(name => name.StartsWith("sack_")), Is.True);
            Assert.That(names.Any(name => name is "dirt_pile" or "sand_pile" or "coal_spill"), Is.True);
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Every_room_has_a_toppled_piece(string roomId)
        {
            var plan = RoomPlans.For(roomId);
            var toppled = RoomDressing.For(roomId).Where(prop => Toppled.Contains(prop.Prop)).ToList();
            var areas = RoomMess.ToppleAreas(plan).Select(area => RoomPlanWalls.Usable(plan, area)).ToList();
            var first = areas.FindIndex(usable => toppled.Any(prop => usable.Contains(prop.Position)));

            Assert.That(toppled.Count, Is.InRange(1, 2));
            Assert.That(first, Is.GreaterThanOrEqualTo(0), "toppled outside the side areas");
            Assert.That(toppled.All(prop => areas[first].Contains(prop.Position)), Is.True, "toppled pieces split over areas");
            Assert.That(areas.Count - first, Is.GreaterThan(areas.Count / 2), $"toppled in a small area, #{first}");
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Fallen_beams_only_in_heavy_rooms(string roomId)
        {
            if (RoomAging.For(roomId) != Aging.Heavy)
            {
                Assert.That(Mess(roomId).Count(prop => prop.Prop == "fallen_beam"), Is.Zero);
            }
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Mess_hugs_the_walls(string roomId)
        {
            var plan = RoomPlans.For(roomId);
            var loose = Mess(roomId).Where(prop => !Toppled.Contains(prop.Prop)).Where(prop =>
            {
                var usable = AreaOf(plan, prop.Position).Value;
                var min = prop.Position - prop.Footprint / 2f;
                var max = prop.Position + prop.Footprint / 2f;
                var gap = Mathf.Min(Mathf.Min(min.x - usable.xMin, usable.xMax - max.x), Mathf.Min(min.y - usable.yMin, usable.yMax - max.y));
                return gap > WallReach + Epsilon;
            }).Select(prop => $"{prop.Prop}@{prop.Position}").ToList();
            Assert.That(loose, Is.Empty);
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Solid_mess_lines_up_with_a_wall(string roomId)
        {
            var plan = RoomPlans.For(roomId);
            var askew = Mess(roomId).Where(prop => prop.Solid && !Toppled.Contains(prop.Prop)).Where(prop =>
            {
                var usable = AreaOf(plan, prop.Position).Value;
                var min = prop.Position - prop.Footprint / 2f;
                var max = prop.Position + prop.Footprint / 2f;
                var turn = prop.Prop == "fallen_beam" ? 90f : 0f;
                var walls = new[] { (min.y - usable.yMin, 0f), (usable.yMax - max.y, 180f), (min.x - usable.xMin, 90f), (usable.xMax - max.x, 270f) };
                return !walls.Any(wall => wall.Item1 <= WallReach + Epsilon && Mathf.Abs(Mathf.DeltaAngle(prop.Yaw, wall.Item2 + turn)) < 0.5f);
            }).Select(prop => $"{prop.Prop}@{prop.Position} yaw {prop.Yaw}").ToList();
            Assert.That(askew, Is.Empty);
        }

        [Test]
        public void Mess_keeps_lanes_and_has_no_collider()
        {
            foreach (var roomId in RoomIds())
            {
                var plan = RoomPlans.For(roomId);
                var lanes = RoomPlanTestGeometry.DoorwayLanes(plan);
                var fronts = RoomContainers.For(roomId).Select(RoomPlanTestGeometry.FrontZone).ToList();
                foreach (var prop in Mess(roomId))
                {
                    var label = $"{roomId}:{prop.Prop}@{prop.Position}";
                    Assert.That(prop.Solid, Is.EqualTo(!PropSizes.IsClutter(prop.Prop)), label);
                    Assert.That(RoomDressing.Blocks(prop, AllDoors, false, false), Is.False, label);
                    Assert.That(RoomPlanTestGeometry.Hits(prop.Position, prop.Footprint, lanes), Is.False, label);
                    Assert.That(RoomPlanTestGeometry.Hits(prop.Position, prop.Footprint, fronts), Is.False, label);
                }
            }
        }
    }
}
