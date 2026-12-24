using Game.Core;
using Game.Player;

namespace Game.Haunt
{
    public interface IHauntScenario
    {
        string Id { get; }

        ulong PickTraitorServer(HauntStartContext context);

        void BeginServer();

        bool TryHandleDeathServer(PlayerLife life);

        HauntWinner EvaluateServer(HauntSnapshot snapshot);
    }
}
