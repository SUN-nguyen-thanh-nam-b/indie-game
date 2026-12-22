using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class PropCoversTests
    {
        const string PropFolder = "Assets/Game/Art/Models/Props";
        const float Overhang = 0.08f;
        const int MinFoldTriangles = 1500;
        static readonly string[] DustSheets = { "sheeted_sofa", "sheeted_armchair", "sheeted_piano", "sheeted_mirror" };
        static readonly string[] SheetHosts = { "sofa_01", "armchair_01", "upright_piano", "ornate_mirror_01" };

        static string[] CoverNames() => PropSizes.Names.Where(p => PropSizes.Group(p) == PropSizes.CoverGroup).ToArray();

        [Test]
        public void Every_cover_names_a_known_host()
        {
            var covers = CoverNames();
            Assert.That(covers, Is.SupersetOf(new[]
            {
                "tablecloth_square", "tablecloth_round", "tablecloth_small", "table_runner",
                "pillows_sofa", "throw_armchair", "throw_rockingchair",
            }));
            foreach (var cover in covers)
            {
                Assert.That(PropCovers.Has(cover), Is.True, cover);
                Assert.That(PropSizes.Has(PropCovers.Of(cover).host), Is.True, cover);
            }
        }

        [Test]
        public void Covers_sit_on_their_host()
        {
            foreach (var cover in CoverNames())
            {
                var (host, offset) = PropCovers.Of(cover);
                var c = PropSizes.Of(cover);
                var h = PropSizes.Of(host);
                Assert.That(Mathf.Abs(offset.x) + c.x / 2f, Is.LessThanOrEqualTo(h.x / 2f + Overhang), $"{cover} x");
                Assert.That(Mathf.Abs(offset.z) + c.z / 2f, Is.LessThanOrEqualTo(h.z / 2f + Overhang), $"{cover} z");
                Assert.That(offset.y, Is.GreaterThanOrEqualTo(0f), cover);
                Assert.That(offset.y + c.y, Is.LessThanOrEqualTo(h.y + 0.15f), cover);
                if (cover.StartsWith("tablecloth_"))
                {
                    Assert.That(offset.y + c.y - h.y, Is.InRange(0f, 0.015f), $"{cover}: things on the cloth neither sink nor float");
                }
            }
        }

        [Test]
        public void Cover_follows_its_host()
        {
            var plan = RoomPlans.For("parlor");
            var spot = RoomPlanWalls.Usable(plan, plan.Main.Id).center;
            var furnisher = new RoomFurnisher("parlor").Add(RoomDressing.At("side_table", spot, 90f));
            furnisher.Cover(plan.Main.Id, "tablecloth_square");

            var cloth = furnisher.Props.Single(p => p.Prop == "tablecloth_square");
            var offset = PropCovers.Of("tablecloth_square").offset;
            var turned = Quaternion.Euler(0f, 90f, 0f) * offset;
            Assert.That(cloth.Yaw, Is.EqualTo(90f));
            Assert.That(Vector2.Distance(cloth.Position, spot + new Vector2(turned.x, turned.z)), Is.LessThan(1e-4f));
            Assert.That(cloth.Elevation, Is.EqualTo(offset.y).Within(1e-4f));
            Assert.That(cloth.Solid, Is.False);
            Assert.That(furnisher.Unplaced, Is.Empty);
        }

        [TestCase("tablecloth_square", "side_table", 0f)]
        [TestCase("throw_armchair", "armchair_01", 90f)]
        [TestCase("pillows_sofa", "sofa_01", 180f)]
        public void Cover_claims_no_floor_beyond_its_host(string cover, string host, float yaw)
        {
            var plan = RoomPlans.For("parlor");
            var spot = RoomPlanWalls.Usable(plan, plan.Main.Id).center;
            var furnisher = new RoomFurnisher("parlor").Add(RoomDressing.At(host, spot, yaw));
            furnisher.Cover(plan.Main.Id, cover);

            var placed = furnisher.Props.Single(p => p.Prop == host);
            var laid = furnisher.Props.Single(p => p.Prop == cover);
            var hostRect = new Rect(placed.Position - placed.Footprint / 2f, placed.Footprint);
            Assert.That(hostRect.Contains(laid.Position - laid.Footprint / 2f + Vector2.one * 1e-4f), Is.True, "min corner");
            Assert.That(hostRect.Contains(laid.Position + laid.Footprint / 2f - Vector2.one * 1e-4f), Is.True, "max corner");
        }

        [Test]
        public void Cover_without_host_is_unplaced()
        {
            var main = RoomPlans.For("parlor").Main.Id;
            var furnisher = new RoomFurnisher("parlor").Cover(main, "tablecloth_square");

            Assert.That(furnisher.Props, Is.Empty);
            Assert.That(furnisher.Unplaced, Is.EqualTo(new[] { $"tablecloth_square@{main}" }));
        }

        [Test]
        public void Cloth_has_real_folds()
        {
            foreach (var prop in CoverNames().Where(p => !PropSizes.IsPolyHaven(p)).Concat(DustSheets))
            {
                Assert.That(Triangles(prop), Is.GreaterThanOrEqualTo(MinFoldTriangles), prop);
            }
        }

        [Test]
        public void Dust_sheets_hide_their_furniture()
        {
            for (var i = 0; i < DustSheets.Length; i++)
            {
                Assert.That(PropSizes.Has(DustSheets[i]), Is.True, DustSheets[i]);
                var sheet = PropSizes.Of(DustSheets[i]);
                var host = PropSizes.Of(SheetHosts[i]);
                Assert.That(PropSizes.Group(DustSheets[i]), Is.EqualTo("solid"), DustSheets[i]);
                Assert.That(sheet.x, Is.GreaterThanOrEqualTo(host.x - 0.02f), DustSheets[i]);
                Assert.That(sheet.z, Is.GreaterThanOrEqualTo(host.z - 0.02f), DustSheets[i]);
                Assert.That(sheet.y, Is.InRange(host.y - 0.02f, host.y + 0.3f), DustSheets[i]);
            }
        }

        [Test]
        public void Placed_covers_have_no_collider()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset");
            var covers = CoverNames();
            foreach (var room in catalog.AllRooms)
            {
                foreach (var placed in room.Prefab.GetComponentsInChildren<Transform>(true).Where(t => covers.Contains(t.name)))
                {
                    Assert.That(placed.GetComponent<Collider>(), Is.Null, $"{room.Id}:{placed.name}");
                }
            }
        }

        static int Triangles(string prop)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{prop}.fbx");
            Assert.That(model, Is.Not.Null, prop);
            return model.GetComponentsInChildren<MeshFilter>(true).Sum(f => Enumerable.Range(0, f.sharedMesh.subMeshCount)
                .Sum(i => (int)f.sharedMesh.GetIndexCount(i) / 3));
        }
    }
}
