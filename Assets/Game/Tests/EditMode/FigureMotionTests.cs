using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Haunt;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode
{
    /// <summary>A boss with a body of its own: the legs walk, the rest is a held pose that only a blow breaks.</summary>
    public sealed class FigureMotionTests
    {
        const float Frame = 1f / 60f;
        const float Walk = 3f;
        const float Tallest = 2.15f;
        const float Widest = 0.9f;

        /// <summary>The blow of the players on a body of two metres: 0.927 wide and 0.925 deep for a moment, in a door of 1.2.</summary>
        const float WidestSwing = 0.93f;
        const int Phases = 8, BlowFrames = 72;

        static readonly string[] Poses = { "Portrait1", "Portrait2", "Portrait3", "Portrait4", "PortraitHeld" };

        GameObject boss;
        MonsterFigure figure;
        Animator animator;
        FigureSteps steps;
        SteadyTorso torso;

        [SetUp]
        public void SetUp()
        {
            boss = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Boss.prefab"));
            boss.GetComponent<MonsterBody>().Wear(MonsterSkin.Portrait);
            figure = boss.GetComponent<MonsterBody>().Figure;
            (animator, steps, torso) = (figure.GetComponent<Animator>(), figure.GetComponent<FigureSteps>(), figure.GetComponent<SteadyTorso>());
            Assert.That(new Object[] { animator, steps, torso }, Has.All.Not.Null);
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.Rebind();
            Go(Vector3.zero);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(boss);

        [Test]
        public void Head_stays_level_while_the_legs_walk()
        {
            var seen = Each(2f, Vector3.forward * Walk, () => (head: Bone("head").position.y, foot: Bone("foot_l").position.z - boss.transform.position.z));

            Assert.That(Range(seen.Select(s => s.head)), Is.LessThan(0.005f), "metres the head goes up and down");
            Assert.That(Range(seen.Select(s => s.foot)), Is.GreaterThan(0.3f), "metres a foot goes to and fro");
        }

        /// <summary>A torso that is put in its place more often than the animator moves it must not drift away.</summary>
        [Test]
        public void Holding_twice_is_holding_once()
        {
            Each(0.3f, Vector3.forward * Walk, () => 0);
            var head = (Bone("head").position, Bone("head").rotation);
            Assert.That(Quaternion.Angle(Bone("pelvis").rotation, boss.transform.rotation), Is.GreaterThan(0.5f), "the hips sway below it");

            torso.Hold();
            torso.Hold();

            Assert.That(Vector3.Distance(Bone("head").position, head.position), Is.LessThan(0.0001f));
            Assert.That(Quaternion.Angle(Bone("head").rotation, head.rotation), Is.LessThan(0.1f));
        }

        [TestCase(10f, 1)]
        [TestCase(0.15f, 4)]
        public void Being_moved_far_at_once_does_not_make_it_run(float metres, int frames)
        {
            var fastest = 0f;
            for (var i = 0; i < 60; i++)
            {
                Go(i < frames ? Vector3.forward * metres : Vector3.zero);
                fastest = Mathf.Max(fastest, Mathf.Abs(animator.GetFloat("MoveX")), Mathf.Abs(animator.GetFloat("MoveY")));
            }

            Assert.That(fastest, Is.LessThanOrEqualTo(SurvivorPose.WalkSpeed));
            Each(1f, Vector3.forward * Walk, () => 0);
            Assert.That(animator.GetFloat("MoveY"), Is.EqualTo(Walk / figure.transform.lossyScale.y).Within(0.05f), "and it still walks afterwards");
        }

        [TestCase("Swing")]
        [TestCase("Hit")]
        public void Only_blows_break_the_pose(string trigger)
        {
            Vector3 Hand() => boss.transform.InverseTransformPoint(Bone("hand_r").position);
            var held = Hand();
            var walking = Each(1f, Vector3.forward * Walk, () => Vector3.Distance(Hand(), held)).Max();

            figure.Act(Enum.Parse<Gesture>(trigger));
            var struck = Each(2f, Vector3.forward * Walk, () => Vector3.Distance(Hand(), held));

            Assert.That(walking, Is.LessThan(0.01f), "steps leave the hand where it is");
            Assert.That(struck.Max(), Is.GreaterThan(0.05f));
            Assert.That(struck.Last(), Is.LessThan(0.01f));
        }

        [Test]
        public void Every_pose_is_a_pose_of_its_own()
        {
            var spots = Poses.Select(pose =>
            {
                Stand(pose, 0f);
                return new[] { "hand_l", "hand_r" }.Select(hand => Bone(hand).position).ToArray();
            }).ToArray();

            for (var i = 0; i < Poses.Length; i++)
            {
                for (var j = 0; j < i; j++)
                {
                    var apart = Mathf.Max(Vector3.Distance(spots[i][0], spots[j][0]), Vector3.Distance(spots[i][1], spots[j][1]));
                    Assert.That(apart, Is.GreaterThan(0.05f), $"{Poses[i]} and {Poses[j]}");
                }
            }

            var hand = boss.transform.InverseTransformPoint(spots[4][1]);
            Assert.That(hand.y, Is.InRange(Bone("spine_03").position.y, Bone("neck_01").position.y), "held, the right hand lies on the chest");
            Assert.That(Mathf.Abs(hand.x), Is.LessThan(0.15f));
        }

        /// <summary>
        /// The width counts all of it. The depth counts what is above the hips: a stride is 1.28 m long from toe to heel, along the way it walks.
        /// </summary>
        [Test]
        public void Every_pose_fits_through_a_door([ValueSource(nameof(Poses))] string pose, [Values(Gesture.Swing, Gesture.Hit)] Gesture blow)
        {
            var part = figure.GetComponentsInChildren<SkinnedMeshRenderer>().First();
            var (posed, struck) = (Vector3.zero, Vector3.zero);
            for (var phase = 0; phase < Phases; phase++)
            {
                Stand(pose, (float)phase / Phases);
                posed = Vector3.Max(posed, Size(part));
                figure.Act(blow);
                for (var i = 0; i < BlowFrames; i++)
                {
                    Go(Vector3.forward * (Walk * Frame));
                    if (i % 2 == 0)
                    {
                        struck = Vector3.Max(struck, Size(part));
                    }
                }
            }

            Assert.That(Mathf.Max(posed.y, struck.y), Is.InRange(1.9f, Tallest));
            Assert.That(Mathf.Max(posed.x, posed.z), Is.LessThanOrEqualTo(Widest), $"{pose} {posed}");
            Assert.That(Mathf.Max(struck.x, struck.z), Is.LessThanOrEqualTo(blow == Gesture.Swing ? WidestSwing : Widest), $"{pose} {blow} {struck}");
        }

        /// <summary>Width, height over the floor and depth above the hips, as the boss faces.</summary>
        Vector3 Size(SkinnedMeshRenderer part)
        {
            var points = AnimatedFigure.Points(part).Select(boss.transform.InverseTransformPoint).ToArray();
            var weights = part.sharedMesh.boneWeights;
            var spine = Bone("spine_01");
            var above = points.Where((_, i) => part.bones[weights[i].boneIndex0].IsChildOf(spine));
            return new Vector3(Range(points.Select(p => p.x)), points.Max(p => p.y), Range(above.Select(p => p.z)));
        }

        void Stand(string pose, float phase)
        {
            Each(0.5f, Vector3.forward * Walk, () => 0);
            animator.Play("Steps", 0, phase);
            animator.Play(pose, animator.GetLayerIndex("Pose"), 0f);
            Go(Vector3.zero);
        }

        List<T> Each<T>(float seconds, Vector3 speed, Func<T> look)
        {
            var seen = new List<T>();
            for (var time = 0f; time < seconds; time += Frame)
            {
                Go(speed * Frame);
                seen.Add(look());
            }

            return seen;
        }

        /// <summary>One frame of the game.</summary>
        void Go(Vector3 by)
        {
            boss.transform.position += by;
            steps.Move(boss.transform.position, boss.transform.eulerAngles.y, Frame);
            animator.Update(Frame);
            torso.Hold();
        }

        Transform Bone(string name) => figure.GetComponentsInChildren<Transform>().First(bone => bone.name == name);

        static float Range(IEnumerable<float> values) => values.Max() - values.Min();
    }
}
