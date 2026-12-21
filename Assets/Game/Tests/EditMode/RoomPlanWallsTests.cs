using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomPlanWallsTests
    {
        const float Tolerance = 1e-3f;
        const float Inner = RoomClearance.InnerHalf;

        internal static RoomPlan Halves(params AreaLink[] links) => new(new[]
        {
            new RoomArea("a", Rect.MinMaxRect(-Inner, -Inner, 0f, Inner), default),
            new RoomArea("b", Rect.MinMaxRect(0f, -Inner, Inner, Inner), default),
        }, links);

        internal static RoomPlan Whole() => new(new[] { new RoomArea("a", Rect.MinMaxRect(-Inner, -Inner, Inner, Inner), default) }, new AreaLink[0]);

        [Test]
        public void Two_areas_sharing_an_edge_get_one_wall()
        {
            var walls = RoomPlanWalls.Interior(Halves());

            Assert.That(walls.Count, Is.EqualTo(1));
            AssertPoint(walls[0].From, new Vector2(0f, -Inner));
            AssertPoint(walls[0].To, new Vector2(0f, Inner));
        }

        [Test]
        public void Link_cuts_a_doorway_in_the_wall()
        {
            var plan = Halves(new AreaLink("a", "b", 0f));
            var walls = RoomPlanWalls.Interior(plan);
            var doorways = RoomPlanWalls.Doorways(plan);

            Assert.That(walls.Count, Is.EqualTo(2));
            AssertPoint(walls[0].To, new Vector2(0f, -HouseGrid.DoorWidth / 2f));
            AssertPoint(walls[1].From, new Vector2(0f, HouseGrid.DoorWidth / 2f));
            Assert.That(doorways.Count, Is.EqualTo(1));
            AssertPoint(doorways[0].Center, Vector2.zero);
            Assert.That(doorways[0].AlongX, Is.False);
        }

        [Test]
        public void Open_link_leaves_no_wall()
        {
            var plan = Halves(new AreaLink("a", "b", 0f, open: true));

            Assert.That(RoomPlanWalls.Interior(plan), Is.Empty);
            Assert.That(RoomPlanWalls.Doorways(plan), Is.Empty);
        }

        [Test]
        public void Outer_edges_get_no_interior_wall()
        {
            Assert.That(RoomPlanWalls.Interior(Whole()), Is.Empty);
        }

        [Test]
        public void Faces_cover_both_sides_with_inward_normals()
        {
            var faces = RoomPlanWalls.Faces(Halves(), DoorMask.None);
            var middle = faces.Where(face => Mathf.Abs(face.From.x) < 1f && Mathf.Abs(face.To.x) < 1f).ToList();

            Assert.That(faces.Count, Is.EqualTo(8));
            Assert.That(middle.Count, Is.EqualTo(2));
            var a = middle.Single(face => face.AreaId == "a");
            var b = middle.Single(face => face.AreaId == "b");
            Assert.That(a.From.x, Is.EqualTo(-RoomPlanWalls.Thickness / 2f).Within(Tolerance));
            AssertPoint(a.Normal, Vector2.left);
            Assert.That(b.From.x, Is.EqualTo(RoomPlanWalls.Thickness / 2f).Within(Tolerance));
            AssertPoint(b.Normal, Vector2.right);
        }

        [Test]
        public void Faces_skip_outer_door_gaps()
        {
            var faces = RoomPlanWalls.Faces(Whole(), DoorMask.North);
            var north = faces.Where(face => face.From.y > Inner - Tolerance && face.To.y > Inner - Tolerance)
                .OrderBy(face => face.From.x).ToList();

            Assert.That(faces.Count, Is.EqualTo(5));
            Assert.That(north.Count, Is.EqualTo(2));
            Assert.That(north[0].To.x, Is.EqualTo(-HouseGrid.DoorWidth / 2f).Within(Tolerance));
            Assert.That(north[1].From.x, Is.EqualTo(HouseGrid.DoorWidth / 2f).Within(Tolerance));
            AssertPoint(north[0].Normal, Vector2.down);
        }

        [Test]
        public void Usable_shrinks_only_walled_edges()
        {
            var walled = RoomPlanWalls.Usable(Halves(), "a");
            var open = RoomPlanWalls.Usable(Halves(new AreaLink("a", "b", 0f, open: true)), "a");

            Assert.That(walled.xMax, Is.EqualTo(-RoomPlanWalls.Thickness / 2f).Within(Tolerance));
            Assert.That(walled.xMin, Is.EqualTo(-Inner).Within(Tolerance));
            Assert.That(walled.yMax, Is.EqualTo(Inner).Within(Tolerance));
            Assert.That(open.xMax, Is.EqualTo(0f).Within(Tolerance));
        }

        static void AssertPoint(Vector2 actual, Vector2 expected)
        {
            Assert.That(Vector2.Distance(actual, expected), Is.LessThan(Tolerance), $"expected {expected} got {actual}");
        }
    }
}
