using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;

namespace Game.Haunt
{
    public sealed partial class NannysLullabyScenario
    {
        void AnnounceChange(CradleState before, CradleState after, GridCell cell, IReadOnlyList<PlayerLife> heroes)
        {
            var announcer = HauntAnnouncer.Instance;
            if (announcer == null || before == after)
            {
                return;
            }

            var area = AreaArg(cell);
            if (after == CradleState.Asleep)
            {
                var awake = LullabyRules.CradleCount - Asleep;
                announcer.AnnounceServer(HauntText.ScenarioKey(Id, "cradle_asleep"), new[] { area, awake.ToString() });
            }
            else if (before == CradleState.Asleep)
            {
                announcer.AnnounceServer(HauntText.ScenarioKey(Id, "cradle_woken"), new[] { area });
            }
            else if (after == CradleState.Lulling)
            {
                var near = heroes.Where(hero => HouseGrid.ToCell(hero.transform.position).Equals(cell)).Select(hero => hero.OwnerClientId).ToList();
                if (near.Count > 0)
                {
                    announcer.AnnounceServer(HauntText.ScenarioKey(Id, "lullaby_near"), new[] { area }, near);
                }
            }
        }

        string AreaArg(GridCell cell)
        {
            var room = house.Layout.Rooms.FirstOrDefault(placed => placed.Cell.Equals(cell));
            return HauntText.AreaKey(room.Id);
        }
    }
}
