using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomSqueezeGapTests
    {
        const float TooTight = 0.6f;
        const float Roomy = 0.99f;
        const float WallSlab = 0.2f;
        const float Epsilon = 1e-3f;

        readonly struct Block
        {
            public readonly string Name;
            public readonly Vector2 Min;
            public readonly Vector2 Max;

            public Block(string name, Vector2 center, Vector2 size)
            {
                Name = name;
                Min = center - size / 2f;
                Max = center + size / 2f;
            }
        }

        [Test]
        public void Solid_props_leave_no_squeeze_gaps()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset");
            var squeezes = new List<string>();
            foreach (var room in catalog.AllRooms)
            {
                var props = RoomDressing.For(room.Id).Where(prop => prop.Solid).Select(prop => new Block(prop.Prop, prop.Position, prop.Footprint)).ToList();
                var blocks = props
                    .Concat(RoomContainers.For(room.Id).Select(spot => new Block($"{spot.Kind}", spot.Position, RoomContainers.Footprint(spot))))
                    .Concat(Walls())
                    .Concat(RoomPlanTestGeometry.WallBlocks(RoomPlans.For(room.Id)).Select(wall => new Block("interior", wall.center, wall.size)))
                    .ToList();
                for (var i = 0; i < props.Count; i++)
                {
                    foreach (var other in blocks.Where(block => !Same(block, props[i])))
                    {
                        var gap = Gap(props[i], other);
                        if (gap >= TooTight && gap < Roomy && !blocks.Any(block => Between(props[i], other, block)))
                        {
                            squeezes.Add($"{room.Id}:{props[i].Name}/{other.Name}={gap:F2}");
                        }
                    }
                }
            }

            Assert.That(squeezes, Is.Empty, string.Join("; ", squeezes));
        }

        [Test]
        public void Gap_ignores_a_block_standing_in_between()
        {
            var left = new Block("left", new Vector2(0f, 0f), Vector2.one);
            var right = new Block("right", new Vector2(1.8f, 0f), Vector2.one);
            var middle = new Block("middle", new Vector2(0.9f, 0f), new Vector2(0.4f, 0.4f));

            Assert.That(Gap(left, right), Is.EqualTo(0.8f).Within(1e-4f));
            Assert.That(Between(left, right, middle), Is.True);
            Assert.That(Between(left, right, new Block("far", new Vector2(0.9f, 3f), Vector2.one)), Is.False);
        }

        static IEnumerable<Block> Walls()
        {
            var edge = RoomClearance.InnerHalf + WallSlab / 2f;
            var length = 2f * RoomClearance.InnerHalf + 2f * WallSlab;
            yield return new Block("wallN", new Vector2(0f, edge), new Vector2(length, WallSlab));
            yield return new Block("wallS", new Vector2(0f, -edge), new Vector2(length, WallSlab));
            yield return new Block("wallE", new Vector2(edge, 0f), new Vector2(WallSlab, length));
            yield return new Block("wallW", new Vector2(-edge, 0f), new Vector2(WallSlab, length));
        }

        static float Gap(Block a, Block b)
        {
            var dx = Mathf.Max(0f, Mathf.Max(b.Min.x - a.Max.x, a.Min.x - b.Max.x));
            var dz = Mathf.Max(0f, Mathf.Max(b.Min.y - a.Max.y, a.Min.y - b.Max.y));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        static bool Between(Block a, Block b, Block c)
        {
            var min = new Vector2(Mathf.Min(Mathf.Max(a.Min.x, b.Min.x), Mathf.Min(a.Max.x, b.Max.x)), Mathf.Min(Mathf.Max(a.Min.y, b.Min.y), Mathf.Min(a.Max.y, b.Max.y)));
            var max = new Vector2(Mathf.Max(Mathf.Max(a.Min.x, b.Min.x), Mathf.Min(a.Max.x, b.Max.x)), Mathf.Max(Mathf.Max(a.Min.y, b.Min.y), Mathf.Min(a.Max.y, b.Max.y)));
            return c.Min.x < max.x - Epsilon && c.Max.x > min.x + Epsilon && c.Min.y < max.y - Epsilon && c.Max.y > min.y + Epsilon
                && !Same(c, a) && !Same(c, b);
        }

        static bool Same(Block a, Block b) => a.Min == b.Min && a.Max == b.Max;
    }
}
