using UnityEngine;

namespace Game.Player
{
    /// <summary>How fast air stops cloth: what falls, and what a leg throws up or aside, which must not fly on.</summary>
    static class ClothAir
    {
        const float DragPerSecond = 3f;
        const float FlungPerSecond = 60f;

        public static Vector3 Slows(Vector3 speed, float seconds)
        {
            var falls = Mathf.Min(speed.y, 0f);
            return (speed - Vector3.up * falls) * Mathf.Exp(-FlungPerSecond * seconds) + Vector3.up * (falls * Mathf.Exp(-DragPerSecond * seconds));
        }
    }
}
