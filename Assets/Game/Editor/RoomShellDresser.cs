using System;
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
        const float WallInner = HouseGrid.CellSize / 2f - Wall;
        const float FrameHalf = HouseGrid.DoorWidth / 2f + 0.1f;
        const float SkirtHeight = 0.12f;
        const float SkirtDepth = 0.03f;
        const float SeamOverlap = 0.02f;

        public static void Dress(Transform room, RoomTheme theme, DoorMask doors, bool ramp)
        {
            foreach (var block in room.GetComponentsInChildren<MeshRenderer>())
            {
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
                var holder = room.Find($"Side{side}");
                var hasDoor = (doors & Doors.ToMask(side)) != 0;
                if (hasDoor)
                {
                    Place("door_frame", holder, new Vector3(0f, 0f, WallCenter), true);
                }
                Skirting(holder, hasDoor);
            }

            if (ramp)
            {
                Place("staircase", room, Vector3.zero, true);
            }
            else
            {
                var lamp = Place("ceiling_lamp", room, new Vector3(0f, HouseGrid.RoomHeight, 0f), true);
                foreach (var renderer in lamp.GetComponentsInChildren<Renderer>())
                {
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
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

        static void Skirting(Transform holder, bool hasDoor)
        {
            var z = WallInner - SkirtDepth / 2f;
            var y = SkirtHeight / 2f;
            if (!hasDoor)
            {
                Board(holder, "Skirting", 0f, y, z, WallInner * 2f);
                return;
            }
            var length = WallInner - FrameHalf;
            var x = FrameHalf + length / 2f;
            Board(holder, "SkirtingLeft", -x, y, z, length);
            Board(holder, "SkirtingRight", x, y, z, length);
        }

        static void Board(Transform holder, string name, float x, float y, float z, float length)
        {
            var position = new Vector3(x, y, z);
            var mesh = MetricBoxMesh.Get(new Vector3(length, SkirtHeight, SkirtDepth), position, 1f);
            Visual(name, holder, position, Quaternion.identity, mesh, "wood_dark");
        }

        static void Visual(string name, Transform parent, Vector3 position, Quaternion rotation, Mesh mesh, string role)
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

        static GameObject Place(string part, Transform parent, Vector3 position, bool isStatic)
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
