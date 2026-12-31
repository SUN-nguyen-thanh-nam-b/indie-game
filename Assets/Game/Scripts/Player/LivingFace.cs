using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Drives the shapes of the face that tools/blender/characters/face_shapes.py makes.</summary>
    public sealed class LivingFace : MonoBehaviour
    {
        const float Full = 100f;
        const float NodDegrees = 7f;
        const float TiltDegrees = 4f;

        readonly List<(SkinnedMeshRenderer part, int index, string shape)> shapes = new();
        FaceMotion motion;
        bool shut;

        public bool Talking { get; set; }

        /// <summary>For a covered face: the head still goes with the words, the mouth does not.</summary>
        public bool MouthShut { get; set; }

        /// <summary>Degrees the head nods down and tilts to the right with the words.</summary>
        public Vector2 HeadTurn => shut || motion == null ? Vector2.zero : new Vector2(motion.Nod * NodDegrees, motion.Tilt * TiltDegrees);

        public void Step(float deltaTime, bool talking)
        {
            motion ??= new FaceMotion(GetEntityId().GetHashCode());
            if (!shut)
            {
                motion.Step(deltaTime, talking);
            }

            Apply();
        }

        /// <summary>For good: the eyes of someone who fell.</summary>
        public void Shut()
        {
            shut = true;
            Apply();
        }

        void Update() => Step(Time.deltaTime, Talking);

        void Apply()
        {
            if (shapes.Count == 0 || shapes[0].part == null)
            {
                Find();
            }

            foreach (var (part, index, shape) in shapes)
            {
                part.SetBlendShapeWeight(index, Weight(shape) * Full);
            }
        }

        void Find()
        {
            shapes.Clear();
            shapes.AddRange(GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .SelectMany(part => Enumerable.Range(0, part.sharedMesh.blendShapeCount)
                    .Select(index => (part, index, part.sharedMesh.GetBlendShapeName(index)))));
        }

        float Weight(string shape) => shape switch
        {
            "Blink" => shut ? 1f : motion.Blink,
            _ when shut => 0f,
            "Open" or "Wide" or "Round" when MouthShut => 0f,
            "Open" => motion.Open,
            "Wide" => motion.Wide,
            "Round" => motion.Round,
            "BrowsUp" => motion.Brows,
            "LookLeft" => Mathf.Max(0f, -motion.LookX),
            "LookRight" => Mathf.Max(0f, motion.LookX),
            "LookUp" => Mathf.Max(0f, motion.LookY),
            "LookDown" => Mathf.Max(0f, -motion.LookY),
            _ => 0f,
        };
    }
}
