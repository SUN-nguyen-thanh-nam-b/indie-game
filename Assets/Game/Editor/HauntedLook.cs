using Game.Core;
using UnityEngine;

namespace Game.Editor
{
    public static class HauntedLook
    {
        public static readonly Color GradeTint = new(1f, 0.94f, 0.86f, 1f);

        public static void Apply(Material material, Aging aging)
        {
            var heavy = aging == Aging.Heavy;
            material.SetColor("_GradeTint", GradeTint);
            material.SetFloat("_Desaturate", heavy ? 0.45f : 0.2f);
            material.SetFloat("_Dust", heavy ? 0.7f : 0.3f);
            material.SetFloat("_Grime", heavy ? 0.75f : 0.3f);
            material.SetFloat("_Stain", heavy ? 0.6f : 0f);
            material.SetFloat("_Wear", heavy ? 0.8f : 0.6f);
        }
    }
}
