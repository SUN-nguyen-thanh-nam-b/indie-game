using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Exploration;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class ContainerBuilder
    {
        const float Panel = 0.04f;
        const float Wall = 0.02f;
        const float TopTrayDepth = 0.22f;
        const float Leg = 0.04f;
        const float LegInset = 0.03f;
        const float LowestLegs = 0.05f;
        const string CatalogPath = "Assets/Game/Prefabs/Pickups/PickupModelCatalog.asset";
        const string ModelFolder = "Assets/Game/Art/Models/Containers";

        public static void Place(Transform room, string roomId, Material body, Material lid, RoomMeshBundle meshes)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<PickupModelCatalog>(CatalogPath);
            if (catalog == null)
            {
                throw new System.InvalidOperationException($"{CatalogPath} missing; run tools/unity/CreatePickupModels.cs first");
            }

            var props = RoomDressing.For(roomId);
            var spots = RoomContainers.For(roomId);
            for (var i = 0; i < spots.Count; i++)
            {
                var spot = spots[i];
                var root = new GameObject($"Container{i}_{spot.Kind}").transform;
                root.SetParent(room, false);
                root.localPosition = new Vector3(spot.Position.x, spot.Height, spot.Position.y);
                root.localRotation = Quaternion.Euler(0f, spot.Yaw, 0f);

                var size = RoomContainers.Size(spot.Kind);
                Hidden(root, "Body", new Vector3(0f, size.y / 2f, 0f), size, body).isStatic = true;
                var hinge = Lid(root, spot.Kind, size, lid);
                Model(spot.Kind, "body", root, true);
                Model(spot.Kind, "lid", hinge, false);
                if (NeedsLegs(spot, props))
                {
                    Legs(root, size, spot.Height, meshes);
                }

                var view = new SerializedObject(root.gameObject.AddComponent<ContainerView>());
                view.FindProperty("spot").intValue = i;
                view.FindProperty("kind").enumValueIndex = (int)spot.Kind;
                view.FindProperty("lid").objectReferenceValue = hinge;
                view.FindProperty("content").objectReferenceValue = Content(root, hinge, spot.Kind, size);
                view.FindProperty("models").objectReferenceValue = catalog;
                view.ApplyModifiedPropertiesWithoutUndo();
                foreach (var collider in root.GetComponentsInChildren<Collider>(true))
                {
                    collider.gameObject.layer = LayerMask.NameToLayer(PropLayers.Props);
                }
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
                    Hidden(hinge, "Panel", new Vector3(0f, 0f, Panel / 2f), new Vector3(size.x * 0.94f, size.y * 0.8f, Panel), material);
                    break;
                case ContainerKind.Cupboard:
                case ContainerKind.Wardrobe:
                    hinge.localPosition = new Vector3(-size.x / 2f, size.y / 2f, size.z / 2f);
                    Hidden(hinge, "Panel", new Vector3(size.x / 2f, 0f, Panel / 2f), new Vector3(size.x * 0.96f, size.y * 0.94f, Panel), material);
                    break;
                default:
                    hinge.localPosition = new Vector3(0f, size.y, -size.z / 2f);
                    Hidden(hinge, "Panel", new Vector3(0f, Panel / 2f, size.z / 2f), new Vector3(size.x, Panel, size.z), material);
                    break;
            }

            return hinge;
        }

        static Transform Content(Transform root, Transform hinge, ContainerKind kind, Vector3 size)
        {
            var content = new GameObject("Content").transform;
            if (kind == ContainerKind.Drawer)
            {
                content.SetParent(hinge, false);
                content.localPosition = new Vector3(0f, -size.y / 2f + Wall, -size.z * 0.35f);
                return content;
            }

            content.SetParent(root, false);
            content.localPosition = new Vector3(0f, kind is ContainerKind.Chest or ContainerKind.Crate ? size.y - TopTrayDepth : Wall, 0f);
            return content;
        }

        static bool NeedsLegs(ContainerSpot spot, IReadOnlyList<PropPlacement> props) =>
            spot.Kind == ContainerKind.Drawer && spot.Height > LowestLegs && !props.Any(prop => RoomDressing.Covers(prop, spot));

        static void Legs(Transform root, Vector3 size, float height, RoomMeshBundle meshes)
        {
            var wood = ArtMaterials.Load("wood_dark");
            var x = size.x / 2f - LegInset;
            var z = size.z / 2f - LegInset;
            foreach (var (sx, sz) in new[] { (-1f, -1f), (1f, -1f), (-1f, 1f), (1f, 1f) })
            {
                var leg = Cube(root, "Leg", new Vector3(sx * x, -height / 2f, sz * z), Vector3.one, wood);
                leg.GetComponent<MeshFilter>().sharedMesh = meshes.Box($"{root.name}Leg{sx}{sz}", new Vector3(Leg, height, Leg), Vector3.zero, 1f);
                Object.DestroyImmediate(leg.GetComponent<Collider>());
                leg.isStatic = true;
            }
        }

        static void Model(ContainerKind kind, string part, Transform parent, bool isStatic)
        {
            var model = RoomPropPlacer.Instantiate($"{ModelFolder}/{kind.ToString().ToLowerInvariant()}_{part}.fbx", parent);
            foreach (var child in model.GetComponentsInChildren<Transform>())
            {
                child.gameObject.isStatic = isStatic;
            }
        }

        static GameObject Hidden(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var cube = Cube(parent, name, position, size, material);
            cube.GetComponent<Renderer>().enabled = false;
            return cube;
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
