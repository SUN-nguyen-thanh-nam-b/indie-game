using System;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Swings the hem of coats and skirts: the front goes along with a leg that swings ahead, the back with one that trails,
    /// so neither is dragged to the other side. Sits on the hips; its bones are made in tools/blender/characters/mpfb_api.py.
    /// </summary>
    public sealed class HangingHem : MonoBehaviour
    {
        const float Loose = 30f;
        const float Pull = 0.3f;

        [Serializable]
        struct Side
        {
            public Transform Thigh;
            public Transform Front;
            public Transform Back;
            public Quaternion ThighAtRest;
            public Quaternion FrontAtRest;
            public Quaternion BackAtRest;
            public float Outward;
        }

        [SerializeField, HideInInspector] Side[] sides = { };
        [SerializeField, HideInInspector] Vector3 right;
        [SerializeField, HideInInspector] Vector3 up;
        [SerializeField, HideInInspector] Vector3 ahead;

        /// <summary>To be called while the skeleton still stands the way the clothes were laid on it.</summary>
        public static void AddTo(Transform hips, Transform figure)
        {
            var hem = hips.gameObject.AddComponent<HangingHem>();
            hem.right = hips.InverseTransformDirection(figure.right);
            hem.up = hips.InverseTransformDirection(figure.up);
            hem.ahead = hips.InverseTransformDirection(figure.forward);
            hem.sides = new[] { hem.On("_l", -1f), hem.On("_r", 1f) };
        }

        Side On(string side, float outward)
        {
            var (thigh, front, back) = (transform.Find("thigh" + side), transform.Find("hem_front" + side), transform.Find("hem_back" + side));
            return new Side
            {
                Thigh = thigh, Front = front, Back = back, Outward = outward,
                ThighAtRest = thigh.localRotation, FrontAtRest = front.localRotation, BackAtRest = back.localRotation,
            };
        }

        public void Hang()
        {
            foreach (var side in sides)
            {
                var leg = side.Thigh.localRotation * Quaternion.Inverse(side.ThighAtRest) * -up;
                var swing = Mathf.Atan2(Vector3.Dot(leg, ahead), -Vector3.Dot(leg, up)) * Mathf.Rad2Deg;
                var spread = Mathf.Max(0f, Mathf.Asin(Mathf.Clamp(Vector3.Dot(leg, right) * side.Outward, -1f, 1f)) * Mathf.Rad2Deg);
                var aside = Quaternion.AngleAxis(spread * side.Outward, ahead);
                side.Front.localRotation = Quaternion.AngleAxis(-Mathf.Max(0f, swing), right) * aside * side.FrontAtRest;
                side.Back.localRotation = Quaternion.AngleAxis(-Mathf.Min(0f, swing) - Pull * Mathf.Max(0f, swing - Loose), right) * aside * side.BackAtRest;
            }
        }

        void LateUpdate() => Hang();
    }
}
