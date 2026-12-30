using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>One body that nobody has dressed yet.</summary>
    public abstract class BodyInEditor
    {
        protected static readonly CharacterProfile Linh = CharacterRoster.For("linh");

        protected CharacterCatalog catalog;
        protected CharacterBody body;

        [SetUp]
        public void SetUp()
        {
            catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CharacterAssets.CatalogPath);
            Assert.That(catalog, Is.Not.Null, CharacterAssets.CatalogPath);
            body = new GameObject("Body").AddComponent<CharacterBody>();
            var serialized = new SerializedObject(body);
            serialized.FindProperty("catalog").objectReferenceValue = catalog;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            if (body != null)
            {
                Object.DestroyImmediate(body.gameObject);
            }
        }

        protected IEnumerable<SkinnedMeshRenderer> Skinned => body.Parts.Cast<SkinnedMeshRenderer>();

        protected SkinnedMeshRenderer Worn(string item) => Skinned.FirstOrDefault(part => part.name == item);
    }
}
