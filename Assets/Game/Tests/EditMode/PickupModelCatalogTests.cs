using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Exploration;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class PickupModelCatalogTests
    {
        const string CatalogPath = "Assets/Game/Prefabs/Pickups/PickupModelCatalog.asset";
        const float MaxWidth = 0.3f;
        const float MaxHeight = 0.2f;

        static IEnumerable<string> Carried() =>
            CardLibrary.All.Where(card => card.Kind != CardKind.Event).Select(card => card.Id);

        static IEnumerable<string> Omens() =>
            CardLibrary.All.Where(card => card.Kind == CardKind.Omen).Select(card => card.Id);

        static IEnumerable<string> Items() =>
            CardLibrary.All.Where(card => card.Kind == CardKind.Item).Select(card => card.Id).Distinct();

        static PickupModelCatalog Catalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<PickupModelCatalog>(CatalogPath);
            Assert.That(catalog, Is.Not.Null, CatalogPath);
            return catalog;
        }

        [TestCaseSource(nameof(Carried))]
        public void Every_item_and_omen_has_a_model_without_colliders(string cardId)
        {
            var prefab = Catalog().PrefabFor(cardId);
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.GetComponentsInChildren<Renderer>(), Is.Not.Empty);
            Assert.That(prefab.GetComponentsInChildren<Collider>(), Is.Empty);
        }

        [TestCaseSource(nameof(Carried))]
        public void Every_model_fits_the_smallest_drawer(string cardId)
        {
            var model = UnityEngine.Object.Instantiate(Catalog().PrefabFor(cardId));
            try
            {
                var renderers = model.GetComponentsInChildren<Renderer>();
                var bounds = renderers[0].bounds;
                foreach (var renderer in renderers)
                {
                    bounds.Encapsulate(renderer.bounds);
                }
                Assert.That(bounds.size.x, Is.LessThanOrEqualTo(MaxWidth), "width");
                Assert.That(bounds.size.z, Is.LessThanOrEqualTo(MaxWidth), "depth");
                Assert.That(bounds.size.y, Is.LessThanOrEqualTo(MaxHeight), "height");
                Assert.That(bounds.min.y, Is.GreaterThanOrEqualTo(-0.001f), "rests on its origin");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(model);
            }
        }

        [TestCaseSource(nameof(Omens))]
        public void Omen_models_glow_purple(string cardId)
        {
            var light = Catalog().PrefabFor(cardId).GetComponentInChildren<Light>();
            Assert.That(light, Is.Not.Null);
            Assert.That(light.color.b, Is.GreaterThan(light.color.g));
        }

        [TestCaseSource(nameof(Items))]
        public void Item_models_glow_warm_and_small(string cardId)
        {
            var light = Catalog().PrefabFor(cardId).GetComponentInChildren<Light>();
            Assert.That(light, Is.Not.Null);
            Assert.That(light.color.r, Is.GreaterThan(light.color.b));
            Assert.That(light.range, Is.LessThanOrEqualTo(0.8f));
        }

        static readonly Dictionary<string, int> OldTriangles = new()
        {
            ["black_candle"] = 668, ["bone_whistle"] = 980, ["chamomile_tea"] = 612, ["cracked_doll"] = 1196,
            ["old_map"] = 164, ["rusted_key"] = 676, ["spare_walkie"] = 368, ["tonic"] = 380,
        };

        static IEnumerable<string> Rebuilt() => OldTriangles.Keys;

        [TestCaseSource(nameof(Rebuilt))]
        public void Pickup_models_have_more_detail(string cardId)
        {
            var triangles = ContainerModelTests.Triangles($"Assets/Game/Art/Models/Pickups/{cardId}.fbx");
            Assert.That(triangles, Is.GreaterThanOrEqualTo(2 * OldTriangles[cardId]));
            Assert.That(triangles, Is.LessThanOrEqualTo(4000));
        }

        [Test]
        public void Planchette_model_is_detailed_but_light()
        {
            var triangles = ContainerModelTests.Triangles("Assets/Game/Art/Models/Pickups/planchette.fbx");
            Assert.That(triangles, Is.InRange(400, 4000));
        }

        [Test]
        public void Event_cards_have_no_model()
        {
            var eventId = CardLibrary.All.First(card => card.Kind == CardKind.Event).Id;
            Assert.Throws<ArgumentException>(() => Catalog().PrefabFor(eventId));
        }

        [Test]
        public void Unknown_card_throws()
        {
            Assert.Throws<ArgumentException>(() => Catalog().PrefabFor("crystal_ball"));
        }
    }
}
