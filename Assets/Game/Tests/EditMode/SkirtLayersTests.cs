using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    /// <summary>No knee through the skirt.</summary>
    public sealed class SkirtLayersTests : LayeredFigure
    {
        /// <summary>Loose wool lies closer: a knee that swings through presses on more of it.</summary>
        const int GrazeWool = 8;
        const int Skirt = 0;
        const int Tights = 1;

        public SkirtLayersTests() : base("linh")
        {
        }

        /// <summary>A knee pulled up in the middle of the fall comes through for one moment at most.</summary>
        [Test]
        public void Legs_come_back_under_the_skirt_at_once_in_the_fall()
        {
            Wear(OutfitSlot.Bottom, "bottom_skirt_wool");
            var skirt = Part("bottom_skirt_wool");
            var bare = Bare(skirt, Tights, skirt, Skirt, "Fall", 10f);
            Assert.That(bare.Select(moment => moment.Split(" at ")[1].Split(' ')[0]).Distinct().Count(), Is.LessThan(2), string.Join("\n", bare));
        }

        [TestCaseSource(nameof(Moves))]
        public void Legs_stay_inside_the_skirt(string move)
        {
            Wear(OutfitSlot.Bottom, "bottom_skirt_wool");
            var skirt = Part("bottom_skirt_wool");
            Assert.That(Bare(skirt, Tights, skirt, Skirt, move, 10f, GrazeWool), Is.Empty);
        }
    }
}
