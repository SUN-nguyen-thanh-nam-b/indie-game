using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class PropBudgetTests
    {
        const string PropFolder = "Assets/Game/Art/Models/Props";
        const int SolidBudget = 10000;
        const int ClutterBudget = 1500;

        static readonly string[] NewSolid =
        {
            "sofa", "wingback_chair", "grandfather_clock", "upright_piano", "bookcase", "standing_mirror", "coat_rack",
            "washstand", "vanity", "toilet", "rocking_horse", "dress_form", "ironing_board", "shelf_unit", "crate_stack",
            "pedestal_bust", "potted_palm", "covered_chair",
        };

        static readonly string[] NewClutter =
        {
            "book_stack", "books_row", "scattered_papers", "candles", "candelabra", "bottles", "tea_set", "plate_stack",
            "fabric_rolls", "toy_blocks", "cobweb", "broken_frame", "letters", "jars",
        };

        [Test]
        public void New_props_have_models_and_sizes()
        {
            foreach (var prop in NewSolid.Concat(NewClutter))
            {
                Assert.That(PropSizes.Has(prop), Is.True, $"{prop} has no size");
                Assert.That(AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{prop}.fbx"), Is.Not.Null, $"{prop} has no model");
            }

            Assert.That(NewSolid.Where(PropSizes.IsClutter), Is.Empty);
            Assert.That(NewClutter.Where(p => !PropSizes.IsClutter(p)), Is.Empty);
        }

        [Test]
        public void Solid_props_stay_under_10k_triangles()
        {
            foreach (var prop in PropSizes.Names.Where(p => !PropSizes.IsPolyHaven(p) && !PropSizes.IsClutter(p)))
            {
                Assert.That(Triangles(prop), Is.LessThan(SolidBudget), prop);
            }
        }

        [Test]
        public void Clutter_stays_under_1500_triangles()
        {
            var clutter = PropSizes.Names.Where(p => !PropSizes.IsPolyHaven(p) && PropSizes.IsClutter(p)).ToList();
            Assert.That(clutter, Is.EquivalentTo(NewClutter));
            foreach (var prop in clutter)
            {
                Assert.That(Triangles(prop), Is.LessThan(ClutterBudget), prop);
            }
        }

        static int Triangles(string prop)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{prop}.fbx");
            Assert.That(model, Is.Not.Null, $"{prop} has no model");
            return model.GetComponentsInChildren<MeshFilter>(true).Sum(f => Enumerable.Range(0, f.sharedMesh.subMeshCount)
                .Sum(i => (int)f.sharedMesh.GetIndexCount(i) / 3));
        }
    }
}
