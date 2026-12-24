using UnityEngine;

namespace Game.Core
{
    public enum FlightState
    {
        Flying,
        Arrived,
        Fizzled,
    }

    public static class PsychicFlight
    {
        public static FlightState Advance(ref Vector3 position, Vector3 target, bool targetAlive, float deltaTime)
        {
            if (!targetAlive)
            {
                return FlightState.Fizzled;
            }

            position = Vector3.MoveTowards(position, target, PsychicRules.BoltSpeed * deltaTime);
            return Vector3.Distance(position, target) <= PsychicRules.ArriveDistance ? FlightState.Arrived : FlightState.Flying;
        }
    }
}
