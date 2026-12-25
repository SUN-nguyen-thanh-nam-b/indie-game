using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class HushHouseScenario
    {
        const double ToldSeconds = 4;

        readonly List<Noise> blows = new();
        readonly List<Noise> noises = new();
        readonly Dictionary<ulong, float> speaking = new();
        readonly Dictionary<ulong, bool> lights = new();
        readonly Dictionary<ulong, double> told = new();

        void StartListening(IEnumerable<PlayerLife> heroes)
        {
            blows.Clear();
            speaking.Clear();
            told.Clear();
            lights.Clear();
            foreach (var hero in heroes)
            {
                lights[hero.OwnerClientId] = hero.GetComponent<PlayerFlashlight>().IsOn.Value;
            }
        }

        void Listen(IReadOnlyList<PlayerLife> heroes, IReadOnlyList<PlayerLife> hands)
        {
            noises.Clear();
            noises.AddRange(blows);
            blows.Clear();
            foreach (var hero in heroes)
            {
                Gather(hero, Mended.Value < HushRules.MendSeconds && hands.Contains(hero));
            }

            if (HushRules.Heard(listener.transform.position, noises) is { } noise)
            {
                heardAt = Now;
                ears.Errand = noise.Position;
                Tell(noise.Maker);
            }
            else if (heroes.Count > 0 && HushRules.TooQuiet(Now - heardAt))
            {
                heardAt = Now;
                var near = heroes.OrderBy(hero => (hero.transform.position - listener.transform.position).sqrMagnitude).First();
                ears.Errand = HouseGrid.ToWorld(HouseGrid.ToCell(near.transform.position));
                Announce("too_quiet", null);
            }
        }

        void Gather(PlayerLife hero, bool hammering)
        {
            var id = hero.OwnerClientId;
            var noise = hero.GetComponent<PlayerNoise>();
            speaking[id] = HushRules.Speak(speaking.GetValueOrDefault(id), TickSeconds, noise.IsSpeaking.Value);
            var lit = hero.GetComponent<PlayerFlashlight>().IsOn.Value;
            var toggled = lights.TryGetValue(id, out var before) && before != lit;
            lights[id] = lit;

            Add(HushRules.IsSpeech(speaking[id]), NoiseKind.Speech);
            Add(hero.GetComponent<PlayerWalkie>().IsTransmitting.Value, NoiseKind.Walkie);
            Add(noise.IsSprinting.Value, NoiseKind.Sprint);
            Add(toggled, NoiseKind.Flashlight);
            Add(hammering, NoiseKind.Hammer);

            void Add(bool made, NoiseKind kind)
            {
                if (made)
                {
                    noises.Add(new Noise(kind, hero.transform.position, id));
                }
            }
        }

        void Tell(ulong maker)
        {
            if (told.TryGetValue(maker, out var at) && Now - at < ToldSeconds)
            {
                return;
            }

            told[maker] = Now;
            Announce("heard", new[] { maker });
        }
    }
}
