using System;
using System.Linq;
using Game.Core;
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
            "wall_plaster_stained",
            "wall_damask_red", "wall_damask_green", "wall_damask_navy",
            "floor_parquet", "fabric_velvet", "fabric_jacquard", "brass", "porcelain",
            "linen", "fabric_floral", "carpet_dirty", "wool_herringbone", "rug_medallion_red", "rug_medallion_green",
            "burlap", "soil", "sand", "rubble",
        };

        static readonly string[] DecayedSurfaces = { "floor_tiles", "floor_wood", "wall_plaster", "wall_plaster_stained" };
        static readonly string[] LargeSurfaces = { "wall_damask_red", "wall_damask_green", "wall_damask_navy", "floor_parquet", "rug_medallion_red", "rug_medallion_green" };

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

        [TestCaseSource(nameof(Roles))]
        public void Every_role_has_light_and_heavy_haunted_materials(string role)
        {
            var light = ArtMaterials.Load(role, Aging.Light);
            var heavy = ArtMaterials.Load(role, Aging.Heavy);
            Assert.That(light.shader.name, Is.EqualTo(ArtMaterials.HauntedShader));
            Assert.That(heavy.shader.name, Is.EqualTo(ArtMaterials.HauntedShader));
            Assert.That(heavy.name, Is.EqualTo($"{role}_heavy"));
            Assert.That(light.IsKeywordEnabled("_WEAR_VERTEX") && heavy.IsKeywordEnabled("_WEAR_VERTEX"), Is.True, "reads wear colours");
            if (role.StartsWith("wall_damask_") || role.StartsWith("rug_medallion_") || DecayedSurfaces.Contains(role))
            {
                Assert.That(heavy.GetTexture("_BaseMap").name, Does.Contain("peeling"), "heavy walls peel, floors crack and stain, rugs wear");
            }
            else
            {
                Assert.That(heavy.GetTexture("_BaseMap"), Is.SameAs(light.GetTexture("_BaseMap")));
            }
            Assert.That(heavy.GetFloat("_Dust"), Is.GreaterThan(light.GetFloat("_Dust")));
            Assert.That(heavy.GetFloat("_Grime"), Is.GreaterThan(light.GetFloat("_Grime")));
            Assert.That(heavy.GetFloat("_Desaturate"), Is.GreaterThan(light.GetFloat("_Desaturate")));
        }

        [TestCaseSource(nameof(Roles))]
        public void Wall_and_floor_textures_are_2k_others_1k(string role)
        {
            var size = ArtMaterials.Load(role).GetTexture("_BaseMap").width;
            if (LargeSurfaces.Contains(role))
            {
                Assert.That(size, Is.EqualTo(2048), role);
            }
            else
            {
                Assert.That(size, Is.LessThanOrEqualTo(1024), role);
            }
        }

        [Test]
        public void Brass_is_metallic()
        {
            Assert.That(ArtMaterials.Load("brass").GetFloat("_Metallic"), Is.GreaterThan(0.7f));
        }

        [Test]
        public void Unity_built_meshes_carry_wear_colors()
        {
            var mesh = MetricBoxMesh.Build(new Vector3(2f, 1f, 3f), Vector3.zero, 2f);
            try
            {
                Assert.That(mesh.colors.Length, Is.EqualTo(mesh.vertexCount));
                Assert.That(mesh.colors.All(c => c.r == 0f && c.g == 0f), Is.True);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        public void Remap_uses_the_heavy_variant_when_asked()
        {
            var model = GameObject.CreatePrimitive(PrimitiveType.Cube);
            model.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "wood_dark" };
            try
            {
                ArtMaterials.Remap(model, Aging.Heavy);
                Assert.That(model.GetComponent<Renderer>().sharedMaterial, Is.SameAs(ArtMaterials.Load("wood_dark", Aging.Heavy)));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(model);
            }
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
