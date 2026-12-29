using System.Linq;
using UnityEngine;

namespace Game.Player
{
    /// <summary>The pose a figure stood in when another animation took over, to glide out of it instead of jumping.</summary>
    sealed class LeftPose
    {
        readonly (Transform bone, Vector3 position, Quaternion rotation)[] bones;

        public LeftPose(Transform figure) => bones = figure.GetComponentsInChildren<Transform>().Where(bone => bone != figure)
            .Select(bone => (bone, bone.localPosition, bone.localRotation)).ToArray();

        /// <summary>To be called after the animator wrote its pose of this frame.</summary>
        /// <param name="share">1: still all of the old pose, 0: nothing of it.</param>
        public void Keep(float share)
        {
            foreach (var (bone, position, rotation) in bones)
            {
                bone.SetLocalPositionAndRotation(Vector3.Lerp(bone.localPosition, position, share), Quaternion.Slerp(bone.localRotation, rotation, share));
            }
        }
    }
}
