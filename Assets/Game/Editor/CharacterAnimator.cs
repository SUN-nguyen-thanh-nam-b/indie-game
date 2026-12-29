using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// The animator of every character: steps for the whole body, one layer per arm so that people can walk, shine and
    /// talk at once, and on top what a gesture or a hit does to the back and the knees.
    /// </summary>
    public static partial class CharacterAnimator
    {
        const string Path = "Assets/Game/Art/Animation/Survivor.controller";
        const string MenPath = "Assets/Game/Art/Animation/SurvivorMen.overrideController";
        const string Hips = "Armature/Root/pelvis";
        const float StepBlend = 0.15f;
        const float ArmBlend = SurvivorPose.ArmBlend;
        const float RoundCoat = 0.14f;
        const float GestureIn = 0.06f;
        const float JoltIn = 0.03f;
        const float LookRange = 60f;

        /// <summary>What a gesture does to the back is a clip of its own, added to any steps.</summary>
        const string InTheBack = "Body";

        static readonly string[] Gestures = { "Swing", "Cast", "Reach" };

        public static AnimatorController Build()
        {
            var controller = Emptied();
            foreach (var number in new[] { "MoveX", "MoveY", "Turn", "LookPitch" })
            {
                controller.AddParameter(number, AnimatorControllerParameterType.Float);
            }

            controller.AddParameter(new AnimatorControllerParameter { name = "StepRate", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
            controller.AddParameter("TorchUp", AnimatorControllerParameterType.Bool);
            controller.AddParameter("RadioUp", AnimatorControllerParameterType.Bool);
            controller.AddParameter("WalkieInHand", AnimatorControllerParameterType.Bool);
            foreach (var trigger in Gestures.Append("Hit"))
            {
                controller.AddParameter(trigger, AnimatorControllerParameterType.Trigger);
            }

            Steps(controller);
            LeftArm(Layer(controller, "Left arm", bone => bone.Contains("/clavicle_l")), controller);
            RightArm(Layer(controller, "Right arm", bone => bone.Contains("/clavicle_r")));
            Jolt(Layer(controller, "Jolt", bone => bone.StartsWith(Hips) && !bone.Contains("/clavicle_l"), AnimatorLayerBlendingMode.Additive));
            EditorUtility.SetDirty(controller);
            return controller;
        }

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

        /// <summary>The same asset without anything in it, so that whoever points at it still does.</summary>
        static AnimatorController Emptied()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Path);
            if (controller == null)
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
                controller = AnimatorController.CreateAnimatorControllerAtPath(Path);
            }

            controller.layers = Array.Empty<AnimatorControllerLayer>();
            controller.parameters = Array.Empty<AnimatorControllerParameter>();
            foreach (var part in AssetDatabase.LoadAllAssetsAtPath(Path).Where(part => part != controller))
            {
                UnityEngine.Object.DestroyImmediate(part, true);
            }

            return controller;
        }

        static AnimatorStateMachine Layer(AnimatorController controller, string name, Func<string, bool> moves,
            AnimatorLayerBlendingMode blending = AnimatorLayerBlendingMode.Override)
        {
            var layer = new AnimatorControllerLayer { name = name, defaultWeight = 1f, blendingMode = blending, stateMachine = new AnimatorStateMachine { name = name } };
            AssetDatabase.AddObjectToAsset(layer.stateMachine, controller);
            if (moves != null)
            {
                layer.avatarMask = Mask(name, moves);
                AssetDatabase.AddObjectToAsset(layer.avatarMask, controller);
            }

            controller.AddLayer(layer);
            return layer.stateMachine;
        }

        static AvatarMask Mask(string name, Func<string, bool> moves)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModels.BodyPath(CharacterRoster.All[0].Id)).transform;
            var bones = model.GetComponentsInChildren<Transform>().Select(bone => AnimationUtility.CalculateTransformPath(bone, model)).ToList();
            var mask = new AvatarMask { name = name, transformCount = bones.Count };
            for (var i = 0; i < bones.Count; i++)
            {
                mask.SetTransformPath(i, bones[i]);
                mask.SetTransformActive(i, moves(bones[i]));
            }

            return mask;
        }

        static void LeftArm(AnimatorStateMachine arm, AnimatorController controller)
        {
            var look = Tree(controller, "Torch", BlendTreeType.Simple1D, "LookPitch");
            look.useAutomaticThresholds = false;
            look.AddChild(Clip("TorchUp"), -LookRange);
            look.AddChild(Clip("TorchLevel"), 0f);
            look.AddChild(Clip("TorchDown"), LookRange);
            var free = arm.AddState("Free");
            var held = arm.AddState("TorchUp");
            held.motion = look;
            When(free, held, "TorchUp", true, ArmBlend);
            When(held, free, "TorchUp", false, ArmBlend);
        }

        /// <summary>On the way to the mouth and back the hand stops at the hip, where the walkie hangs: WalkieArm.cs.</summary>
        static void RightArm(AnimatorStateMachine arm)
        {
            var free = arm.AddState("Free");
            var hip = arm.AddState("RadioHip");
            hip.motion = Clip("RadioHip");
            var aside = arm.AddState("RadioAside");
            aside.motion = Clip("RadioAside");
            var radio = arm.AddState("RadioUp");
            radio.motion = Clip("Radio");
            foreach (var (near, far, seconds) in new[] { (free, hip, ArmBlend), (hip, aside, RoundCoat), (aside, radio, ArmBlend) })
            {
                When(near, far, "RadioUp", true, seconds);
                When(far, near, "RadioUp", false, seconds);
            }

            foreach (var name in Gestures)
            {
                var gesture = Gesture(arm, name, name, GestureIn);
                var talks = After(gesture, radio, ArmBlend);
                talks.AddCondition(AnimatorConditionMode.If, 0f, "RadioUp");
                talks.AddCondition(AnimatorConditionMode.If, 0f, "WalkieInHand");
                After(gesture, hip, ArmBlend).AddCondition(AnimatorConditionMode.If, 0f, "RadioUp");
                After(gesture, hip, ArmBlend).AddCondition(AnimatorConditionMode.If, 0f, "WalkieInHand");
                After(gesture, free, ArmBlend);
            }
        }

        static void Jolt(AnimatorStateMachine chest)
        {
            var still = chest.AddState("Still");
            After(Gesture(chest, "Hit", "Hit", JoltIn), still, StepBlend);
            foreach (var name in Gestures)
            {
                After(Gesture(chest, name, name + InTheBack, GestureIn), still, ArmBlend);
            }
        }

        static void When(AnimatorState from, AnimatorState to, string parameter, bool isOn, float seconds) =>
            Now(from.AddTransition(to), seconds).AddCondition(isOn ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, parameter);

        static AnimatorState Gesture(AnimatorStateMachine layer, string trigger, string clip, float blend)
        {
            var state = layer.AddState(clip);
            state.motion = Clip(clip);
            Now(layer.AddAnyStateTransition(state), blend).AddCondition(AnimatorConditionMode.If, 0f, trigger);
            return state;
        }

        static AnimatorStateTransition Now(AnimatorStateTransition transition, float seconds)
        {
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = seconds;
            return transition;
        }

        static AnimatorStateTransition After(AnimatorState gesture, AnimatorState next, float seconds)
        {
            var transition = Now(gesture.AddTransition(next), seconds);
            transition.hasExitTime = true;
            transition.exitTime = Mathf.Max(0f, 1f - seconds / gesture.motion.averageDuration);
            return transition;
        }

        static BlendTree Tree(AnimatorController controller, string name, BlendTreeType type, string parameter)
        {
            var tree = new BlendTree { name = name, blendType = type, blendParameter = parameter };
            AssetDatabase.AddObjectToAsset(tree, controller);
            return tree;
        }

        static AnimationClip Clip(string name, BodyBuild build = BodyBuild.Female) =>
            CharacterModels.Clip(build, name)
            ?? throw new InvalidOperationException($"{CharacterModels.ClipsPath(build)} has no {name} clip; run tools/blender/characters/convert_clips.py");
    }
}
