using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Wool swings from one shape to the next on every machine, however many frames it draws, and never jumps.</summary>
    public sealed class SkirtSmoothnessTests : AnimatedFigure
    {
        /// <summary>Metres per second, seen from the hips: a knee that kicks up throws wool about as fast.</summary>
        const float Fastest = 9f;
        /// <summary>Degrees per second. A fold that tips over is quick; wool that snaps turns over within one frame, at 20 000 and more.</summary>
        const float FastestTurn = 6000f;

        public SkirtSmoothnessTests() : base("linh")
        {
        }

        [Test]
        public void Skirt_never_jumps([Values("WalkForward", "WalkLeft", "WalkRight", "WalkBackLeft", "WalkBackRight", "Run", "Fall")] string move, [Values(60, 144, 200)] int rate)
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(OutfitSlot.Bottom, "bottom_skirt_wool"));
            figure.transform.localScale = Vector3.one;
            animator = figure.GetComponent<CharacterBody>().Animator;
            var bones = figure.GetComponentInChildren<HangingSkirt>().Bones;
            var clip = CharacterModels.Clip(BodyBuild.Female, move);
            WarmUp(clip);
            clip.SampleAnimation(animator.gameObject, 0f);
            for (var frame = 0; frame < rate / 10; frame++)
            {
                Hang(1f / rate);
            }

            var hips = Bone("pelvis");
            (Vector3 position, Quaternion rotation)[] Now() => bones.Select(bone => (bone.position - hips.position, bone.rotation)).ToArray();
            var before = Now();
            var (farthest, turned) = ((way: 0f, time: 0f), (angle: 0f, time: 0f));
            for (var frame = 1; frame < clip.length * rate; frame++)
            {
                clip.SampleAnimation(animator.gameObject, (float)frame / rate);
                Hang(1f / rate);
                var now = Now();
                Assert.That(now.All(bone => float.IsFinite(bone.position.sqrMagnitude)), Is.True, "every bone is somewhere");
                var way = now.Zip(before, (a, b) => Vector3.Distance(a.position, b.position)).Max();
                var angle = now.Zip(before, (a, b) => Quaternion.Angle(a.rotation, b.rotation)).Max();
                (farthest, turned) = (way > farthest.way ? (way, (float)frame / rate) : farthest, angle > turned.angle ? (angle, (float)frame / rate) : turned);
                before = now;
            }

            Assert.That((farthest.way * rate, turned.angle * rate), Is.LessThan((Fastest, FastestTurn)).Using<(float way, float turn)>((a, b) => a.way < b.way && a.turn < b.turn ? -1 : 1),
                $"metres and degrees per second, {farthest.way * 1000f:0} mm in one frame at {farthest.time:0.00} s, {turned.angle:0} degrees at {turned.time:0.00} s");
        }
    }
}
