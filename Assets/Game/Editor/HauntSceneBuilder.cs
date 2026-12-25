using Game.Haunt;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class HauntSceneBuilder
    {
        const string PrefabDir = "Assets/Game/Prefabs";
        const string StrandPath = "Assets/Game/Materials/KeeperStrand.mat";

        static readonly Color Strand = new(1f, 0.72f, 0.3f);

        public static void AddScenarios(GameObject house)
        {
            house.AddComponent<HauntAnnouncer>();
            house.AddComponent<WallsHungerScenario>();
            AddSeals(house, house.AddComponent<MidnightRiteScenario>(), "Seal");
            AddSeals(house, house.AddComponent<LastSeanceScenario>(), "SeanceCandles");
            house.AddComponent<NannysLullabyScenario>();
            Set(house.AddComponent<CradleView>(), "cradlePrefab", Prefab("Cradle"));
            AddSeals(house, house.AddComponent<CountInTheDarkScenario>(), "Seal");
            AddSeals(house, house.AddComponent<EchoInTheWireScenario>(), "Seal");
            Set(house.AddComponent<FalseFrequencyScenario>(), "leverPrefab", Prefab("Lever").GetComponent<LeverView>());
            house.AddComponent<PortraitGazeScenario>();
            house.AddComponent<ShepherdOfShadesScenario>();
            house.AddComponent<CaughtInTheBeamScenario>();
            house.AddComponent<WexleyTwinsScenario>();
            house.AddComponent<MastersKeeperScenario>();
            Set(house.AddComponent<KeeperStrandView>(), "material", StrandMaterial());
        }

        static void AddSeals(GameObject house, Component source, string prefab)
        {
            var view = house.AddComponent<SealView>();
            Set(view, "source", source);
            Set(view, "sealPrefab", Prefab(prefab));
        }

        static GameObject Prefab(string name) => AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/{name}.prefab");

        static void Set(Component component, string field, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static Material StrandMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(StrandPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(material, StrandPath);
            }

            material.SetColor("_BaseColor", Strand * 2f);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
