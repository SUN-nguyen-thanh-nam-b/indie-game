using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public enum Aging
    {
        Light,
        Heavy,
    }

    public static class RoomAging
    {
        static readonly string[] heavy = { "pantry", "kitchen", "bathroom", "nursery" };
        static readonly string[] mossyStone = { "chapel", "stairs_lower" };

        public static IReadOnlyList<string> HeavyRooms => heavy;

        public static Aging For(string roomId) => heavy.Contains(roomId) ? Aging.Heavy : Aging.Light;

        public static bool MossyStone(string roomId) => mossyStone.Contains(roomId);
    }
}
