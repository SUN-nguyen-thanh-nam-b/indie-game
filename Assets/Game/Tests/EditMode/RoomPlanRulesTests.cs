using System;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomPlanRulesTests
    {
        const float Inner = RoomClearance.InnerHalf;

        static RoomPlan Ring() => new(new[]
        {
            new RoomArea("main", Rect.MinMaxRect(-3f, -3f, 3f, 3f), default),
            new RoomArea("west", Rect.MinMaxRect(-Inner, -Inner, -3f, Inner), default),
            new RoomArea("east", Rect.MinMaxRect(3f, -Inner, Inner, Inner), default),
            new RoomArea("north", Rect.MinMaxRect(-3f, 3f, 3f, Inner), default),
            new RoomArea("south", Rect.MinMaxRect(-3f, -Inner, 3f, -3f), default),
        }, new[]
        {
            new AreaLink("main", "west", 0f), new AreaLink("main", "east", 0f),
            new AreaLink("main", "north", 0f), new AreaLink("main", "south", 0f),
        });

        [Test]
        public void Unreachable_area_is_detected()
        {
            Assert.That(RoomPlanRules.Reachable(RoomPlanWallsTests.Halves()), Is.False);
            Assert.That(RoomPlanRules.Reachable(RoomPlanWallsTests.Halves(new AreaLink("a", "b", 0f))), Is.True);
            Assert.That(RoomPlanRules.Reachable(Ring()), Is.True);
        }

        [Test]
        public void Link_near_a_corner_does_not_fit()
        {
            var plan = RoomPlanWallsTests.Halves();

            Assert.That(RoomPlanRules.LinkFits(plan, new AreaLink("a", "b", 7.2f)), Is.False);
            Assert.That(RoomPlanRules.LinkFits(plan, new AreaLink("a", "b", 0f)), Is.True);
            Assert.That(RoomPlanRules.LinkFits(plan, new AreaLink("a", "b", 7.2f, open: true)), Is.True);
        }

        [Test]
        public void Link_between_areas_without_a_shared_edge_does_not_fit()
        {
            Assert.That(RoomPlanRules.LinkFits(Ring(), new AreaLink("west", "east", 0f)), Is.False);
            Assert.That(RoomPlanRules.LinkFits(Ring(), new AreaLink("main", "nowhere", 0f)), Is.False);
        }

        [Test]
        public void Wall_through_the_center_breaks_the_clearing()
        {
            Assert.That(RoomPlanRules.HoldsCenterClearing(RoomPlanWallsTests.Halves()), Is.False);
            Assert.That(RoomPlanRules.HoldsCenterClearing(Ring()), Is.True);
        }

        [Test]
        public void Door_lane_split_by_a_wall_is_rejected()
        {
            Assert.That(RoomPlanRules.HoldsDoorLanes(RoomPlanWallsTests.Halves(), DoorMask.North), Is.False);
            Assert.That(RoomPlanRules.HoldsDoorLanes(RoomPlanWallsTests.Whole(), DoorMask.North | DoorMask.West), Is.True);
            Assert.That(RoomPlanRules.HoldsDoorLanes(Ring(), DoorMask.North | DoorMask.East | DoorMask.South | DoorMask.West), Is.True);
        }

        [Test]
        public void Stair_zone_cut_by_a_wall_is_rejected()
        {
            Assert.That(RoomPlanRules.HoldsStairZone(Ring()), Is.False);
            Assert.That(RoomPlanRules.HoldsStairZone(RoomPlanWallsTests.Whole()), Is.True);
        }

        [Test]
        public void Main_is_the_area_holding_the_center()
        {
            Assert.That(Ring().Main.Id, Is.EqualTo("main"));
            Assert.That(Ring().Area("east").Bounds.xMin, Is.EqualTo(3f));
            Assert.Throws<ArgumentException>(() => Ring().Area("nowhere"));
        }
    }
}
