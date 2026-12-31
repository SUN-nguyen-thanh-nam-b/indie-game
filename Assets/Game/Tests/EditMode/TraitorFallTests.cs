using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The traitor goes down, as everybody but them sees it.</summary>
    public sealed class TraitorFallTests : TraitorInEditor
    {
        [SetUp]
        public void SetUp() => life.SideVar.Value = CombatSide.Traitor;

        [Test]
        public void Traitor_falls_as_the_friend_they_were()
        {
            var own = Shown;
            character.Wear(Heir, 0);

            Call(life, "Fall");

            var fallen = Object.FindObjectsByType<FallenBody>().Single().GetComponentsInChildren<SkinnedMeshRenderer>();
            Assert.That(fallen.Select(part => part.name), Is.EquivalentTo(own));
            Assert.That(fallen.SelectMany(part => part.sharedMaterials), Has.No.Member(Wardrobe.Catalog.Material(BodyLook.Traitor)));
            Assert.That(life.IsFalling, Is.True);
            Assert.That(body.Parts.Any(part => part.enabled), Is.False, "nobody stands beside their own fall");

            life.IsGhost.Value = true;
            Assert.That(life.IsFalling, Is.False);
        }

        [Test]
        public void Traitor_without_a_form_still_falls_dark()
        {
            Call(life, "Fall");

            var fallen = Object.FindObjectsByType<FallenBody>().Single().GetComponentsInChildren<SkinnedMeshRenderer>();
            Assert.That(fallen.SelectMany(part => part.sharedMaterials), Does.Contain(Wardrobe.Catalog.Material(BodyLook.Traitor)));
        }

        [Test]
        public void Fall_that_comes_after_the_death_does_not_last()
        {
            life.IsGhost.Value = true;

            Call(life, "Fall");

            Assert.That(Object.FindObjectsByType<FallenBody>(), Has.Length.EqualTo(1));
            Assert.That(life.IsFalling, Is.False);
        }
    }
}
