#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Editor-side content audit for the Spider VR project. Reports findings without silently changing assets.</summary>
public static class SpiderVRProjectAudit
{
    [MenuItem("Spider VR/Audit Project Content")]
    public static void RunAudit()
    {
        var report = new StringBuilder();
        int missingScripts = 0;
        int scannedScenes = 0;
        int scannedPrefabs = 0;
        report.AppendLine("SPIDER VR PROJECT CONTENT AUDIT");
        report.AppendLine("Unity target: 2022.3.62f1");
        report.AppendLine("This is a static Editor asset audit; it is not a runtime or Quest certification test.");
        report.AppendLine();

        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" });
        foreach (string guid in sceneGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            try
            {
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                scannedScenes++;
                foreach (GameObject root in scene.GetRootGameObjects())
                    missingScripts += CountMissing(root, report, path);
                EditorSceneManager.CloseScene(scene, true);
            }
            catch (System.Exception ex) { report.AppendLine("SCENE ERROR " + path + ": " + ex.Message); }
        }

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" });
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab) continue;
            scannedPrefabs++;
            missingScripts += CountMissing(prefab, report, path);
        }

        int scripts = AssetDatabase.FindAssets("t:MonoScript", new[] { "Assets/Scripts" }).Length;
        int models = CountFiles("Assets", ".fbx", ".obj", ".blend", ".gltf", ".glb");
        int textures = CountFiles("Assets", ".png", ".jpg", ".jpeg", ".tga", ".psd");
        int animationAssets = CountFiles("Assets", ".anim", ".controller");
        int audio = CountFiles("Assets", ".wav", ".mp3", ".ogg");

        report.AppendLine();
        report.AppendLine("SUMMARY");
        report.AppendLine("Scenes scanned: " + scannedScenes);
        report.AppendLine("Prefabs scanned: " + scannedPrefabs);
        report.AppendLine("C# scripts found: " + scripts);
        report.AppendLine("Missing MonoBehaviour scripts: " + missingScripts);
        report.AppendLine("Imported model files: " + models);
        report.AppendLine("Imported texture files: " + textures);
        report.AppendLine("Animator/animation files: " + animationAssets);
        report.AppendLine("Audio files: " + audio);
        AuditCampaign(report);
        report.AppendLine();
        report.AppendLine("LIMITATIONS");
        report.AppendLine("A zero missing-script count does not prove scripts compile or gameplay works.");
        report.AppendLine("This audit does not test XR hardware, input bindings, physics, boss behavior, frame rate, or APK output.");

        string output = "SpiderVR_Content_Audit.txt";
        File.WriteAllText(output, report.ToString());
        AssetDatabase.Refresh();
        Debug.Log(report.ToString());
        EditorUtility.RevealInFinder(Path.GetFullPath(output));
    }


    static void AuditCampaign(StringBuilder report)
    {
        GameObject temp = new GameObject("__SpiderVRAuditCampaignTemp");
        try
        {
            StoryCampaignDirector director = temp.AddComponent<StoryCampaignDirector>();
            int firstBoss = -1;
            System.Collections.Generic.HashSet<SpiderBossType> configured = new System.Collections.Generic.HashSet<SpiderBossType>();
            for (int i=0;i<director.campaign.Length;i++)
            {
                StoryCampaignDirector.MissionEntry mission = director.campaign[i];
                if (mission != null && mission.hasBoss)
                {
                    if (firstBoss < 0) firstBoss = i;
                    configured.Add(mission.boss);
                }
            }
            int missing = 0;
            foreach (SpiderBossType type in System.Enum.GetValues(typeof(SpiderBossType)))
                if (!configured.Contains(type)) { missing++; report.AppendLine("CAMPAIGN MISSING BOSS: " + type); }
            report.AppendLine("Campaign missions generated: " + director.campaign.Length);
            report.AppendLine("Street missions before first boss: " + (firstBoss < 0 ? 0 : firstBoss));
            report.AppendLine("Boss types in campaign: " + configured.Count + "/" + System.Enum.GetValues(typeof(SpiderBossType)).Length);
            report.AppendLine("Boss roster omissions: " + missing);
        }
        catch (System.Exception ex) { report.AppendLine("CAMPAIGN AUDIT ERROR: " + ex.Message); }
        finally { Object.DestroyImmediate(temp); }
    }

    static int CountMissing(GameObject root, StringBuilder report, string assetPath)
    {
        int count = 0;
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject);
            if (missing <= 0) continue;
            count += missing;
            report.AppendLine("MISSING SCRIPT: " + assetPath + " :: " + HierarchyPath(child));
        }
        return count;
    }

    static string HierarchyPath(Transform t)
    {
        string path = t.name;
        while (t.parent) { t = t.parent; path = t.name + "/" + path; }
        return path;
    }

    static int CountFiles(string root, params string[] extensions)
    {
        int count = 0;
        foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
            foreach (string extension in extensions)
                if (string.Equals(Path.GetExtension(file), extension, System.StringComparison.OrdinalIgnoreCase)) { count++; break; }
        return count;
    }
}
#endif
