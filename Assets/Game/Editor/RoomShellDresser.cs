using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class RoomShellDresser
    {
        const string PartsFolder = "Assets/Game/Art/Models/RoomParts";
        const float Tile = 2f;
        const float Wall = 0.2f;
        const float WallCenter = HouseGrid.CellSize / 2f - Wall / 2f;
        const float SeamOverlap = 0.02f;
        static readonly Dictionary<string, string> MainLamps = new()
        {
            ["parlor"] = "chandelier_02", ["hall"] = "chandelier_02", ["dining_room"] = "chandelier_02",
            ["library"] = "chandelier_02", ["gallery"] = "chandelier_02", ["bedroom"] = "chandelier_02",
        };

        public static string MainLampOf(string roomId) => MainLamps.GetValueOrDefault(roomId);

        public static void Dress(Transform room, string roomId, RoomTheme theme, DoorMask doors, bool ramp)
        {
            foreach (var block in room.GetComponentsInChildren<MeshRenderer>())
            {
                if (!block.enabled)
                {
                    continue;
                }

                var name = block.name;
                if (name.StartsWith("Floor"))
                {
                    Surface(block, theme.Floor);
                }
                else if (name == "Ceiling")
                {
                    Surface(block, theme.Ceiling);
                }
                else if (name.StartsWith("Wall") || name == "Lintel")
                {
                    Surface(block, theme.Wall);
                }
                else if (name == "Ramp")
                {
                    block.enabled = false;
                }
                else if (name == "Door")
                {
                    DressDoor(block);
                }
            }

            for (var i = 0; i < 4; i++)
            {
                var side = (DoorSide)i;
                if ((doors & Doors.ToMask(side)) != 0)
                {
                    Place("door_frame", room.Find($"Side{side}"), new Vector3(0f, 0f, WallCenter), true);
                }
            }

            if (ramp)
            {
                Place("staircase", room, Vector3.zero, true);
                return;
            }

            var mainMount = $"LampMount_{RoomPlans.For(roomId).Main.Id}";
            foreach (var mount in room.Cast<Transform>().Where(t => t.name.StartsWith("LampMount_")).ToList())
            {
                var spot = new Vector3(mount.localPosition.x, HouseGrid.RoomHeight, mount.localPosition.z);
                var prop = mount.name == mainMount ? MainLampOf(roomId) : null;
                var lamp = prop != null ? Chandelier(prop, room, spot) : Place("pendant_lantern", room, spot, true);
                foreach (var renderer in lamp.GetComponentsInChildren<Renderer>())
                {
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
        }

        static GameObject Chandelier(string prop, Transform room, Vector3 mount)
        {
            var holder = new GameObject(prop);
            holder.transform.SetParent(room, false);
            holder.transform.localPosition = mount;
            holder.isStatic = true;
            var model = RoomPropPlacer.Instantiate($"{RoomPropPlacer.Folder}/{prop}.fbx", holder.transform);
            model.transform.localPosition = new Vector3(0f, -PropSizes.Of(prop).y, 0f);
            return holder;
        }

        static void Surface(MeshRenderer block, string role)
        {
            block.enabled = false;
            var source = block.transform;
            var size = source.localScale;
            if (source.name == "Lintel")
            {
                size.x += SeamOverlap;
            }
            var mesh = MetricBoxMesh.Get(size, source.localPosition, Tile);
            Visual($"{source.name}Visual", source.parent, source.localPosition, source.localRotation, mesh, role);
        }

        internal static void Visual(string name, Transform parent, Vector3 position, Quaternion rotation, Mesh mesh, string role)
        {
            var visual = new GameObject(name);
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = position;
            visual.transform.localRotation = rotation;
            visual.AddComponent<MeshFilter>().sharedMesh = mesh;
            visual.AddComponent<MeshRenderer>().sharedMaterial = ArtMaterials.Load(role);
            visual.isStatic = true;
        }

        static void DressDoor(MeshRenderer block)
        {
            block.enabled = false;
            var model = Place("door", block.transform.parent, new Vector3(0f, 0f, WallCenter), false);
            var view = new SerializedObject(block.GetComponent<DoorView>());
            view.FindProperty("panel").objectReferenceValue = model.GetComponentInChildren<Renderer>();
            view.FindProperty("closedMaterial").objectReferenceValue = ArtMaterials.Load("wood_dark");
            view.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static GameObject Place(string part, Transform parent, Vector3 position, bool isStatic)
        {
            var path = $"{PartsFolder}/{part}.fbx";
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null)
            {
                throw new InvalidOperationException($"{path} missing; run tools/blender/build_room_parts.py");
            }
            var model = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            model.transform.localPosition = position;
            model.transform.localRotation = Quaternion.identity;
            ArtMaterials.Remap(model);
            foreach (var child in model.GetComponentsInChildren<Transform>())
            {
                child.gameObject.isStatic = isStatic;
            }
            return model;
        }
    }
}
