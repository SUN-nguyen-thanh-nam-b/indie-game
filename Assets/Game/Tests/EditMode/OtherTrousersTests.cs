using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Every top goes over every pair of trousers it may be worn with, in the widest step there is.</summary>
    [TestFixtureSource(nameof(Pairs))]
    public sealed class OtherTrousersTests : LayeredFigure
    {
        const int Graze = 5;

        readonly string top;
        readonly string bottom;

        public OtherTrousersTests(string id, string top, string bottom) : base(id) => (this.top, this.bottom) = (top, bottom);

        static IEnumerable<object[]> Pairs =>
            from id in Wardrobe.Models
            from top in Wardrobe.TopIds
            from file in Wardrobe.Bottoms
            where Wardrobe.BuildOf(file) == CharacterRoster.For(id).Build && !file.StartsWith("bottom_skirt") && !file.EndsWith("_tucked")
            select new object[] { id, top, Wardrobe.ItemOf(file) };

        [Test]
        public void Trousers_stay_inside_the_top_in_the_run()
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(OutfitSlot.Top, top).With(OutfitSlot.Bottom, bottom));
            figure.transform.localScale = Vector3.one;
            animator = figure.GetComponent<CharacterBody>().Animator;

            Assert.That(Bare(Part(bottom), 0, Part(top), null, "Run", float.MaxValue, Graze), Is.Empty);
        }
    }
}
