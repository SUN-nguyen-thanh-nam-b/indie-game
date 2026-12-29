using UnityEngine;

namespace Game.Player
{
    /// <summary>The torch in the left hand, and the walkie-talkie at the right hip or in the right hand.</summary>
    public sealed class HeldItems : MonoBehaviour
    {
        const float HipWidth = 0.2f;
        const float HipHeight = 0.12f;
        const float TorchFront = 0.127f;

        /// <summary>The front of the torch is on the side of the little finger, the aerial of the walkie on that of the thumb.</summary>
        static readonly (float slant, float ahead, float depth, float front) TorchGrip = (20f, 0f, 0.033f, -1f);
        static readonly (float slant, float ahead, float depth, float front) WalkieGrip = (15f, -0.014f, 0.029f, 1f);

        [SerializeField] CharacterBody body;
        [SerializeField] Renderer flashlight;
        [SerializeField] Renderer walkie;

        Renderer torchHeld;
        Renderer walkieHeld;
        bool atMouth;

        /// <summary>Where the light leaves the torch, if there is one in the hand.</summary>
        public Vector3? Lens => torchHeld == null ? null : torchHeld.transform.TransformPoint(Vector3.forward * TorchFront);

        /// <param name="torch">In the hand, shining or not.</param>
        public void Carry(bool torch, bool radio, bool talking)
        {
            if (Show(ref torchHeld, flashlight, torch))
            {
                PutInHand(torchHeld.transform, "_l", TorchGrip);
            }

            if (Show(ref walkieHeld, walkie, radio) || (radio && talking != atMouth))
            {
                atMouth = talking;
                if (talking)
                {
                    PutInHand(walkieHeld.transform, "_r", WalkieGrip);
                }
                else
                {
                    PutAtHip(walkieHeld.transform);
                }
            }
        }

        /// <summary>True when the thing is new: the first time, and after another character dropped it with its skeleton.</summary>
        bool Show(ref Renderer held, Renderer prefab, bool shown)
        {
            var isNew = shown && held == null;
            if (isNew)
            {
                held = Instantiate(prefab);
                held.name = prefab.name;
                held.gameObject.layer = body.gameObject.layer;
                held.transform.localScale = body.transform.lossyScale;
            }

            if (held != null && held.gameObject.activeSelf != shown)
            {
                held.gameObject.SetActive(shown);
            }

            return isNew;
        }

        /// <summary>Where tools/blender/characters/hand_poses.py closes the fingers: the same numbers there.</summary>
        void PutInHand(Transform item, string side, (float slant, float ahead, float depth, float front) grip)
        {
            var hand = body.Bone("hand" + side);
            var knuckle = body.Bone("middle_01" + side).position;
            var fingers = knuckle - hand.position;
            var across = Vector3.ProjectOnPlane(body.Bone("index_01" + side).position - body.Bone("pinky_01" + side).position, fingers);
            var palm = Vector3.Cross(fingers, across).normalized * (side == "_l" ? -1f : 1f);
            var stick = Vector3.RotateTowards(across.normalized, fingers.normalized, grip.slant * Mathf.Deg2Rad, 0f);
            Put(item, hand, knuckle + fingers.normalized * grip.ahead + palm * grip.depth, Quaternion.LookRotation(stick * grip.front, palm));
        }

        void PutAtHip(Transform item)
        {
            var left = body.Bone("thigh_l").position;
            var right = body.Bone("thigh_r").position;
            var outward = (right - left).normalized;
            var up = Vector3.ProjectOnPlane(body.Bone("spine_01").position - left, outward).normalized;
            Put(item, body.Bone("pelvis"), (left + right) / 2f + outward * HipWidth + up * HipHeight, Quaternion.LookRotation(up, outward));
        }

        void Put(Transform item, Transform bone, Vector3 position, Quaternion rotation)
        {
            item.SetPositionAndRotation(position, rotation);
            item.SetParent(bone, true);
            body.AddHeld(item.GetComponent<Renderer>());
        }
    }
}
