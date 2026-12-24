using System;
using System.Linq;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class CountInTheDarkScenario
    {
        void SetClock(ClockState clock)
        {
            Struck.Value = clock.Struck;
            NextChimeAt.Value = clock.NextChimeAt;
        }

        void Chime(ClockState clock, double now)
        {
            SetClock(clock);
            RevealUntil.Value = now + HallClock.RevealSeconds;
            var announcer = HauntAnnouncer.Instance;
            var over = HallClock.IsOver(clock);
            if (announcer != null)
            {
                var left = HallClock.Chimes - clock.Struck;
                announcer.AnnounceServer(HauntText.ScenarioKey(Id, over ? "last_chime" : "chime"),
                    over ? Array.Empty<string>() : new[] { left.ToString() });
            }

            if (!over && traitor != null && traitor.AwaitingReturn.Value)
            {
                ReturnTraitorServer();
            }
        }

        void ReturnTraitorServer()
        {
            var hall = house.Layout.Rooms.FirstOrDefault(room => room.Id == HallId).Cell;
            traitor.ReviveServer(HouseGrid.ToWorld(hall) + Vector3.up * 0.1f, new PlayerKeep(revealSheet, keep.Items, keep.HasWalkie));
            traitor.SetCanFightServer(true);
        }
    }
}
