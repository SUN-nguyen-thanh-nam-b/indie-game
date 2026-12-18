using System.IO;
using Game.Core;
using Game.Editor;
using Game.House;
using UnityEditor;
using UnityEngine;

public static class CreateRoomPrefabs
{
    const string RoomDir = "Assets/Game/House/Rooms";
    const string CatalogPath = "Assets/Game/House/RoomCatalog.asset";
    const string MaterialDir = "Assets/Game/Materials";

    const FloorMask Ground = FloorMask.Ground;
    const FloorMask Upper = FloorMask.Upper;
    const FloorMask Both = FloorMask.Ground | FloorMask.Upper;
    const DoorMask N = DoorMask.North;
    const DoorMask E = DoorMask.East;
    const DoorMask S = DoorMask.South;
    const DoorMask W = DoorMask.West;

    static readonly (string id, FloorMask floors, DoorMask doors)[] Rooms =
    {
        ("hall", Ground, N | E | S | W),
        ("stairs_lower", Ground, S),
        ("stairs_upper", Upper, E | W | N),
        ("parlor", Ground, N | S),
        ("kitchen", Ground, N | E),
        ("dining_room", Ground, N | E | S | W),
        ("pantry", Ground, S),
        ("library", Both, N | E | S),
        ("study", Both, S | W),
        ("bathroom", Both, S),
        ("chapel", Both, N | E | S),
        ("gallery", Upper, N | S),
        ("bedroom", Upper, S | E),
        ("nursery", Upper, S),
        ("sewing_room", Upper, N | E | S | W),
    };

    static readonly (string id, int x, int z, int floor)[] Starts =
    {
        ("hall", 0, 0, 0),
        ("stairs_lower", 0, 1, 0),
        ("stairs_upper", 0, 1, 1),
    };

    public static string Run()
    {
        Directory.CreateDirectory(RoomDir);
        Directory.CreateDirectory(MaterialDir);
        AssetDatabase.Refresh();
        var builder = new GreyboxRoomBuilder(
            Material("RoomWall", new Color(0.7f, 0.68f, 0.62f)),
            Material("DoorClosed", new Color(0.45f, 0.3f, 0.18f)),
            Material("DoorSealed", new Color(0.12f, 0.1f, 0.1f)));

        var definitions = new RoomDefinition[Rooms.Length];
        for (var i = 0; i < Rooms.Length; i++)
        {
            var (id, floors, doors) = Rooms[i];
            var floor = Material($"Floor_{id}", Color.HSVToRGB(i / (float)Rooms.Length, 0.45f, 0.5f));
            var path = $"{RoomDir}/{id}.prefab";
            var prefab = builder.SavePrefab(id, doors, floor, id == "stairs_upper", id == "stairs_lower", path);
            definitions[i] = SaveDefinition(id, floors, doors, prefab);
        }

        SaveCatalog(definitions);
        AssetDatabase.SaveAssets();
        return $"rooms={definitions.Length} catalog={CatalogPath}";
    }

    static RoomDefinition SaveDefinition(string id, FloorMask floors, DoorMask doors, GameObject prefab)
    {
        var path = $"{RoomDir}/{id}.asset";
        var definition = AssetDatabase.LoadAssetAtPath<RoomDefinition>(path);
        if (definition == null)
        {
            definition = ScriptableObject.CreateInstance<RoomDefinition>();
            AssetDatabase.CreateAsset(definition, path);
        }

        var serialized = new SerializedObject(definition);
        serialized.FindProperty("id").stringValue = id;
        serialized.FindProperty("floors").intValue = (int)floors;
        serialized.FindProperty("doors").intValue = (int)doors;
        serialized.FindProperty("prefab").objectReferenceValue = prefab;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return definition;
    }

    static void SaveCatalog(RoomDefinition[] definitions)
    {
        var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<RoomCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }

        var serialized = new SerializedObject(catalog);
        var starts = serialized.FindProperty("startingRooms");
        starts.arraySize = Starts.Length;
        for (var i = 0; i < Starts.Length; i++)
        {
            var element = starts.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("Room").objectReferenceValue = System.Array.Find(definitions, d => d.Id == Starts[i].id);
            element.FindPropertyRelative("X").intValue = Starts[i].x;
            element.FindPropertyRelative("Z").intValue = Starts[i].z;
            element.FindPropertyRelative("Floor").intValue = Starts[i].floor;
            element.FindPropertyRelative("Rotation").intValue = 0;
        }

        var deck = serialized.FindProperty("deck");
        deck.arraySize = definitions.Length - Starts.Length;
        for (var i = Starts.Length; i < definitions.Length; i++)
        {
            deck.GetArrayElementAtIndex(i - Starts.Length).objectReferenceValue = definitions[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(catalog);
    }

    static Material Material(string name, Color color)
    {
        var path = $"{MaterialDir}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_BaseColor", color);
        EditorUtility.SetDirty(material);
        return material;
    }
}
