using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class CharacterModels
    {
        const string Root = "Assets/Game/Art/Models/Characters";

        public const string BodyFolder = Root + "/Bodies";
        public const string ItemFolder = Root + "/Items";
        public const string HeldFolder = Root + "/Held";
        public const string FigureFolder = "Assets/Game/Art/Models/Figures";
        public const string MaterialFolder = "Assets/Game/Art/Materials/characters/";

        static readonly string[] Loop =
        {
            "Idle", "WalkForward", "WalkBack", "WalkLeft", "WalkRight", "WalkBackLeft", "WalkBackRight", "Run",
            "TurnLeft", "TurnRight", "TorchUp", "TorchLevel", "TorchDown", "Radio", "RadioHip", "RadioAside",
        };

        public static string BodyPath(string character) => $"{BodyFolder}/{character}.fbx";

        public static string ItemPath(string item, BodyBuild build, string variant = null) =>
            $"{ItemFolder}/{item}_{Suffix(build)}{(variant == null ? "" : "_" + variant)}.fbx";

        public static string ClipsPath(BodyBuild build) => $"Assets/Game/Art/Animation/clips_{Suffix(build)}.fbx";

        /// <summary>The poses that only monsters stand in, from tools/blender/figures/figure_poses.py.</summary>
        public static string FigureClipsPath(BodyBuild build) => $"Assets/Game/Art/Animation/figures_{Suffix(build)}.fbx";

        public static string MaterialPath(string name, string wearer = null) =>
            $"{MaterialFolder}{name}{(wearer == null ? "" : "_" + wearer)}.mat";

        /// <summary>Everything that hangs on the skeleton of the players, the figures of the monsters too.</summary>
        public static bool IsCharacterModel(string path) => path.StartsWith(Root + "/") || path.StartsWith(FigureFolder + "/");

        public static bool IsBody(string path) => path.StartsWith(BodyFolder + "/");

        public static bool IsClipFile(string path) => path == ClipsPath(BodyBuild.Female) || path == ClipsPath(BodyBuild.Male) || path == FigureClipsPath(BodyBuild.Male);

        public static bool Loops(string clip) => Loop.Contains(clip);

        /// <summary>Added on top of what the body does, as the difference from where the clip ends.</summary>
        public static bool AddsUp(string clip) => clip == "Hit" || clip.EndsWith("Body");

        public static AnimationClip Clip(BodyBuild build, string name) =>
            new[] { ClipsPath(build), FigureClipsPath(build) }.SelectMany(AssetDatabase.LoadAllAssetsAtPath).OfType<AnimationClip>().FirstOrDefault(clip => clip.name == name);

        static string Suffix(BodyBuild build) => build == BodyBuild.Female ? "f" : "m";
    }
}
