#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// <summary>Stops an Android build whose scenes are still the empty placeholders.</summary>
public class EmptySceneGuard : IPreprocessBuildWithReport
{
    public int callbackOrder => -100;

    public void OnPreprocessBuild(BuildReport report)
    {
        foreach (var scene in EditorBuildSettings.scenes)
            if (scene.enabled && new FileInfo(scene.path).Length < 500)
                throw new BuildFailedException(scene.path + " is empty. Set the Pre-Export Method to Quest2BuildSetup.PreExport.");
    }
}
#endif
