using System;
using System.Collections.Generic;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class HauntNetwork
    {
        const float JoinCheckInterval = 0.25f;

        readonly Dictionary<PlayerTraits, Action<TraitSheet, TraitSheet>> deathWatches = new();
        readonly HashSet<ulong> startedWith = new();
        float nextJoinCheck;

        void WatchDeathsServer(SortedDictionary<ulong, PlayerLife> players)
        {
            foreach (var (clientId, life) in players)
            {
                startedWith.Add(clientId);
                var traits = life.GetComponent<PlayerTraits>();
                Action<TraitSheet, TraitSheet> watch = (before, after) => OnSheetChangedServer(life, before, after);
                traits.SheetChangedServer += watch;
                deathWatches[traits] = watch;
            }
        }

        void UnwatchDeaths()
        {
            foreach (var (traits, watch) in deathWatches)
            {
                if (traits != null)
                {
                    traits.SheetChangedServer -= watch;
                }
            }

            deathWatches.Clear();
        }

        void OnSheetChangedServer(PlayerLife life, TraitSheet before, TraitSheet after)
        {
            if (Phase != HauntPhase.Haunt || !life.IsAlive || !HauntDeath.Kills(before, after))
            {
                return;
            }

            if (!ActiveScenario.TryHandleDeathServer(life))
            {
                life.BecomeGhostServer();
            }
        }

        void GhostLateJoinersServer()
        {
            if (Phase == HauntPhase.Exploring || Time.time < nextJoinCheck)
            {
                return;
            }

            nextJoinCheck = Time.time + JoinCheckInterval;
            foreach (var (clientId, life) in PlayersInGame())
            {
                if (!startedWith.Contains(clientId) && life.IsAlive)
                {
                    life.BecomeGhostServer(showFall: false);
                }
            }
        }
    }
}
