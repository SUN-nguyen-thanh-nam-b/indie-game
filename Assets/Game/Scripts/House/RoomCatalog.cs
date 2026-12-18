using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.House
{
    [Serializable]
    public sealed class StartingRoom
    {
        public RoomDefinition Room;
        public int X;
        public int Z;
        public int Floor;
        public int Rotation;

        public GridCell Cell => new(X, Z, Floor);
    }

    [CreateAssetMenu(menuName = "Game/Room Catalog")]
    public sealed class RoomCatalog : ScriptableObject
    {
        [SerializeField] List<StartingRoom> startingRooms = new();
        [SerializeField] List<RoomDefinition> deck = new();

        public IReadOnlyList<StartingRoom> StartingRooms => startingRooms;
        public IReadOnlyList<RoomDefinition> Deck => deck;

        public IEnumerable<RoomDefinition> AllRooms => startingRooms.Select(start => start.Room).Concat(deck);

        public RoomDefinition Find(string id)
        {
            return AllRooms.FirstOrDefault(room => room != null && room.Id == id);
        }
    }
}
