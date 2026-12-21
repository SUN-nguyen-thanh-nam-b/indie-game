using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomDressingPlanTests
    {
        const float LowContainer = 1.2f;

        static IEnumerable<string> RoomIds() =>
            AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset").AllRooms.Select(room => room.Id);

        [Test]
        public void No_prop_crosses_an_interior_wall()
        {
            var crossing = RoomIds().SelectMany(id => RoomDressing.For(id)
                .Where(prop => RoomPlanTestGeometry.Hits(prop.Position, prop.Footprint, RoomPlanTestGeometry.WallBlocks(RoomPlans.For(id))))
                .Select(prop => $"{id}:{prop.Prop}@{prop.Position}"));
            Assert.That(crossing, Is.Empty);
        }

        [Test]
        public void No_prop_blocks_a_doorway()
        {
            var blocking = RoomIds().SelectMany(id => RoomDressing.For(id)
                .Where(prop => RoomPlanTestGeometry.Hits(prop.Position, prop.Footprint, RoomPlanTestGeometry.DoorwayLanes(RoomPlans.For(id))))
                .Select(prop => $"{id}:{prop.Prop}@{prop.Position}"));
            Assert.That(blocking, Is.Empty);
        }

        [Test]
        public void No_container_crosses_an_interior_wall_or_doorway()
        {
            var bad = new List<string>();
            foreach (var id in RoomIds())
            {
                var plan = RoomPlans.For(id);
                var blocks = RoomPlanTestGeometry.WallBlocks(plan).Concat(RoomPlanTestGeometry.DoorwayLanes(plan)).ToList();
                bad.AddRange(RoomContainers.For(id)
                    .Where(spot => RoomPlanTestGeometry.Hits(spot.Position, RoomContainers.Footprint(spot), blocks))
                    .Select(spot => $"{id}:{spot.Kind}@{spot.Position}"));
            }

            Assert.That(bad, Is.Empty);
        }

        [Test]
        public void Containers_face_open_floor()
        {
            var bad = new List<string>();
            foreach (var id in RoomIds())
            {
                var plan = RoomPlans.For(id);
                var spots = RoomContainers.For(id);
                var solids = RoomDressing.For(id).Where(prop => prop.Solid).ToList();
                foreach (var spot in spots)
                {
                    var front = RoomPlanTestGeometry.Front(spot);
                    var sameArea = RoomPlanTestGeometry.InsideAnyArea(plan, spot.Position, out var home)
                        && RoomPlanWalls.Usable(plan, home).Contains(front);
                    var underProp = solids.Any(prop => new Rect(prop.Position - prop.Footprint / 2f, prop.Footprint).Contains(front));
                    var underContainer = spots.Any(other => other.Height < LowContainer
                        && new Rect(other.Position - RoomContainers.Footprint(other) / 2f, RoomContainers.Footprint(other)).Contains(front));
                    if (!sameArea || underProp || underContainer)
                    {
                        bad.Add($"{id}:{spot.Kind}@{spot.Position} area={sameArea} prop={underProp} container={underContainer}");
                    }
                }
            }

            Assert.That(bad, Is.Empty);
        }
    }
}
