using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Cloth is cut with the arms held out and worn with the arms down: where it folds away in the armpit it must
    /// not turn from the light all at once, or a black spot sits in the middle of a bright sleeve.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.Dressed))]
    public sealed class ArmpitLightTests : AnimatedFigure
    {
        const float Reach = 0.07f;
        /// <summary>Degrees between two points beside each other, as light sees them.</summary>
        const float Turn = 67f;

        readonly string item;

        public ArmpitLightTests(string id, string item) : base(id) => this.item = item;

        [Test]
        public void Light_goes_over_the_armpit_without_a_break([Values("Idle", "WalkForward", "Run")] string move)
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(OutfitSlot.Top, item));
            var top = Part(item);
            var clip = CharacterModels.Clip(Who.Build, move);
            var breaks = new List<string>();
            for (var time = 0f; time < clip.length; time += 4 * Frame)
            {
                clip.SampleAnimation(animator.gameObject, time);
                Hang(4 * Frame);
                var turns = "lr".SelectMany(side => Turns(top, Bone($"upperarm_{side}").position + Vector3.down * 0.08f)).ToArray();
                if (turns.Any(turn => turn > Turn))
                {
                    breaks.Add($"{time:0.00} s: {turns.Count(turn => turn > Turn)} of {turns.Length} edges, up to {turns.Max():0} degrees");
                }
            }

            Assert.That(breaks, Is.Empty);
        }

        static IEnumerable<float> Turns(SkinnedMeshRenderer top, Vector3 armpit)
        {
            var baked = new Mesh();
            top.BakeMesh(baked, true);
            var (points, lit, corners) = (baked.vertices.Select(top.transform.TransformPoint).ToArray(), baked.normals, baked.triangles);
            Object.DestroyImmediate(baked);
            return Enumerable.Range(0, corners.Length).Select(i => (from: corners[i], to: corners[i % 3 == 2 ? i - 2 : i + 1]))
                .Where(edge => Vector3.Distance(points[edge.from], armpit) < Reach && Vector3.Distance(points[edge.to], armpit) < Reach)
                .Select(edge => Vector3.Angle(lit[edge.from], lit[edge.to]));
        }
    }
}
