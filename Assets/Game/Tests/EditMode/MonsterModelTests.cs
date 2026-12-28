using Game.Core;
using Game.Haunt;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class MonsterModelTests
    {
        const string ModelFolder = "Assets/Game/Art/Models/Monsters";

        [TestCase(MonsterKind.Shade, 2.1f)]
        [TestCase(MonsterKind.Boss, 2.1f)]
        public void Model_stands_on_its_origin_and_has_its_height(MonsterKind kind, float height)
        {
            var bounds = ModelBounds.Of($"{ModelFolder}/{kind.ToString().ToLowerInvariant()}.fbx");

            Assert.That(bounds.min.y, Is.EqualTo(0f).Within(0.02f));
            Assert.That(bounds.size.y, Is.EqualTo(height).Within(0.05f));
        }

        [TestCase(MonsterKind.Shade, 0.5f)]
        [TestCase(MonsterKind.Boss, 0.25f)]
        public void Model_fits_through_a_door_even_at_the_top_of_its_bob(MonsterKind kind, float peak)
        {
            var bounds = ModelBounds.Of($"{ModelFolder}/{kind.ToString().ToLowerInvariant()}.fbx");

            Assert.That(bounds.max.y + MonsterLook.Bob(peak, kind), Is.LessThan(HouseGrid.DoorHeight - 0.01f));
            Assert.That(bounds.size.x, Is.LessThanOrEqualTo(HouseGrid.DoorWidth - 0.15f));
        }

        [Test]
        public void Boss_is_bulkier_than_the_shade()
        {
            var shade = ModelBounds.Of($"{ModelFolder}/shade.fbx");
            var boss = ModelBounds.Of($"{ModelFolder}/boss.fbx");

            Assert.That(boss.size.x * boss.size.z, Is.GreaterThan(1.5f * shade.size.x * shade.size.z));
        }

        [TestCase("Assets/Game/Prefabs/Shade.prefab")]
        [TestCase("Assets/Game/Prefabs/Boss.prefab")]
        public void Prefab_sways_the_model_and_flashes_it(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var body = prefab.transform.Find("Body");
            var renderer = body.GetComponentInChildren<MeshRenderer>();
            var flash = new SerializedObject(prefab.GetComponent<HitFlash>());

            Assert.That(prefab.GetComponent<MonsterSway>(), Is.Not.Null);
            Assert.That(renderer.GetComponent<MeshFilter>().sharedMesh.name, Does.Not.Contain("Capsule"));
            Assert.That(flash.FindProperty("parts").arraySize, Is.EqualTo(1));
            Assert.That(flash.FindProperty("parts").GetArrayElementAtIndex(0).objectReferenceValue, Is.EqualTo(renderer));
        }
    }
}
