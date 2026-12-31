#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Imports the Quaternius CC0 base characters as Unity Humanoid models and
/// creates Resources prefabs so the city spawner can use the real skinned meshes.
/// </summary>
public sealed class SpiderVRHumanoidModelImporter : AssetPostprocessor
{
    const string CharacterFolder = "Assets/Models/Characters/QuaterniusUniversal/";
    const string PrefabFolder = "Assets/Resources/CharacterModels/";

    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith(CharacterFolder, StringComparison.OrdinalIgnoreCase))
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

    static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets,
        string[] movedAssets, string[] movedFromAssetPaths)
    {
        foreach (string path in importedAssets)
        {
            if (path.StartsWith(CharacterFolder, StringComparison.OrdinalIgnoreCase) &&
                path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            {
                EditorApplication.delayCall += RebuildCharacterPrefabs;
                break;
            }
        }
    }

    [MenuItem("Spider VR/Characters/Rebuild Quaternius NPC Prefabs")]
    public static void RebuildCharacterPrefabs()
    {
        Directory.CreateDirectory(PrefabFolder);
        BuildPrefab("Male", "QuaterniusMale");
        BuildPrefab("Female", "QuaterniusFemale");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Spider VR: rebuilt Quaternius Humanoid NPC prefabs in Resources/CharacterModels.");
    }

    static void BuildPrefab(string modelName, string prefabName)
    {
        string modelPath = CharacterFolder + modelName + ".fbx";
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (!model)
        {
            Debug.LogWarning("Spider VR: model not found at " + modelPath);
            return;
        }

        Avatar avatar = null;
        UnityEngine.Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(modelPath);
        foreach (UnityEngine.Object item in subAssets)
            if (item is Avatar) { avatar = (Avatar)item; break; }

        if (avatar == null || !avatar.isValid || !avatar.isHuman)
        {
            Debug.LogError("Spider VR: " + modelName + " did not produce a valid Humanoid Avatar. Prefab was not generated.");
            return;
        }

        GameObject root = new GameObject(prefabName);
        GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(model);
        visual.name = modelName + "_Visual";
        visual.transform.SetParent(root.transform, false);
        Animator animator = root.AddComponent<Animator>();
        animator.avatar = avatar;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        root.AddComponent<HumanoidMotionDriver>();

        string prefabPath = PrefabFolder + prefabName + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        UnityEngine.Object.DestroyImmediate(root);
    }
}
#endif
