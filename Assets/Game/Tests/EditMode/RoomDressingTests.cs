using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomDressingTests
    {
        const string CatalogPath = "Assets/Game/House/RoomCatalog.asset";
        const string PropFolder = "Assets/Game/Art/Models/Props";
        static readonly string[] Wraps = { "kitchen_counter", "bookshelf" };

        static IEnumerable<RoomDefinition> Rooms()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>(CatalogPath);
            Assert.That(catalog, Is.Not.Null);
            return catalog.AllRooms;
        }

        static IEnumerable<string> PropNames() => Rooms().SelectMany(room => RoomDressing.For(room.Id)).Select(prop => prop.Prop).Distinct();

        [Test]
        public void Every_room_is_dressed()
        {
            var bare = Rooms().Where(room => RoomDressing.For(room.Id).Count < 2).Select(room => room.Id).ToList();

            Assert.That(Rooms().Count(), Is.EqualTo(15));
            Assert.That(bare, Is.Empty);
        }

        [Test]
        public void Unknown_room_is_bare()
        {
            Assert.That(RoomDressing.For("attic"), Is.Empty);
        }

        [Test]
        public void No_prop_blocks_doors_center_or_stairs()
        {
            var blocked = new List<string>();
            foreach (var room in Rooms())
            {
                foreach (var prop in RoomDressing.For(room.Id))
                {
                    if (RoomDressing.Blocks(prop, room.Doors, room.Id == "stairs_upper", room.Id == "stairs_lower"))
                    {
                        blocked.Add($"{room.Id}:{prop.Prop}@{prop.Position}");
                    }
                }
            }

            Assert.That(blocked, Is.Empty);
        }

        [Test]
        public void Blocks_detects_stairwell_and_ramp()
        {
            var prop = RoomDressing.At("side_table", new Vector2(0f, 3.5f), 0f);

            Assert.That(RoomDressing.Blocks(prop, DoorMask.None, false, false), Is.False);
            Assert.That(RoomDressing.Blocks(prop, DoorMask.None, true, false), Is.True);
            Assert.That(RoomDressing.Blocks(prop, DoorMask.None, false, true), Is.True);
        }

        [Test]
        public void No_solid_prop_covers_a_container()
        {
            var covering = new List<string>();
            foreach (var room in Rooms())
            {
                covering.AddRange(RoomDressing.For(room.Id)
                    .Where(prop => prop.Solid && RoomDressing.CoversContainer(prop, room.Id))
                    .Select(prop => $"{room.Id}:{prop.Prop}"));
            }

            Assert.That(covering, Is.Empty);
        }

        [Test]
        public void Wraps_hold_containers_without_a_collider_of_their_own()
        {
            var wraps = Rooms().SelectMany(room => RoomDressing.For(room.Id)
                .Where(prop => Wraps.Contains(prop.Prop))
                .Select(prop => (room.Id, prop))).ToList();

            Assert.That(wraps.Select(wrap => wrap.prop.Prop), Is.EquivalentTo(Wraps));
            foreach (var (roomId, prop) in wraps)
            {
                Assert.That(prop.Solid, Is.False, prop.Prop);
                Assert.That(RoomDressing.CoversContainer(prop, roomId), Is.True, prop.Prop);
            }
        }

        [Test]
        public void Solid_props_do_not_overlap()
        {
            var overlaps = new List<string>();
            foreach (var room in Rooms())
            {
                var solid = RoomDressing.For(room.Id).Where(prop => prop.Solid).ToList();
                for (var i = 0; i < solid.Count; i++)
                {
                    for (var j = i + 1; j < solid.Count; j++)
                    {
                        if (RoomDressing.Overlap(solid[i], solid[j]))
                        {
                            overlaps.Add($"{room.Id}:{solid[i].Prop}/{solid[j].Prop}");
                        }
                    }
                }
            }

            Assert.That(overlaps, Is.Empty);
        }

        [Test]
        public void Footprint_turns_with_yaw()
        {
            var bed = RoomDressing.At("bed", Vector2.zero, 90f);

            Assert.That(bed.Footprint.x, Is.EqualTo(RoomDressing.Size("bed").z).Within(1e-4f));
            Assert.That(bed.Footprint.y, Is.EqualTo(RoomDressing.Size("bed").x).Within(1e-4f));
            Assert.That(bed.Height, Is.EqualTo(RoomDressing.Size("bed").y).Within(1e-4f));
        }

        [Test]
        public void Unknown_prop_throws()
        {
            Assert.Throws<ArgumentException>(() => RoomDressing.Size("spaceship"));
        }

        [Test]
        public void Prop_models_match_their_size()
        {
            foreach (var prop in PropNames())
            {
                var bounds = ModelBounds.Of($"{PropFolder}/{prop}.fbx");
                var size = RoomDressing.Size(prop);
                Assert.That(Vector3.Distance(bounds.size, size), Is.LessThan(0.05f), $"{prop} size {bounds.size} vs {size}");
                Assert.That(bounds.min.y, Is.EqualTo(0f).Within(0.01f), $"{prop} rests on its origin");
                Assert.That(bounds.center.x, Is.EqualTo(0f).Within(0.03f), $"{prop} centred on x");
                Assert.That(bounds.center.z, Is.EqualTo(0f).Within(0.03f), $"{prop} centred on z");
            }
        }

        [Test]
        public void Room_prefabs_hold_their_props()
        {
            foreach (var room in Rooms())
            {
                var props = room.Prefab.transform.Find("Props");
                var expected = RoomDressing.For(room.Id);
                Assert.That(props, Is.Not.Null, room.Id);
                Assert.That(props.childCount, Is.EqualTo(expected.Count), room.Id);
                for (var i = 0; i < expected.Count; i++)
                {
                    var collider = props.GetChild(i).GetComponent<BoxCollider>();
                    Assert.That(collider != null, Is.EqualTo(expected[i].Solid), $"{room.Id}:{expected[i].Prop}");
                }
            }
        }

        [Test]
        public void Room_lights_cast_shadows_so_players_see_their_own()
        {
            foreach (var room in Rooms())
            {
                var main = $"Light_{RoomPlans.For(room.Id).Main.Id}";
                var light = room.Prefab.GetComponentsInChildren<Light>(true).FirstOrDefault(l => l.name == main);
                Assert.That(light != null && light.shadows != LightShadows.None, Is.True, room.Id);
            }
        }
    }
}
