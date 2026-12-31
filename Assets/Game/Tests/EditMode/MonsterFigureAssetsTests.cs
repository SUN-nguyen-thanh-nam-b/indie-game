using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>What the generators write into the prefabs of the monsters.</summary>
    public sealed class MonsterFigureAssetsTests
    {
        /// <summary>Unity measures the parts anew whenever they are listed, and measures skinned ones too large.</summary>
        [Test]
        public void Distance_is_judged_by_the_height_of_a_person()
        {
            var levels = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Figures/Portrait.prefab").GetComponent<LODGroup>();

            Assert.That(levels.size, Is.EqualTo(1.8f).Within(0.001f));
            Assert.That(Vector3.Distance(levels.localReferencePoint, Vector3.up * 0.9f), Is.LessThan(0.001f));
        }

        [Test]
        public void Only_meshes_with_a_known_name_become_parts()
        {
            Assert.That(MonsterFigureAssets.PartName("Portrait", "near"), Is.EqualTo("Portrait"));
            Assert.That(MonsterFigureAssets.PartName("Portrait", "far"), Is.EqualTo("PortraitFar"));
            Assert.That(() => MonsterFigureAssets.PartName("Portrait", "frame"), Throws.InvalidOperationException.With.Message.Contains("frame"));
        }

        [TestCase("Boss", true)]
        [TestCase("Shade", false)]
        public void Only_a_boss_shows_everyone_its_blows(string prefab, bool shows) =>
            Assert.That(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Game/Prefabs/{prefab}.prefab").GetComponent<PlayerGestures>() != null, Is.EqualTo(shows));
    }
}
