using System;
using System.Linq;
using Game.Core;

namespace Game.Haunt
{
    public sealed partial class HauntNetwork
    {
        ulong omenOpener = HauntStateData.NoTraitor;

        public IHauntScenario ActiveScenario => Phase == HauntPhase.Exploring ? null : FindScenario(ScenarioId);

        public void StartHauntServer(string scenarioId)
        {
            RequireServer();
            var scenario = HauntScenarios.Find(scenarioId) ?? throw new ArgumentException($"Unknown scenario {scenarioId}", nameof(scenarioId));
            StartHauntServer(scenario.Id, PickTraitorServer(scenario));
        }

        IHauntScenario FindScenario(string scenarioId) =>
            GetComponents<IHauntScenario>().FirstOrDefault(scenario => scenario.Id == scenarioId)
            ?? throw new InvalidOperationException($"No component runs scenario {scenarioId}.");

        ulong PickTraitorServer(HauntScenario scenario)
        {
            if (!scenario.HasTraitor)
            {
                return HauntStateData.NoTraitor;
            }

            var context = new HauntStartContext(PlayersInGame(), omenOpener, random);
            return FindScenario(scenario.Id).PickTraitorServer(context);
        }
    }
}
