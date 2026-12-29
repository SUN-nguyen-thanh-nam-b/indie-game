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
                    var inside = spots.Where(spot => solid.Hides(walkie.transform.TransformPoint(spot))).ToArray();
                    if (inside.Length > 0)
                    {
                        hidden.Add($"{inside.Length} of {spots.Length} at {time:0.00} s, talks: {talks}, such as {inside[0]:F3}");
                    }
                }
            }

            Assert.That(hidden, Is.Empty);
        }
    }
}
