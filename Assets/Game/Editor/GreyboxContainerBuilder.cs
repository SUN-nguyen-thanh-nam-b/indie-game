using Game.Core;
using Game.Exploration;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class GreyboxContainerBuilder
    {
        const float Panel = 0.04f;
        const float Wall = 0.02f;
        const float TopTrayDepth = 0.22f;
        const string CatalogPath = "Assets/Game/Prefabs/Pickups/PickupModelCatalog.asset";

        public static void Place(Transform room, string roomId, Material body, Material lid)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<PickupModelCatalog>(CatalogPath);
            if (catalog == null)
            {
                throw new System.InvalidOperationException($"{CatalogPath} missing; run tools/unity/CreatePickupModels.cs first");
            }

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
                box.GetComponent<Renderer>().enabled = false;
                Shell(root, spot.Kind, size, body);
                var hinge = Lid(root, spot.Kind, size, lid);
                var content = Content(root, hinge, spot.Kind, size, body);

                var view = new SerializedObject(root.gameObject.AddComponent<ContainerView>());
                view.FindProperty("spot").intValue = i;
                view.FindProperty("kind").enumValueIndex = (int)spot.Kind;
                view.FindProperty("lid").objectReferenceValue = hinge;
                view.FindProperty("content").objectReferenceValue = content;
                view.FindProperty("models").objectReferenceValue = catalog;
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

        static void Shell(Transform root, ContainerKind kind, Vector3 size, Material material)
        {
            var shell = new GameObject("Shell").transform;
            shell.SetParent(root, false);
            var halfX = size.x / 2f - Wall / 2f;
            var halfZ = size.z / 2f - Wall / 2f;
            Visual(shell, "Floor", new Vector3(0f, Wall / 2f, 0f), new Vector3(size.x, Wall, size.z), material);
            Visual(shell, "Left", new Vector3(-halfX, size.y / 2f, 0f), new Vector3(Wall, size.y, size.z), material);
            Visual(shell, "Right", new Vector3(halfX, size.y / 2f, 0f), new Vector3(Wall, size.y, size.z), material);
            Visual(shell, "Back", new Vector3(0f, size.y / 2f, -halfZ), new Vector3(size.x, size.y, Wall), material);
            if (OpensFromTop(kind))
            {
                Visual(shell, "Front", new Vector3(0f, size.y / 2f, halfZ), new Vector3(size.x, size.y, Wall), material);
            }
            else
            {
                Visual(shell, "Top", new Vector3(0f, size.y - Wall / 2f, 0f), new Vector3(size.x, Wall, size.z), material);
            }
        }

        static Transform Content(Transform root, Transform hinge, ContainerKind kind, Vector3 size, Material material)
        {
            var content = new GameObject("Content").transform;
            if (kind == ContainerKind.Drawer)
            {
                var tray = new Vector3(0f, -size.y / 2f + Wall / 2f, -size.z * 0.35f);
                Visual(hinge, "Tray", tray, new Vector3(size.x * 0.9f, Wall, size.z * 0.68f), material);
                content.SetParent(hinge, false);
                content.localPosition = tray + Vector3.up * (Wall / 2f);
                return content;
            }

            var floor = Wall;
            if (OpensFromTop(kind))
            {
                floor = size.y - TopTrayDepth;
                Visual(root, "Tray", new Vector3(0f, floor - Wall / 2f, 0f), new Vector3(size.x - 2f * Wall, Wall, size.z - 2f * Wall), material);
            }

            content.SetParent(root, false);
            content.localPosition = new Vector3(0f, floor, 0f);
            return content;
        }

        static bool OpensFromTop(ContainerKind kind) => kind is ContainerKind.Chest or ContainerKind.Crate;

        static void Visual(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var panel = Cube(parent, name, position, size, material);
            Object.DestroyImmediate(panel.GetComponent<Collider>());
            panel.isStatic = true;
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
