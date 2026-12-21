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
        const float Slab = HouseGrid.SlabThickness;
        const float LightRange = HouseGrid.CellSize;
        const float LampDrop = 0.75f;
        const float WarmKelvin = 2700f;
        const float StairwellX = 2.4f;
        const float RampWidth = 2f;
        const float RampRun = 6f;
        const float StairwellZ = RampRun;

        readonly Material wall;
        readonly Material door;
        readonly Material sealedDoor;
        readonly Material containerBody;
        readonly Material containerLid;

        public GreyboxRoomBuilder(Material wall, Material door, Material sealedDoor, Material containerBody, Material containerLid)
        {
            this.wall = wall;
            this.door = door;
            this.sealedDoor = sealedDoor;
            this.containerBody = containerBody;
            this.containerLid = containerLid;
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
                Block(root, "Floor", new Vector3(0f, -Slab / 2f, 0f), new Vector3(Size, Slab, Size), floor);
            }

            if (ramp)
            {
                Ramp(root, floor);
            }
            else
            {
                Block(root, "Ceiling", new Vector3(0f, Height + Slab / 2f, 0f), new Vector3(Size, Slab, Size), wall);
            }

            var wallHeight = ramp ? Height + Slab : Height;
            for (var i = 0; i < 4; i++)
            {
                var side = (DoorSide)i;
                var holder = new GameObject($"Side{side}").transform;
                holder.SetParent(root, false);
                holder.localRotation = Quaternion.Euler(0f, 90f * i, 0f);
                if ((doors & Doors.ToMask(side)) != 0)
                {
                    DoorWall(holder, side, wallHeight);
                }
                else
                {
                    Block(holder, "Wall", new Vector3(0f, wallHeight / 2f, WallCenter), new Vector3(Size, wallHeight, Wall), wall);
                }
            }

            RoomShellDresser.Dress(root, RoomPlans.For(id).Main.Theme, doors, ramp);
            ContainerBuilder.Place(root, id, containerBody, containerLid);
            RoomPropPlacer.Place(root, id);

            var light = new GameObject("Light").AddComponent<Light>();
            light.transform.SetParent(root, false);
            light.transform.localPosition = new Vector3(0f, Height - (ramp ? 0.4f : LampDrop), 0f);
            light.type = LightType.Point;
            light.range = LightRange;
            light.intensity = 6f;
            light.useColorTemperature = true;
            light.colorTemperature = WarmKelvin;
            light.shadows = LightShadows.Soft;

            var prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, path);
            Object.DestroyImmediate(root.gameObject);
            return prefab;
        }

        void DoorWall(Transform holder, DoorSide side, float height)
        {
            var width = HouseGrid.DoorWidth;
            var doorHeight = HouseGrid.DoorHeight;
            var piece = (Size - width) / 2f;
            var offset = width / 2f + piece / 2f;
            Block(holder, "WallLeft", new Vector3(-offset, height / 2f, WallCenter), new Vector3(piece, height, Wall), wall);
            Block(holder, "WallRight", new Vector3(offset, height / 2f, WallCenter), new Vector3(piece, height, Wall), wall);
            var lintel = height - doorHeight;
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
            var y = -Slab / 2f;
            Block(root, "FloorWest", new Vector3(-x, y, 0f), new Vector3(sideWidth, Slab, Size), floor);
            Block(root, "FloorEast", new Vector3(x, y, 0f), new Vector3(sideWidth, Slab, Size), floor);
            Block(root, "FloorNorth", new Vector3(0f, y, z), new Vector3(StairwellX, Slab, endDepth), floor);
            Block(root, "FloorSouth", new Vector3(0f, y, -z), new Vector3(StairwellX, Slab, endDepth), floor);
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
