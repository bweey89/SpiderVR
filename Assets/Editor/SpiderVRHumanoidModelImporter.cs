#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Configures imported character FBX files for Unity Humanoid retargeting.
/// Place licensed character FBX files under Assets/Models/Characters.
/// </summary>
public sealed class SpiderVRHumanoidModelImporter : AssetPostprocessor
{
    const string CharacterFolder = "Assets/Models/Characters/";

    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith(CharacterFolder, System.StringComparison.OrdinalIgnoreCase))
            return;

        var model = (ModelImporter)assetImporter;
        model.animationType = ModelImporterAnimationType.Human;
        model.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        model.optimizeGameObjects = false;
        model.importCameras = false;
        model.importLights = false;
        model.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        model.importAnimation = true;
        model.animationCompression = ModelImporterAnimationCompression.Optimal;
    }

    [MenuItem("Spider VR/Characters/Reimport Humanoid Models")]
    static void ReimportHumanoids()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Models/Characters"))
        {
            Debug.LogWarning("Create Assets/Models/Characters and add licensed FBX character files first.");
            return;
        }

        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { CharacterFolder.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        AssetDatabase.Refresh();
        Debug.Log("Spider VR humanoid model import settings applied. Check each model's Rig tab and Avatar validity.");
    }
}
#endif
