using UnityEditor;

public sealed class TulayCharacterImporter : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if(!assetPath.StartsWith("Assets/Resources/Characters/")) return;
        var importer=(ModelImporter)assetImporter;
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.importAnimation=true;
        importer.optimizeGameObjects=false;
        importer.meshCompression=ModelImporterMeshCompression.Low;
        importer.importCameras=false;
        importer.importLights=false;
    }
}
