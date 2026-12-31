using System.Linq;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class HitFlashTests
    {
        GameObject target;
        HitFlash flash;
        Renderer[] parts;

        [SetUp]
        public void SetUp()
        {
            target = new GameObject("Target");
            flash = target.AddComponent<HitFlash>();
            parts = Enumerable.Range(0, 3).Select(_ =>
            {
                var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
                part.transform.SetParent(target.transform);
                return part.GetComponent<Renderer>();
            }).ToArray();
            flash.SetRenderers(parts);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(target);

        [Test]
        public void Every_part_flashes_and_goes_back()
        {
            var flashes = 0;
            flash.Flashed += () => flashes++;

            flash.Flash();
            Assert.That(parts.Select(part => part.HasPropertyBlock()), Is.All.True);
            Assert.That(flashes, Is.EqualTo(1));

            flash.EndFlash();
            Assert.That(parts.Select(part => part.HasPropertyBlock()), Is.All.False);
        }

        [Test]
        public void A_part_that_was_taken_off_does_not_stop_the_flash()
        {
            Object.DestroyImmediate(parts[0].gameObject);

            flash.Flash();

            Assert.That(parts[1].HasPropertyBlock() && parts[2].HasPropertyBlock(), Is.True);
            Assert.DoesNotThrow(flash.EndFlash);
        }

        [Test]
        public void Parts_replaced_during_a_flash_do_not_stay_white()
        {
            flash.Flash();
            Assert.That(parts[0].HasPropertyBlock(), Is.True);

            flash.SetRenderers(new[] { parts[1] });

            Assert.That(parts[0].HasPropertyBlock(), Is.False);
            flash.EndFlash();
            Assert.That(parts[1].HasPropertyBlock(), Is.False);
        }

        [TestCase(true, 0.2f)]
        [TestCase(false, 3f)]
        public void Pale_bodies_flash_dark(bool pale, float brightness)
        {
            flash.IsPale = pale;

            flash.Flash();

            var block = new MaterialPropertyBlock();
            parts[0].GetPropertyBlock(block);
            var red = block.GetColor("_BaseColor").r;
            Assert.That(red, pale ? Is.LessThan(brightness) : Is.EqualTo(brightness).Within(0.001f));
        }
    }
}
