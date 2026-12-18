using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class DiceTests
    {
        [Test]
        public void Faces_are_zero_zero_one_one_two_three()
        {
            Assert.That(Dice.Faces, Is.EqualTo(new[] { 0, 0, 1, 1, 2, 3 }));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(8)]
        public void Roll_returns_count_faces_from_the_die(int count)
        {
            var faces = Dice.Roll(count, new System.Random(3));

            Assert.That(faces.Length, Is.EqualTo(count));
            Assert.That(faces.All(face => Dice.Faces.Contains(face)), Is.True);
        }

        [Test]
        public void Every_face_comes_up()
        {
            var faces = Dice.Roll(600, new System.Random(11));

            Assert.That(faces.Distinct().OrderBy(face => face), Is.EqualTo(new[] { 0, 1, 2, 3 }));
        }

        [Test]
        public void Same_seed_rolls_the_same()
        {
            Assert.That(Dice.Roll(8, new System.Random(42)), Is.EqualTo(Dice.Roll(8, new System.Random(42))));
        }
    }
}
