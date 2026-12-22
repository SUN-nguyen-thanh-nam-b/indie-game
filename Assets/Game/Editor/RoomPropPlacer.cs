using System;
using Game.Core;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class RoomPropPlacer
    {
        public const string Folder = "Assets/Game/Art/Models/Props";

        public static void Place(Transform room, string roomId)
        {
            var holder = new GameObject("Props").transform;
            holder.SetParent(room, false);
            foreach (var prop in RoomDressing.For(roomId))
            {
                var model = Instantiate($"{Folder}/{prop.Prop}.fbx", holder);
                model.name = prop.Prop;
                model.transform.localPosition = new Vector3(prop.Position.x, prop.Elevation, prop.Position.y);
                model.transform.localRotation = Quaternion.Euler(0f, prop.Yaw, 0f);
                if (PropSizes.Group(prop.Prop) == PropSizes.DressingGroup)
                {
                    foreach (var renderer in model.GetComponentsInChildren<Renderer>())
                    {
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                }

                if (prop.Solid)
                {
                    var size = RoomDressing.Size(prop.Prop);
                    var box = model.AddComponent<BoxCollider>();
                    box.size = size;
                    box.center = new Vector3(0f, size.y / 2f, 0f);
                    model.layer = LayerMask.NameToLayer(PropLayers.Props);
                }
            }
        }

        public static GameObject Instantiate(string path, Transform parent)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null)
            {
                throw new InvalidOperationException($"{path} missing; run the Blender scripts in tools/blender");
            }

            var model = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            ArtMaterials.Remap(model);
            foreach (var child in model.GetComponentsInChildren<Transform>())
            {
                child.gameObject.isStatic = true;
            }

            return model;
        }
    }
}
