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
    public sealed class CharacterCatalogTests
    {
        /// <summary>Somebody whose models are not there.</summary>
        static readonly CharacterProfile Unbuilt = new("nobody", "Nobody", BodyBuild.Male, 1f, Color.white, CharacterRoster.All[0].Outfit.With(OutfitSlot.Top, "top_of_nobody"));

        static CharacterCatalog Catalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CharacterAssets.CatalogPath);
            Assert.That(catalog, Is.Not.Null, CharacterAssets.CatalogPath);
            return catalog;
        }

        [Test]
        public void Everything_the_characters_wear_is_in_the_catalog()
        {
            Assert.That(CharacterRoster.All.SelectMany(character => Catalog().Missing(character, character.Outfit)), Is.Empty);
        }

        [Test]
        public void Missing_pieces_are_listed_by_name()
        {
            var missing = Catalog().Missing(Unbuilt, Unbuilt.Outfit).ToList();

            Assert.That(missing, Does.Contain("body nobody").And.Contain("top_of_nobody Male"));
        }

        [Test]
        public void Only_a_character_without_models_borrows_the_look_of_another()
        {
            Assert.That(Catalog().Drawable(Unbuilt).Id, Is.EqualTo("linh"));
            Assert.That(CharacterRoster.All.Select(character => Catalog().Drawable(character)), Is.EqualTo(CharacterRoster.All));
        }

        [Test]
        public void Another_colour_of_a_thing_shares_its_model()
        {
            var catalog = Catalog();
            var red = catalog.Item("scarf_red", BodyBuild.Female, null);
            var own = red.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterials;

            Assert.That(catalog.Item("scarf_cream", BodyBuild.Female, null), Is.SameAs(red));
            Assert.That(catalog.Materials("scarf_red", "linh", own), Is.EqualTo(own));
            Assert.That(catalog.Materials("scarf_cream", "linh", own).Select(material => material.name), Is.EqualTo(new[] { "chr_chunky_cream" }));
        }

        [Test]
        public void Every_recolour_of_the_palette_can_be_worn()
        {
            var recolours = CharacterPalette.Load().recolours;
            Assert.That(recolours, Is.Not.Empty);
            foreach (var (recolour, build) in recolours.SelectMany(recolour => new[] { (recolour, BodyBuild.Female), (recolour, BodyBuild.Male) }))
            {
                var model = Catalog().Item(recolour.name, build, null);
                Assert.That(model, Is.Not.Null, recolour.name);
                var own = model.GetComponentsInChildren<SkinnedMeshRenderer>().First().sharedMaterials;
                var worn = Catalog().Materials(recolour.name, "linh", own);
                Assert.That(worn, Has.None.Null, recolour.name);
                Assert.That(worn, Is.Not.EqualTo(own), recolour.name);
            }
        }

        static IEnumerable<string> TopsAndHats => Wardrobe.Items.Where(name => name.StartsWith("top_") || name.StartsWith("hat_"));

        [TestCaseSource(nameof(TopsAndHats))]
        public void Main_cloth_near_the_head_has_the_colour_of_whoever_wears_it(string file)
        {
            var item = Wardrobe.ItemOf(file);
            var own = Catalog().Item(item, Wardrobe.BuildOf(file), null).GetComponentsInChildren<SkinnedMeshRenderer>().First().sharedMaterials;
            foreach (var character in CharacterRoster.All)
            {
                var colours = Catalog().Materials(item, character.Id, own).Select(material => (Color32)material.GetColor("_BaseColor"));
                Assert.That(colours, Does.Contain((Color32)character.Signature), character.Id);
            }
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
