using System.Linq;
using UnityEngine;

namespace Game.Player
{
    /// <summary>The legs under a skirt as stretches that wool lies on.</summary>
    static class ClothLegs
    {
        /// <summary>
        /// Down a leg with wool on it: which joint it is measured from, the share of the way to the next one, the metres by which
        /// the flesh lies ahead of the bone, and how thick it is from there.
        /// </summary>
        static readonly (int joint, float share, float ahead, float thick)[] Shape =
        {
            (0, 0f, 0.005f, 0.118f), (0, 0.5f, 0.018f, 0.105f), (1, 0f, 0f, 0.086f), (1, 0.35f, -0.025f, 0.094f), (1, 1f, -0.01f, 0.065f),
        };

        public static int Limbs => 2 * (Shape.Length - 1);

        /// <summary>Hip, knee and ankle of the left leg, then of the right one.</summary>
        public static Transform[] Joints(Transform hips) => new[] { "_l", "_r" }
            .SelectMany(side => new[] { "thigh" + side, $"thigh{side}/calf{side}", $"thigh{side}/calf{side}/foot{side}" }).Select(hips.Find).ToArray();

        /// <param name="size">Metres to one metre of a body of height 1.</param>
        public static void Reach(ClothLimb[] limbs, Transform[] joints, Vector3 down, Vector3 ahead, float size)
        {
            for (var i = 0; i < limbs.Length; i++)
            {
                var part = i % (Shape.Length - 1);
                var leg = i / (Shape.Length - 1) * 3;
                var (from, to) = (Shape[part], Shape[part + 1]);
                var outside = Quaternion.FromToRotation(down, joints[leg + from.joint + 1].position - joints[leg + from.joint].position);
                Vector3 Middle((int joint, float share, float ahead, float thick) ring) =>
                    Vector3.Lerp(joints[leg + ring.joint].position, joints[leg + ring.joint + 1].position, ring.share) + outside * ahead * (ring.ahead * size);
                limbs[i] = new ClothLimb
                {
                    From = Middle(from), To = Middle(to), FromRadius = from.thick * size, ToRadius = to.thick * size, Outside = outside,
                };
            }
        }
    }
}
