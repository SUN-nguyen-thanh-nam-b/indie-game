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
