using System;
using System.Linq;
using UnityEngine;

namespace Game.Player
{
    /// <summary>The torch in the left hand, and the walkie-talkie behind the right hip or in the right hand. Moves after the clothes do.</summary>
    [DefaultExecutionOrder(5)]
    public sealed class HeldItems : MonoBehaviour
    {
        /// <summary>Metres above the hip joints, low enough for an arm that fetches it with the elbow down.</summary>
        public const float HipHeight = 0.03f;
        /// <summary>Degrees from the right side towards the back, where the arm never swings.</summary>
        public const float HipTurn = 65f;
        const float BackToMiddle = 0.026f;
        const float TorchFront = 0.127f;
        const float ChangesHands = 0.12f;
        /// <summary>The share of the swing of the coat that the walkie clipped to it goes along with: that of the cloth behind its middle.</summary>
        const float WithTheCoat = 0.55f;
        /// <summary>Metres the walkie keeps off the cloth while it turns over.</summary>
        const float OffTheCoat = 0.065f;

        /// <summary>The front of the torch is on the side of the little finger, the aerial of the walkie on that of the thumb.</summary>
        static readonly (float slant, float ahead, float depth, float front) TorchGrip = (20f, 0f, 0.033f, -1f);
        static readonly (float slant, float ahead, float depth, float front) WalkieGrip = (15f, -0.014f, 0.029f, 1f);

        [SerializeField] CharacterBody body;
        [SerializeField] Renderer flashlight;
        [SerializeField] Renderer walkie;

        Renderer torchHeld;
        Renderer walkieHeld;
        bool atMouth;
        float hungAt;
        (Vector3 position, Quaternion rotation) from;
        (Vector3 position, Quaternion rotation) to;
        HangingHem coat;
        float settled = ChangesHands;

        /// <summary>Where the light leaves the torch, if there is one in the hand.</summary>
        public Vector3? Lens => torchHeld == null ? null : torchHeld.transform.TransformPoint(Vector3.forward * TorchFront);

        /// <param name="torch">In the hand, shining or not.</param>
        public void Carry(bool torch, bool radio, bool talking)
        {
            if (Show(ref torchHeld, flashlight, torch))
            {
                PutInHand(torchHeld.transform, "_l", TorchGrip);
            }

            var isNew = Show(ref walkieHeld, walkie, radio);
            if (isNew || (radio && (talking != atMouth || hungAt != body.HipWidth)))
            {
                var changesHands = !isNew && talking != atMouth;
                var item = walkieHeld.transform;
                var (position, rotation) = (item.position, item.rotation);
                atMouth = talking;
                hungAt = body.HipWidth;
                if (talking)
                {
                    PutInHand(item, "_r", WalkieGrip);
                }
                else
                {
                    PutAtHip(item);
                }

                settled = changesHands ? 0f : ChangesHands;
                to = (item.localPosition, item.localRotation);
                coat = item.parent.GetComponent<HangingHem>();
                from = (item.parent.InverseTransformPoint(position), Quaternion.Inverse(item.parent.rotation) * rotation);
                Settle(0f);
            }
        }

        /// <summary>From the hip into the hand and back the walkie turns over quickly, but never jumps.</summary>
        public void Settle(float deltaTime)
        {
            if (walkieHeld == null || (atMouth && settled >= ChangesHands))
            {
                return;
            }

            settled = Mathf.Min(settled + deltaTime, ChangesHands);
            var share = Mathf.SmoothStep(0f, 1f, settled / ChangesHands);
            var item = walkieHeld.transform;
            var goal = atMouth ? to : coat.BehindRight(to.position, to.rotation, WithTheCoat);
            item.SetLocalPositionAndRotation(Vector3.Lerp(from.position, goal.position, share), Quaternion.Slerp(from.rotation, goal.rotation, share));
            var outward = Vector3.ProjectOnPlane(item.position - body.Bone("pelvis").position, body.transform.up).normalized;
            item.position += outward * (OffTheCoat * Mathf.Sin(Mathf.PI * share));
        }

        void LateUpdate() => Settle(Time.deltaTime);

        /// <summary>True when the thing is new: the first time, and after another character dropped it with its skeleton.</summary>
        bool Show(ref Renderer held, Renderer prefab, bool shown)
        {
            var isNew = shown && held == null;
            if (isNew)
            {
                held = Instantiate(prefab);
                held.name = prefab.name;
                foreach (var part in held.GetComponentsInChildren<Transform>())
                {
                    part.gameObject.layer = body.gameObject.layer;
                }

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
            var aside = (right - left).normalized;
            var pelvis = body.Bone("pelvis");
            var up = Vector3.ProjectOnPlane(UpAtRest(pelvis), aside).normalized;
            var outward = Quaternion.AngleAxis(HipTurn, up) * aside;
            var scale = body.transform.lossyScale.y;
            var lean = Quaternion.AngleAxis(body.HipLean, Vector3.Cross(outward, up));
            Put(item, pelvis, (left + right) / 2f + outward * (body.HipWidth * scale) + lean * outward * BackToMiddle + up * HipHeight * scale, Quaternion.LookRotation(lean * up, lean * outward));
        }

        /// <summary>What was up for a bone when the clothes were laid on it, wherever it is turned to now.</summary>
        Vector3 UpAtRest(Transform bone)
        {
            var part = body.Parts.OfType<SkinnedMeshRenderer>().First(part => part.bones.Contains(bone));
            var up = part.transform.InverseTransformDirection(body.transform.up);
            return bone.TransformDirection(part.sharedMesh.bindposes[Array.IndexOf(part.bones, bone)].MultiplyVector(up));
        }

        void Put(Transform item, Transform bone, Vector3 position, Quaternion rotation)
        {
            item.SetPositionAndRotation(position, rotation);
            item.SetParent(bone, true);
            body.AddHeld(item.GetComponentsInChildren<Renderer>());
        }
    }
}
