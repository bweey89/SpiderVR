#if UNITY_EDITOR
using System.IO;
using UnityEditor;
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
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)29;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)32;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.prototype.spidervr");
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

        // Input System only (the scripts do not use the old Input class).
        var project = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var handler = project.FindProperty("activeInputHandler");
        if (handler != null) { handler.intValue = 1; project.ApplyModifiedProperties(); }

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

    [MenuItem("Spider VR/Build Quest 2 APK")]
    public static void BuildApk()
    {
        Directory.CreateDirectory("Builds");
        var scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);
        if (scenes.Length == 0) { Debug.LogError("Run Spider VR > Build Starter Scenes first."); return; }
        BuildReport report = BuildPipeline.BuildPlayer(scenes, "Builds/SpiderVR_Quest2.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("APK build result: " + report.summary.result + " (" + report.summary.totalErrors + " errors)");
    }
}
#endif
