using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Whoever comes back to life jumps to another room by their own hand, so the others hear of the life before the jump and
    /// would see somebody stand where they died.
    /// </summary>
    public static class ReturnArrival
    {
        const float Near = 1.5f;
        const float Longest = 1f;

        /// <param name="waited">Seconds since the others heard.</param>
        public static bool IsHere(Vector3 position, Vector3 target, float waited) => waited > Longest || Vector3.Distance(position, target) < Near;
    }
}
