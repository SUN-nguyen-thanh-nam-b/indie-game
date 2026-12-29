using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class LivingFaceTests
    {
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
            var linh = CharacterRoster.For("linh");
            body.Dress(linh, linh.Outfit);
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
