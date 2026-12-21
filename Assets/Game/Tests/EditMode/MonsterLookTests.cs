using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class MonsterLookTests
    {
        [Test]
        public void Shade_bobs_8cm_every_2_seconds()
        {
            Assert.That(MonsterLook.Bob(0.5f, MonsterKind.Shade), Is.EqualTo(0.08f).Within(1e-4f));
            Assert.That(MonsterLook.Bob(0f, MonsterKind.Shade), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(MonsterLook.Bob(2.5f, MonsterKind.Shade), Is.EqualTo(0.08f).Within(1e-4f));
        }

        [Test]
        public void Boss_bobs_3cm_every_second()
        {
            Assert.That(MonsterLook.Bob(0.25f, MonsterKind.Boss), Is.EqualTo(0.03f).Within(1e-4f));
            Assert.That(MonsterLook.Bob(0.75f, MonsterKind.Boss), Is.EqualTo(-0.03f).Within(1e-4f));
        }

        [Test]
        public void Standing_still_does_not_lean()
        {
            Assert.That(MonsterLook.Lean(Vector3.zero), Is.EqualTo(0f));
        }

        [Test]
        public void Lean_reaches_12_degrees_at_shade_speed()
        {
            Assert.That(MonsterLook.Lean(new Vector3(3.5f, 0f, 0f)), Is.EqualTo(12f).Within(1e-4f));
            Assert.That(MonsterLook.Lean(new Vector3(0f, 0f, 1.75f)), Is.EqualTo(6f).Within(1e-4f));
        }

        [Test]
        public void Lean_is_capped_and_ignores_falling()
        {
            Assert.That(MonsterLook.Lean(new Vector3(10f, 0f, 0f)), Is.EqualTo(12f).Within(1e-4f));
            Assert.That(MonsterLook.Lean(new Vector3(0f, -5f, 0f)), Is.EqualTo(0f));
        }
    }
}
