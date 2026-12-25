using System.Collections.Generic;
using Game.Core;
using Game.Player;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Haunt
{
    [RequireComponent(typeof(Monster), typeof(MonsterBrain))]
    public sealed class EchoBossDriver : MonoBehaviour
    {
        const float StopFraction = 0.6f;

        readonly List<PlayerLife> living = new();
        Monster monster;
        MonsterBrain brain;
        NetworkTransform sync;
        PlayerLife target;
        EchoMode mode;
        float nextHitAt;

        void Awake()
        {
            monster = GetComponent<Monster>();
            brain = GetComponent<MonsterBrain>();
            sync = GetComponent<NetworkTransform>();
            brain.enabled = false;
            GetComponent<NavMeshAgent>().enabled = false;
        }

        public void Follow(EchoMode next, PlayerLife chased, IEnumerable<PlayerLife> heroes)
        {
            mode = next;
            target = chased;
            living.Clear();
            living.AddRange(heroes);
        }

        public void TeleportServer(Vector3 point)
        {
            var facing = FacingTowards(point, target != null ? target.transform.position : point);
            if (sync != null)
            {
                sync.Teleport(point, facing, transform.localScale);
            }
            else
            {
                transform.SetPositionAndRotation(point, facing);
            }
        }

        void Update()
        {
            if (brain.Frozen || !monster.IsAlive || mode == EchoMode.WindingUp)
            {
                return;
            }

            if (target != null && mode is EchoMode.Chasing or EchoMode.Hunting)
            {
                Glide(target.transform.position);
            }

            TryHit();
        }

        void Glide(Vector3 goal)
        {
            transform.rotation = FacingTowards(transform.position, goal);
            if (Vector3.Distance(transform.position, goal) > monster.Stats.Reach * StopFraction)
            {
                transform.position = Vector3.MoveTowards(transform.position, goal, EchoBossRules.Speed * Time.deltaTime);
            }
        }

        void TryHit()
        {
            if (Time.time < nextHitAt)
            {
                return;
            }

            foreach (var life in living)
            {
                if (life == null || !life.IsAlive || Vector3.Distance(transform.position, life.transform.position) > monster.Stats.Reach)
                {
                    continue;
                }

                nextHitAt = Time.time + monster.Stats.Cooldown;
                CombatHits.Resolve(life, monster.Stats.Dice, AttackKind.Physical, CombatHits.ServerRandom);
                return;
            }
        }

        Quaternion FacingTowards(Vector3 from, Vector3 goal)
        {
            var flat = new Vector3(goal.x - from.x, 0f, goal.z - from.z);
            return flat.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(flat) : transform.rotation;
        }
    }
}
