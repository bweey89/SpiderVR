#if UNITY_EDITOR
using System;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

/// <summary>
/// Imports the Homecoming Tech Suit archive stored in the repository, applies the
/// supplied PBR texture set to matching model materials, and builds a reusable prefab.
/// This deliberately fails loudly when the archive has no importable FBX.
/// </summary>
[InitializeOnLoad]
public static class HomecomingTechSuitImport
{
    const string Archive = "spider-man-2017-homecoming-tech-suit/source/Homecoming.zip";
    const string ModelRoot = "Assets/Models/HomecomingTechSuit";
    const string TextureSource = "spider-man-2017-homecoming-tech-suit/textures";
    const string TextureRoot = "Assets/Textures/HomecomingTechSuit";
    const string PrefabPath = "Assets/Resources/CharacterModels/HomecomingTechSuit.prefab";

    static HomecomingTechSuitImport()
    {
        // No automatic import on editor launch: build preprocessing calls Prepare explicitly.
    }

    public static void Prepare()
    {
        if (!File.Exists(Archive))
            throw new BuildFailedException("Homecoming suit archive is missing: " + Archive);

        Directory.CreateDirectory(ModelRoot);
        Directory.CreateDirectory(TextureRoot);
        if (Directory.Exists(TextureSource))
        {
            foreach (string source in Directory.GetFiles(TextureSource, "*.png", SearchOption.AllDirectories))
            {
                string target = Path.Combine(TextureRoot, Path.GetFileName(source));
                if (!File.Exists(target) || File.GetLastWriteTimeUtc(source) > File.GetLastWriteTimeUtc(target))
                    File.Copy(source, target, true);
            }
        }
        else
            throw new BuildFailedException("Homecoming texture folder is missing: " + TextureSource);
        if (!Directory.GetFiles(ModelRoot, "*.fbx", SearchOption.AllDirectories).Length.Equals(0))
        {
            // Model was extracted by a previous editor/build run.
        }
        else
        {
            using (ZipArchive zip = ZipFile.OpenRead(Archive))
            {
                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    string normalized = entry.FullName.Replace('\\', '/');
                    if (String.IsNullOrEmpty(normalized) || normalized.EndsWith("/")) continue;
                    string destination = Path.GetFullPath(Path.Combine(ModelRoot, normalized));
                    string root = Path.GetFullPath(ModelRoot) + Path.DirectorySeparatorChar;
                    if (!destination.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                        throw new BuildFailedException("Unsafe path in suit archive: " + entry.FullName);
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    entry.ExtractToFile(destination, true);
                }
            }
        }

        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        ApplyTextureMaps();
        BuildPrefab();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    static Texture2D FindTexture(string token)
    {
        string[] guids = AssetDatabase.FindAssets(token + " t:Texture2D", new[] { TextureRoot });
        if (guids.Length == 0) return null;
        Array.Sort(guids, StringComparer.Ordinal);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guids[0]));
    }

    static void ApplyTextureMaps()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { ModelRoot });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material) continue;
            string n = material.name.ToLowerInvariant();
            bool red = n.Contains("red") || n.Contains("fabric") || n.Contains("suit");
            bool blue = n.Contains("blue");
            bool lens = n.Contains("lens") || n.Contains("eye");
            bool rubber = n.Contains("rubber") || n.Contains("black");
            bool web = n.Contains("web") || n.Contains("shooter") || n.Contains("cartridge");
            bool logo = n.Contains("logo") || n.Contains("spider");

            Texture2D baseMap = null, normal = null, roughness = null, metallic = null;
            if (lens) { baseMap = FindTexture("Lens_BaseColor"); normal = FindTexture("Lens_Normal"); }
            else if (web) { baseMap = FindTexture("webshooters_BaseColor"); normal = FindTexture("webshooters_Normal"); roughness = FindTexture("webshooters_Roughness"); }
            else if (logo) { baseMap = FindTexture("FrontLogo_BaseColor"); normal = FindTexture("BackLogo_Normal"); }
            else if (rubber) { baseMap = FindTexture("Rubber_BaseColor"); normal = FindTexture("Rubber_Normal"); }
            else if (blue) { baseMap = FindTexture("blue_BaseColor"); normal = FindTexture("blue_Normal"); roughness = FindTexture("blue_Roughness"); metallic = FindTexture("blue_Metallic"); }
            else if (red) { baseMap = FindTexture("red_BaseColor"); normal = FindTexture("red_Normal"); roughness = FindTexture("red_Roughness"); metallic = FindTexture("red_Metallic"); }

            if (baseMap && material.HasProperty("_MainTex")) material.SetTexture("_MainTex", baseMap);
            if (baseMap && material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", baseMap);
            if (normal && material.HasProperty("_BumpMap"))
            {
                string normalPath = AssetDatabase.GetAssetPath(normal);
                TextureImporter ti = AssetImporter.GetAtPath(normalPath) as TextureImporter;
                if (ti != null && ti.textureType != TextureImporterType.NormalMap)
                { ti.textureType = TextureImporterType.NormalMap; ti.SaveAndReimport(); }
                material.SetTexture("_BumpMap", normal);
                material.EnableKeyword("_NORMALMAP");
            }
            if (roughness && material.HasProperty("_GlossMap"))
            {
                material.SetTexture("_GlossMap", roughness);
                material.SetFloat("_Glossiness", 1f);
                material.EnableKeyword("_SPECGLOSSMAP");
            }
            if (metallic && material.HasProperty("_MetallicGlossMap"))
            {
                material.SetTexture("_MetallicGlossMap", metallic);
                material.EnableKeyword("_METALLICGLOSSMAP");
            }
            if (lens)
            {
                material.EnableKeyword("_EMISSION");
                if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", new Color(.18f,.32f,.48f));
            }
            EditorUtility.SetDirty(material);
        }
    }

    static void BuildPrefab()
    {
        string[] models = AssetDatabase.FindAssets("t:Model", new[] { ModelRoot });
        string modelPath = null;
        foreach (string guid in models)
        {
            string candidate = AssetDatabase.GUIDToAssetPath(guid);
            if (candidate.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            { modelPath = candidate; break; }
        }
        if (String.IsNullOrEmpty(modelPath))
            throw new BuildFailedException("The Homecoming archive was extracted, but no FBX model was found. Check the archive's contents and supported format.");

        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (!model) throw new BuildFailedException("Unity could not load the Homecoming FBX: " + modelPath);

        Directory.CreateDirectory("Assets/Resources/CharacterModels");
        GameObject root = new GameObject("HomecomingTechSuit");
        GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(model);
        visual.name = "HomecomingTechSuit_Model";
        visual.transform.SetParent(root.transform, false);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;
        Animator sourceAnimator = visual.GetComponentInChildren<Animator>(true);
        Animator animator = root.AddComponent<Animator>();
        if (sourceAnimator && sourceAnimator.avatar) animator.avatar = sourceAnimator.avatar;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        UnityEngine.Object.DestroyImmediate(root);
        Debug.Log("SpiderVR: imported Homecoming Tech Suit model and generated " + PrefabPath + " from " + modelPath);
    }
}
#endif
