using System.IO;
using Game.Core;
using Game.Editor;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Head and shoulders of every character for the main menu, taken from the same models the game draws.</summary>
public static class CreateCharacterPortraits
{
    const string Folder = "Assets/Game/Art/Textures/characters/portraits";
    const string PlayerPath = "Assets/Game/Prefabs/Player.prefab";
    const int Size = 512;
    const float Distance = 2.6f;
    const float FieldOfView = 11.5f;
    const float FaceAboveJoint = 0.03f;
    const float Turned = 18f;
    static readonly Color Dark = new(0.05f, 0.045f, 0.055f);

    public static string Run()
    {
        Directory.CreateDirectory(Folder);
        foreach (var character in CharacterRoster.All)
        {
            var path = $"{Folder}/{character.Id}.png";
            File.WriteAllBytes(path, Picture(character));
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = Size;
            importer.SaveAndReimport();
        }

        return $"{CharacterRoster.All.Count} portraits in {Folder}";
    }

    static byte[] Picture(CharacterProfile character)
    {
        var scene = EditorSceneManager.NewPreviewScene();
        var target = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 };
        var picture = new Texture2D(Size, Size, TextureFormat.RGB24, false);
        try
        {
            var body = Posed(character, scene);
            var camera = Add<Camera>(scene);
            camera.scene = scene;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Dark;
            camera.fieldOfView = FieldOfView;
            camera.targetTexture = target;
            var face = body.Bone("head").position + Vector3.up * FaceAboveJoint;
            camera.transform.position = face + Quaternion.Euler(0f, Turned, 0f) * new Vector3(0f, 0.04f, Distance);
            camera.transform.LookAt(face);
            Lamp(scene, new Vector3(35f, 180f + Turned + 40f, 0f), new Color(1f, 0.86f, 0.68f), 2.1f);
            Lamp(scene, new Vector3(5f, 180f + Turned - 60f, 0f), new Color(0.55f, 0.68f, 1f), 0.6f);
            Lamp(scene, new Vector3(25f, Turned - 30f, 0f), new Color(0.6f, 0.75f, 1f), 1.6f);

            camera.Render();
            RenderTexture.active = target;
            picture.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
            return picture.EncodeToPNG();
        }
        finally
        {
            RenderTexture.active = null;
            EditorSceneManager.ClosePreviewScene(scene);
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(picture);
        }
    }

    static CharacterBody Posed(CharacterProfile character, Scene scene)
    {
        var player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath));
        SceneManager.MoveGameObjectToScene(player, scene);
        foreach (var light in player.GetComponentsInChildren<Light>())
        {
            light.enabled = false;
        }

        var body = player.GetComponentInChildren<CharacterBody>();
        body.Dress(character, character.Outfit);
        body.GetComponent<LODGroup>().ForceLOD(0);
        CharacterModels.Clip(character.Build, "Idle").SampleAnimation(body.gameObject, 0f);
        body.GetComponentInChildren<HangingHem>().Hang();
        return body;
    }

    static void Lamp(Scene scene, Vector3 angles, Color color, float intensity)
    {
        var lamp = Add<Light>(scene);
        lamp.type = LightType.Directional;
        lamp.transform.rotation = Quaternion.Euler(angles);
        lamp.color = color;
        lamp.intensity = intensity;
        lamp.shadows = LightShadows.Soft;
    }

    static T Add<T>(Scene scene) where T : Component
    {
        var holder = new GameObject(typeof(T).Name);
        SceneManager.MoveGameObjectToScene(holder, scene);
        return holder.AddComponent<T>();
    }
}
