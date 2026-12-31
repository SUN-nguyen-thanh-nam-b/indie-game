using System.Linq;
using System.Reflection;
using Game.Core;
using Game.Editor;
using Game.Haunt;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class MonsterFigureTests
    {
        const float Lifted = 5f;

        GameObject boss;
        MonsterBody body;
        HitFlash flash;
        CapsuleCollider capsule;

        GameObject Block => boss.transform.Find("Body").gameObject;

        [SetUp]
        public void SetUp()
        {
            boss = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Boss.prefab"));
            (body, flash, capsule) = (boss.GetComponent<MonsterBody>(), boss.GetComponent<HitFlash>(), boss.GetComponent<CapsuleCollider>());
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(boss);

        [Test]
        public void Boss_with_a_figure_hides_the_block_and_keeps_its_hit_volume()
        {
            var before = (capsule.height, capsule.radius, boss.transform.localScale);

            body.Wear(MonsterSkin.Portrait);

            Assert.That(Block.activeSelf, Is.False);
            Assert.That(body.Figure, Is.Not.Null);
            Assert.That((capsule.height, capsule.radius, boss.transform.localScale), Is.EqualTo(before));
            Assert.That(body.Figure.GetComponentsInChildren<Collider>(true), Is.Empty);
        }

        [TestCase(MonsterSkin.None)]
        [TestCase(MonsterSkin.Ada)]
        [TestCase(MonsterSkin.Edwin)]
        public void Skin_without_a_figure_keeps_the_block(MonsterSkin skin)
        {
            body.Wear(MonsterSkin.Portrait);
            Assert.That(Block.activeSelf, Is.False);

            body.Wear(skin);

            Assert.That(Block.activeSelf, Is.True);
            Assert.That(body.Figure, Is.Null);
        }

        [Test]
        public void Wearing_twice_leaves_one_figure()
        {
            body.Wear(MonsterSkin.Portrait);
            body.Wear(MonsterSkin.Portrait);
            Assert.That(boss.GetComponentsInChildren<MonsterFigure>(true), Has.Length.EqualTo(1));

            body.Wear(MonsterSkin.None);
            Assert.That(boss.GetComponentsInChildren<MonsterFigure>(true), Is.Empty);
            Assert.That(Block.activeSelf, Is.True);
        }

        [Test]
        public void Flash_covers_the_figure_and_leaves_out_glass()
        {
            body.Wear(MonsterSkin.Portrait);
            Assert.That(body.Figure, Is.Not.Null);
            var clear = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            TransparentMaterial.Apply(clear);
            var glass = GameObject.CreatePrimitive(PrimitiveType.Sphere).GetComponent<Renderer>();
            glass.transform.SetParent(body.Figure.transform, false);
            glass.sharedMaterial = clear;

            var flashing = body.Figure.Flashing;
            Object.DestroyImmediate(clear);

            Assert.That(flashing, Is.Not.Empty.And.No.Member(glass));
            Assert.That(flashing, Is.EquivalentTo(body.Figure.GetComponentsInChildren<SkinnedMeshRenderer>(true)));
        }

        [Test]
        public void A_hit_flashes_what_is_worn_and_the_block_again_afterwards()
        {
            var block = Block.GetComponentInChildren<MeshRenderer>();
            body.Wear(MonsterSkin.Portrait);
            Assert.That(body.Figure, Is.Not.Null);
            var figure = body.Figure.GetComponentsInChildren<SkinnedMeshRenderer>(true);

            flash.Flash();
            Assert.That(figure.Select(part => part.HasPropertyBlock()), Is.Not.Empty.And.All.True);
            Assert.That(block.HasPropertyBlock(), Is.False);

            body.Wear(MonsterSkin.None);
            flash.Flash();
            Assert.That(block.HasPropertyBlock(), Is.True);
        }

        [TestCase(MonsterSkin.Portrait, false)]
        [TestCase(MonsterSkin.BackwardServant, true)]
        public void Only_a_pale_skin_flashes_dark(MonsterSkin skin, bool pale) => Assert.That(MonsterSkins.IsPale(skin), Is.EqualTo(pale));

        [TestCase(true)]
        [TestCase(false)]
        public void Only_a_gliding_figure_sways(bool glides)
        {
            body.Wear(MonsterSkin.Portrait);
            Assert.That(body.Figure, Is.Not.Null);
            var figure = new SerializedObject(body.Figure);
            figure.FindProperty("glides").boolValue = glides;
            figure.ApplyModifiedPropertiesWithoutUndo();
            body.Figure.transform.localPosition = Vector3.up * Lifted;

            var sway = boss.GetComponent<MonsterSway>();
            foreach (var step in new[] { "Awake", "Update" })
            {
                typeof(MonsterSway).GetMethod(step, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(sway, null);
            }

            Assert.That(body.Figure.transform.localPosition.y, glides ? Is.LessThan(0.2f) : Is.EqualTo(Lifted));
        }

        [Test]
        public void Skins_keep_the_numbers_they_have_on_the_network() =>
            Assert.That(new[] { MonsterSkin.None, MonsterSkin.Ada, MonsterSkin.Edwin, MonsterSkin.Portrait, MonsterSkin.BackwardServant }.Select(skin => (byte)skin),
                Is.EqualTo(new byte[] { 0, 1, 2, 3, 4 }));

        [Test]
        public void Portrait_stands_two_metres_tall_on_the_skeleton_of_the_men()
        {
            body.Wear(MonsterSkin.Portrait);
            Assert.That(body.Figure, Is.Not.Null);
            var parts = body.Figure.GetComponentsInChildren<SkinnedMeshRenderer>();
            var men = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModels.BodyPath("tomas")).GetComponentsInChildren<Transform>().Select(bone => bone.name).ToHashSet();

            foreach (var part in parts)
            {
                var skin = new Mesh();
                part.BakeMesh(skin, true);
                var heights = skin.vertices.Select(point => part.transform.TransformPoint(point).y).ToArray();
                Object.DestroyImmediate(skin);
                Assert.That(heights.Min(), Is.EqualTo(0f).Within(0.01f), part.name);
                Assert.That(heights.Max(), Is.EqualTo(2f).Within(0.01f), part.name);
            }

            Assert.That(parts.SelectMany(part => part.bones).Select(bone => bone.name).Where(bone => !men.Contains(bone)), Is.Empty);
        }

        /// <summary>A model that came in before the importer knew its folder faces backwards, and its skin tears under the clips.</summary>
        [Test]
        public void Portrait_rests_like_the_people_whose_clips_it_uses()
        {
            var bones = new[] { "Assets/Game/Prefabs/Figures/Portrait.prefab", CharacterModels.BodyPath("tomas") }
                .Select(path => AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<Transform>().Where(bone => bone.name is "Armature" or "pelvis" or "foot_l").ToArray()).ToArray();

            Assert.That(bones[0].Select(bone => bone.name), Is.EqualTo(bones[1].Select(bone => bone.name)));
            Assert.That(bones[0].Zip(bones[1], (own, theirs) => Quaternion.Angle(own.localRotation, theirs.localRotation)), Is.All.LessThan(0.5f));
        }

        [Test]
        public void Portrait_has_a_lighter_mesh_for_a_distance()
        {
            body.Wear(MonsterSkin.Portrait);
            Assert.That(body.Figure, Is.Not.Null);
            var levels = body.Figure.GetComponent<LODGroup>().GetLODs().Select(level => level.renderers.Cast<SkinnedMeshRenderer>().Sum(part => part.sharedMesh.triangles.Length / 3)).ToArray();

            Assert.That(levels, Has.Length.EqualTo(2));
            Assert.That(levels[0], Is.InRange(1, 25000));
            Assert.That(levels[1], Is.InRange(1, Mathf.Min(12500, levels[0] - 1)));
        }
    }
}
