using System.Collections.Generic;

namespace Game.Core
{
    public static class Dice
    {
        static readonly int[] FaceValues = { 0, 0, 1, 1, 2, 3 };

        public static IReadOnlyList<int> Faces => FaceValues;

        public static int[] Roll(int count, System.Random random)
        {
            var faces = new int[count];
            for (var i = 0; i < count; i++)
            {
                faces[i] = FaceValues[random.Next(FaceValues.Length)];
            }

            return faces;
        }
    }
}
