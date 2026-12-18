using Game.Core;

namespace Game.House
{
    public static class DoorPrompt
    {
        public static string KeyFor(DoorState state)
        {
            return state switch
            {
                DoorState.Unexplored => "hud.door_open",
                DoorState.Sealed => "hud.door_sealed",
                _ => null,
            };
        }

        public static bool CanRequestOpen(DoorState state)
        {
            return state == DoorState.Unexplored;
        }
    }
}
