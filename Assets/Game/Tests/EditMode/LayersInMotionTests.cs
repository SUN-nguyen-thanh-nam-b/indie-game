using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    /// <summary>No trousers through the coat.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.Dressed))]
    public sealed class LayersInMotionTests : LayeredFigure
    {
        readonly string top;

        public LayersInMotionTests(string id, string top) : base(id) => this.top = top;

        static IEnumerable<string> EveryMove => Moves.Append("Fall");

        /// <summary>A hem and a skirt are both soft: more of them may touch.</summary>
        const int GrazeWool = 20;
        const int Graze = 5;
        const int MomentsInTheFall = 6;
        const int MomentsUnderALongCoat = 8;

        /// <summary>A knee pulled up in the middle of the fall presses on the hem for a fifth of a second at most, a little longer under a long coat.</summary>
        [TestCaseSource(nameof(EveryMove))]
        public void Trousers_stay_inside_the_top(string move)
        {
            Wear(OutfitSlot.Top, top);
            var bottom = Who.Outfit.Item(OutfitSlot.Bottom);
            var bare = Bare(Part(bottom), 0, Part(top), null, move, float.MaxValue, bottom.StartsWith("bottom_skirt") ? GrazeWool : Graze);
            var moments = bare.Select(told => told.Split(" at ")[1].Split(' ')[0]).Distinct();
            Assert.That(moments.Count(), Is.LessThanOrEqualTo(move != "Fall" ? 0 : top == "top_coat_long" ? MomentsUnderALongCoat : MomentsInTheFall), string.Join("\n", bare));
        }
    }
}
