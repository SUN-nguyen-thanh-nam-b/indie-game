using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class LivingFaceTests
    {
        readonly CharacterProfile who;

        public LivingFaceTests(string id) => who = CharacterRoster.For(id);

        const float Frame = 1f / 60f;

        GameObject player;
        CharacterBody body;
        LivingFace face;

        [SetUp]
        public void SetUp()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            body = player.GetComponentInChildren<CharacterBody>();
            face = body.GetComponent<LivingFace>();
            Assert.That(face, Is.Not.Null, "the player prefab has a lifeless face");
            body.Dress(who, who.Outfit);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(player);

        SkinnedMeshRenderer Part(string name) => (SkinnedMeshRenderer)body.Parts.First(part => part.name == name);

        float Weight(string part, string shape)
        {
            var renderer = Part(part);
            var index = renderer.sharedMesh.GetBlendShapeIndex(shape);
            Assert.That(index, Is.Not.Negative, $"{part} has no {shape}");
            return renderer.GetBlendShapeWeight(index);
        }

        [Test]
        public void Model_starts_with_its_eyes_open_and_mouth_closed()
        {
            foreach (var part in body.Parts.OfType<SkinnedMeshRenderer>())
            {
                for (var index = 0; index < part.sharedMesh.blendShapeCount; index++)
                {
                    Assert.That(part.GetBlendShapeWeight(index), Is.Zero, part.sharedMesh.GetBlendShapeName(index));
                }
            }
        }

        [Test]
        public void Lids_and_lashes_close_together()
        {
            float lids = 0f;
            for (var time = 0f; time < 8f; time += Frame)
            {
                face.Step(Frame, false);
                lids = Mathf.Max(lids, Weight("Skin", "Blink"));
                Assert.That(Weight("Eyelashes", "Blink"), Is.EqualTo(Weight("Skin", "Blink")));
            }

            Assert.That(lids, Is.GreaterThan(95f));
        }

        [TestCase("Open")]
        [TestCase("Wide")]
        [TestCase("Round")]
        public void Mouth_takes_every_shape_while_talking(string shape)
        {
            var most = 0f;
            for (var time = 0f; time < 6f; time += Frame)
            {
                face.Step(Frame, true);
                most = Mathf.Max(most, Weight("Skin", shape));
            }

            Assert.That(most, Is.GreaterThan(40f));
        }

        [TestCase("Open")]
        [TestCase("Wide")]
        [TestCase("Round")]
        public void Nobody_sees_through_an_open_mouth(string shape)
        {
            var skin = Part("Skin");
            skin.SetBlendShapeWeight(skin.sharedMesh.GetBlendShapeIndex(shape), 100f);
            using var head = new SolidHead(skin);

            Assert.That(head.HolesRoundTheMouth(), Is.Empty);
        }

        [Test]
        public void Back_of_the_mouth_stays_inside_the_head()
        {
            using var head = new SolidHead(Part("Skin"));

            Assert.That(head.MouthOutsideTheSkin(), Is.Empty);
        }

        [Test]
        public void Brows_rise_with_the_skin_under_them_while_talking()
        {
            var most = 0f;
            for (var time = 0f; time < 8f; time += Frame)
            {
                face.Step(Frame, true);
                most = Mathf.Max(most, Weight("Eyebrows", "BrowsUp"));
                Assert.That(Weight("Skin", "BrowsUp"), Is.EqualTo(Weight("Eyebrows", "BrowsUp")));
            }

            Assert.That(most, Is.GreaterThan(50f));
        }

        [Test]
        public void Head_moves_while_talking_and_not_after_death()
        {
            var most = 0f;
            for (var time = 0f; time < 8f; time += Frame)
            {
                face.Step(Frame, true);
                most = Mathf.Max(most, face.HeadTurn.magnitude);
            }

            Assert.That(most, Is.InRange(4f, 10f), "degrees");
            face.Shut();
            Assert.That(face.HeadTurn, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void Dead_eyes_are_shut_and_stay_shut()
        {
            face.Shut();
            face.Step(Frame, true);

            Assert.That(Weight("Skin", "Blink"), Is.EqualTo(100f));
            foreach (var shape in new[] { "Open", "Wide", "Round" })
            {
                Assert.That(Weight("Skin", shape), Is.Zero, shape);
            }
        }

        [Test]
        public void Eyes_turn_with_the_look_shapes()
        {
            var seen = 0f;
            for (var time = 0f; time < 10f; time += Frame)
            {
                face.Step(Frame, false);
                seen = Mathf.Max(seen, Weight("Eyes", "LookLeft"), Weight("Eyes", "LookRight"));
            }

            Assert.That(seen, Is.GreaterThan(20f));
        }
    }
}
