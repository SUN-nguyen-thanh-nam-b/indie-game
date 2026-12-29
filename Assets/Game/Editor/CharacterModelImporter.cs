using System.Linq;
using UnityEditor;

namespace Game.Editor
{
    public sealed class CharacterModelImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 5;

        void OnPreprocessModel()
        {
            var clips = CharacterModels.IsClipFile(assetPath);
            if (!clips && !CharacterModels.IsCharacterModel(assetPath))
            {
                return;
            }

            var importer = (ModelImporter)assetImporter;
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
            importer.bakeAxisConversion = true;
            importer.materialImportMode = clips ? ModelImporterMaterialImportMode.None : ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importBlendShapes = CharacterModels.IsBody(assetPath);
            if (importer.importBlendShapes)
            {
                importer.importBlendShapeNormals = ModelImporterNormals.None;
            }

            importer.preserveHierarchy = true;
            importer.importAnimation = clips;
        }

        void OnPreprocessAnimation()
        {
            if (!CharacterModels.IsClipFile(assetPath))
            {
                return;
            }

            var importer = (ModelImporter)assetImporter;
            importer.clipAnimations = importer.defaultClipAnimations.Select(clip =>
            {
                clip.name = clip.takeName.Substring(clip.takeName.LastIndexOf('|') + 1);
                clip.loopTime = CharacterModels.Loops(clip.name);
                clip.hasAdditiveReferencePose = CharacterModels.AddsUp(clip.name);
                clip.additiveReferencePoseFrame = clip.lastFrame;
                return clip;
            }).ToArray();
        }
    }
}
