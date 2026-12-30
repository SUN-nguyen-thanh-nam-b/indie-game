using System;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Swings the hem of coats and skirts: the front goes along with a leg that swings ahead, the back with one that trails,
    /// so neither is dragged to the other side, and legs that cross stay under it. Over a leg that is lifted high the front
    /// folds at the groin and lies down on the thigh. Sits on the hips; its bones are made in tools/blender/characters/mpfb_api.py.
    /// </summary>
    public sealed class HangingHem : MonoBehaviour
    {
        const float Loose = 30f;
        const float Pull = 0.3f;

        /// <summary>Metres by which cloth over the seat swells out behind a leg that trails.</summary>
        const float Room = 0.055f;

        /// <summary>How far down the calf a skirt still reaches.</summary>
        const float BelowKnee = 0.6f;
        /// <summary>Metres by which the thigh gets thicker at the hip when it is lifted.</summary>
        const float Bulge = 0.035f;
        /// <summary>Degrees inwards between which a leg comes to stand where the other one belongs.</summary>
        const float Straight = 5f;
        const float Crossed = 17f;
        /// <summary>The share of the way of a knee pulled up that the front over the other leg is drawn along, and the degrees ahead between which that begins.</summary>
        const float Drawn = 0.5f;
        const float DrawnFrom = 55f;
        const float DrawnFully = 70f;

        /// <summary>Metres ahead of and above the hip joint: the crease round which the front folds.</summary>
        static readonly Vector2 Groin = new(0.08f, 0.17f);
        /// <summary>Degrees ahead between which cloth stops to swing and starts to fold.</summary>
        const float Folds = 20f;
        const float Folded = 60f;
        /// <summary>A leg that goes so many degrees to a side leaves nothing to fold over.</summary>
        const float Beside = 45f;
        /// <summary>The share of the way back down to the thigh that folded cloth sinks on somebody upright, and on somebody who lies.</summary>
        const float Sinks = 0.2f;
        const float SinksLying = 0.42f;
        /// <summary>Degrees by which the front comes down on the legs of who lies on the back.</summary>
        const float Settles = 10f;
        /// <summary>How far up the spine points on somebody who lies and on somebody upright: 1 is straight up.</summary>
        const float Lies = 0.2f;
        const float Stands = 0.9f;

        /// <summary>Metres from the middle to where cloth follows one leg only.</summary>
        const float Middle = 0.12f;

        [Serializable]
        struct Side
        {
            public Transform Thigh;
            public Transform Calf;
            public Transform Foot;
            public Transform Front;
            public Transform Back;
            public Quaternion FrontAtRest;
            public Quaternion BackAtRest;
            public Vector3 Joint;
            public float Outward;
        }

        [SerializeField, HideInInspector] Side[] sides = { };
        [SerializeField, HideInInspector] Vector3 right;
        [SerializeField, HideInInspector] Vector3 up;
        [SerializeField, HideInInspector] Vector3 ahead;
        [SerializeField, HideInInspector] float metre;

        /// <summary>To be called while the skeleton still stands the way the clothes were laid on it.</summary>
        public static void AddTo(Transform hips, Transform figure)
        {
            var hem = hips.gameObject.AddComponent<HangingHem>();
            hem.right = hips.InverseTransformDirection(figure.right);
            hem.up = hips.InverseTransformDirection(figure.up);
            hem.ahead = hips.InverseTransformDirection(figure.forward);
            hem.metre = hips.InverseTransformVector(figure.up).magnitude;
            hem.sides = new[] { hem.On("_l", -1f), hem.On("_r", 1f) };
        }

        /// <summary>The way up along the back, seen from the hips.</summary>
        public Vector3 Up => up * metre;

        public Vector3 Ahead => ahead;

        /// <summary>1 for somebody who stands, 0 for somebody who lies.</summary>
        public float Upright => Mathf.InverseLerp(Lies, Stands, transform.TransformDirection(up).y);

        /// <summary>1 for somebody whose belly looks up, 0 for somebody who stands or lies on it.</summary>
        float OnTheBack => (1f - Upright) * Mathf.Clamp01(transform.TransformDirection(ahead).normalized.y);

        /// <summary>Where cloth goes that rests at this spot, seen from the hips: shared among the bones as in garment_drape.join_legs.</summary>
        public Vector3 Carry(Vector3 spot)
        {
            var (ahead, left) = (Vector3.Dot(spot - sides[0].Joint, this.ahead) / metre, -Vector3.Dot(spot - (sides[0].Joint + sides[1].Joint) / 2f, right) / metre);
            var front = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.07f, 0.05f, ahead));
            var share = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-Middle, Middle, left));
            Vector3 With(Side side) => Vector3.Lerp(Moved(side.Back, side.BackAtRest, side.Joint, spot), Moved(side.Front, side.FrontAtRest, side.Joint, spot), front);
            return transform.TransformPoint(Vector3.Lerp(With(sides[1]), With(sides[0]), share));
        }

        /// <summary>Where something goes that is clipped to the back of a coat on the right side, seen from the hips.</summary>
        /// <param name="share">Of the swing of the hem there.</param>
        public (Vector3 position, Quaternion rotation) BehindRight(Vector3 position, Quaternion rotation, float share)
        {
            var side = sides[1];
            var turn = side.Back.localRotation * Quaternion.Inverse(side.BackAtRest);
            var trails = Mathf.Max(0f, Vector3.Dot(turn * up, ahead));
            var room = -ahead * (trails * trails * Room * metre);
            return (Vector3.Lerp(position, side.Back.localPosition + turn * (position - side.Joint), share) + room, Quaternion.Slerp(Quaternion.identity, turn, share * 0.68f) * rotation);
        }

        static Vector3 Moved(Transform bone, Quaternion atRest, Vector3 joint, Vector3 spot) =>
            bone.localPosition + bone.localRotation * Quaternion.Inverse(atRest) * (spot - joint);

        Side On(string side, float outward)
        {
            var (thigh, front, back) = (transform.Find("thigh" + side), transform.Find("hem_front" + side), transform.Find("hem_back" + side));
            return new Side
            {
                Thigh = thigh, Calf = thigh.Find("calf" + side), Foot = thigh.Find($"calf{side}/foot{side}"), Front = front, Back = back, Outward = outward,
                FrontAtRest = front.localRotation, BackAtRest = back.localRotation, Joint = front.localPosition,
            };
        }

        public void Hang()
        {
            var (leftLeg, rightLeg) = (Of(sides[0]), Of(sides[1]));
            Hang(sides[0], leftLeg, rightLeg);
            Hang(sides[1], rightLeg, leftLeg);
        }

        /// <summary>Where a leg is, in degrees: the foremost of it ahead, the last of it back, the farthest out and in.</summary>
        (float ahead, float back, float outward, float inward) Of(Side side)
        {
            var knee = transform.InverseTransformPoint(side.Calf.position);
            var thigh = (knee - side.Thigh.localPosition).normalized;
            var calf = (Vector3.Lerp(knee, transform.InverseTransformPoint(side.Foot.position), BelowKnee) - side.Thigh.localPosition).normalized;
            var (above, below) = (Aside(thigh) * side.Outward, Aside(calf) * side.Outward);
            return (Mathf.Max(0f, Swing(thigh)), Mathf.Min(0f, Mathf.Min(Swing(thigh), Swing(calf))), Mathf.Max(0f, Mathf.Max(above, below)), Mathf.Max(0f, Mathf.Max(-above, -below)));
        }

        float Aside(Vector3 way) => Mathf.Asin(Mathf.Clamp(Vector3.Dot(way, right), -1f, 1f)) * Mathf.Rad2Deg;

        float Swing(Vector3 way) => Mathf.Atan2(Vector3.Dot(way, ahead), -Vector3.Dot(way, up)) * Mathf.Rad2Deg;

        /// <summary>The cloth of one side lies over its own leg, and over the other one as far as that crosses.</summary>
        void Hang(Side side, (float ahead, float back, float outward, float inward) own, (float ahead, float back, float outward, float inward) other)
        {
            var crossed = Mathf.InverseLerp(Straight, Crossed, other.inward);
            var front = Mathf.Max(own.ahead, other.ahead * Mathf.Max(crossed, Drawn * Upright * Mathf.InverseLerp(DrawnFrom, DrawnFully, other.ahead)));
            var back = Mathf.Min(own.back, other.back * crossed);
            var spread = Mathf.Max(own.outward, other.inward - Crossed);
            var aside = Quaternion.AngleAxis(spread * side.Outward, ahead);
            var fold = Mathf.InverseLerp(Folds, Folded, front);
            var lifted = Quaternion.AngleAxis(Settles * OnTheBack * Mathf.InverseLerp(Folds + 12f, Folds - 6f, Mathf.Max(own.ahead, other.ahead)) - front * (1f - fold * Mathf.Lerp(SinksLying, Sinks, Upright)), right);
            var groin = ahead * Groin.x + up * Groin.y;
            var over = Vector3.Lerp(lifted * ahead * (Mathf.Sin(front * Mathf.Deg2Rad) * Bulge), groin - lifted * groin,
                fold * Upright * Mathf.InverseLerp(Beside, 0f, Mathf.Max(own.outward, own.inward)));
            var room = over + aside * right * (side.Outward * Mathf.Sin(spread * Mathf.Deg2Rad) * Bulge);
            side.Front.SetLocalPositionAndRotation(side.Joint + room * metre, lifted * aside * side.FrontAtRest);
            var behind = Quaternion.AngleAxis(-back - Pull * Mathf.Max(0f, own.ahead - Loose), right);
            side.Back.SetLocalPositionAndRotation(side.Joint + behind * ahead * (Mathf.Sin(back * Mathf.Deg2Rad) * Bulge * metre), behind * aside * side.BackAtRest);
        }

        void LateUpdate() => Hang();
    }
}
