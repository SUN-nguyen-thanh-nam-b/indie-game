using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.House
{
    [RequireComponent(typeof(HouseNetwork))]
    public sealed class HouseView : MonoBehaviour
    {
        readonly Dictionary<GridCell, GameObject> builtRooms = new();
        readonly List<DoorView> doors = new();
        HouseNetwork house;

        void Awake()
        {
            house = GetComponent<HouseNetwork>();
        }

        void OnEnable()
        {
            house.LayoutChanged += Refresh;
        }

        void OnDisable()
        {
            house.LayoutChanged -= Refresh;
        }

        void Refresh()
        {
            var layout = house.Layout;
            foreach (var room in layout.Rooms)
            {
                if (!builtRooms.ContainsKey(room.Cell))
                {
                    Build(room);
                }
            }

            foreach (var door in doors)
            {
                door.Apply(layout.GetDoorState(door.Cell, door.WorldSide));
            }
        }

        void Build(PlacedRoom room)
        {
            var definition = house.Catalog.Find(room.Id);
            var rotation = Quaternion.Euler(0f, 90f * room.Rotation, 0f);
            var instance = Instantiate(definition.Prefab, HouseGrid.ToWorld(room.Cell), rotation, transform);
            instance.name = $"{room.Id} {room.Cell}";
            builtRooms.Add(room.Cell, instance);
            foreach (var door in instance.GetComponentsInChildren<DoorView>())
            {
                door.Bind(room.Cell, room.Rotation);
                doors.Add(door);
            }

            Physics.SyncTransforms();
        }
    }
}
