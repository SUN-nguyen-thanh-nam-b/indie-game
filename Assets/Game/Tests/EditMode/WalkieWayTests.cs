using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The walkie-talkie at the hip, and its way to the mouth and back.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class WalkieWayTests : ActingPerson
    {
        public WalkieWayTests(string id) : base(id)
        {
        }

        /// <summary>An elbow far out at the side looks like a hand put on the hip.</summary>
        [Test]
        public void Elbow_stays_close_while_the_hand_fetches_the_walkie()
        {
            foreach (var talks in new[] { true, false })
            {
                body.Animator.SetBool("RadioUp", talks);
                var widest = Run(0.9f).Max(_ => At("lowerarm_r").x - At("upperarm_r").x);
                Assert.That(widest, Is.LessThan(0.165f), $"metres beside the shoulder, talks: {talks}");
            }
        }

        /// <summary>A walkie that hangs too high makes the arm fold up like a wing behind the back.</summary>
        [Test]
        public void Elbow_hangs_low_while_the_hand_fetches_the_walkie()
        {
            foreach (var talks in new[] { true, false })
            {
                body.Animator.SetBool("RadioUp", talks);
                var highest = Run(0.9f).Min(_ => At("upperarm_r").y - At("lowerarm_r").y);
                Assert.That(highest, Is.GreaterThan(0.13f), $"metres below the shoulder, talks: {talks}");
            }
        }

        [Test]
        public void Walkie_lies_against_the_coat([Values("top_parka", "top_sweater_cable")] string top)
        {
            body.Dress(who, who.Outfit.With(OutfitSlot.Top, top));
            Run(0.1f).Count();
            var (coat, trunk) = Trunk(top);
            var walkie = body.Parts.First(part => part.name == "Walkie");
            var box = walkie.GetComponent<MeshFilter>().sharedMesh.bounds;
            using var solid = new SolidTrunk(Points(coat), trunk);
            var gaps = new[] { -0.05f, 0f, 0.05f }.Select(height => solid.Gap(walkie.transform.TransformPoint(new Vector3(0f, box.min.y, height)), -walkie.transform.up)).ToArray();
            Assert.That(gaps.Max(), Is.LessThan(0.016f), "metres from the back of the walkie to the coat, at the bottom, the middle and the top: " + string.Join(", ", gaps));
        }

        /// <summary>The coat swings with a leg that trails; what is clipped to it swings along instead of sinking in or being left behind.</summary>
        [Test]
        public void Walkie_swings_with_the_coat([Values("top_parka", "top_sweater_cable")] string top, [Values("0 2.2", "0 -2", "2 0", "-2 0", "0 4.5")] string way)
        {
            body.Dress(who, who.Outfit.With(OutfitSlot.Top, top));
            var speed = way.Split(' ').Select(float.Parse).ToArray();
            body.Animator.SetFloat("MoveX", speed[0]);
            body.Animator.SetFloat("MoveY", speed[1]);
            Run(0.7f).Count();
            var (coat, trunk) = Trunk(top);
            var walkie = body.Parts.First(part => part.name == "Walkie");
            var box = walkie.GetComponent<MeshFilter>().sharedMesh.bounds;
            var found = Run(1.2f).Select(time =>
            {
                using var solid = new SolidTrunk(Points(coat), trunk);
                return (time, gaps: new[] { -0.05f, 0f, 0.05f }.Select(height => solid.Gap(walkie.transform.TransformPoint(new Vector3(0f, box.min.y, height)), -walkie.transform.up)).ToArray());
            }).ToArray();
            var (deepest, loosest) = (found.OrderBy(moment => moment.gaps.Min()).First(), found.OrderBy(moment => moment.gaps.Max()).Last());
            string Told((float time, float[] gaps) moment) => $"at {moment.time:0.00} s, bottom, middle and top: {string.Join(" ", moment.gaps.Select(gap => $"{gap:0.000}"))}";
            Assert.That(deepest.gaps.Min(), Is.GreaterThan(-0.015f), $"metres off the coat, less than 0 is in it, {Told(deepest)}; {Told(loosest)}");
            Assert.That(loosest.gaps.Max(), Is.LessThan(0.025f), $"metres off the coat, {Told(loosest)}");
        }

        [Test]
        public void Walkie_stays_out_of_the_coat_on_its_way()
        {
            var (coat, trunk) = Trunk();
            var walkie = body.Parts.First(part => part.name == "Walkie");
            var spots = walkie.GetComponent<MeshFilter>().sharedMesh.vertices;
            var hidden = new List<string>();
            foreach (var talks in new[] { true, false })
            {
                body.Animator.SetBool("RadioUp", talks);
                foreach (var time in Run(0.7f))
                {
                    using var solid = new SolidTrunk(Points(coat), trunk);
                    var inside = spots.Count(spot => solid.Hides(walkie.transform.TransformPoint(spot)));
                    if (inside > 0)
                    {
                        hidden.Add($"{inside} of {spots.Length} at {time:0.00} s, talks: {talks}");
                    }
                }
            }

            Assert.That(hidden, Is.Empty);
        }
    }
}
