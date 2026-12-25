using System.Collections.Generic;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class SleepwalkerScenario
    {
        public IEnumerable<StatusLine> StatusFor(PlayerLife viewer)
        {
            var walker = AdaNpc.Instance;
            if (walker == null)
            {
                yield break;
            }

            yield return Line("goal_at", house.AreaKey(Goal.Value.Cell));
            yield return Line("touches", Touches.Value, SleepwalkerRules.MaxTouches);
            if (Arrived.Value > 0f)
            {
                yield return Line("arriving", Mathf.CeilToInt(SleepwalkerRules.ArriveSeconds - Arrived.Value));
            }
            else if (walker.LeaderId.Value == viewer.OwnerClientId)
            {
                yield return Line("you_lead");
            }
            else
            {
                yield return Line(walker.LeaderId.Value == AdaNpc.NoLeader ? "ada_at" : "led", house.AreaKey(walker.transform.position));
            }

            if (viewer.IsAlive && walker.LitBy(viewer))
            {
                yield return Line("ada_frozen");
            }
        }

        StatusLine Line(string line, params object[] args) => new(HauntText.ScenarioKey(Id, line), args);
    }
}
