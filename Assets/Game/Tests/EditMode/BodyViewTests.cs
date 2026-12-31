using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class BodyViewTests
    {
        [Test]
        public void Owner_sees_only_shadow()
        {
            Assert.That(BodyView.For(true, false, false), Is.EqualTo(BodyMode.ShadowsOnly));
        }

        [Test]
        public void Owner_ghost_is_hidden_to_self()
        {
            Assert.That(BodyView.For(true, true, true), Is.EqualTo(BodyMode.Hidden));
        }

        [Test]
        public void Living_viewer_cannot_see_ghost()
        {
            Assert.That(BodyView.For(false, false, true), Is.EqualTo(BodyMode.Hidden));
        }

        [Test]
        public void Ghost_viewer_sees_ghost()
        {
            Assert.That(BodyView.For(false, true, true), Is.EqualTo(BodyMode.Visible));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Anyone_sees_living_other(bool viewerIsGhost)
        {
            Assert.That(BodyView.For(false, viewerIsGhost, false), Is.EqualTo(BodyMode.Visible));
        }

        [TestCase(false, CombatSide.Hero, BodyLook.Normal)]
        [TestCase(false, CombatSide.Traitor, BodyLook.Traitor)]
        [TestCase(true, CombatSide.Hero, BodyLook.Ghost)]
        [TestCase(true, CombatSide.Traitor, BodyLook.Ghost)]
        public void Look_follows_death_first_and_then_the_side(bool isGhost, CombatSide side, BodyLook look)
        {
            Assert.That(BodyView.Look(isGhost, side), Is.EqualTo(look));
        }

        [TestCase(false, CombatSide.Traitor, true, BodyLook.Normal)]
        [TestCase(false, CombatSide.Traitor, false, BodyLook.Traitor)]
        [TestCase(true, CombatSide.Traitor, true, BodyLook.Ghost)]
        public void Look_knows_about_the_form(bool ghost, CombatSide side, bool transformed, BodyLook look)
        {
            Assert.That(BodyView.Look(ghost, side, transformed), Is.EqualTo(look));
        }
    }
}
