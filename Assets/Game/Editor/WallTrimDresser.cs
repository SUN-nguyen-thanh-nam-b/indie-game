using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Editor
{
    public static class WallTrimDresser
    {
        const float PictureRailHeight = 3f;
        const float StripModule = 1f;
        const float CofferModule = 2f;

        public static void Dress(Transform room, RoomPlan plan, DoorMask doors, bool ramp)
        {
            var trim = new GameObject("Trim").transform;
            trim.SetParent(room, false);

            var faces = RoomPlanWalls.Faces(plan, doors);
            for (var i = 0; i < faces.Count; i++)
            {
                if (plan.Area(faces[i].AreaId).Theme.Panelled)
                {
                    Strip(trim, "wainscot_panel", $"Wainscot{i}_", faces[i], 0f);
                    Strip(trim, "picture_rail", $"PictureRail{i}_", faces[i], PictureRailHeight);
                }

                if (!ramp)
                {
                    Strip(trim, "crown_molding", $"Crown{i}_", faces[i], HouseGrid.RoomHeight);
                }
            }

            var doorways = RoomPlanWalls.Doorways(plan);
            for (var i = 0; i < doorways.Count; i++)
            {
                var frame = Piece(trim, "arch_frame", $"ArchFrame{i}", new Vector3(doorways[i].Center.x, 0f, doorways[i].Center.y));
                frame.localRotation = doorways[i].AlongX ? Quaternion.identity : Quaternion.Euler(0f, 90f, 0f);
            }

            foreach (var area in plan.Areas)
            {
                if (area.Theme.Coffered)
                {
                    Coffers(trim, area.Id, RoomPlanWalls.Usable(plan, area.Id));
                }
            }

            if (!ramp)
            {
                Rosettes(room, trim, plan);
            }
        }

        static void Strip(Transform trim, string part, string prefix, WallFace face, float height)
        {
            var length = (face.To - face.From).magnitude;
            var count = Mathf.Max(1, Mathf.CeilToInt(length / StripModule - 0.01f));
            var width = length / count;
            var direction = (face.To - face.From) / length;
            var normal = new Vector3(face.Normal.x, 0f, face.Normal.y);
            for (var k = 0; k < count; k++)
            {
                var along = face.From + direction * (width * (k + 0.5f));
                var piece = Piece(trim, part, $"{prefix}{k}", new Vector3(along.x, height, along.y) + normal * AreaSurfaceDresser.FaceDepth);
                piece.localRotation = Quaternion.LookRotation(normal);
                piece.localScale = new Vector3(width, 1f, 1f);
            }
        }

        static void Coffers(Transform trim, string areaId, Rect usable)
        {
            var columns = Mathf.Max(1, Mathf.RoundToInt(usable.width / CofferModule));
            var rows = Mathf.Max(1, Mathf.RoundToInt(usable.height / CofferModule));
            var size = new Vector2(usable.width / columns, usable.height / rows);
            for (var x = 0; x < columns; x++)
            {
                for (var z = 0; z < rows; z++)
                {
                    var center = new Vector3(usable.xMin + size.x * (x + 0.5f), HouseGrid.RoomHeight, usable.yMin + size.y * (z + 0.5f));
                    var piece = Piece(trim, "coffer_grid", $"Coffer_{areaId}_{x}_{z}", center);
                    piece.localScale = new Vector3(size.x / CofferModule, 1f, size.y / CofferModule);
                }
            }
        }

        static void Rosettes(Transform room, Transform trim, RoomPlan plan)
        {
            foreach (var mount in room.Cast<Transform>().Where(t => t.name.StartsWith("LampMount_")).ToList())
            {
                var areaId = mount.name.Substring("LampMount_".Length);
                if (!plan.Area(areaId).Theme.Coffered)
                {
                    var spot = mount.localPosition;
                    Piece(trim, "ceiling_rosette", $"Rosette_{areaId}", new Vector3(spot.x, HouseGrid.RoomHeight, spot.z));
                }
            }
        }

        static Transform Piece(Transform trim, string part, string name, Vector3 position)
        {
            var piece = RoomShellDresser.Place(part, trim, position, true).transform;
            piece.name = name;
            return piece;
        }
    }
}
