using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The loose strands of a skirt through what the game does to a body: slow machines, other places, copies, other clothes.</summary>
    public sealed class StrandClothTests : AnimatedFigure
    {
        const string Item = "bottom_skirt_wool";

        public StrandClothTests() : base("linh")
        {
        }

        HangingSkirt Skirt => figure.GetComponentInChildren<HangingSkirt>();

        [Test]
        public void Skirt_of_who_stands_still_keeps_its_cut()
        {
            Wear(Item);
            Rest();
            Hang(Frame);
            var before = Spots();
            Hang(Frame, 300);

            Assert.That(Farthest(before, Spots()), Is.LessThan(0.03f), "metres it sags in five seconds");
        }

        [TestCase(1f / 200f)]
        [TestCase(1f / 24f)]
        [TestCase(0.25f)]
        public void Skirt_comes_to_rest_alike_on_fast_and_slow_machines(float frame)
        {
            Wear(Item);
            Rest();
            Hang(Frame, 300);
            var usual = Spots();
            Hang(frame, Mathf.CeilToInt(5f / frame));

            Assert.That(Farthest(usual, Spots()), Is.LessThan(0.02f));
        }

        [Test]
        public void Skirt_comes_along_at_once_when_somebody_is_put_elsewhere()
        {
            Wear(Item);
            Rest();
            Hang(Frame, 60);
            var before = Spots().Select(spot => spot - figure.transform.position).ToArray();
            figure.transform.position += new Vector3(12f, 3f, -7f);
            Hang(Frame);

            Assert.That(Farthest(before, Spots().Select(spot => spot - figure.transform.position).ToArray()), Is.LessThan(0.04f));
        }

        [Test]
        public void Paused_game_leaves_the_skirt_alone()
        {
            Wear(Item);
            Rest();
            Hang(Frame, 60);
            var before = Spots();
            Hang(0f, 20);

            Assert.That(Farthest(before, Spots()), Is.LessThan(0.001f));
        }

        [Test]
        public void Copy_of_a_body_goes_on_from_the_same_folds()
        {
            Wear(Item);
            Rest();
            Hang(Frame, 30);
            Bone("thigh_l").Rotate(40f, 0f, 0f, Space.World);
            Hang(Frame, 5);
            var before = Spots();
            var copy = Object.Instantiate(figure, figure.transform.position, figure.transform.rotation);
            try
            {
                var own = copy.GetComponentInChildren<HangingSkirt>();
                copy.GetComponentInChildren<HangingHem>().Hang();
                own.Hang(Frame);

                Assert.That(own.Bones.All(bone => bone.IsChildOf(copy.transform)), Is.True);
                Assert.That(Farthest(before, own.Bones.Select(bone => bone.position).ToArray()), Is.LessThan(0.03f));
            }
            finally
            {
                Object.DestroyImmediate(copy);
            }
        }

        [Test]
        public void Bones_of_the_skirt_come_and_go_with_it()
        {
            Assert.That(Skirt == null, Is.True, "trousers bring none");
            Wear(Item);
            Assert.That(Part(Item).bones, Is.Not.Empty.And.None.Null);
            Wear("bottom_jeans");
            Assert.That(Skirt == null, Is.True, "gone with the skirt");
            Wear(Item);
            Assert.That(Part(Item).bones.All(bone => bone != null && bone.IsChildOf(figure.transform)), Is.True);
            Assert.That(figure.GetComponentsInChildren<HangingSkirt>(), Has.Length.EqualTo(1));
        }

        void Wear(string bottom)
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(OutfitSlot.Bottom, bottom));
            figure.transform.localScale = Vector3.one;
        }

        void Hang(float frame, int times)
        {
            for (var i = 0; i < times; i++)
            {
                Hang(frame);
            }
        }

        Vector3[] Spots()
        {
            var spots = Skirt.Bones.Select(bone => bone.position).ToArray();
            Assert.That(spots.All(spot => float.IsFinite(spot.sqrMagnitude)), Is.True, "every bone is somewhere");
            return spots;
        }

        static float Farthest(Vector3[] a, Vector3[] b) => a.Zip(b, Vector3.Distance).Max();
    }
}
