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
    }
}
