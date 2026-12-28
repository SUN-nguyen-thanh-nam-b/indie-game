using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public enum BodyFolder
    {
        Female,
        Male,
    }

    public static class CharacterModels
    {
        const string Root = "Assets/Game/Art/Models/Characters";

        static readonly string[] Loop = { "Idle", "WalkForward" };

        public static string BodyPath(string character) => $"{Root}/Bodies/{character}.fbx";

        public static string ClipsPath(BodyFolder build) => $"Assets/Game/Art/Animation/clips_{(build == BodyFolder.Female ? "f" : "m")}.fbx";

        public static bool IsCharacterModel(string path) => path.StartsWith(Root + "/") && !path.StartsWith(Root + "/survivor");

        public static bool IsClipFile(string path) => path == ClipsPath(BodyFolder.Female) || path == ClipsPath(BodyFolder.Male);

        public static bool Loops(string clip) => Loop.Contains(clip);

        public static AnimationClip Clip(BodyFolder build, string name) =>
            AssetDatabase.LoadAllAssetsAtPath(ClipsPath(build)).OfType<AnimationClip>().FirstOrDefault(clip => clip.name == name);
    }
}
