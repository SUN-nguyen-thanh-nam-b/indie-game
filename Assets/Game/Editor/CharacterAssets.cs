using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Core;
using Game.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Editor
{
    public static class CharacterAssets
    {
        public const string CatalogPath = "Assets/Game/Art/CharacterCatalog.asset";
        const string ControllerPath = "Assets/Game/Art/Animation/Survivor.controller";
        const string TraitorPath = "Assets/Game/Materials/TraitorBody.mat";
        const string GhostPath = "Assets/Game/Materials/GhostBody.mat";
        const float BlendSeconds = 0.15f;
        const float GhostAlpha = 0.35f;

        static readonly Regex ItemFile = new($"^(?<item>.+)_(?<build>[fm])(_(?<variant>{Outfit.UnderHat}|{Outfit.Tucked}))?$");

        public static CharacterCatalog BuildCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<CharacterCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            var serialized = new SerializedObject(catalog);
            Fill(serialized.FindProperty("bodies"), CharacterModels.BodyFolder, (entry, name) =>
                entry.FindPropertyRelative("character").stringValue = name);
            Fill(serialized.FindProperty("items"), CharacterModels.ItemFolder, (entry, name) =>
            {
                var parts = ItemFile.Match(name).Groups;
                entry.FindPropertyRelative("item").stringValue = parts["item"].Value;
                entry.FindPropertyRelative("build").enumValueIndex = (int)(parts["build"].Value == "f" ? BodyBuild.Female : BodyBuild.Male);
                entry.FindPropertyRelative("variant").stringValue = parts["variant"].Value;
            });
            serialized.FindProperty("female").objectReferenceValue = Controller();
            serialized.FindProperty("traitor").objectReferenceValue = Traitor();
            serialized.FindProperty("ghost").objectReferenceValue = Ghost();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        static void Fill(SerializedProperty entries, string folder, System.Action<SerializedProperty, string> describe)
        {
            var paths = AssetDatabase.FindAssets("t:Model", new[] { folder }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(path => path).ToList();
            entries.arraySize = paths.Count;
            for (var i = 0; i < paths.Count; i++)
            {
                var entry = entries.GetArrayElementAtIndex(i);
                describe(entry, Path.GetFileNameWithoutExtension(paths[i]));
                entry.FindPropertyRelative("model").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]);
            }
        }

        static AnimatorController Controller()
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
            walk.motion = Clip("WalkForward");
            walk.speedParameterActive = true;
            walk.speedParameter = "WalkRate";
            machine.defaultState = idle;
            Transition(idle, walk, AnimatorConditionMode.Greater);
            Transition(walk, idle, AnimatorConditionMode.Less);
            EditorUtility.SetDirty(controller);
            return controller;
        }

        static Material Traitor() => Material(TraitorPath, new Color(0.03f, 0.03f, 0.035f));

        static Material Ghost()
        {
            var ghost = Material(GhostPath, new Color(0.92f, 0.94f, 0.97f, GhostAlpha));
            ghost.shader = Shader.Find("Game/Ghost");
            ghost.shaderKeywords = System.Array.Empty<string>();
            ghost.renderQueue = -1;
            return ghost;
        }

        static Material Material(string path, Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            material.SetTexture("_BaseMap", null);
            material.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(material);
            return material;
        }

        static AnimationClip Clip(string name) =>
            CharacterModels.Clip(BodyBuild.Female, name)
            ?? throw new System.InvalidOperationException($"{CharacterModels.ClipsPath(BodyBuild.Female)} has no {name} clip; run tools/blender/characters/convert_clips.py");

        static void Transition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode)
        {
            var transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = BlendSeconds;
            transition.AddCondition(mode, SurvivorGait.WalkThreshold, "Speed");
        }
    }
}
