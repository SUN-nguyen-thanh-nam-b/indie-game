using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class OutfitTests
    {
        static Outfit Dressed() => new(new Dictionary<OutfitSlot, string>
        {
            [OutfitSlot.Hair] = "hair_a", [OutfitSlot.Top] = "top_a", [OutfitSlot.Bottom] = "bottom_a", [OutfitSlot.Shoes] = "shoes_a",
        });

        [TestCase(OutfitSlot.Top)]
        [TestCase(OutfitSlot.Bottom)]
        [TestCase(OutfitSlot.Shoes)]
        public void Nobody_goes_without_a_top_a_bottom_or_shoes(OutfitSlot slot)
        {
            var items = new Dictionary<OutfitSlot, string>
            {
                [OutfitSlot.Top] = "top_a", [OutfitSlot.Bottom] = "bottom_a", [OutfitSlot.Shoes] = "shoes_a",
            };
            Assert.That(() => new Outfit(items), Throws.Nothing);

            items.Remove(slot);
            Assert.That(() => new Outfit(items), Throws.ArgumentException);
            items[slot] = "";
            Assert.That(() => new Outfit(items), Throws.ArgumentException);
            Assert.That(() => Dressed().With(slot, null), Throws.ArgumentException);
        }

        [Test]
        public void A_change_touches_one_slot_of_a_copy()
        {
            var dressed = Dressed();
            var changed = dressed.With(OutfitSlot.Hat, "hat_a");

            Assert.That(changed.Item(OutfitSlot.Hat), Is.EqualTo("hat_a"));
            Assert.That(changed.Item(OutfitSlot.Top), Is.EqualTo("top_a"));
            Assert.That(dressed.Item(OutfitSlot.Hat), Is.Null);
            Assert.That(changed.With(OutfitSlot.Hat, null).Item(OutfitSlot.Hat), Is.Null);
        }

        [Test]
        public void Hair_flattens_under_a_hat()
        {
            var hatted = Dressed().With(OutfitSlot.Hat, "hat_a");

            Assert.That(hatted.Variant(OutfitSlot.Hair), Is.EqualTo("underhat"));
            Assert.That(hatted.With(OutfitSlot.Hat, null).Variant(OutfitSlot.Hair), Is.Null);
            Assert.That(hatted.With(OutfitSlot.Hair, null).Variant(OutfitSlot.Hair), Is.Null);
        }

        [Test]
        public void Trousers_tuck_into_high_boots_and_skirts_do_not()
        {
            var booted = Dressed().With(OutfitSlot.Shoes, "shoes_high_boots");

            Assert.That(booted.Variant(OutfitSlot.Bottom), Is.EqualTo("tucked"));
            Assert.That(booted.With(OutfitSlot.Bottom, "bottom_skirt_wool").Variant(OutfitSlot.Bottom), Is.Null);
            Assert.That(Dressed().Variant(OutfitSlot.Bottom), Is.Null);
            Assert.That(booted.Variant(OutfitSlot.Top), Is.Null);
        }
    }
}
