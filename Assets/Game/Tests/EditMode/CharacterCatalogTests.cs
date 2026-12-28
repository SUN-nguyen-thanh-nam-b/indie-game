using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;

namespace Game.Tests.EditMode
{
    public sealed class CharacterCatalogTests
    {
        // Characters whose models are still to come; each one leaves this list when it is built.
        static readonly string[] Unbuilt = { "marta", "amara", "tomas", "kofi", "henrik" };

        static CharacterCatalog Catalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CharacterAssets.CatalogPath);
            Assert.That(catalog, Is.Not.Null, CharacterAssets.CatalogPath);
            return catalog;
        }

        static IEnumerable<CharacterProfile> Built => CharacterRoster.All.Where(character => !Unbuilt.Contains(character.Id));

        [Test]
        public void Everything_the_built_characters_wear_is_in_the_catalog()
        {
            Assert.That(Built.SelectMany(character => Catalog().Missing(character, character.Outfit)), Is.Empty);
        }

        [Test]
        public void Missing_pieces_are_listed_by_name()
        {
            var missing = Catalog().Missing(CharacterRoster.For("tomas"), CharacterRoster.For("tomas").Outfit).ToList();

            Assert.That(missing, Does.Contain("body tomas").And.Contain("top_parka_tomas Male"));
        }

        [Test]
        public void Unbuilt_characters_borrow_the_look_of_a_built_one()
        {
            foreach (var id in Unbuilt)
            {
                Assert.That(Catalog().Drawable(CharacterRoster.For(id)).Id, Is.EqualTo("linh"), id);
            }

            Assert.That(Catalog().Drawable(CharacterRoster.For("linh")).Id, Is.EqualTo("linh"));
        }

        [Test]
        public void Every_model_of_the_wardrobe_is_listed()
        {
            var files = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Game/Art/Models/Characters/Items" }).Length;
            var items = new SerializedObject(Catalog()).FindProperty("items");

            Assert.That(items.arraySize, Is.EqualTo(files));
        }
    }
}
