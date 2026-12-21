using System.Linq;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class SurvivorModelTests
    {
        const string ModelPath = "Assets/Game/Art/Models/Characters/survivor.fbx";
        const string PlayerPath = "Assets/Game/Prefabs/Player.prefab";

        [Test]
        public void Model_is_a_skinned_survivor_1_8m_tall()
        {
            var bounds = ModelBounds.Of(ModelPath);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);

            Assert.That(model.GetComponentInChildren<SkinnedMeshRenderer>(), Is.Not.Null);
            Assert.That(bounds.size.y, Is.EqualTo(1.8f).Within(0.05f));
            Assert.That(bounds.min.y, Is.EqualTo(0f).Within(0.02f));
            Assert.That(bounds.size.x, Is.LessThan(0.7f), "fits the 0.35 m capsule");
            Assert.That(bounds.size.z, Is.LessThan(0.7f), "fits the 0.35 m capsule");
        }

        [TestCase("Idle")]
        [TestCase("Walk")]
        public void Model_has_a_one_second_looping_clip(string name)
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<AnimationClip>().FirstOrDefault(c => c.name == name);

            Assert.That(clip, Is.Not.Null, name);
            Assert.That(clip.isLooping, Is.True);
            Assert.That(clip.length, Is.EqualTo(1f).Within(0.05f));
        }

        [Test]
        public void Player_prefab_animates_the_survivor()
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath);
            var animator = player.GetComponentInChildren<Animator>();
            var life = new SerializedObject(player.GetComponent<PlayerLife>());

            Assert.That(player.GetComponent<PlayerAnimation>(), Is.Not.Null);
            Assert.That(animator, Is.Not.Null);
            var controller = animator.runtimeAnimatorController as AnimatorController;
            Assert.That(controller, Is.Not.Null);
            Assert.That(controller.parameters.Select(p => p.name), Is.SupersetOf(new[] { "Speed", "WalkRate" }));
            Assert.That(life.FindProperty("body").objectReferenceValue, Is.InstanceOf<SkinnedMeshRenderer>());
        }
    }
}
