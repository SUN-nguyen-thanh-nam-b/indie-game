using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomPlansTests
    {
        const float Inner = RoomClearance.InnerHalf;
        static readonly string[] StairRooms = { "stairs_lower", "stairs_upper" };

        static IEnumerable<RoomDefinition> Rooms() =>
            AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset").AllRooms;

        static IEnumerable<(string id, RoomPlan plan)> Plans() => Rooms().Select(room => (room.Id, RoomPlans.For(room.Id)));

        [Test]
        public void Every_catalog_room_has_a_plan()
        {
            var ids = Rooms().Select(room => room.Id).ToList();
            Assert.That(ids.Count, Is.EqualTo(15));
            Assert.That(ids.Where(id => !RoomPlans.Has(id)), Is.Empty);
        }

        [Test]
        public void Areas_stay_inside_the_room()
        {
            var house = Rect.MinMaxRect(-Inner, -Inner, Inner, Inner);
            var outside = Plans().SelectMany(p => p.plan.Areas.Where(area => !Inside(house, area.Bounds)).Select(area => $"{p.id}/{area.Id}"));
            Assert.That(outside, Is.Empty);
        }

        [Test]
        public void Areas_do_not_overlap()
        {
            var overlaps = new List<string>();
            foreach (var (id, plan) in Plans())
            {
                for (var i = 0; i < plan.Areas.Count; i++)
                {
                    for (var j = i + 1; j < plan.Areas.Count; j++)
                    {
                        if (OverlapArea(plan.Areas[i].Bounds, plan.Areas[j].Bounds) > 1e-3f)
                        {
                            overlaps.Add($"{id}: {plan.Areas[i].Id} x {plan.Areas[j].Id}");
                        }
                    }
                }
            }

            Assert.That(overlaps, Is.Empty);
        }

        [Test]
        public void Areas_cover_the_floor()
        {
            foreach (var (id, plan) in Plans())
            {
                var covered = plan.Areas.Sum(area => area.Bounds.width * area.Bounds.height);
                Assert.That(covered, Is.EqualTo(4f * Inner * Inner).Within(0.01f), id);
            }
        }

        [Test]
        public void Every_area_is_reachable()
        {
            Assert.That(Plans().Where(p => !RoomPlanRules.Reachable(p.plan)).Select(p => p.id), Is.Empty);
        }

        [Test]
        public void Areas_are_wide_enough()
        {
            var narrow = Plans().SelectMany(p => p.plan.Areas
                .Where(area => Mathf.Min(RoomPlanWalls.Usable(p.plan, area.Id).width, RoomPlanWalls.Usable(p.plan, area.Id).height) < RoomPlanRules.MinWidth)
                .Select(area => $"{p.id}/{area.Id}"));
            Assert.That(narrow, Is.Empty);
        }

        [Test]
        public void Links_fit_their_wall()
        {
            var bad = Plans().SelectMany(p => p.plan.Links.Where(link => !RoomPlanRules.LinkFits(p.plan, link)).Select(link => $"{p.id}: {link.A}-{link.B}@{link.Along}"));
            Assert.That(bad, Is.Empty);
        }

        [Test]
        public void Main_area_holds_the_center_clearing()
        {
            var bad = Plans().Where(p => !StairRooms.Contains(p.id) && !RoomPlanRules.HoldsCenterClearing(p.plan)).Select(p => p.id);
            Assert.That(bad, Is.Empty);
        }

        [Test]
        public void Door_lanes_stay_in_one_area()
        {
            var bad = Rooms().Where(room => !RoomPlanRules.HoldsDoorLanes(RoomPlans.For(room.Id), room.Doors)).Select(room => room.Id);
            Assert.That(bad, Is.Empty);
        }

        [TestCaseSource(nameof(StairRooms))]
        public void Stair_zone_stays_in_one_area(string roomId)
        {
            Assert.That(RoomPlanRules.HoldsStairZone(RoomPlans.For(roomId)), Is.True);
        }

        [Test]
        public void Each_room_has_three_to_seven_areas()
        {
            var bad = Plans().Where(p => p.plan.Areas.Count < 3 || p.plan.Areas.Count > 7).Select(p => $"{p.id}={p.plan.Areas.Count}");
            Assert.That(bad, Is.Empty);
        }

        [Test]
        public void Area_ids_are_unique_within_a_room()
        {
            var bad = Plans().Where(p => p.plan.Areas.Select(area => area.Id).Distinct().Count() != p.plan.Areas.Count).Select(p => p.id);
            Assert.That(bad, Is.Empty);
        }

        [Test]
        public void Unknown_room_has_no_plan()
        {
            Assert.That(RoomPlans.Has("attic"), Is.False);
            Assert.Throws<System.ArgumentException>(() => RoomPlans.For("attic"));
        }

        static bool Inside(Rect outer, Rect inner) =>
            inner.xMin >= outer.xMin - 1e-3f && inner.xMax <= outer.xMax + 1e-3f && inner.yMin >= outer.yMin - 1e-3f && inner.yMax <= outer.yMax + 1e-3f;

        static float OverlapArea(Rect a, Rect b) =>
            Mathf.Max(0f, Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin)) * Mathf.Max(0f, Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin));
    }
}
