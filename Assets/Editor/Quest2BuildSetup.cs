#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;

public static class Quest2BuildSetup
{
    [MenuItem("Spider VR/Configure Quest 2 (Android)")]
    public static void Configure()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        EditorUserBuildSettings.buildAppBundle = false;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)29;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)32;
        PlayerSettings.productName = "SpiderVR";
        PlayerSettings.companyName = "SpiderVR";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.prototype.spidervr");
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

        // Input System only. Use the serialized PlayerSettings field: the legacy
        // GetPropertyInt API does not reliably read this enum in batch mode.
        var playerSettingsObject = new SerializedObject(Resources.FindObjectsOfTypeAll<PlayerSettings>()[0]);
        var inputHandlerProperty = playerSettingsObject.FindProperty("activeInputHandler");
        if (inputHandlerProperty == null)
            throw new BuildFailedException("Could not find PlayerSettings.activeInputHandler.");
        inputHandlerProperty.intValue = 1; // Input System Package (New)
        playerSettingsObject.ApplyModifiedProperties();
        if (inputHandlerProperty.intValue != 1)
            throw new BuildFailedException("Active Input Handling must be Input System Package (New). Current value: " + inputHandlerProperty.intValue);

        // XR Plug-in Management: OpenXR loader for Android.
        XRGeneralSettingsPerBuildTarget perTarget;
        if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out perTarget))
        {
            Directory.CreateDirectory("Assets/XR");
            perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
        }
        if (!perTarget.HasSettingsForBuildTarget(BuildTargetGroup.Android))
            perTarget.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
        if (!perTarget.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android))
            perTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);
        var manager = perTarget.SettingsForBuildTarget(BuildTargetGroup.Android).Manager;
        if (!XRPackageMetadataStore.AssignLoader(manager, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android))
            Debug.LogWarning("Could not assign the OpenXR loader automatically. Tick it in XR Plug-in Management.");

        // Meta Quest support + Touch controller profile.
        FeatureHelpers.RefreshFeatures(BuildTargetGroup.Android);
        var openxr = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
        int enabled = 0;
        if (openxr != null)
            foreach (var feature in openxr.GetFeatures())
            {
                string n = feature.GetType().Name;
                if (n == "MetaQuestFeature" || n == "OculusTouchControllerProfile")
                { feature.enabled = true; EditorUtility.SetDirty(feature); enabled++; }
            }
        if (enabled < 2) Debug.LogWarning("Check Project Settings > XR > OpenXR: enable Meta Quest Support and Oculus Touch Controller Profile.");
        AssetDatabase.SaveAssets();
        Debug.Log("Quest 2 settings applied. Restart the Editor once so the input setting takes effect.");
    }

    /// <summary>Unity Build Automation "Pre-Export Method": Quest2BuildSetup.PreExport</summary>
    public static void PreExport()
    {
        HomecomingTechSuitImport.Prepare();
        SpiderVRHumanoidModelImporter.RebuildCharacterPrefabs();
        SpiderVRSceneBuilder.BuildScenes();
        Configure();
        KeepShaders();
        Validate();
    }

    // Materials are created in code, so ship one that keeps Standard + emission from being stripped.
    static void KeepShaders()
    {
        Directory.CreateDirectory("Assets/Resources");
        const string path = "Assets/Resources/KeepStandardEmission.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;
        var material = new Material(Shader.Find("Standard"));
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", Color.gray);
        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();
    }

    static void Validate()
    {
        if (LayerMask.NameToLayer("WebAnchor") < 0)
            throw new BuildFailedException("WebAnchor layer missing (user layer 8 is already taken?).");
        XRGeneralSettingsPerBuildTarget perTarget;
        EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out perTarget);
        var settings = perTarget != null ? perTarget.SettingsForBuildTarget(BuildTargetGroup.Android) : null;
        if (settings == null || settings.Manager == null || settings.Manager.activeLoaders.Count == 0)
            throw new BuildFailedException("No XR loader is assigned for Android.");
        var openxr = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
        int enabled = 0;
        if (openxr != null)
            foreach (var feature in openxr.GetFeatures())
            {
                string n = feature.GetType().Name;
                if (feature.enabled && (n == "MetaQuestFeature" || n == "OculusTouchControllerProfile")) enabled++;
            }
        if (enabled < 2) throw new BuildFailedException("Meta Quest Support / Oculus Touch profile are not enabled.");
    }

    [MenuItem("Spider VR/Build Quest 2 APK")]
    public static void BuildApk()
    {
        try
        {
            PreExport();

            var enabledScenes = System.Array.FindAll(EditorBuildSettings.scenes, s => s.enabled);
            if (enabledScenes.Length == 0)
                throw new BuildFailedException("No enabled scenes are listed in File > Build Settings. Run Spider VR > Configure Quest 2 and check the Scenes In Build list.");

            var scenePaths = System.Array.ConvertAll(enabledScenes, s => s.path);
            foreach (string scenePath in scenePaths)
            {
                if (!File.Exists(scenePath))
                    throw new BuildFailedException("A scene listed in Build Settings is missing: " + scenePath);
            }

            Directory.CreateDirectory("Builds");
            const string outputPath = "Builds/SpiderVR_Quest2.apk";
            Debug.Log("Spider VR: starting Android ARM64 APK build. Enabled scenes: " + scenePaths.Length +
                ". Output: " + outputPath);

            BuildReport report = BuildPipeline.BuildPlayer(scenePaths, outputPath, BuildTarget.Android, BuildOptions.None);
            BuildSummary summary = report.summary;
            string resultMessage = "Spider VR APK build result: " + summary.result +
                "\\nErrors: " + summary.totalErrors +
                "\\nWarnings: " + summary.totalWarnings +
                "\\nOutput: " + summary.outputPath +
                "\\nSize: " + summary.totalSize + " bytes";
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError(resultMessage);
                throw new BuildFailedException(resultMessage +
                    "\\nOpen the Console and Editor.log for the first error above this summary.");
            }

            Debug.Log(resultMessage);
            EditorUtility.RevealInFinder(Path.GetFullPath(outputPath));
        }
        catch (BuildFailedException ex)
        {
            Debug.LogError("Spider VR build stopped: " + ex.Message);
            throw;
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
            throw new BuildFailedException("Spider VR build script encountered an unexpected error: " + ex.Message);
        }
    }
}

/// <summary>
/// Prepares generated scenes and Quest XR settings for cloud/CI builds too.
/// </summary>
public sealed class SpiderVRBuildPreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder { get { return -1000; } }

    public void OnPreprocessBuild(BuildReport report)
    {
        Quest2BuildSetup.PreExport();
    }
}
#endif
