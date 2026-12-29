using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Player
{
    /// <summary>
    /// What the materials of a body become in another look. Cloth and skin all get the one material of the look; hair, lashes,
    /// brows and eyes are pictures and keep theirs, or they would turn into solid plates and blank balls.
    /// </summary>
    static class BodyLooks
    {
        const string CutOut = "_ALPHATEST_ON";
        const string EyeMaterials = "chr_eye";
        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int Cutoff = Shader.PropertyToID("_Cutoff");
        static readonly int Cull = Shader.PropertyToID("_Cull");
        static readonly int Smoothness = Shader.PropertyToID("_Smoothness");

        static readonly Dictionary<(Material look, Material own), Material> Made = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => Made.Clear();

        /// <param name="material">The material of the look, or null for everybody's own.</param>
        public static Material[] For(BodyLook look, Material material, Material[] own) =>
            material == null ? own : own.Select(source => For(look, material, source)).ToArray();

        static Material For(BodyLook look, Material material, Material own)
        {
            var isCutOut = own.IsKeywordEnabled(CutOut);
            var isEye = own.name.StartsWith(EyeMaterials);
            if (!isCutOut && !isEye)
            {
                return material;
            }

            if (isEye && look == BodyLook.Traitor)
            {
                return own;
            }

            if (!Made.TryGetValue((material, own), out var made) || made == null)
            {
                Made[(material, own)] = made = look == BodyLook.Ghost ? Pale(material, own, isCutOut) : Dark(material, own);
            }

            return made;
        }

        /// <summary>The own material painted over, so that a build holds its shader variant already.</summary>
        static Material Dark(Material look, Material own)
        {
            var made = Copy(own, own);
            made.SetColor(BaseColor, look.GetColor(BaseColor));
            made.SetFloat(Smoothness, look.GetFloat(Smoothness));
            return made;
        }

        static Material Pale(Material look, Material own, bool isCutOut)
        {
            var made = Copy(look, own);
            made.SetTexture(BaseMap, own.GetTexture(BaseMap));
            if (isCutOut)
            {
                made.EnableKeyword(CutOut);
                made.SetFloat(Cutoff, own.GetFloat(Cutoff) * look.GetColor(BaseColor).a);
                made.SetFloat(Cull, (float)CullMode.Off);
            }

            return made;
        }

        static Material Copy(Material source, Material own) => new(source) { name = own.name, hideFlags = HideFlags.HideAndDontSave };
    }
}
