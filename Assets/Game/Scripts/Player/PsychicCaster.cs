using System;
using System.Collections.Generic;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PsychicBoltView))]
    public sealed class PsychicCaster : NetworkBehaviour
    {
        public const float ChestHeight = 1.4f;

        static readonly RaycastHit[] Hits = new RaycastHit[16];

        public readonly NetworkVariable<double> ReadyAt = new();
        public readonly NetworkVariable<bool> Granted = new();

        sealed class Bolt
        {
            public PlayerLife Target;
            public Vector3 Position;
            public int Damage;
        }

        readonly List<Bolt> bolts = new();
        readonly List<(double due, PlayerLife target)> misses = new();
        readonly List<PsychicCandidate> candidates = new();
        readonly List<PlayerLife> lives = new();
        IDamageable self;
        PlayerLife life;
        PlayerBag bag;
        PsychicBoltView view;

        void Awake()
        {
            self = GetComponent<IDamageable>();
            life = GetComponent<PlayerLife>();
            bag = GetComponent<PlayerBag>();
            view = GetComponent<PsychicBoltView>();
        }

        public static Vector3 Chest(Component body) => body.transform.position + Vector3.up * ChestHeight;

        public bool TryCastServer(Vector3 origin, Vector3 aim, int attackerLevel) =>
            CastServer(origin, attackerLevel, () => PsychicRules.PickTarget(origin, aim, candidates));

        public bool TryCastNearestServer(Vector3 origin, int attackerLevel) =>
            CastServer(origin, attackerLevel, () => PsychicRules.PickNearest(origin, candidates));

        bool CastServer(Vector3 origin, int attackerLevel, Func<int> pick)
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server casts psychic attacks.");
            }

            var now = NetworkManager.ServerTime.Time;
            var canFight = life == null || life.CanFight.Value;
            var hasItem = bag == null || PsychicRules.HasAttack(Granted.Value, bag.Items);
            if (!PsychicRules.CanCast(canFight, self.IsAlive, hasItem, now, ReadyAt.Value))
            {
                return false;
            }

            Gather(origin);
            var index = pick();
            if (index < 0)
            {
                return false;
            }

            ReadyAt.Value = now + PsychicRules.Cooldown;
            var target = lives[index];
            var toTarget = Chest(target) - origin;
            var damage = CombatContest.Resolve(attackerLevel, target.DefenceLevel(AttackKind.Psychic), CombatHits.ServerRandom);
            if (damage > 0)
            {
                bolts.Add(new Bolt { Target = target, Position = origin, Damage = damage });
                BoltRpc(target.NetworkObject, origin, toTarget.normalized, true);
            }
            else
            {
                misses.Add((now + toTarget.magnitude / PsychicRules.BoltSpeed, target));
                BoltRpc(target.NetworkObject, origin, PsychicRules.MissDirection(toTarget, CombatHits.ServerRandom), false);
            }

            return true;
        }

        void Gather(Vector3 origin)
        {
            lives.Clear();
            candidates.Clear();
            foreach (var other in FindObjectsByType<PlayerLife>())
            {
                if (ReferenceEquals(other, self))
                {
                    continue;
                }

                var chest = Chest(other);
                lives.Add(other);
                candidates.Add(new PsychicCandidate(chest, CombatRules.AreHostile(self.Side, other.Side), other.IsAlive, Clear(origin, chest, other.transform)));
            }
        }

        bool Clear(Vector3 from, Vector3 to, Transform target)
        {
            var offset = to - from;
            var count = Physics.RaycastNonAlloc(from, offset.normalized, Hits, offset.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var hit = Hits[i].transform;
                if (!hit.IsChildOf(transform) && !hit.IsChildOf(target))
                {
                    return false;
                }
            }

            return true;
        }

        void Update()
        {
            if (!IsServer)
            {
                return;
            }

            for (var i = bolts.Count - 1; i >= 0; i--)
            {
                var bolt = bolts[i];
                var alive = bolt.Target != null && bolt.Target.IsAlive;
                var state = PsychicFlight.Advance(ref bolt.Position, alive ? Chest(bolt.Target) : bolt.Position, alive, Time.deltaTime);
                if (state == FlightState.Flying)
                {
                    continue;
                }

                bolts.RemoveAt(i);
                if (state == FlightState.Arrived)
                {
                    CombatHits.Apply(bolt.Target, bolt.Damage, AttackKind.Psychic);
                }
            }

            var now = NetworkManager.ServerTime.Time;
            for (var i = misses.Count - 1; i >= 0; i--)
            {
                var (due, target) = misses[i];
                if (now < due)
                {
                    continue;
                }

                misses.RemoveAt(i);
                if (target != null && target.IsAlive)
                {
                    CombatHits.Apply(target, 0, AttackKind.Psychic);
                }
            }
        }

        [Rpc(SendTo.Everyone)]
        void BoltRpc(NetworkObjectReference target, Vector3 origin, Vector3 direction, bool homing)
        {
            view.Launch(target.TryGet(out NetworkObject body) ? body : null, origin, direction, homing);
        }
    }
}
