using System.Collections.Generic;
using Game.Player;

namespace Game.Haunt
{
    public sealed partial class EchoInTheWireScenario
    {
        readonly Dictionary<ulong, bool> transmitting = new();
        (ulong id, double at)? pendingPress;

        void ResetPresses(IEnumerable<PlayerLife> heroes)
        {
            transmitting.Clear();
            pendingPress = null;
            foreach (var hero in heroes)
            {
                transmitting[hero.OwnerClientId] = IsTransmitting(hero);
            }
        }

        void ListenForPresses(IEnumerable<PlayerLife> heroes, double now)
        {
            foreach (var hero in heroes)
            {
                var id = hero.OwnerClientId;
                var on = IsTransmitting(hero);
                var was = transmitting.TryGetValue(id, out var previous) && previous;
                transmitting[id] = on;
                if (on && !was && (pendingPress is not { } press || now < press.at || (now == press.at && id < press.id)))
                {
                    pendingPress = (id, now);
                }
            }
        }

        (ulong id, double at)? TakePress()
        {
            var press = pendingPress;
            pendingPress = null;
            return press;
        }

        static bool IsTransmitting(PlayerLife hero) => hero.TryGetComponent<PlayerWalkie>(out var walkie) && walkie.IsTransmitting.Value;
    }
}
