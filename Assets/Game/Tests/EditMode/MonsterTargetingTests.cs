using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class MonsterTargetingTests
    {
        [Test]
        public void Chooses_the_nearest()
        {
            var candidates = new[] { (new Vector3(5f, 0f, 0f), true, true), (new Vector3(0f, 0f, 2f), true, true), (new Vector3(-9f, 0f, 0f), true, true) };
            Assert.That(MonsterTargeting.ChooseNearest(Vector3.zero, candidates), Is.EqualTo(1));
        }

        [Test]
        public void Ignores_those_who_are_not_hostile()
        {
            var candidates = new[] { (new Vector3(1f, 0f, 0f), false, true), (new Vector3(4f, 0f, 0f), true, true) };
            Assert.That(MonsterTargeting.ChooseNearest(Vector3.zero, candidates), Is.EqualTo(1));
        }

        [Test]
        public void Ignores_the_dead()
        {
            var candidates = new[] { (new Vector3(1f, 0f, 0f), true, false), (new Vector3(0f, 4f, 3f), true, true) };
            Assert.That(MonsterTargeting.ChooseNearest(Vector3.zero, candidates), Is.EqualTo(1));
        }

        [Test]
        public void No_living_hostile_means_no_target()
        {
            Assert.That(MonsterTargeting.ChooseNearest(Vector3.zero, new (Vector3, bool, bool)[0]), Is.EqualTo(-1));
            var ghosts = new[] { (new Vector3(1f, 0f, 0f), true, false), (new Vector3(2f, 0f, 0f), true, false) };
            Assert.That(MonsterTargeting.ChooseNearest(Vector3.zero, ghosts), Is.EqualTo(-1));
        }
    }
}
