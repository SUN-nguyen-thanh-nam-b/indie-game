using System.Collections.Generic;
using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Haunt
{
    [RequireComponent(typeof(Monster), typeof(NavMeshAgent))]
    public sealed class MonsterBrain : NetworkBehaviour
    {
        const float ThinkInterval = 0.25f;
        const float HeadHeight = 1.7f;

        readonly List<PlayerLife> players = new();
        readonly List<(Vector3, bool, bool)> candidates = new();
        Monster monster;
        PsychicCaster caster;
        PlayerGestures gestures;
        NavMeshAgent agent;
        float nextThink;
        float nextHitAt;

        public bool Frozen { get; private set; }
        public bool Held { get; private set; }
        public PlayerLife Preferred { get; set; }
        public Vector3? Errand { get; set; }

        void Awake()
        {
            monster = GetComponent<Monster>();
            caster = GetComponent<PsychicCaster>();
            gestures = GetComponent<PlayerGestures>();
            agent = GetComponent<NavMeshAgent>();
            agent.enabled = false;
        }

        public override void OnNetworkSpawn()
        {
            if (!IsServer)
            {
                enabled = false;
                return;
            }

            agent.enabled = true;
            agent.Warp(transform.position);
            agent.speed = monster.Stats.Speed;
            agent.stoppingDistance = monster.Stats.Reach * 0.6f;
        }

        public void FreezeServer()
        {
            Frozen = true;
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
            }
        }

        public void HoldServer(bool held)
        {
            if (Frozen || Held == held)
            {
                return;
            }

            Held = held;
            if (!agent.isOnNavMesh)
            {
                return;
            }

            agent.isStopped = held;
            if (held)
            {
                agent.velocity = Vector3.zero;
            }
        }

        public void SetSpeedServer(float speed) => agent.speed = speed;

        void Update()
        {
            if (Frozen || Held || Time.time < nextThink)
            {
                return;
            }

            nextThink = Time.time + ThinkInterval;
            var target = monster.IsAlive ? ChooseTarget() : null;
            Walk(!monster.IsAlive ? null : Errand ?? (target != null ? target.transform.position : null));
            if (target == null)
            {
                return;
            }

            if (monster.Attack == AttackKind.Psychic)
            {
                var head = transform.position + Vector3.up * HeadHeight;
                caster.TryCastNearestServer(head, monster.Stats.Dice);
                return;
            }

            if (Vector3.Distance(transform.position, target.transform.position) <= monster.Stats.Reach && Time.time >= nextHitAt)
            {
                nextHitAt = Time.time + monster.Stats.Cooldown;
                if (gestures != null)
                {
                    gestures.PlayServer(Gesture.Swing);
                }

                CombatHits.Resolve(target, monster.Stats.Dice, AttackKind.Physical, CombatHits.ServerRandom);
            }
        }

        void Walk(Vector3? goal)
        {
            if (!agent.isOnNavMesh)
            {
                return;
            }

            if (goal is { } point)
            {
                agent.SetDestination(point);
                return;
            }

            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }

        public static (Vector3 position, bool hostile, bool alive) AsPrey(PlayerLife life) =>
            (life.transform.position, CombatRules.AreHostile(CombatSide.Monster, life.Side), life.IsHere);

        PlayerLife ChooseTarget()
        {
            if (Preferred != null && AsPrey(Preferred) is (_, true, true))
            {
                return Preferred;
            }

            players.Clear();
            candidates.Clear();
            foreach (var clientId in NetworkManager.ConnectedClientsIds)
            {
                var player = NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId);
                if (player != null && player.TryGetComponent<PlayerLife>(out var life))
                {
                    players.Add(life);
                    candidates.Add(AsPrey(life));
                }
            }

            var index = MonsterTargeting.ChooseNearest(transform.position, candidates);
            return index < 0 ? null : players[index];
        }
    }
}
