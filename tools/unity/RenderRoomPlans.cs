using System.IO;
using System.Linq;
using System.Text;
using Game.Core;
using Game.House;
using UnityEditor;
using UnityEngine;

public static class RenderRoomPlans
{
    const string OutDir = "Builds/room-plans";
    const int Size = 400;
    const int Columns = 5;
    const int Gap = 12;
    const float Half = HouseGrid.CellSize / 2f;
    const float Scale = Size / HouseGrid.CellSize;

    static readonly string[] Digits =
    {
        "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001",
        "111100111001111", "111100111101111", "111001001001001", "111101111101111", "111101111001111",
    };

    public static string Run()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset");
        var rooms = catalog.AllRooms.ToList();
        Directory.CreateDirectory(OutDir);
        var rows = (rooms.Count + Columns - 1) / Columns;
        var sheet = Canvas(Columns * (Size + Gap) - Gap, rows * (Size + Gap) - Gap, new Color(0.15f, 0.15f, 0.15f));
        var legend = new StringBuilder();
        for (var i = 0; i < rooms.Count; i++)
        {
            var room = rooms[i];
            var plan = RoomPlans.For(room.Id);
            var image = Render(plan, room.Doors, room.Id.StartsWith("stairs"));
            File.WriteAllBytes($"{OutDir}/{room.Id}.png", image.EncodeToPNG());
            sheet.SetPixels((i % Columns) * (Size + Gap), (rows - 1 - i / Columns) * (Size + Gap), Size, Size, image.GetPixels());
            legend.AppendLine($"{i + 1}. {room.Id}: " + string.Join(", ", plan.Areas.Select((area, n) => $"{n + 1}={area.Id}")));
        }

        File.WriteAllBytes($"{OutDir}/all.png", sheet.EncodeToPNG());
        File.WriteAllText($"{OutDir}/legend.txt", legend.ToString());
        return $"rendered {rooms.Count} plans to {OutDir}";
    }

    static Texture2D Render(RoomPlan plan, DoorMask doors, bool stairs)
    {
        var image = Canvas(Size, Size, Color.black);
        for (var i = 0; i < plan.Areas.Count; i++)
        {
            Fill(image, plan.Areas[i].Bounds, Tint(plan.Areas[i].Theme, i));
        }

        var wall = RoomPlanWalls.Thickness / 2f;
        foreach (var run in RoomPlanWalls.Interior(plan))
        {
            Fill(image, Rect.MinMaxRect(Mathf.Min(run.From.x, run.To.x) - wall, Mathf.Min(run.From.y, run.To.y) - wall,
                Mathf.Max(run.From.x, run.To.x) + wall, Mathf.Max(run.From.y, run.To.y) + wall), Color.black);
        }

        var door = HouseGrid.DoorWidth / 2f;
        if ((doors & DoorMask.North) != 0) Fill(image, Rect.MinMaxRect(-door, RoomClearance.InnerHalf, door, Half), Color.red);
        if ((doors & DoorMask.South) != 0) Fill(image, Rect.MinMaxRect(-door, -Half, door, -RoomClearance.InnerHalf), Color.red);
        if ((doors & DoorMask.East) != 0) Fill(image, Rect.MinMaxRect(RoomClearance.InnerHalf, -door, Half, door), Color.red);
        if ((doors & DoorMask.West) != 0) Fill(image, Rect.MinMaxRect(-Half, -door, -RoomClearance.InnerHalf, door), Color.red);

        if (stairs)
        {
            Outline(image, RoomDressing.StairZone, Color.yellow);
        }
        else
        {
            Circle(image, RoomClearance.CenterClearRadius, Color.white);
        }

        for (var i = 0; i < plan.Areas.Count; i++)
        {
            Number(image, plan.Areas[i].Bounds.center, i + 1);
        }

        image.Apply();
        return image;
    }

    static Color Tint(RoomTheme theme, int index)
    {
        var baseColor = theme.Wall == "wall_damask_red" ? new Color(0.5f, 0.14f, 0.14f)
            : theme.Wall == "wall_damask_green" ? new Color(0.25f, 0.42f, 0.22f)
            : theme.Wall == "wall_damask_navy" ? new Color(0.2f, 0.26f, 0.48f)
            : theme.Equals(RoomThemes.Tiled) ? new Color(0.42f, 0.55f, 0.62f)
            : theme.Equals(RoomThemes.Stone) ? new Color(0.45f, 0.45f, 0.48f)
            : new Color(0.58f, 0.46f, 0.3f);
        return baseColor * (0.8f + 0.2f * (index % 3)) + Color.black;
    }

    static Texture2D Canvas(int width, int height, Color color)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.SetPixels(Enumerable.Repeat(color, width * height).ToArray());
        return texture;
    }

    static int Px(float metres) => Mathf.RoundToInt((metres + Half) * Scale);

    static void Fill(Texture2D image, Rect rect, Color color)
    {
        for (var x = Mathf.Max(0, Px(rect.xMin)); x < Mathf.Min(Size, Px(rect.xMax)); x++)
        {
            for (var y = Mathf.Max(0, Px(rect.yMin)); y < Mathf.Min(Size, Px(rect.yMax)); y++)
            {
                image.SetPixel(x, y, color);
            }
        }
    }

    static void Outline(Texture2D image, Rect rect, Color color)
    {
        var px = 1f / Scale;
        Fill(image, Rect.MinMaxRect(rect.xMin, rect.yMin, rect.xMax, rect.yMin + 2 * px), color);
        Fill(image, Rect.MinMaxRect(rect.xMin, rect.yMax - 2 * px, rect.xMax, rect.yMax), color);
        Fill(image, Rect.MinMaxRect(rect.xMin, rect.yMin, rect.xMin + 2 * px, rect.yMax), color);
        Fill(image, Rect.MinMaxRect(rect.xMax - 2 * px, rect.yMin, rect.xMax, rect.yMax), color);
    }

    static void Circle(Texture2D image, float radius, Color color)
    {
        for (var step = 0; step < 720; step++)
        {
            var angle = step * Mathf.PI / 360f;
            image.SetPixel(Px(Mathf.Cos(angle) * radius), Px(Mathf.Sin(angle) * radius), color);
        }
    }

    static void Number(Texture2D image, Vector2 at, int value)
    {
        const int dot = 5;
        var pattern = Digits[value % 10];
        var left = Px(at.x) - 3 * dot / 2;
        var top = Px(at.y) + 5 * dot / 2;
        for (var row = 0; row < 5; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                var on = pattern[row * 3 + column] == '1';
                for (var dx = -1; dx <= dot; dx++)
                {
                    for (var dy = -1; dy <= dot; dy++)
                    {
                        var inside = dx >= 0 && dx < dot && dy >= 0 && dy < dot;
                        if (on && inside) image.SetPixel(left + column * dot + dx, top - row * dot - dy, Color.white);
                        else if (on && image.GetPixel(left + column * dot + dx, top - row * dot - dy) != Color.white)
                            image.SetPixel(left + column * dot + dx, top - row * dot - dy, Color.black);
                    }
                }
            }
        }
    }
}
