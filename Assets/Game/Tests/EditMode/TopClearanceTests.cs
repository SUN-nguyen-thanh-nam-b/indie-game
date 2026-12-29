using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The free hand and the walkie at the hip beside every top.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.Dressed))]
    public sealed class TopClearanceTests : ActingPerson
    {
        readonly string top;

        public TopClearanceTests(string id, string top) : base(id) => this.top = top;

        [SetUp]
        public void Wear() => body.Dress(who, who.Outfit.With(OutfitSlot.Top, top));

        /// <summary>A leg that comes up lifts the hem, but not over the hand that swings past it.</summary>
        [Test]
        public void Free_hand_never_goes_into_the_coat([Values(-3f, 0f, 3f)] float right, [Values(-3f, 0f, 3f, 5f)] float forward)
        {
            var (coat, trunk) = Trunk(top);
            var speed = Mathf.Max(3f, forward);
            var way = new Vector2(right, forward).normalized * speed;
            body.Animator.SetFloat("MoveX", way.x);
            body.Animator.SetFloat("MoveY", way.y);
            var bones = new[] { "hand_r" }.Concat(new[] { "index", "middle", "ring", "pinky", "thumb" }.SelectMany(finger => new[] { finger + "_01_r", finger + "_02_r", finger + "_03_r" })).ToArray();
            var worst = Run(1.2f).Select(time =>
            {
                using var solid = new SolidTrunk(Points(coat), trunk);
                return (hidden: bones.Count(bone => solid.Hides(At(bone))), time);
            }).ToArray().Max();
            Assert.That(worst.hidden, Is.LessThan(2), $"joints of the hand inside the coat after {worst.time:0.00} s");
        }

        [Test]
        public void Walkie_lies_against_the_coat()
        {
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
        public void Walkie_swings_with_the_coat([Values("0 2.2", "0 -2", "2 0", "-2 0", "0 4.5")] string way)
        {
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
    }
}
