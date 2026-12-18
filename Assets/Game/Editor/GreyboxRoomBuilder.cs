using Game.Core;
using Game.House;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public sealed class GreyboxRoomBuilder
    {
        const float Wall = 0.2f;
        const float WallCenter = HouseGrid.CellSize / 2f - Wall / 2f;
        const float Size = HouseGrid.CellSize;
        const float Height = HouseGrid.RoomHeight;
        const float StairwellX = 2.4f;
        const float StairwellZ = 6.4f;
        const float RampWidth = 2f;
        const float RampRun = 6f;

        readonly Material wall;
        readonly Material door;
        readonly Material sealedDoor;

        public GreyboxRoomBuilder(Material wall, Material door, Material sealedDoor)
        {
            this.wall = wall;
            this.door = door;
            this.sealedDoor = sealedDoor;
        }

        public GameObject SavePrefab(string id, DoorMask doors, Material floor, bool stairwell, bool ramp, string path)
        {
            var root = new GameObject(id).transform;
            if (stairwell)
            {
                FloorWithStairwell(root, floor);
            }
            else
            {
                Block(root, "Floor", new Vector3(0f, -Wall / 2f, 0f), new Vector3(Size, Wall, Size), floor);
            }

            if (ramp)
            {
                Ramp(root, floor);
            }
            else
            {
                Block(root, "Ceiling", new Vector3(0f, Height + Wall / 2f, 0f), new Vector3(Size, Wall, Size), wall);
            }

            for (var i = 0; i < 4; i++)
            {
                var side = (DoorSide)i;
                var holder = new GameObject($"Side{side}").transform;
                holder.SetParent(root, false);
                holder.localRotation = Quaternion.Euler(0f, 90f * i, 0f);
                if ((doors & Doors.ToMask(side)) != 0)
                {
                    DoorWall(holder, side);
                }
                else
                {
                    Block(holder, "Wall", new Vector3(0f, Height / 2f, WallCenter), new Vector3(Size, Height, Wall), wall);
                }
            }

            var light = new GameObject("Light").AddComponent<Light>();
            light.transform.SetParent(root, false);
            light.transform.localPosition = new Vector3(0f, 2.6f, 0f);
            light.type = LightType.Point;
            light.range = 10f;
            light.intensity = 3f;

            var prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, path);
            Object.DestroyImmediate(root.gameObject);
            return prefab;
        }

        void DoorWall(Transform holder, DoorSide side)
        {
            var width = HouseGrid.DoorWidth;
            var doorHeight = HouseGrid.DoorHeight;
            var piece = (Size - width) / 2f;
            var offset = width / 2f + piece / 2f;
            Block(holder, "WallLeft", new Vector3(-offset, Height / 2f, WallCenter), new Vector3(piece, Height, Wall), wall);
            Block(holder, "WallRight", new Vector3(offset, Height / 2f, WallCenter), new Vector3(piece, Height, Wall), wall);
            var lintel = Height - doorHeight;
            Block(holder, "Lintel", new Vector3(0f, doorHeight + lintel / 2f, WallCenter), new Vector3(width, lintel, Wall), wall);

            var panel = Block(holder, "Door", new Vector3(0f, doorHeight / 2f, WallCenter), new Vector3(width, doorHeight, 0.1f), door);
            panel.isStatic = false;
            var view = new SerializedObject(panel.AddComponent<DoorView>());
            view.FindProperty("localSide").enumValueIndex = (int)side;
            view.FindProperty("panel").objectReferenceValue = panel.GetComponent<Renderer>();
            view.FindProperty("blocker").objectReferenceValue = panel.GetComponent<Collider>();
            view.FindProperty("closedMaterial").objectReferenceValue = door;
            view.FindProperty("sealedMaterial").objectReferenceValue = sealedDoor;
            view.ApplyModifiedPropertiesWithoutUndo();
        }

        static void FloorWithStairwell(Transform root, Material floor)
        {
            var sideWidth = (Size - StairwellX) / 2f;
            var endDepth = (Size - StairwellZ) / 2f;
            var x = (StairwellX + sideWidth) / 2f;
            var z = (StairwellZ + endDepth) / 2f;
            var y = -Wall / 2f;
            Block(root, "FloorWest", new Vector3(-x, y, 0f), new Vector3(sideWidth, Wall, Size), floor);
            Block(root, "FloorEast", new Vector3(x, y, 0f), new Vector3(sideWidth, Wall, Size), floor);
            Block(root, "FloorNorth", new Vector3(0f, y, z), new Vector3(StairwellX, Wall, endDepth), floor);
            Block(root, "FloorSouth", new Vector3(0f, y, -z), new Vector3(StairwellX, Wall, endDepth), floor);
        }

        static void Ramp(Transform root, Material material)
        {
            var rise = HouseGrid.FloorHeight;
            var angle = Mathf.Atan2(rise, RampRun);
            var length = Mathf.Sqrt(RampRun * RampRun + rise * rise);
            var center = new Vector3(0f, rise / 2f - Wall / 2f * Mathf.Cos(angle), Wall / 2f * Mathf.Sin(angle));
            var ramp = Block(root, "Ramp", center, new Vector3(RampWidth, Wall, length), material);
            ramp.transform.localRotation = Quaternion.Euler(-angle * Mathf.Rad2Deg, 0f, 0f);
        }

        static GameObject Block(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(parent, false);
            block.transform.localPosition = position;
            block.transform.localScale = size;
            block.GetComponent<Renderer>().sharedMaterial = material;
            block.isStatic = true;
            return block;
        }
    }
}
