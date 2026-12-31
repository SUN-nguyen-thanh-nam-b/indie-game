using Game.Editor;
using UnityEditor;

// Makes a prefab of every monster figure under Models/Figures and lists it in the catalog. Run after new models, before CreateMonsterPrefabs.
public static class CreateMonsterFigures
{
    public static string Run()
    {
        var catalog = MonsterFigureAssets.BuildCatalog();
        AssetDatabase.SaveAssets();
        return AssetDatabase.GetAssetPath(catalog);
    }
}
