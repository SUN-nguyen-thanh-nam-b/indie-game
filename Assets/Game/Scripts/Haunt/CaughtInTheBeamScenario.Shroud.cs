using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class CaughtInTheBeamScenario
    {
        const float SeenLinger = 0.25f;

        readonly Dictionary<Monster, float> seenUntil = new();

        void LateUpdate()
        {
            if (!IsActive)
            {
                if (seenUntil.Count > 0)
                {
                    Unveil();
                }

                return;
            }

            var ghost = LocalIsGhost();
            var lamps = FindObjectsByType<PlayerFlashlight>();
            foreach (var shade in Monster.Active)
            {
                if (lamps.Any(lamp => lamp.Lights(PsychicCaster.Chest(shade), shade.transform)))
                {
                    seenUntil[shade] = Time.time + SeenLinger;
                }

                seenUntil.TryAdd(shade, 0f);
                Show(shade, ghost || Time.time < seenUntil[shade]);
            }
        }

        void Unveil()
        {
            foreach (var shade in seenUntil.Keys.Where(shade => shade != null))
            {
                Show(shade, true);
            }

            seenUntil.Clear();
        }

        static void Show(Monster shade, bool visible)
        {
            foreach (var part in shade.GetComponentsInChildren<Renderer>(true))
            {
                part.enabled = visible;
            }
        }

        bool LocalIsGhost()
        {
            var local = NetworkManager.LocalClient?.PlayerObject;
            return local != null && local.TryGetComponent<PlayerLife>(out var life) && life.IsGhost.Value;
        }
    }
}
