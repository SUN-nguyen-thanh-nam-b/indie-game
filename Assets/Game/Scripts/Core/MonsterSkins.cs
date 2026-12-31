using UnityEngine;

namespace Game.Core
{
    public enum MonsterSkin : byte
    {
        None,
        Ada,
        Edwin,
        Portrait,
        BackwardServant,
    }

    public static class MonsterSkins
    {
        public static float Scale(MonsterSkin skin) => skin switch
        {
            MonsterSkin.Ada => 0.68f,
            MonsterSkin.Edwin => 0.76f,
            _ => 1f,
        };

        /// <summary>So light that a white flash would not show on it.</summary>
        public static bool IsPale(MonsterSkin skin) => skin == MonsterSkin.BackwardServant;

        public static Color? Eyes(MonsterSkin skin) => skin switch
        {
            MonsterSkin.Ada => new Color(0.45f, 0.8f, 1f),
            MonsterSkin.Edwin => new Color(1f, 0.5f, 0.08f),
            _ => null,
        };
    }
}
