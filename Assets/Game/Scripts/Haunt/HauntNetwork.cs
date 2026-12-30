using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Exploration;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Haunt
{
    [RequireComponent(typeof(ExplorationNetwork))]
    public sealed partial class HauntNetwork : NetworkBehaviour
    {
        readonly NetworkVariable<HauntStateData> state = new(HauntStateData.Exploring);
        ExplorationNetwork exploration;
        System.Random random;

        public static HauntNetwork Instance { get; private set; }

        public HauntPhase Phase => state.Value.Phase;
        public string ScenarioId => state.Value.ScenarioId.ToString();
        public ulong TraitorClientId => state.Value.TraitorClientId;
        public bool HasTraitor => TraitorClientId != HauntStateData.NoTraitor;
        public HauntWinner Winner => state.Value.Winner;

        public event Action StateChanged;
        public event Action<int[], int> HauntRolled;
        public event Action HauntStartedServer;

        public override void OnNetworkSpawn()
        {
            Instance = this;
            state.OnValueChanged += OnStateChanged;
            StateChanged?.Invoke();
            if (!IsServer)
            {
                return;
            }

            random = new System.Random(Environment.TickCount);
            exploration = GetComponent<ExplorationNetwork>();
            exploration.OmenPickedServer += OnOmenPicked;
        }

        public override void OnNetworkDespawn()
        {
            state.OnValueChanged -= OnStateChanged;
            UnwatchDeaths();
            if (exploration != null)
            {
                exploration.OmenPickedServer -= OnOmenPicked;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void StartHauntServer(string scenarioId, ulong traitorClientId)
        {
            RequireServer();
            var scenario = HauntScenarios.Find(scenarioId) ?? throw new ArgumentException($"Unknown scenario {scenarioId}", nameof(scenarioId));
            var runner = FindScenario(scenario.Id);
            if (Phase != HauntPhase.Exploring)
            {
                throw new InvalidOperationException($"The haunt already started ({ScenarioId}).");
            }

            var players = PlayersInGame();
            var traitor = scenario.HasTraitor ? traitorClientId : HauntStateData.NoTraitor;
            if (scenario.HasTraitor && !players.ContainsKey(traitor))
            {
                throw new ArgumentException($"Client {traitorClientId} has no player.", nameof(traitorClientId));
            }

            foreach (var (clientId, life) in players)
            {
                life.SetSideServer(clientId == traitor ? CombatSide.Traitor : CombatSide.Hero);
                life.SetCanFightServer(true);
            }

            WatchDeathsServer(players);

            state.Value = new HauntStateData
            {
                Phase = HauntPhase.Haunt,
                ScenarioId = scenario.Id,
                TraitorClientId = traitor,
                Winner = HauntWinner.None,
            };
            runner.BeginServer();
            HauntStartedServer?.Invoke();
        }

        public void EndServer(HauntWinner winner)
        {
            RequireServer();
            if (Phase != HauntPhase.Haunt)
            {
                return;
            }

            foreach (var life in PlayersInGame().Values)
            {
                life.SetCanFightServer(false);
                life.EndWaitServer();
            }

            GetComponent<MonsterSpawner>().FreezeAllServer();

            var ended = state.Value;
            ended.Phase = HauntPhase.Ended;
            ended.Winner = winner;
            state.Value = ended;
        }

        void Update()
        {
            if (!IsServer)
            {
                return;
            }

            GhostLateJoinersServer();
            EvaluateOutcomeServer();
            if (Debug.isDebugBuild && Phase == HauntPhase.Exploring
                && Keyboard.current != null && Keyboard.current.f10Key.wasPressedThisFrame)
            {
                StartRandomHauntServer();
            }
        }

        void OnOmenPicked(ulong clientId)
        {
            if (!HauntRoll.ShouldRoll(Phase))
            {
                return;
            }

            omenOpener = clientId;
            var omenCount = exploration.OmenCount;
            var faces = Dice.Roll(HauntRoll.DiceCount, random);
            HauntRolledRpc(faces.Select(face => (byte)face).ToArray(), (byte)omenCount);
            if (HauntRoll.Starts(faces, omenCount))
            {
                StartRandomHauntServer();
            }
        }

        void StartRandomHauntServer()
        {
            var scenario = HauntScenarios.Pick(PlayersInGame().Count, random);
            StartHauntServer(scenario.Id, PickTraitorServer(scenario));
        }

        SortedDictionary<ulong, PlayerLife> PlayersInGame()
        {
            var players = new SortedDictionary<ulong, PlayerLife>();
            foreach (var clientId in NetworkManager.ConnectedClientsIds)
            {
                var player = NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId);
                if (player != null && player.TryGetComponent<PlayerLife>(out var life))
                {
                    players[clientId] = life;
                }
            }

            return players;
        }

        void RequireServer()
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server runs the haunt.");
            }
        }

        void OnStateChanged(HauntStateData previous, HauntStateData current) => StateChanged?.Invoke();

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void HauntRolledRpc(byte[] faces, byte omenCount)
        {
            HauntRolled?.Invoke(faces.Select(face => (int)face).ToArray(), omenCount);
        }
    }
}
