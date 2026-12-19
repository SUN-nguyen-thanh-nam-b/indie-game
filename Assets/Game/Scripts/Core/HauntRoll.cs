using System.Collections.Generic;

namespace Game.Core
{
    public static class HauntRoll
    {
        public const int DiceCount = 4;
        public const int GuaranteedOmenCount = 4;

        public static bool ShouldRoll(HauntPhase phase) => phase == HauntPhase.Exploring;

        public static int Threshold(int omenCount) => 2 * omenCount;

        public static bool Starts(IReadOnlyList<int> faces, int omenCount)
        {
            if (omenCount >= GuaranteedOmenCount)
            {
                return true;
            }

            var total = 0;
            foreach (var face in faces)
            {
                total += face;
            }

            return total < Threshold(omenCount);
        }
    }
}
