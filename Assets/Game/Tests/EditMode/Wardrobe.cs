using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Everybody and everything built so far: what is new gets the same tests by itself.</summary>
    public static class Wardrobe
    {
        static readonly Regex File = new("^(?<item>.+)_(?<build>[fm])(_(?<variant>[a-z]+))?$");

        public static CharacterCatalog Catalog => AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CharacterAssets.CatalogPath);

        /// <summary>Ids of the characters with a body.</summary>
        public static IEnumerable<string> People => CharacterRoster.All.Select(character => character.Id).Where(id => Model(CharacterModels.BodyPath(id)) != null);

        /// <summary>One person of every build, for what depends on the build and not on the face.</summary>
        public static IEnumerable<string> Models => People.GroupBy(id => CharacterRoster.For(id).Build).Select(build => build.First());

        public static IEnumerable<string> TopIds => Tops.Select(ItemOf).Distinct();

        /// <summary>Everybody in their own top, and one person of every build in each of the others: (character, top).</summary>
        public static IEnumerable<object[]> Dressed => People.Select(id => (id, top: CharacterRoster.For(id).Outfit.Item(OutfitSlot.Top)))
            .Union(Models.SelectMany(id => TopIds.Select(top => (id, top)))).Select(pair => new object[] { pair.id, pair.top });

        /// <summary>Somebody in another top, and in trousers if it does not go over what they wear.</summary>
        public static Outfit In(CharacterProfile who, string top)
        {
            var outfit = who.Outfit.With(OutfitSlot.Top, top);
            return outfit.Settled(who.Outfit).Item(OutfitSlot.Top) == top ? outfit : outfit.With(OutfitSlot.Bottom, "bottom_jeans");
        }

        /// <summary>Names of the item files, such as hair_ponytail_f_underhat.</summary>
        public static IEnumerable<string> Items => AssetDatabase.FindAssets("t:Model", new[] { CharacterModels.ItemFolder })
            .Select(AssetDatabase.GUIDToAssetPath).Select(System.IO.Path.GetFileNameWithoutExtension).OrderBy(name => name);

        public static IEnumerable<string> Tops => Items.Where(name => name.StartsWith("top_"));

        public static IEnumerable<string> Bottoms => Items.Where(name => name.StartsWith("bottom_"));

        public static string PathOf(string file) => $"{CharacterModels.ItemFolder}/{file}.fbx";

        public static GameObject Model(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);

        /// <summary>The near or the far mesh of an item file.</summary>
        public static SkinnedMeshRenderer Mesh(string file, string name)
        {
            var mesh = Model(PathOf(file)).GetComponentsInChildren<SkinnedMeshRenderer>().FirstOrDefault(part => part.name == name);
            Assert.That(mesh, Is.Not.Null, $"{file} has a {name} mesh");
            return mesh;
        }

        public static string ItemOf(string file) => File.Match(file).Groups["item"].Value;

        public static BodyBuild BuildOf(string file) => File.Match(file).Groups["build"].Value == "f" ? BodyBuild.Female : BodyBuild.Male;

        /// <summary>Somebody built who fits into a thing of this build.</summary>
        public static CharacterProfile WearerOf(string file) => CharacterRoster.For(People.First(id => CharacterRoster.For(id).Build == BuildOf(file)));

        public static int Triangles(Mesh mesh) => Enumerable.Range(0, mesh.subMeshCount).Sum(part => (int)mesh.GetIndexCount(part)) / 3;

        public static int Triangles(Renderer part) => Triangles(part is SkinnedMeshRenderer skinned ? skinned.sharedMesh : part.GetComponent<MeshFilter>().sharedMesh);
    }
}
