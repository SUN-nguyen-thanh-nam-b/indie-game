using Game.Core;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class RoomAgingApplier
    {
        public static void Apply(GameObject root, Aging aging)
        {
            if (aging == Aging.Light)
            {
                return;
            }

            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                var materials = renderer.sharedMaterials;
                for (var i = 0; i < materials.Length; i++)
                {
                    materials[i] = ArtMaterials.HeavyOf(materials[i]);
                }
                renderer.sharedMaterials = materials;
            }

            foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                var serialized = new SerializedObject(behaviour);
                var property = serialized.GetIterator();
                while (property.Next(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue is Material material)
                    {
                        property.objectReferenceValue = ArtMaterials.HeavyOf(material);
                    }
                }
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
