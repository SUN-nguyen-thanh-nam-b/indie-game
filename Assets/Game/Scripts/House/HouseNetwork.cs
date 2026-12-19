using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.House
{
    public sealed class HouseNetwork : NetworkBehaviour
    {
        const float MaxDoorReach = 3f;

        [SerializeField] RoomCatalog catalog;

        readonly NetworkList<PlacedRoomData> rooms = new();
        readonly NetworkList<SealedDoorData> sealedDoors = new();
        HouseExplorer explorer;

        public static HouseNetwork Instance { get; private set; }
        public RoomCatalog Catalog => catalog;
        public HouseLayout Layout { get; private set; } = new();
        public event Action LayoutChanged;
        public event Action<PlacedRoom> RoomPlacedServer;

        public override void OnNetworkSpawn()
        {
            Instance = this;
            rooms.OnListChanged += OnRoomsChanged;
            sealedDoors.OnListChanged += OnSealedDoorsChanged;
            if (IsServer)
            {
                PlaceStartingRooms();
            }

            Rebuild();
        }

        public override void OnNetworkDespawn()
        {
            rooms.OnListChanged -= OnRoomsChanged;
            sealedDoors.OnListChanged -= OnSealedDoorsChanged;
            if (Instance == this)
            {
                Instance = null;
            }
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void RequestOpenDoorRpc(int x, int z, int floor, DoorSide side, RpcParams rpcParams = default)
        {
            var cell = new GridCell(x, z, floor);
            if (explorer == null || !IsWithinReach(rpcParams.Receive.SenderClientId, cell, side))
            {
                return;
            }

            switch (explorer.OpenDoor(cell, side, out var placed))
            {
                case OpenDoorResult.Placed:
                    rooms.Add(new PlacedRoomData(placed));
                    RoomPlacedServer?.Invoke(placed);
                    break;
                case OpenDoorResult.Sealed:
                    var door = new SealedDoorData(cell, side);
                    if (!sealedDoors.Contains(door))
                    {
                        sealedDoors.Add(door);
                    }

                    break;
            }
        }

        void PlaceStartingRooms()
        {
            var layout = new HouseLayout();
            foreach (var start in catalog.StartingRooms)
            {
                rooms.Add(new PlacedRoomData(layout.Place(start.Room.ToSpec(), start.Cell, start.Rotation)));
            }

            explorer = new HouseExplorer(layout, catalog.Deck.Select(room => room.ToSpec()), Environment.TickCount);
        }

        bool IsWithinReach(ulong clientId, GridCell cell, DoorSide side)
        {
            var player = NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId);
            return player != null && Living.Is(player)
                && Vector3.Distance(player.transform.position, HouseGrid.DoorWorldPosition(cell, side)) <= MaxDoorReach;
        }

        void OnRoomsChanged(NetworkListEvent<PlacedRoomData> change) => Rebuild();

        void OnSealedDoorsChanged(NetworkListEvent<SealedDoorData> change) => Rebuild();

        void Rebuild()
        {
            Layout = HouseSnapshot.Rebuild(Items(rooms), Items(sealedDoors), id => catalog.Find(id)?.ToSpec());
            LayoutChanged?.Invoke();
        }

        static IEnumerable<T> Items<T>(NetworkList<T> list) where T : unmanaged, IEquatable<T>
        {
            for (var i = 0; i < list.Count; i++)
            {
                yield return list[i];
            }
        }
    }
}
