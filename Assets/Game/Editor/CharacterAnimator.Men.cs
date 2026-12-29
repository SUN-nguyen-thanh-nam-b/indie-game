using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Editor
{
    public static partial class CharacterAnimator
    {
        const string MenPath = "Assets/Game/Art/Animation/SurvivorMen.overrideController";

        /// <summary>The same animator with the clips made for men.</summary>
        public static AnimatorOverrideController ForMen(AnimatorController women)
        {
            var men = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(MenPath);
            if (men == null)
            {
                men = new AnimatorOverrideController();
                AssetDatabase.CreateAsset(men, MenPath);
            }

            men.runtimeAnimatorController = women;
            men.ApplyOverrides(women.animationClips.Distinct().Select(clip => new KeyValuePair<AnimationClip, AnimationClip>(clip, Clip(clip.name, BodyBuild.Male))).ToList());
            EditorUtility.SetDirty(men);
            return men;
        }
    }
}
