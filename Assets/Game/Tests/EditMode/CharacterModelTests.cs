using System.Linq;
using Game.Core;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class CharacterModelTests
    {
        const float WomansCrown = 1.66f;
        const float MansCrown = 1.75f;

        readonly BodyBuild build;
        readonly string body;

        public CharacterModelTests(string id) => (build, body) = (CharacterRoster.For(id).Build, CharacterModels.BodyPath(id));

        [Test]
        public void Body_uses_the_shared_skeleton_and_has_no_skin_below_the_hands()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(body);
            Assert.That(model, Is.Not.Null, body);
            var bones = model.GetComponentsInChildren<Transform>().Select(b => b.name).ToList();

            Assert.That(bones, Is.SupersetOf(new[] { "Root", "pelvis", "spine_03", "head", "hand_l", "hand_r", "foot_l", "foot_r" }));
            Assert.That(model.GetComponentsInChildren<SkinnedMeshRenderer>(), Is.Not.Empty);
            Assert.That(ModelBounds.Of(body).min.y, Is.GreaterThan(0.6f));
            Assert.That(ModelBounds.Of(body).max.y, Is.EqualTo(build == BodyBuild.Female ? WomansCrown : MansCrown).Within(0.06f));
        }

        [Test]
        public void Body_faces_forward()
        {
            var model = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(body));
            try
            {
                var bones = model.GetComponentsInChildren<Transform>().ToDictionary(b => b.name, b => b.position);
                Assert.That(bones["ball_l"].z, Is.GreaterThan(bones["foot_l"].z), "toes point to +Z");
                Assert.That(bones["hand_l"].x, Is.LessThan(bones["hand_r"].x), "left hand on the left");
            }
            finally
            {
                Object.DestroyImmediate(model);
            }
        }

        [TestCase("Idle")]
        [TestCase("WalkForward")]
        public void Clip_loops_and_moves_the_body_bones(string name)
        {
            var clip = CharacterModels.Clip(build, name);
            Assert.That(clip, Is.Not.Null, name);
            Assert.That(clip.isLooping, Is.True);

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(body).transform;
            var paths = AnimationUtility.GetCurveBindings(clip).Select(b => b.path).Distinct().ToList();
            Assert.That(paths, Is.Not.Empty);
            Assert.That(paths.Where(path => model.Find(path) == null), Is.Empty, "every curve finds its bone");
        }

        [Test]
        public void Walking_swings_the_legs_but_stays_in_place()
        {
            var model = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(body));
            try
            {
                var clip = CharacterModels.Clip(build, "WalkForward");
                Assert.That(clip, Is.Not.Null);
                var foot = model.GetComponentsInChildren<Transform>().First(b => b.name == "foot_l");
                var hips = model.GetComponentsInChildren<Transform>().First(b => b.name == "pelvis");
                var standing = hips.position.y;
                var steps = Enumerable.Range(0, 20).Select(i =>
                {
                    clip.SampleAnimation(model, clip.length * i / 20f);
                    return (foot: foot.position.z, hips: hips.position);
                }).ToList();

                Assert.That(steps.Max(s => s.foot) - steps.Min(s => s.foot), Is.GreaterThan(0.4f));
                Assert.That(steps.Max(s => Mathf.Abs(s.hips.z)), Is.LessThan(0.15f));
                Assert.That(steps.Select(s => s.hips.y), Is.All.InRange(standing - 0.15f, standing + 0.05f));
            }
            finally
            {
                Object.DestroyImmediate(model);
            }
        }
    }
}
