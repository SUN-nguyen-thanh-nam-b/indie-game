using Game.Core;
using UnityEngine;

namespace Game.Haunt
{
    public static class MonsterSkinView
    {
        const string EyesMaterial = "MonsterEyes";
        const float Glow = 4f;

        public static void Apply(Component monster, MonsterSkin skin)
        {
            monster.transform.localScale = Vector3.one * MonsterSkins.Scale(skin);
            if (MonsterSkins.Eyes(skin) is not { } color)
            {
                return;
            }

            foreach (var material in monster.GetComponentInChildren<MeshRenderer>().materials)
            {
                if (material.name.StartsWith(EyesMaterial))
                {
                    material.SetColor("_BaseColor", color);
                    material.SetColor("_EmissionColor", color * Glow);
                }
            }
        }
    }
}
