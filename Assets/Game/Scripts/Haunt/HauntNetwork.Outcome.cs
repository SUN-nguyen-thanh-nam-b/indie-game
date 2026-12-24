using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class HauntNetwork
    {
        const float OutcomeCheckInterval = 0.25f;

        float nextOutcomeCheck;

        public IReadOnlyList<PlayerLife> LivingPlayersServer() => PlayersInGame().Values.Where(life => life.IsAlive).ToList();

        void EvaluateOutcomeServer()
        {
            if (Phase != HauntPhase.Haunt || Time.time < nextOutcomeCheck)
            {
                return;
            }

            nextOutcomeCheck = Time.time + OutcomeCheckInterval;
            var players = PlayersInGame();
            var snapshot = HauntSnapshot.From(
                players.Select(pair => (pair.Value.IsAlive, pair.Value.Side, pair.Key == TraitorClientId)),
                HasTraitor && players.ContainsKey(TraitorClientId));
            var winner = ActiveScenario.EvaluateServer(snapshot);
            if (winner != HauntWinner.None)
            {
                EndServer(winner);
            }
        }
    }
}
