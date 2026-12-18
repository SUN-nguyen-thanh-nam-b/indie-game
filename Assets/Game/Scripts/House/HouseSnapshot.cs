using System;
using System.Collections.Generic;
using Game.Core;

namespace Game.House
{
    public static class HouseSnapshot
    {
        public static HouseLayout Rebuild(IEnumerable<PlacedRoomData> rooms, IEnumerable<SealedDoorData> sealedDoors,
            Func<string, RoomSpec?> specFor)
        {
            var layout = new HouseLayout();
            foreach (var room in rooms)
            {
                var spec = specFor(room.Id.ToString());
                if (spec.HasValue)
                {
                    layout.Place(spec.Value, room.Cell, room.Rotation);
                }
            }

            foreach (var door in sealedDoors)
            {
                layout.Seal(door.Cell, door.DoorSide);
            }

            return layout;
        }
    }
}
