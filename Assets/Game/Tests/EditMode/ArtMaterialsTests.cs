using System;
using System.Linq;
using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class ArtMaterialsTests
    {
        static readonly string[] Roles =
        {
            "floor_wood", "floor_tiles", "wall_paper", "wall_plaster", "wood_dark",
            "fabric", "leather", "metal_old", "stone", "paper",
            "wall_paper_red", "wall_paper_green", "wall_paper_navy", "wall_plaster_stained",
        };

        [Test]
        public void Roles_match_the_material_table()
        {
            Assert.That(ArtMaterials.Roles, Is.EquivalentTo(Roles.Append("window_glow")));
        }

        [TestCaseSource(nameof(Roles))]
        public void Every_role_has_a_material(string role)
        {
            var material = ArtMaterials.Load(role);
            Assert.That(material, Is.Not.Null);
            Assert.That(material.GetTexture("_BaseMap"), Is.Not.Null);
            Assert.That(material.GetTexture("_BumpMap"), Is.Not.Null);
        }

        [Test]
        public void Remap_replaces_by_material_name()
        {
            var model = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var child = GameObject.CreatePrimitive(PrimitiveType.Cube);
            child.transform.SetParent(model.transform);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var other = new Material(shader) { name = "not_a_role" };
            model.GetComponent<Renderer>().sharedMaterial = new Material(shader) { name = "wood_dark" };
            child.GetComponent<Renderer>().sharedMaterials = new[] { new Material(shader) { name = "metal_old" }, other };
            try
            {
                ArtMaterials.Remap(model);
                Assert.That(model.GetComponent<Renderer>().sharedMaterial, Is.SameAs(ArtMaterials.Load("wood_dark")));
                var childMaterials = child.GetComponent<Renderer>().sharedMaterials;
                Assert.That(childMaterials[0], Is.SameAs(ArtMaterials.Load("metal_old")));
                Assert.That(childMaterials[1], Is.SameAs(other));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(model);
            }
        }

        [Test]
        public void Missing_role_throws()
        {
            Assert.Throws<ArgumentException>(() => ArtMaterials.Load("velvet_curtain"));
        }
    }
}
