using Game.Core;
using UnityEngine;

namespace Game.House
{
    [CreateAssetMenu(menuName = "Game/Room Definition")]
    public sealed class RoomDefinition : ScriptableObject
    {
        [SerializeField] string id;
        [SerializeField] FloorMask floors;
        [SerializeField] DoorMask doors;
        [SerializeField] GameObject prefab;
        [SerializeField] RoomFeature feature;

        public string Id => id;
        public FloorMask Floors => floors;
        public DoorMask Doors => doors;
        public GameObject Prefab => prefab;
        public RoomFeature Feature => feature;

        public RoomSpec ToSpec()
        {
            return new RoomSpec(id, floors, doors);
        }
    }
}
