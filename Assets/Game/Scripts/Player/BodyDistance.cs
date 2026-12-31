using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Draws the light version of every part that has one when the body is small on the screen.</summary>
    public static class BodyDistance
    {
        public const string Far = "Far";
        const float FigureHeight = 1.8f;
        const float FarBelowScreenHeight = 0.26f;

        /// <param name="parts">The light version of a part carries its name with "Far" behind it.</param>
        public static void Set(LODGroup levels, IReadOnlyCollection<Renderer> parts)
        {
            var names = parts.Select(part => part.name).ToHashSet();
            var near = parts.Where(part => !part.name.EndsWith(Far)).ToArray();
            var far = parts.Where(part => !names.Contains(part.name + Far)).ToArray();
            // SetLODs measures the parts itself and takes the loose box round a skinned one.
            levels.SetLODs(new[] { new LOD(FarBelowScreenHeight, near), new LOD(0f, far) });
            levels.localReferencePoint = Vector3.up * (FigureHeight / 2f);
            levels.size = FigureHeight;
        }
    }
}
