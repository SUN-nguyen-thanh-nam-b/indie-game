using Game.Core;
using Game.Exploration;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class GreyboxContainerBuilder
    {
        const float Panel = 0.04f;

        public static void Place(Transform room, string roomId, Material body, Material lid)
        {
            var spots = RoomContainers.For(roomId);
            for (var i = 0; i < spots.Count; i++)
            {
                var spot = spots[i];
                var root = new GameObject($"Container{i}_{spot.Kind}").transform;
                root.SetParent(room, false);
                root.localPosition = new Vector3(spot.Position.x, spot.Height, spot.Position.y);
                root.localRotation = Quaternion.Euler(0f, spot.Yaw, 0f);

                var size = RoomContainers.Size(spot.Kind);
                var box = Cube(root, "Body", new Vector3(0f, size.y / 2f, 0f), size, body);
                box.isStatic = true;
                var hinge = Lid(root, spot.Kind, size, lid);

                var view = new SerializedObject(root.gameObject.AddComponent<ContainerView>());
                view.FindProperty("spot").intValue = i;
                view.FindProperty("kind").enumValueIndex = (int)spot.Kind;
                view.FindProperty("lid").objectReferenceValue = hinge;
                view.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        static Transform Lid(Transform root, ContainerKind kind, Vector3 size, Material material)
        {
            var hinge = new GameObject("Lid").transform;
            hinge.SetParent(root, false);
            switch (kind)
            {
                case ContainerKind.Drawer:
                    hinge.localPosition = new Vector3(0f, size.y / 2f, size.z / 2f);
                    Cube(hinge, "Panel", new Vector3(0f, 0f, Panel / 2f), new Vector3(size.x * 0.94f, size.y * 0.8f, Panel), material);
                    break;
                case ContainerKind.Cupboard:
                case ContainerKind.Wardrobe:
                    hinge.localPosition = new Vector3(-size.x / 2f, size.y / 2f, size.z / 2f);
                    Cube(hinge, "Panel", new Vector3(size.x / 2f, 0f, Panel / 2f), new Vector3(size.x * 0.96f, size.y * 0.94f, Panel), material);
                    break;
                default:
                    hinge.localPosition = new Vector3(0f, size.y, -size.z / 2f);
                    Cube(hinge, "Panel", new Vector3(0f, Panel / 2f, size.z / 2f), new Vector3(size.x, Panel, size.z), material);
                    break;
            }

            return hinge;
        }

        static GameObject Cube(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = position;
            cube.transform.localScale = size;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            return cube;
        }
    }
}
