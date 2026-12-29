using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>What a top does when the back turns and the right arm works.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class ClothInMotionTests : AnimatedFigure
    {
        public ClothInMotionTests(string id) : base(id)
        {
        }

        /// <summary>Turning the shoulders over still hips must not shear the cloth in one narrow band.</summary>
        [TestCaseSource(typeof(Wardrobe), nameof(Wardrobe.Tops))]
        public void Cloth_twists_over_the_whole_back(string file)
        {
            var body = figure.GetComponent<CharacterBody>();
            body.Dress(Who, Who.Outfit.With(OutfitSlot.Top, Wardrobe.ItemOf(file)));
            var coat = Part(Wardrobe.ItemOf(file));
            var before = Points(coat);
            foreach (var bone in new[] { "spine_01", "spine_02", "spine_03" })
            {
                Bone(bone).rotation = Quaternion.AngleAxis(10f, Vector3.up) * Bone(bone).rotation;
            }

            var after = Points(coat);
            var hips = Bone("thigh_l").position.y;
            var axis = Bone("spine_01").position;
            float Turned(int i) => Vector3.SignedAngle(Vector3.ProjectOnPlane(before[i] - axis, Vector3.up), Vector3.ProjectOnPlane(after[i] - axis, Vector3.up), Vector3.up);
            var rows = Enumerable.Range(0, 9).Select(row => hips + 0.1f + row * 0.05f).Select(height => Enumerable.Range(0, before.Count)
                .Where(i => Mathf.Abs(before[i].y - height) < 0.025f && Mathf.Abs(before[i].x) < 0.12f && before[i].z > axis.z + 0.08f).Average(Turned)).ToArray();

            Assert.That(rows.Zip(rows.Skip(1), (low, high) => high - low).Max(), Is.LessThan(8.5f), "degrees between two rows 5 cm apart: " + string.Join(" ", rows.Select(turn => turn.ToString("0"))));
        }

        [TestCase("Swing", 0.9f)]
        [TestCase("Cast", 1.1f)]
        [TestCase("Reach", 0.9f)]
        [TestCase("Hit", 0.7f)]
        public void Right_arm_never_goes_into_the_coat(string trigger, float seconds)
        {
            Rest();
            Run(Frame);
            animator.SetTrigger(trigger);
            Assert.That(InTheCoat(seconds), Is.Empty);
        }

        /// <summary>To the hip for the walkie, up to the mouth and all the way back.</summary>
        [Test]
        public void Right_arm_fetches_the_walkie_round_the_coat()
        {
            Rest();
            Run(Frame);
            animator.SetBool("RadioUp", true);
            var up = InTheCoat(0.8f);
            animator.SetBool("RadioUp", false);
            Assert.That(up.Concat(InTheCoat(0.8f)), Is.Empty);
        }

        /// <summary>Cloth pinched into one point under a raised arm catches the light like a tear.</summary>
        [TestCaseSource(typeof(Wardrobe), nameof(Wardrobe.Tops))]
        public void Armpit_folds_softly_under_a_raised_arm(string file)
        {
            var body = figure.GetComponent<CharacterBody>();
            body.Dress(Who, Who.Outfit.With(OutfitSlot.Top, Wardrobe.ItemOf(file)));
            figure.transform.localScale = Vector3.one;
            animator = body.Animator;
            var top = Part(Wardrobe.ItemOf(file));
            Rest();
            var laid = Points(top);
            var shoulder = Bone("upperarm_r").position;
            bool IsAtArmpit(Vector3 spot) => Mathf.Abs(spot.x - shoulder.x) < 0.09f && spot.y < shoulder.y && spot.y > shoulder.y - 0.2f;
            animator.SetTrigger("Cast");
            Run(0.6f);
            var points = Points(top);
            var corners = top.sharedMesh.triangles;
            Vector3 Out(int face) => Vector3.Cross(points[corners[face + 1]] - points[corners[face]], points[corners[face + 2]] - points[corners[face]]) * 1e6f;
            var key = laid.Select(spot => Vector3Int.RoundToInt(spot * 1e5f)).ToArray();
            var sides = from face in Enumerable.Range(0, corners.Length / 3).Select(face => face * 3) from side in new[] { (0, 1), (1, 2), (2, 0) }
                let a = corners[face + side.Item1] let b = corners[face + side.Item2] where IsAtArmpit(laid[a]) && IsAtArmpit(laid[b])
                select (edge: key[a].GetHashCode() < key[b].GetHashCode() ? (key[a], key[b]) : (key[b], key[a]), face);
            var bends = sides.GroupBy(side => side.edge, side => side.face).Where(faces => faces.Count() == 2).Select(faces => Vector3.Angle(Out(faces.First()), Out(faces.Last()))).ToArray();

            Assert.That(bends.Count(bend => bend > 70f) * 100f / bends.Length, Is.LessThan(5f), $"percent of {bends.Length} edges bent by more than 70 degrees, the worst by {bends.Max():0}");
        }

        List<string> InTheCoat(float seconds)
        {
            var coat = Part(Who.Outfit.Item(OutfitSlot.Top));
            var arm = coat.bones.Select(bone => bone.IsChildOf(Bone("upperarm_r")) || bone.IsChildOf(Bone("upperarm_l"))).ToArray();
            var weights = coat.sharedMesh.boneWeights;
            var body = coat.sharedMesh.triangles.Select((index, corner) => (index, face: corner / 3)).GroupBy(corner => corner.face, corner => corner.index)
                .Where(face => face.All(index => !arm[weights[index].boneIndex0])).SelectMany(face => face).ToArray();
            var inside = new List<string>();
            for (var time = 0f; time < seconds; time += 2 * Frame)
            {
                Run(2 * Frame);
                using var trunk = new SolidTrunk(Points(coat), body);
                var (elbow, wrist) = (Bone("lowerarm_r").position, Bone("hand_r").position);
                var spots = new[] { ("elbow", elbow), ("forearm", (elbow + wrist) / 2f), ("wrist", wrist) };
                inside.AddRange(spots.Where(spot => trunk.Hides(spot.Item2)).Select(spot => $"{spot.Item1} at {time:0.00} s"));
            }

            return inside;
        }
    }
}
