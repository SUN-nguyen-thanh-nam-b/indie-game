using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class CharacterAnimatorTests : AnimatedFigure
    {
        public CharacterAnimatorTests(string id) : base(id)
        {
        }

        static readonly string[] Moving = { "Idle", "WalkForward", "WalkBack", "WalkLeft", "WalkRight", "Run", "TurnLeft", "TurnRight" };
        static readonly string[] Held = { "TorchUp", "TorchLevel", "TorchDown", "Radio", "RadioHip", "RadioAside" };
        static readonly string[] Once = { "Fall", "Hit", "Swing", "Cast", "Reach", "SwingBody", "CastBody", "ReachBody" };

        [Test]
        public void Every_clip_is_there_and_only_steps_and_held_poses_repeat()
        {
            foreach (var name in Moving.Concat(Held).Concat(Once))
            {
                var clip = CharacterModels.Clip(Who.Build, name);
                Assert.That(clip, Is.Not.Null, name);
                Assert.That(clip.isLooping, Is.EqualTo(!Once.Contains(name)), name);
            }
        }

        /// <summary>Clips made for the other build put the hands beside the eyes, the torch and the hips of somebody else.</summary>
        [Test]
        public void Everybody_moves_with_the_clips_of_their_build()
        {
            var clips = Catalog.Controller(Who.Build).animationClips;

            Assert.That(clips, Is.Not.Empty);
            Assert.That(clips.Select(AssetDatabase.GetAssetPath), Is.All.EqualTo(CharacterModels.ClipsPath(Who.Build)));
        }

        [Test]
        public void Controller_has_what_the_game_drives()
        {
            var parameters = animator.parameters.ToDictionary(p => p.name, p => p.type);

            Assert.That(parameters, Is.EquivalentTo(new Dictionary<string, AnimatorControllerParameterType>
            {
                ["MoveX"] = AnimatorControllerParameterType.Float,
                ["MoveY"] = AnimatorControllerParameterType.Float,
                ["StepRate"] = AnimatorControllerParameterType.Float,
                ["Turn"] = AnimatorControllerParameterType.Float,
                ["LookPitch"] = AnimatorControllerParameterType.Float,
                ["TorchUp"] = AnimatorControllerParameterType.Bool,
                ["RadioUp"] = AnimatorControllerParameterType.Bool,
                ["WalkieInHand"] = AnimatorControllerParameterType.Bool,
                ["Swing"] = AnimatorControllerParameterType.Trigger,
                ["Cast"] = AnimatorControllerParameterType.Trigger,
                ["Reach"] = AnimatorControllerParameterType.Trigger,
                ["Hit"] = AnimatorControllerParameterType.Trigger,
            }));
        }

        static readonly string[] Back = { "spine_01", "spine_02", "spine_03", "neck_01", "head" };
        static readonly string[] Knees = { "thigh_l", "thigh_r", "calf_l", "calf_r", "foot_l", "foot_r" };

        [TestCase("TorchUp", "clavicle_l")]
        [TestCase("RadioUp", "clavicle_r")]
        public void One_arm_moves_and_the_rest_keeps_walking(string parameter, string arm)
        {
            var moved = MovedBy(parameter);

            Assert.That(moved, Is.Not.Empty);
            Assert.That(moved.Where(bone => !bone.IsChildOf(Bone(arm))).Select(bone => bone.name), Is.Empty);
        }

        [TestCase("Hit")]
        [TestCase("Swing")]
        [TestCase("Cast")]
        [TestCase("Reach")]
        public void Acts_move_the_back_the_knees_and_the_right_arm_but_not_the_torch(string trigger)
        {
            var moved = MovedBy(trigger);

            Assert.That(moved.Select(bone => bone.name), Does.Contain("spine_02").And.Contain("upperarm_r"));
            Assert.That(moved.Where(bone => !bone.IsChildOf(Bone("clavicle_r"))).Select(bone => bone.name), Is.SubsetOf(Back.Concat(Knees)));
        }

        [TestCase("Swing")]
        [TestCase("Cast")]
        [TestCase("Reach")]
        [TestCase("Hit")]
        public void A_gesture_ends_by_itself(string trigger)
        {
            Assert.That(MovedBy(trigger, 2f), Is.Empty);
        }

        [Test]
        public void A_fall_ends_flat_on_the_floor_and_stays_there()
        {
            Rest();
            animator.Play("Fall", 0, 0f);
            Run(1.2f);

            Assert.That(Bone("head").position.y, Is.LessThan(0.35f));
            Assert.That(Bone("pelvis").position.y, Is.InRange(0f, 0.35f));
            var head = Bone("head").position;
            Run(1f);
            Assert.That(Vector3.Distance(Bone("head").position, head), Is.LessThan(0.02f));
        }

        List<Transform> MovedBy(string parameter, float after = 0.2f)
        {
            Rest();
            Run(after);
            var bones = Bone("Root").GetComponentsInChildren<Transform>().Where(bone => !bone.name.StartsWith("hem_") && !bone.name.StartsWith("skirt_")).ToArray();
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
    }
}
