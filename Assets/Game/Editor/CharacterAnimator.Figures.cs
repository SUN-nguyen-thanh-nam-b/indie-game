using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Editor
{
    public static partial class CharacterAnimator
    {
        const string FigureFolder = "Assets/Game/Art/Animation/Figures";

        /// <summary>The animator of a boss that walks like people do and holds one of these poses above its hips; the first unless told otherwise.</summary>
        public static RuntimeAnimatorController BuildFigure(string name, BodyBuild build, params string[] poses)
        {
            var controller = Emptied($"{FigureFolder}/{name}.controller");
            Numbers(controller, "MoveX", "MoveY");
            controller.AddParameter("Swing", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            Steps(controller, build);

            var held = Layer(controller, "Pose", AboveHips);
            var stands = poses.Select(pose =>
            {
                var state = held.AddState(pose);
                state.motion = Clip(pose, build);
                return state;
            }).ToArray();
            After(Gesture(held, "Swing", "Swing", GestureIn, build), stands[0], ArmBlend);

            var jolt = Layer(controller, "Jolt", AboveHips, AnimatorLayerBlendingMode.Additive);
            var still = jolt.AddState("Still");
            After(Gesture(jolt, "Hit", "Hit", JoltIn, build), still, StepBlend);
            EditorUtility.SetDirty(controller);
            return controller;
        }

        static bool AboveHips(string bone) => bone.Contains("/spine_01");
    }
}
