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
        const int DressingBudget = 3000;
        const int CoverBudget = 6000;

        static readonly string[] NewSolid =
        {
            "wingback_chair", "upright_piano", "bookcase", "standing_mirror", "coat_rack",
            "washstand", "vanity", "toilet", "rocking_horse", "dress_form", "ironing_board", "shelf_unit", "crate_stack",
            "pedestal", "potted_palm", "sheeted_chair",
        };

        static readonly string[] NewClutter =
        {
            "book_stack", "books_row", "scattered_papers", "candles", "candelabra", "bottles", "plate_stack",
            "fabric_rolls", "toy_blocks", "broken_frame", "letters", "jars",
        };

        static readonly string[] VictorianSolid =
        {
            "doll_pram", "dollhouse", "child_chair", "fire_screen", "birdcage_stand",
            "chair_b", "chair_c", "side_table_b", "painting_frame_b", "painting_frame_c",
        };

        static readonly string[] VictorianClutter =
        {
            "porcelain_doll", "music_box", "pull_horse", "toy_drum", "spinning_top",
            "coal_scuttle", "fire_irons", "gramophone", "candles_b", "candles_c",
        };

        static readonly string[] Dressing =
        {
            "cobweb", "cobweb_span", "cobweb_drape", "mould_patch_a", "mould_patch_b", "mould_patch_c",
            "vine", "weed_tuft", "root", "moss_patch",
        };

        static string[] AllSolid => NewSolid.Concat(VictorianSolid).Concat(MessPropsTests.Solid).ToArray();

        static string[] AllClutter => NewClutter.Concat(VictorianClutter).Concat(MessPropsTests.Clutter).ToArray();

        [Test]
        public void Real_prop_types_reach_140()
        {
            Assert.That(PropSizes.Names.Count(p => !PropSizes.IsDressing(p)), Is.GreaterThanOrEqualTo(140));
        }

        [Test]
        public void New_props_have_models_and_sizes()
        {
            foreach (var prop in AllSolid.Concat(AllClutter))
            {
                Assert.That(PropSizes.Has(prop), Is.True, $"{prop} has no size");
                Assert.That(AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{prop}.fbx"), Is.Not.Null, $"{prop} has no model");
            }

            Assert.That(AllSolid.Where(PropSizes.IsClutter), Is.Empty);
            Assert.That(AllClutter.Where(p => !PropSizes.IsClutter(p)), Is.Empty);
        }

        [Test]
        public void Variants_are_their_own_models_in_their_base_group()
        {
            var variants = PropSizes.Names.Where(p => PropSizes.Group(p) != PropSizes.DressingGroup && (p.EndsWith("_b") || p.EndsWith("_c"))).ToList();
            Assert.That(variants, Is.Not.Empty);
            foreach (var variant in variants)
            {
                var prop = variant[..^2];
                Assert.That(PropSizes.Has(prop), Is.True, $"{variant} has no base prop");
                Assert.That(PropSizes.Group(variant), Is.EqualTo(PropSizes.Group(prop)), variant);
                Assert.That(Triangles(variant), Is.Not.EqualTo(Triangles(prop)), $"{variant} copies {prop}");
            }
        }

        [Test]
        public void Solid_props_stay_under_10k_triangles()
        {
            foreach (var prop in PropSizes.Names.Where(p => !PropSizes.IsPolyHaven(p) && PropSizes.Group(p) == "solid"))
            {
                Assert.That(Triangles(prop), Is.LessThan(SolidBudget), prop);
            }
        }

        [Test]
        public void Clutter_stays_under_1500_triangles()
        {
            var clutter = PropSizes.Names.Where(p => !PropSizes.IsPolyHaven(p) && PropSizes.IsClutter(p)).ToList();
            Assert.That(clutter, Is.EquivalentTo(AllClutter));
            foreach (var prop in clutter)
            {
                Assert.That(Triangles(prop), Is.LessThan(ClutterBudget), prop);
            }
        }

        [Test]
        public void Dressing_stays_under_3000_triangles()
        {
            var dressing = PropSizes.Names.Where(p => PropSizes.Group(p) == PropSizes.DressingGroup).ToList();
            Assert.That(dressing, Is.EquivalentTo(Dressing));
            foreach (var prop in dressing)
            {
                Assert.That(Triangles(prop), Is.LessThan(DressingBudget), prop);
            }
        }

        [Test]
        public void Covers_stay_under_6000_triangles()
        {
            var covers = PropSizes.Names.Where(p => !PropSizes.IsPolyHaven(p) && PropSizes.Group(p) == PropSizes.CoverGroup).ToList();
            Assert.That(covers, Is.Not.Empty);
            foreach (var prop in covers)
            {
                Assert.That(Triangles(prop), Is.LessThan(CoverBudget), prop);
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
