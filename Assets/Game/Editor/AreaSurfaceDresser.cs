using Game.Core;
using UnityEngine;

namespace Game.Editor
{
    public static class AreaSurfaceDresser
    {
        const float Tile = 2f;
        internal const float FaceDepth = 0.02f;
        const float SkirtHeight = 0.12f;
        const float SkirtDepth = 0.03f;
        const float Edge = HouseGrid.CellSize / 2f;
        const float Slab = HouseGrid.SlabThickness;

        public static void Dress(Transform root, RoomPlan plan, DoorMask doors, float wallHeight, RoomMeshBundle meshes, bool floors, bool ceiling)
        {
            var holder = new GameObject("Surfaces").transform;
            holder.SetParent(root, false);
            foreach (var area in plan.Areas)
            {
                var bounds = ToCellEdge(area.Bounds);
                var size = new Vector3(bounds.width, Slab, bounds.height);
                if (floors)
                {
                    Box(holder, meshes, $"AreaFloor_{area.Id}", new Vector3(bounds.center.x, -Slab / 2f, bounds.center.y), size, area.Theme.Floor, Tile);
                }

                if (ceiling)
                {
                    var y = HouseGrid.RoomHeight + Slab / 2f;
                    Box(holder, meshes, $"AreaCeiling_{area.Id}", new Vector3(bounds.center.x, y, bounds.center.y), size, area.Theme.Ceiling, Tile);
                }
            }

            Hide(root, floors ? "Floor" : null, ceiling ? "Ceiling" : null);
            InteriorWalls(root, holder, meshes, plan.Main.Theme.Wall);
            Faces(holder, plan, doors, wallHeight, meshes);
        }

        static void Faces(Transform holder, RoomPlan plan, DoorMask doors, float wallHeight, RoomMeshBundle meshes)
        {
            var faces = RoomPlanWalls.Faces(plan, doors);
            for (var i = 0; i < faces.Count; i++)
            {
                var face = faces[i];
                var role = plan.Area(face.AreaId).Theme.Wall;
                var middle = (face.From + face.To) / 2f;
                var length = (face.To - face.From).magnitude;
                var alongX = Mathf.Abs(face.To.y - face.From.y) < 1e-3f;
                var normal = new Vector3(face.Normal.x, 0f, face.Normal.y);
                var plate = alongX ? new Vector3(length, wallHeight, FaceDepth) : new Vector3(FaceDepth, wallHeight, length);
                var at = new Vector3(middle.x, wallHeight / 2f, middle.y) + normal * (FaceDepth / 2f);
                Box(holder, meshes, $"Face{i}Visual", at, plate, role, Tile);

                var board = alongX ? new Vector3(length, SkirtHeight, SkirtDepth) : new Vector3(SkirtDepth, SkirtHeight, length);
                var boardAt = new Vector3(middle.x, SkirtHeight / 2f, middle.y) + normal * (FaceDepth + SkirtDepth / 2f);
                Box(holder, meshes, $"FaceSkirting{i}", boardAt, board, "wood_dark", 1f);
            }
        }

        static void InteriorWalls(Transform root, Transform holder, RoomMeshBundle meshes, string role)
        {
            foreach (Transform child in root)
            {
                if (!child.name.StartsWith("Interior"))
                {
                    continue;
                }

                child.GetComponent<MeshRenderer>().enabled = false;
                Box(holder, meshes, $"{child.name}Visual", child.localPosition, child.localScale, role, Tile);
            }
        }

        static void Hide(Transform root, params string[] names)
        {
            foreach (var name in names)
            {
                var block = name == null ? null : root.Find(name);
                if (block != null)
                {
                    block.GetComponent<MeshRenderer>().enabled = false;
                }
            }
        }

        static Rect ToCellEdge(Rect bounds)
        {
            float Out(float v) => Mathf.Abs(Mathf.Abs(v) - RoomClearance.InnerHalf) < 1e-3f ? Mathf.Sign(v) * Edge : v;
            return Rect.MinMaxRect(Out(bounds.xMin), Out(bounds.yMin), Out(bounds.xMax), Out(bounds.yMax));
        }

        static void Box(Transform holder, RoomMeshBundle meshes, string name, Vector3 position, Vector3 size, string role, float tile)
        {
            var mesh = meshes.Box(name, size, position, tile);
            RoomShellDresser.Visual(name, holder, position, Quaternion.identity, mesh, role);
        }
    }
}
