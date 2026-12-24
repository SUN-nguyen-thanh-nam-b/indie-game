using System;
using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public sealed class Monster : NetworkBehaviour, IDamageable
    {
        [SerializeField] MonsterKind kind;

        readonly NetworkVariable<int> health = new();
        readonly NetworkVariable<int> maxHealth = new(1);

        public MonsterKind Kind => kind;
        public MonsterStats Stats { get; private set; }
        public AttackKind Attack { get; private set; } = AttackKind.Physical;
        public CombatSide Side => CombatSide.Monster;
        public bool IsAlive => health.Value > 0;
        public float HealthFraction => Mathf.Clamp01((float)health.Value / Mathf.Max(1, maxHealth.Value));

        public event Action<Monster> DiedServer;
        public event Action HealthChanged;

        public override void OnNetworkSpawn()
        {
            health.OnValueChanged += OnHealthChanged;
            if (IsServer)
            {
                maxHealth.Value = Stats.Health;
                health.Value = Stats.Health;
            }
        }

        public override void OnNetworkDespawn()
        {
            health.OnValueChanged -= OnHealthChanged;
        }

        public void Prepare(int heroCount)
        {
            Stats = MonsterKinds.StatsFor(kind, heroCount);
        }

        public void UsePsychicServer()
        {
            RequireServer();
            if (!TryGetComponent<PsychicCaster>(out _))
            {
                throw new InvalidOperationException($"{name} has no psychic attack.");
            }

            Attack = AttackKind.Psychic;
        }

        public int DefenceLevel(AttackKind kind) => Stats.Dice;

        public void TakeHitServer(int damage, AttackKind kind)
        {
            RequireServer();
            if (!IsAlive)
            {
                return;
            }

            health.Value = Mathf.Max(0, health.Value - damage);
            if (!IsAlive)
            {
                DiedServer?.Invoke(this);
                NetworkObject.Despawn();
            }
        }

        void RequireServer()
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server changes monsters.");
            }
        }

        void OnHealthChanged(int previous, int current) => HealthChanged?.Invoke();
    }
}
