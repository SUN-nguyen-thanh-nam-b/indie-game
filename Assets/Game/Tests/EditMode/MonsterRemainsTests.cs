using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class MonsterRemainsTests
    {
        const string Melting = "Game/Melting";

        GameObject boss;
        MonsterBody body;
        MonsterRemains remains;

        static ParticleSystem Mist => Object.FindObjectsByType<ParticleSystem>().FirstOrDefault(cloud => cloud.name.StartsWith("DeathMist"));

        Material[] Materials => remains.GetComponentsInChildren<Renderer>().SelectMany(part => part.sharedMaterials).ToArray();

        [SetUp]
        public void SetUp()
        {
            boss = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Boss.prefab"), new Vector3(3f, 0f, 2f), Quaternion.Euler(0f, 70f, 0f));
            body = boss.GetComponent<MonsterBody>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(boss);
            if (Mist != null)
            {
                Object.DestroyImmediate(Mist.gameObject);
            }

            foreach (var left in Object.FindObjectsByType<MonsterRemains>())
            {
                Object.DestroyImmediate(left.gameObject);
            }
        }

        [TestCase(0.5f, 1f)]
        [TestCase(1f, 0.5f)]
        [TestCase(1.5f, 0f)]
        public void Remains_stand_and_then_melt(float seconds, float left)
        {
            Assert.That(MonsterLook.Remains(seconds), Is.EqualTo(left).Within(0.001f));

            Die();
            var own = Materials;
            remains.Melt(seconds);

            if (left >= 1f)
            {
                Assert.That(Materials, Is.EqualTo(own));
                Assert.That(Mist, Is.Null);
            }
            else if (left > 0f)
            {
                Assert.That(Materials.Select(material => material.shader.name), Is.Not.Empty.And.All.EqualTo(Melting));
                Assert.That(Materials.Select(material => material.GetFloat("_Left")), Is.All.EqualTo(left).Within(0.001f));
                Assert.That(Mist, Is.Not.Null);
            }
            else
            {
                Assert.That(remains == null, Is.True);
            }
        }

        [Test]
        public void Remains_stay_where_and_how_the_boss_stood_and_nothing_moves_them()
        {
            body.Wear(MonsterSkin.Portrait);
            var bones = body.Figure.GetComponentsInChildren<Transform>();
            var before = bones.Select(bone => (bone.position, bone.rotation)).ToArray();
            boss.GetComponent<HitFlash>().Flash();

            remains = body.LeaveRemains();

            Assert.That(remains, Is.Not.Null);
            Assert.That(bones.All(bone => bone.IsChildOf(remains.transform)), Is.True);
            Assert.That(bones.Where((bone, i) => Vector3.Distance(bone.position, before[i].position) > 0.001f || Quaternion.Angle(bone.rotation, before[i].rotation) > 0.1f), Is.Empty);
            Assert.That(remains.GetComponentInChildren<Animator>().enabled, Is.False);
            Assert.That(remains.GetComponentsInChildren<MonoBehaviour>().Where(part => part.enabled), Is.EqualTo(new[] { remains }));
            Assert.That(remains.GetComponentsInChildren<Collider>(), Is.Empty);
            Assert.That(remains.GetComponentsInChildren<Renderer>().Select(part => part.HasPropertyBlock()), Is.All.False, "the white of the last hit");
        }

        [Test]
        public void Remains_clean_up_after_themselves()
        {
            Die();
            remains.Melt(1f);
            var copies = Materials;
            Assert.That(copies.Select(material => material.shader.name), Is.Not.Empty.And.All.EqualTo(Melting));

            remains.Melt(1.6f);

            Assert.That(remains == null, Is.True);
            Assert.That(copies.All(copy => copy == null), Is.True, "copies of the materials");
            Assert.That(Object.FindObjectsByType<MonsterFigure>(), Is.Empty);
        }

        [Test]
        public void A_boss_without_a_figure_leaves_no_remains()
        {
            Assert.That(body.LeaveRemains(), Is.Null);
            body.Wear(MonsterSkin.Portrait);
            Assert.That(body.LeaveRemains(), Is.Not.Null, "with one it does");
            Assert.That(body.LeaveRemains(), Is.Null, "and only once");

            Assert.That(Object.FindObjectsByType<MonsterRemains>(), Has.Length.EqualTo(1));
        }

        void Die()
        {
            body.Wear(MonsterSkin.Portrait);
            remains = body.LeaveRemains();
            Assert.That(remains, Is.Not.Null);
        }
    }
}
