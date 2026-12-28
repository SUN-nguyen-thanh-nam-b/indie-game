using Game.Editor;
using UnityEditor;

// Lists every body and item under Models/Characters in the catalog the players are dressed from, with the
// animator controller and the traitor and ghost materials. Run after new models, clips or materials.
public static class CreateCharacterCatalog
{
    public static string Run()
    {
        var catalog = CharacterAssets.BuildCatalog();
        AssetDatabase.SaveAssets();
        return AssetDatabase.GetAssetPath(catalog);
    }
}
