using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomDecayTests
    {
        const float VineReach = 0.5f;
        const float Epsilon = 1e-3f;
        const DoorMask AllDoors = DoorMask.North | DoorMask.East | DoorMask.South | DoorMask.West;
        static readonly string[] SampleRooms = { "parlor", "nursery" };
        static readonly string[] Windows = { "fake_window", "boarded_window" };
        static readonly string[] HeavyOnly = { "vine", "root", "cobweb_span", "mould_patch_c" };

        static List<PropPlacement> Decor(string roomId) =>
            RoomDressing.For(roomId).Where(prop => PropSizes.Group(prop.Prop) == PropSizes.DressingGroup).ToList();

        static float FloorArea(string roomId)
        {
            var plan = RoomPlans.For(roomId);
            return plan.Areas.Sum(area =>
            {
                var usable = RoomPlanWalls.Usable(plan, area.Id);
                return usable.width * usable.height;
            });
        }

        [Test]
        public void Heavy_rooms_have_more_decay()
        {
            var parlor = Decor("parlor").Count / FloorArea("parlor");
            var nursery = Decor("nursery").Count / FloorArea("nursery");

            Assert.That(parlor, Is.GreaterThan(0f));
            Assert.That(nursery, Is.GreaterThan(2f * parlor), $"nursery {nursery:F3}/m2 vs parlor {parlor:F3}/m2");
        }

        [Test]
        public void Decay_follows_the_room_aging()
        {
            var parlor = Decor("parlor").Select(prop => prop.Prop).ToList();
            var nursery = Decor("nursery").Select(prop => prop.Prop).ToList();

            Assert.That(parlor.Where(HeavyOnly.Contains), Is.Empty);
            Assert.That(parlor, Does.Contain("cobweb").And.Contain("cobweb_drape").And.Contain("mould_patch_a").And.Contain("weed_tuft"));
            Assert.That(HeavyOnly.Where(prop => !nursery.Contains(prop)), Is.Empty);
        }

        [Test]
        public void Dressing_has_no_collider_and_keeps_lanes()
        {
            foreach (var roomId in SampleRooms)
            {
                var plan = RoomPlans.For(roomId);
                var lanes = RoomPlanTestGeometry.DoorwayLanes(plan);
                var fronts = RoomContainers.For(roomId).Select(RoomPlanTestGeometry.FrontZone).ToList();
                var decor = Decor(roomId);
                Assert.That(decor, Is.Not.Empty, roomId);
                foreach (var prop in decor)
                {
                    var label = $"{roomId}:{prop.Prop}@{prop.Position}";
                    Assert.That(prop.Solid, Is.False, label);
                    Assert.That(RoomDressing.Blocks(prop, AllDoors, false, false), Is.False, label);
                    Assert.That(RoomPlanTestGeometry.Hits(prop.Position, prop.Footprint, lanes), Is.False, label);
                    if (prop.Elevation < Epsilon)
                    {
                        Assert.That(RoomPlanTestGeometry.Hits(prop.Position, prop.Footprint, fronts), Is.False, label);
                    }
                }
            }
        }

        [Test]
        public void Vines_start_at_windows()
        {
            var props = RoomDressing.For("nursery");
            var windows = props.Where(prop => Windows.Contains(prop.Prop)).ToList();
            var vines = props.Where(prop => prop.Prop == "vine").ToList();

            Assert.That(vines.Count, Is.EqualTo(windows.Count));
            foreach (var vine in vines)
            {
                Assert.That(windows.Min(window => Gap(vine, window)), Is.LessThanOrEqualTo(VineReach), $"vine@{vine.Position}");
            }
        }

        [Test]
        public void Mossy_stone_adds_moss_along_the_walls()
        {
            var plain = new RoomFurnisher("chapel").Decay("nave", Aging.Light, false).Props;
            var mossy = new RoomFurnisher("chapel").Decay("nave", Aging.Light, true).Props;

            Assert.That(plain.Count(prop => prop.Prop == "moss_patch"), Is.Zero);
            Assert.That(mossy.Count(prop => prop.Prop == "moss_patch"), Is.InRange(2, 3));
            Assert.That(mossy.Where(prop => prop.Prop == "moss_patch").All(prop => prop.Elevation < Epsilon && !prop.Solid), Is.True);
        }

        [Test]
        public void Real_item_count_leaves_out_dressing_and_windows()
        {
            var props = RoomDressing.For("nursery");
            var real = props.Count(prop => PropSizes.Group(prop.Prop) != PropSizes.DressingGroup && !Windows.Contains(prop.Prop));

            Assert.That(RoomDressing.RealItemCount("nursery"), Is.EqualTo(real));
            Assert.That(PropSizes.IsDressing("boarded_window") && PropSizes.IsDressing("cobweb") && !PropSizes.IsDressing("chair"), Is.True);
        }

        static float Gap(PropPlacement a, PropPlacement b)
        {
            var dx = Mathf.Max(0f, Mathf.Abs(a.Position.x - b.Position.x) - (a.Footprint.x + b.Footprint.x) / 2f);
            var dz = Mathf.Max(0f, Mathf.Abs(a.Position.y - b.Position.y) - (a.Footprint.y + b.Footprint.y) / 2f);
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
