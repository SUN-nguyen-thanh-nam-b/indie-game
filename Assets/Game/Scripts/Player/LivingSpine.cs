using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Bends back, neck and head after the eyes, on top of whatever the animator does with them.</summary>
    [DefaultExecutionOrder(-10)]
    public sealed class LivingSpine : MonoBehaviour
    {
        static readonly string[] Bones = { "spine_01", "spine_02", "spine_03", "neck_01", "head" };
        const int Back = 3;

        readonly List<(Transform bone, Quaternion before)> bent = new();
        Transform[] bones;
        float pitch;
        float twist;

        /// <param name="lookPitch">Degrees below the horizon.</param>
        /// <param name="chestTwist">Degrees the chest is turned to the right of the feet.</param>
        public void Aim(float lookPitch, float chestTwist)
        {
            pitch = lookPitch;
            twist = chestTwist;
        }

        public void Bend()
        {
            Straighten();
            if (pitch == 0f && twist == 0f)
            {
                return;
            }

            if (bones == null || bones.Any(bone => bone == null))
            {
                var all = GetComponentsInChildren<Transform>();
                bones = Bones.Select(name => all.First(bone => bone.name == name)).ToArray();
            }

            var share = LookBend.For(pitch);
            for (var i = 0; i < bones.Length; i++)
            {
                var turned = Mathf.Min(1f, (i + 1f) / Back) * twist;
                var turn = i < Back ? twist / Back : 0f;
                var nod = i < Back ? share.Back / Back : i == Back ? share.Neck : share.Head;
                var side = Quaternion.AngleAxis(turned, transform.up) * transform.right;
                bent.Add((bones[i], bones[i].localRotation));
                bones[i].rotation = Quaternion.AngleAxis(nod, side) * Quaternion.AngleAxis(turn, transform.up) * bones[i].rotation;
            }
        }

        /// <summary>The animator leaves the bones alone while nobody sees them, so every bend is taken back first.</summary>
        public void Straighten()
        {
            foreach (var (bone, before) in bent)
            {
                if (bone != null)
                {
                    bone.localRotation = before;
                }
            }

            bent.Clear();
        }

        void Update() => Straighten();

        void LateUpdate() => Bend();
    }
}
