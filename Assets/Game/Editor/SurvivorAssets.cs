using System.IO;
using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    public static class SurvivorAssets
    {
        public const string ModelPath = "Assets/Game/Art/Models/Characters/survivor.fbx";
        const string AtlasPath = "Assets/Game/Art/Textures/survivor/survivor_atlas.png";
        const string ControllerPath = "Assets/Game/Art/Animation/Survivor.controller";
        const float BlendSeconds = 0.15f;
        const float GhostAlpha = 0.35f;

        public static void ImportModel()
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.bakeAxisConversion = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importCameras = false;
            importer.importLights = false;
            importer.clipAnimations = importer.importedTakeInfos.Select(take => new ModelImporterClipAnimation
            {
                name = take.name.Substring(take.name.LastIndexOf('|') + 1),
                takeName = take.name,
                firstFrame = take.startTime * take.sampleRate,
                lastFrame = take.stopTime * take.sampleRate,
                loopTime = true,
            }).ToArray();
            importer.SaveAndReimport();
        }

        public static AnimatorController Controller()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ControllerPath));
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            controller.parameters = new AnimatorControllerParameter[0];
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("WalkRate", AnimatorControllerParameterType.Float);
            var machine = controller.layers[0].stateMachine;
            foreach (var child in machine.states)
            {
                machine.RemoveState(child.state);
            }

            var idle = machine.AddState("Idle");
            idle.motion = Clip("Idle");
            var walk = machine.AddState("Walk");
            walk.motion = Clip("Walk");
            walk.speedParameterActive = true;
            walk.speedParameter = "WalkRate";
            machine.defaultState = idle;
            Transition(idle, walk, AnimatorConditionMode.Greater);
            Transition(walk, idle, AnimatorConditionMode.Less);
            EditorUtility.SetDirty(controller);
            return controller;
        }

        public static void Dress(Material normal, Material traitor, Material ghost)
        {
            var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);
            normal.SetTexture("_BaseMap", atlas);
            normal.SetColor("_BaseColor", Color.white);
            traitor.SetTexture("_BaseMap", atlas);
            traitor.SetColor("_BaseColor", new Color(0.03f, 0.03f, 0.035f));
            ghost.SetTexture("_BaseMap", atlas);
            ghost.SetColor("_BaseColor", new Color(0.92f, 0.94f, 0.97f, GhostAlpha));
            Transparent(ghost);
            foreach (var material in new[] { normal, traitor, ghost })
            {
                EditorUtility.SetDirty(material);
            }
        }

        static AnimationClip Clip(string name)
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<AnimationClip>().FirstOrDefault(c => c.name == name);
            if (clip == null)
            {
                throw new System.InvalidOperationException($"{ModelPath} has no {name} clip; run tools/blender/build_character.py");
            }

            return clip;
        }

        static void Transition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode)
        {
            var transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = BlendSeconds;
            transition.AddCondition(mode, SurvivorGait.WalkThreshold, "Speed");
        }

        static void Transparent(Material material)
        {
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            material.SetShaderPassEnabled("DepthOnly", false);
            material.SetShaderPassEnabled("ShadowCaster", false);
        }
    }
}
