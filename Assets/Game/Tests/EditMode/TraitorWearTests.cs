using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The traitor as every machine dresses them: into the form of the haunt and back.</summary>
    public sealed class TraitorWearTests : TraitorInEditor
    {
        static readonly TraitorForm Pale = new("pale", 1, true, (who, stage) => who.Outfit.With(OutfitSlot.Hair, null));
        static readonly TraitorForm Unbuilt = new("unbuilt", 1, true, (who, stage) => who.Outfit.With(OutfitSlot.Top, "top_of_nobody"));

        static IEnumerable<string> People => Wardrobe.People;

        [SetUp]
        public void SetUp() => life.SideVar.Value = CombatSide.Traitor;

        static IEnumerable<string> Items(Outfit outfit) =>
            ((OutfitSlot[])System.Enum.GetValues(typeof(OutfitSlot))).Where(slot => outfit.Item(slot) != null)
            .Select(slot => outfit.Variant(slot) == null ? outfit.Item(slot) : $"{outfit.Item(slot)}_{outfit.Variant(slot)}");

        [TestCaseSource(nameof(People))]
        public void Form_replaces_every_piece_and_bares_the_hands(string id)
        {
            var who = Become(id);

            Assert.That(character.Wear(Heir, 0), Is.True);

            Assert.That(character.IsTransformed, Is.True);
            var form = Items(Heir.Outfit(who, 0)).ToArray();
            Assert.That(Shown, Is.SupersetOf(form));
            Assert.That(Shown, Has.None.Matches<string>(name => name.StartsWith("hair_") || name.StartsWith("hat_") || name.StartsWith("gloves_")));
            Assert.That(Shown.Intersect(Items(who.Outfit).Except(form)), Is.Empty, "own clothes left");
            Assert.That(Shown, Does.Contain("Hands"));
            Assert.That(IsDark, Is.False);
        }

        [Test]
        public void Next_stage_takes_the_place_of_the_last_one()
        {
            character.Wear(Heir, 0);
            Assert.That(Shown, Does.Contain("scarf_red"));

            character.Wear(Heir, 2);

            Assert.That(Shown, Does.Contain("scarf_navy").And.Not.Contain("scarf_red"));
        }

        [TestCaseSource(nameof(People))]
        public void Own_clothes_come_back(string id)
        {
            Become(id);
            var before = Shown;
            character.Wear(Heir, 1);
            Assert.That(Shown, Is.Not.EquivalentTo(before));

            Assert.That(character.Wear(null, 0), Is.True);

            Assert.That(character.IsTransformed, Is.False);
            Assert.That(Shown, Is.EquivalentTo(before));
        }

        [Test]
        public void Missing_model_falls_back_to_the_dark_look()
        {
            var before = Shown;
            character.Wear(Heir, 0);
            Assert.That(IsDark, Is.False);

            Assert.That(character.Wear(Unbuilt, 0), Is.False);

            Assert.That(character.IsTransformed, Is.False);
            Assert.That(Shown, Is.EquivalentTo(before));
            Assert.That(IsDark, Is.True);
            Assert.That(player.GetComponent<HitFlash>().IsPale, Is.False);
        }

        [Test]
        public void Character_that_is_heard_of_later_wears_the_form_too()
        {
            character.Wear(Heir, 0);

            var marta = Become("marta");

            Assert.That(Shown, Is.SupersetOf(Items(Heir.Outfit(marta, 0))).And.No.Member("bottom_skirt_wool"));
        }

        [Test]
        public void Held_things_stay_in_the_hand()
        {
            var held = player.GetComponent<HeldItems>();
            held.Carry(true, true, false);
            var things = body.Parts.Where(part => part.name.StartsWith("Flashlight") || part.name.StartsWith("Walkie")).ToArray();
            Assert.That(things, Is.Not.Empty);

            Assert.That(character.Wear(Heir, 0) && character.IsTransformed, Is.True);

            Assert.That(body.Parts, Is.SupersetOf(things));
            Assert.That(things.Select(part => part.gameObject.activeInHierarchy), Is.All.True);
        }

        [Test]
        public void Pale_form_flashes_dark_until_the_own_clothes_are_back()
        {
            var flash = player.GetComponent<HitFlash>();
            character.Wear(Pale, 0);
            Assert.That(flash.IsPale, Is.True);

            character.Wear(null, 0);

            Assert.That(flash.IsPale, Is.False);
        }

        [Test]
        public void Hands_that_go_into_gloves_during_a_flash_do_not_stay_white()
        {
            Become("kofi");
            character.Wear(Heir, 0);
            Assert.That(Shown, Does.Contain("Hands"));
            var hands = body.Parts.First(part => part.name == "Hands");
            player.GetComponent<HitFlash>().Flash();
            Assert.That(hands.HasPropertyBlock(), Is.True);

            character.Wear(null, 0);

            Assert.That(hands.HasPropertyBlock(), Is.False);
        }

        [Test]
        public void Head_nods_but_the_mouth_is_still()
        {
            character.Wear(Heir, 0);
            var face = body.GetComponent<LivingFace>();
            var skin = (SkinnedMeshRenderer)body.Parts.First(part => part.name == "Skin");
            float Weight(string shape) => skin.GetBlendShapeWeight(skin.sharedMesh.GetBlendShapeIndex(shape));
            var (mouth, nod, blink) = (0f, 0f, 0f);
            for (var time = 0f; time < 8f; time += 1f / 60f)
            {
                face.Step(1f / 60f, true);
                mouth = Mathf.Max(mouth, Weight("Open") + Weight("Wide") + Weight("Round"));
                nod = Mathf.Max(nod, face.HeadTurn.magnitude);
                blink = Mathf.Max(blink, Weight("Blink"));
            }

            Assert.That(nod, Is.GreaterThan(4f), "degrees");
            Assert.That(blink, Is.GreaterThan(95f));
            Assert.That(mouth, Is.Zero);
            character.Wear(null, 0);
            Assert.That(face.MouthShut, Is.False);
        }
    }
}
