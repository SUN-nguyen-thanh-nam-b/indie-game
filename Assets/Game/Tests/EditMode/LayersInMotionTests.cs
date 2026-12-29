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
        const int Graze = 10;

        /// <summary>A knee pulled up in the middle of the fall presses on the hem of a long top for two moments at most.</summary>
        [TestCaseSource(nameof(EveryMove))]
        public void Trousers_stay_inside_the_top(string move)
        {
            Wear(OutfitSlot.Top, top);
            var bottom = Who.Outfit.Item(OutfitSlot.Bottom);
            var bare = Bare(Part(bottom), 0, Part(top), null, move, 0.4f, bottom.StartsWith("bottom_skirt") ? GrazeWool : Graze);
            Assert.That(bare, Has.Count.LessThan(move == "Fall" ? 3 : 1), string.Join("\n", bare));
        }
    }
}
