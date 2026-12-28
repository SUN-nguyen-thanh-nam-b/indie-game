using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class CharacterAnimatorTests
    {
        const float Frame = 1f / 60f;
        const float OnFloor = 0.03f;
        const float MaxSlip = 0.05f;

        static readonly string[] Moving = { "Idle", "WalkForward", "WalkBack", "WalkLeft", "WalkRight", "Run" };
        static readonly string[] Held = { "TorchUp", "TorchLevel", "TorchDown", "Radio" };
        static readonly string[] Once = { "Fall", "Hit", "Swing", "Cast", "Reach" };

        GameObject figure;
        Animator animator;

        static CharacterCatalog Catalog => AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CharacterAssets.CatalogPath);

        [SetUp]
        public void SetUp()
        {
            var linh = CharacterRoster.For("linh");
            var body = new GameObject("Body").AddComponent<CharacterBody>();
            figure = body.gameObject;
            var serialized = new SerializedObject(body);
            serialized.FindProperty("catalog").objectReferenceValue = Catalog;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            body.Dress(linh, linh.Outfit);
            figure.transform.localScale = Vector3.one;
            animator = body.Animator;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(figure);

        [Test]
        public void Every_clip_is_there_and_only_steps_and_held_poses_repeat()
        {
            foreach (var name in Moving.Concat(Held).Concat(Once))
            {
                var clip = CharacterModels.Clip(BodyBuild.Female, name);
                Assert.That(clip, Is.Not.Null, name);
                Assert.That(clip.isLooping, Is.EqualTo(!Once.Contains(name)), name);
            }
        }

        [Test]
        public void Controller_has_what_the_game_drives()
        {
            var controller = (AnimatorController)Catalog.Controller(BodyBuild.Female);
            var parameters = controller.parameters.ToDictionary(p => p.name, p => p.type);

            Assert.That(parameters, Is.EquivalentTo(new Dictionary<string, AnimatorControllerParameterType>
            {
                ["MoveX"] = AnimatorControllerParameterType.Float,
                ["MoveY"] = AnimatorControllerParameterType.Float,
                ["StepRate"] = AnimatorControllerParameterType.Float,
                ["LookPitch"] = AnimatorControllerParameterType.Float,
                ["TorchUp"] = AnimatorControllerParameterType.Bool,
                ["RadioUp"] = AnimatorControllerParameterType.Bool,
                ["Swing"] = AnimatorControllerParameterType.Trigger,
                ["Cast"] = AnimatorControllerParameterType.Trigger,
                ["Reach"] = AnimatorControllerParameterType.Trigger,
                ["Hit"] = AnimatorControllerParameterType.Trigger,
            }));
        }

        [TestCase("TorchUp", "clavicle_l")]
        [TestCase("RadioUp", "clavicle_r")]
        [TestCase("Swing", "clavicle_r")]
        [TestCase("Cast", "clavicle_r")]
        [TestCase("Reach", "clavicle_r")]
        public void One_arm_moves_and_the_rest_keeps_walking(string parameter, string arm)
        {
            var moved = MovedBy(parameter);

            Assert.That(moved, Is.Not.Empty);
            Assert.That(moved.Where(bone => !bone.IsChildOf(Bone(arm))).Select(bone => bone.name), Is.Empty);
        }

        [Test]
        public void A_hit_shakes_the_chest_and_head_but_not_the_legs()
        {
            var moved = MovedBy("Hit").Select(bone => bone.name).ToList();

            Assert.That(moved, Does.Contain("spine_02"));
            Assert.That(moved, Is.SubsetOf(new[] { "spine_01", "spine_02", "spine_03", "neck_01", "head" }));
        }

        [TestCase("Swing")]
        [TestCase("Cast")]
        [TestCase("Reach")]
        [TestCase("Hit")]
        public void A_gesture_ends_by_itself(string trigger)
        {
            Assert.That(MovedBy(trigger, 2f), Is.Empty);
        }

        [TestCase(0f, 0f)]
        [TestCase(-40f, 40f)]
        [TestCase(40f, -40f)]
        [TestCase(80f, -40f)]
        public void Torch_points_where_the_eyes_look(float pitch, float elevation)
        {
            Rest();
            animator.SetBool("TorchUp", true);
            animator.SetFloat("LookPitch", pitch);
            Run(1f);

            var fingers = Bone("middle_01_l").position - Bone("hand_l").position;
            var beam = Vector3.ProjectOnPlane(Bone("index_01_l").position - Bone("pinky_01_l").position, fingers).normalized;
            Assert.That(Mathf.Asin(beam.y) * Mathf.Rad2Deg, Is.EqualTo(elevation).Within(12f));
            Assert.That(Vector3.Angle(new Vector3(beam.x, 0f, beam.z), Vector3.forward), Is.LessThan(15f));
        }

        [TestCase(0f, 3f)]
        [TestCase(0f, 5f)]
        [TestCase(3f, 0f)]
        [TestCase(-3f, 0f)]
        [TestCase(0f, -3f)]
        public void Standing_foot_stays_on_its_spot(float right, float forward)
        {
            Rest();
            animator.SetFloat("MoveX", right);
            animator.SetFloat("MoveY", forward);
            Run(1f);
            var frames = new List<(Vector3 left, Vector3 right)>();
            var step = new Vector3(right, 0f, forward) * Frame;
            for (var i = 0; i < 150; i++)
            {
                animator.Update(Frame);
                frames.Add((Bone("ball_l").position + step * i, Bone("ball_r").position + step * i));
            }

            Assert.That(Slip(frames.Select(frame => frame.left).ToList()), Is.LessThanOrEqualTo(MaxSlip), "left");
            Assert.That(Slip(frames.Select(frame => frame.right).ToList()), Is.LessThanOrEqualTo(MaxSlip), "right");
        }

        /// <summary>The furthest a foot gets from where it came down, over every time it stands.</summary>
        static float Slip(List<Vector3> path)
        {
            var floor = path.Min(point => point.y) + OnFloor;
            var worst = 0f;
            var standing = 0;
            Vector3? down = null;
            foreach (var point in path.SkipWhile(point => point.y < floor))
            {
                if (point.y >= floor)
                {
                    down = null;
                    continue;
                }

                standing++;
                down ??= point;
                var off = point - down.Value;
                worst = Mathf.Max(worst, new Vector2(off.x, off.z).magnitude);
            }

            TestContext.WriteLine($"slip {worst * 100f:0.0} cm, standing {100f * standing / path.Count:0}%");
            Assert.That(standing, Is.GreaterThan(path.Count / 10), "the foot hardly ever stands");
            return worst;
        }

        List<Transform> MovedBy(string parameter, float after = 0.2f)
        {
            Rest();
            Run(after);
            var bones = Bone("Root").GetComponentsInChildren<Transform>();
            var before = bones.Select(bone => bone.localRotation).ToList();
            Rest();
            if (animator.parameters.Single(p => p.name == parameter).type == AnimatorControllerParameterType.Bool)
            {
                animator.SetBool(parameter, true);
            }
            else
            {
                animator.SetTrigger(parameter);
            }

            Run(after);
            return bones.Where((bone, i) => Quaternion.Angle(bone.localRotation, before[i]) > 0.5f).ToList();
        }

        void Rest()
        {
            animator.Rebind();
            animator.SetFloat("StepRate", 1f);
        }

        void Run(float seconds)
        {
            for (var time = 0f; time < seconds; time += Frame)
            {
                animator.Update(Frame);
            }
        }

        Transform Bone(string name) => figure.GetComponentsInChildren<Transform>().First(bone => bone.name == name);
    }
}
