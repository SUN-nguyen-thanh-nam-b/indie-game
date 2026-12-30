using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Whoever spins round on the spot takes the skirt along; wool left behind would end up tangled between the legs.</summary>
    public sealed class SkirtTurnTests : AnimatedFigure
    {
        const int Rate = 60;

        public SkirtTurnTests() : base("linh")
        {
        }

        /// <param name="seconds">0 is somebody set down facing another way.</param>
        [Test]
        public void Skirt_goes_round_with_the_hips([Values(90f, 180f, -180f)] float degrees, [Values(0f, 0.1f, 0.25f)] float seconds)
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(OutfitSlot.Bottom, "bottom_skirt_wool"));
            figure.transform.localScale = Vector3.one;
            animator = figure.GetComponent<CharacterBody>().Animator;
            var bones = figure.GetComponentInChildren<HangingSkirt>().Bones;
            var clip = CharacterModels.Clip(BodyBuild.Female, "Idle");
            WarmUp(clip);
            clip.SampleAnimation(animator.gameObject, 0f);
            for (var frame = 0; frame < Rate; frame++)
            {
                Hang(1f / Rate);
            }

            Vector3[] Now() => bones.Select(bone => figure.transform.InverseTransformPoint(bone.position)).ToArray();
            var still = Now();
            float Off() => Now().Zip(still, Vector3.Distance).Max();

            var steps = Mathf.Max(1, Mathf.RoundToInt(seconds * Rate));
            var farthest = 0f;
            for (var step = 1; step <= steps; step++)
            {
                figure.transform.rotation = Quaternion.Euler(0f, degrees * step / steps, 0f);
                Hang(1f / Rate);
                farthest = Mathf.Max(farthest, Off());
            }

            for (var frame = 0; frame < Rate / 2; frame++)
            {
                Hang(1f / Rate);
            }

            var after = Off();
            var told = $"metres from where the wool hangs on somebody who stands still: {farthest:0.00} while turning, {after:0.00} half a second later";
            Assert.That(farthest, Is.LessThan(0.15f), told);
            Assert.That(after, Is.LessThan(0.04f), told);
        }

        /// <summary>Wool that nobody looks at is not worked out; it must not come back into view on its way from where it was last seen.</summary>
        [Test]
        public void Wool_that_rested_starts_again_on_the_hips()
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(OutfitSlot.Bottom, "bottom_skirt_wool"));
            var skirt = figure.GetComponentInChildren<HangingSkirt>();
            Hang(1f / Rate);
            var hung = skirt.Bones.Select(bone => figure.transform.InverseTransformPoint(bone.position)).ToArray();
            skirt.Rest();
            figure.transform.SetPositionAndRotation(new Vector3(0.6f, 0f, 0.4f), Quaternion.Euler(0f, 140f, 0f));
            Hang(1f / Rate);

            Assert.That(skirt.Bones.Select(bone => figure.transform.InverseTransformPoint(bone.position)).Zip(hung, Vector3.Distance).Max(), Is.LessThan(0.03f));
        }

        /// <summary>Somebody walks into the picture: the wool moves on as if it had been watched all along; at its cut it would drop from there.</summary>
        [TestCase("WalkForward", 0.25f, 0.04f)]
        [TestCase("WalkForward", 0.75f, 0.04f)]
        [TestCase("Run", 0.4f, 0.04f)]
        [TestCase("Idle", 0.5f, 0.001f)]
        public void Wool_that_wakes_does_not_drop_before_the_eyes(string move, float share, float most)
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(OutfitSlot.Bottom, "bottom_skirt_wool"));
            animator = figure.GetComponent<CharacterBody>().Animator;
            var skirt = figure.GetComponentInChildren<HangingSkirt>();
            var clip = CharacterModels.Clip(BodyBuild.Female, move);
            Vector3[][] Seen(bool wakes)
            {
                WarmUp(clip);
                var time = 0f;
                for (; time < share * clip.length; time += Frame)
                {
                    clip.SampleAnimation(animator.gameObject, time);
                    Hang(Frame);
                }

                if (wakes)
                {
                    skirt.Rest();
                }

                return Enumerable.Range(0, 12).Select(frame =>
                {
                    clip.SampleAnimation(animator.gameObject, time + frame * Frame);
                    Hang(Frame);
                    return skirt.Bones.Select(bone => bone.position).ToArray();
                }).ToArray();
            }

            var (watched, woken) = (Seen(false), Seen(true));
            var extra = Enumerable.Range(1, 11).Select(i => Enumerable.Range(0, watched[i].Length).Max(k => (woken[i][k] - woken[i - 1][k] - watched[i][k] + watched[i - 1][k]).magnitude)).ToArray();
            Assert.That(extra.Max(), Is.LessThan(most), "metres the wool moves in one frame, besides what it does when watched all along");
        }

        /// <summary>No camera has drawn a new body in its first frame, and one that is drawn may be hidden for a moment.</summary>
        [Test]
        public void Wool_rests_only_when_nobody_has_seen_it_for_a_while()
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(OutfitSlot.Bottom, "bottom_skirt_wool"));
            var skirt = figure.GetComponentInChildren<HangingSkirt>();
            bool Moves(bool isSeen, float seconds)
            {
                var was = skirt.Bones[^1].position;
                figure.transform.position += Vector3.right * 0.1f;
                var carried = skirt.Bones[^1].position;
                skirt.Follow(isSeen, seconds);
                return Vector3.Distance(skirt.Bones[^1].position, carried) > 1e-4f && was != carried;
            }

            Assert.That(Moves(false, Frame), Is.True, "in the first frame");
            Assert.That(Moves(false, 0.1f), Is.True, "out of sight for a moment");
            Moves(false, 0.3f);
            Assert.That(Moves(false, Frame), Is.False, "out of sight for good");
            Assert.That(Moves(true, Frame), Is.True, "seen again");
        }

        [TestCase(BodyMode.Visible, true)]
        [TestCase(BodyMode.ShadowsOnly, false)]
        [TestCase(BodyMode.Hidden, false)]
        public void Only_wool_that_somebody_sees_is_worked_out(BodyMode mode, bool isSeen)
        {
            var body = figure.GetComponent<CharacterBody>();
            body.Dress(Who, Who.Outfit.With(OutfitSlot.Bottom, "bottom_skirt_wool"));
            body.Show(mode, BodyLook.Normal);
            var eye = new GameObject("Eye").AddComponent<Camera>();
            var picture = new RenderTexture(64, 64, 16);
            eye.targetTexture = picture;
            eye.transform.position = new Vector3(0f, 1f, 3f);
            eye.transform.LookAt(Vector3.up);
            eye.Render();
            var seen = figure.GetComponentInChildren<HangingSkirt>().IsSeen;
            Object.DestroyImmediate(eye.gameObject);
            Object.DestroyImmediate(picture);

            Assert.That(seen, Is.EqualTo(isSeen));
        }
    }
}
