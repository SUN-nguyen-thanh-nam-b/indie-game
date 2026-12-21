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

        public bool BossAlive => TryGetComponent<WallsHungerScenario>(out var walls) && walls.BossAlive;

        public int SealsBroken => TryGetComponent<MidnightRiteScenario>(out var rite) ? rite.SealsBroken : 0;

        public IReadOnlyList<PlayerLife> LivingPlayersServer() => PlayersInGame().Values.Where(life => life.IsAlive).ToList();

        void EvaluateOutcomeServer()
        {
            if (Phase != HauntPhase.Haunt || Time.time < nextOutcomeCheck)
            {
                return;
            }

            nextOutcomeCheck = Time.time + OutcomeCheckInterval;
            var livingHeroes = 0;
            var traitorAlive = false;
            foreach (var (clientId, life) in PlayersInGame())
            {
                if (!life.IsAlive)
                {
                    continue;
                }

                if (life.Side == CombatSide.Hero)
                {
                    livingHeroes++;
                }
                else if (clientId == TraitorClientId)
                {
                    traitorAlive = true;
                }
            }

            var winner = HauntOutcome.Evaluate(ScenarioId, livingHeroes, traitorAlive, BossAlive, SealsBroken);
            if (winner != HauntWinner.None)
            {
                EndServer(winner);
            }
        }
    }
}
