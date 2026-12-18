namespace Game.Core
{
    public readonly struct RoomSpec
    {
        public RoomSpec(string id, FloorMask floors, DoorMask doors)
        {
            Id = id;
            Floors = floors;
            Doors = doors;
        }

        public string Id { get; }
        public FloorMask Floors { get; }
        public DoorMask Doors { get; }
    }

    public readonly struct PlacedRoom
    {
        public PlacedRoom(string id, GridCell cell, int rotation, DoorMask doors)
        {
            Id = id;
            Cell = cell;
            Rotation = rotation;
            Doors = doors;
        }

        public string Id { get; }
        public GridCell Cell { get; }
        public int Rotation { get; }
        public DoorMask Doors { get; }
    }

    public enum DoorState
    {
        NoDoor,
        Unexplored,
        Open,
        Sealed,
    }
}
