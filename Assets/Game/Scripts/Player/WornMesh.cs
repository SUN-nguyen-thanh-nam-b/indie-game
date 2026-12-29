using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Player
{
    /// <summary>A mesh made for the rig, hung on the bones of one body.</summary>
    static class WornMesh
    {
        const float Reach = 1.25f;

        public static SkinnedMeshRenderer Hang(SkinnedMeshRenderer source, string name, Material[] materials, Transform body,
            IReadOnlyDictionary<string, Transform> bones, string hips)
        {
            var part = new GameObject(name).AddComponent<SkinnedMeshRenderer>();
            part.gameObject.layer = body.gameObject.layer;
            part.transform.SetParent(body, false);
            part.sharedMesh = source.sharedMesh;
            part.sharedMaterials = materials;
            part.bones = source.bones.Select(bone => bones[bone.name]).ToArray();
            Enclose(part, body, bones[hips]);
            return part;
        }

        /// <summary>The model's own box fits its rest pose only; a raised hand outside it would not be drawn.</summary>
        public static void Enclose(SkinnedMeshRenderer part, Transform body, Transform hips)
        {
            part.rootBone = hips;
            part.localBounds = new Bounds(Vector3.zero, Vector3.one * (2f * Reach / hips.lossyScale.y * body.lossyScale.y));
        }
    }
}
